// File manually added for the WaitForCompletion helpers. Stainless does not generate it.
// See CONTRIBUTING.md ("Modifying/Adding code").

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Exceptions;

namespace LlamaCloud.Core;

/// <summary>
/// Where a polled job stands. <see cref="JobOutcome.Failed"/> covers failed and cancelled jobs.
/// </summary>
enum JobOutcome
{
    InProgress,
    Completed,
    Failed,
}

/// <summary>
/// The wait loop behind the <c>WaitForCompletion</c> helpers.
///
/// <para>For the first <see cref="LongPollWindow"/> of a wait it asks the product's
/// <c>/completion</c> route, which holds each request open until the job ends or the hold
/// passes. Any error from a held request, such as a server without the route, switches the
/// rest of the wait to plain polling of the job. So does the end of the window, or less than
/// <see cref="MinLongPollHold"/> of the window or the budget left.</para>
///
/// <para>At most <see cref="LongPollPermits"/> held requests run at once per process. A
/// wait that finds none free polls plainly that round and tries again on the next.</para>
///
/// <para>Plain polling sleeps before each request, starting at
/// <see cref="PollingOptions.Interval"/> and adding a second per request up to
/// <see cref="PollingOptions.MaxInterval"/> (raised to the interval when smaller).</para>
///
/// <para>No sleep runs past <see cref="PollingOptions.Timeout"/>. A sleep that reaches it is
/// followed by one last read, so the job is always read at least once. That read has no
/// retries and a request timeout of at most <see cref="FinalReadTimeout"/>. If it fails with
/// an error another read could fix (408, 429, 5xx, I/O, its own timeout), the wait throws
/// <see cref="LlamaCloudPollingTimeoutException"/> with the error inside; other errors, such
/// as not found or unauthorized, are rethrown as they are. A wait whose budget is spent
/// before a sleep, after a read was tried, throws without another read.</para>
/// </summary>
static class JobPoller
{
    /// <summary>The longest hold of one long-poll request.</summary>
    internal static readonly TimeSpan LongPollHold = TimeSpan.FromSeconds(25);

    /// <summary>The shortest hold worth a long-poll request.</summary>
    internal static readonly TimeSpan MinLongPollHold = TimeSpan.FromSeconds(1);

    /// <summary>How long a wait long-polls before it polls plainly.</summary>
    internal static readonly TimeSpan LongPollWindow = TimeSpan.FromSeconds(60);

    /// <summary>How far the HTTP timeout of a long-poll request sits above its hold.</summary>
    internal static readonly TimeSpan LongPollTimeoutMargin = TimeSpan.FromSeconds(15);

    /// <summary>The request timeout cap of the last read at the end of the budget.</summary>
    internal static readonly TimeSpan FinalReadTimeout = TimeSpan.FromSeconds(60);

    /// <summary>Waits for the given time. Tests replace it to simulate a timer that fires late.</summary>
    internal static Func<TimeSpan, CancellationToken, Task> Sleep = Task.Delay;

    /// <summary>The longest single <see cref="Task.Delay(TimeSpan, CancellationToken)"/>.</summary>
    static readonly TimeSpan MaxDelay = TimeSpan.FromMilliseconds(int.MaxValue);

    /// <summary>
    /// Bounds the held requests in flight across all waits in the process, so they don't
    /// take every connection to the API. See <see cref="LongPollPermitCount(string, int)"/>.
    /// The runtime and connection limit are read once.
    /// </summary>
    internal static readonly SemaphoreSlim LongPollPermits = new(LongPollPermitCount());

    static int LongPollPermitCount()
    {
#if NET
        return 16;
#else
        return LongPollPermitCount(
            System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
            System.Net.ServicePointManager.DefaultConnectionLimit
        );
#endif
    }

    /// <summary>
    /// The bound on held requests for a runtime. .NET Core and .NET 5+ don't cap
    /// HttpClient connections per host, so they get 16. Every other runtime, such as .NET
    /// Framework or Mono, caps them at <c>ServicePointManager.DefaultConnectionLimit</c> (2 by
    /// default), and a held request occupies one for up to 25 seconds, so the bound is one
    /// below that limit. A custom HttpClient whose handler sets its own per-server cap isn't
    /// detected.
    /// </summary>
    /// <param name="frameworkDescription">The runtime's
    /// <c>RuntimeInformation.FrameworkDescription</c>, such as ".NET 8.0.11".</param>
    /// <param name="defaultConnectionLimit">The runtime's
    /// <c>ServicePointManager.DefaultConnectionLimit</c>.</param>
    internal static int LongPollPermitCount(string frameworkDescription, int defaultConnectionLimit)
    {
        var modern =
            frameworkDescription.StartsWith(".NET Core", StringComparison.Ordinal)
            || (
                frameworkDescription.StartsWith(".NET ", StringComparison.Ordinal)
                && frameworkDescription.Length > 5
                && char.IsDigit(frameworkDescription[5])
            );
        return modern ? 16 : Math.Max(0, defaultConnectionLimit - 1);
    }

    /// <summary>
    /// Client options for one long-poll request: an HTTP timeout above the hold, and no
    /// retries, because a failed long-poll request falls back to plain polling.
    /// </summary>
    internal static ClientOptions LongPollOptions(ClientOptions options, TimeSpan hold) =>
        options with
        {
            Timeout = hold + LongPollTimeoutMargin,
            MaxRetries = 0,
        };

    /// <summary>
    /// Client options for the last read at the end of the budget: no retries, and the
    /// client's request timeout capped at <see cref="FinalReadTimeout"/>. An infinite or
    /// non-positive client timeout uses the cap.
    /// </summary>
    internal static ClientOptions FinalReadOptions(ClientOptions options)
    {
        var timeout = options.Timeout ?? ClientOptions.DefaultTimeout;
        return options with
        {
            Timeout = timeout > TimeSpan.Zero ? Min(timeout, FinalReadTimeout) : FinalReadTimeout,
            MaxRetries = 0,
        };
    }

    /// <summary>
    /// Waits until <paramref name="outcome"/> reports the job as completed and returns it.
    /// </summary>
    /// <param name="jobID">The job's ID, for exception messages.</param>
    /// <param name="longPoll">Asks the <c>/completion</c> route for the job, holding the
    /// request for up to the given time.</param>
    /// <param name="get">Asks for the job without holding the request.</param>
    /// <param name="finalGet">Asks for the job with <see cref="FinalReadOptions"/>, for the
    /// last read at the end of the budget.</param>
    /// <param name="outcome">Reads where the job stands.</param>
    /// <param name="status">Reads the job's status as the API sent it.</param>
    /// <param name="errorMessage">Reads the job's error message.</param>
    /// <param name="options">Polling intervals and the overall wait budget.</param>
    /// <param name="cancellationToken">Ends the wait with an <see cref="OperationCanceledException"/>.</param>
    /// <exception cref="LlamaCloudPollingException">The job failed or was cancelled.</exception>
    /// <exception cref="LlamaCloudPollingTimeoutException">The job did not finish within
    /// <see cref="PollingOptions.Timeout"/>.</exception>
    internal static async Task<T> WaitForCompletion<T>(
        string jobID,
        Func<TimeSpan, CancellationToken, Task<T>> longPoll,
        Func<CancellationToken, Task<T>> get,
        Func<CancellationToken, Task<T>> finalGet,
        Func<T, JobOutcome> outcome,
        Func<T, string> status,
        Func<T, string?> errorMessage,
        PollingOptions? options,
        CancellationToken cancellationToken
    )
    {
        options ??= new();
        var budget = Budget(options);
        var clock = Stopwatch.StartNew();
        var interval = options.Interval;
        var maxInterval = Max(options.Interval, options.MaxInterval);
        var longPolling = true;
        // A held or plain read has been tried.
        var attempted = false;
        // The last sleep reached the end of the budget: the next read is the last one.
        var finalRead = false;

        while (true)
        {
            T job = default!;
            var answered = false;
            var pause = TimeSpan.Zero;
            var askedAt = clock.Elapsed;
            var hold = Min(LongPollHold, Min(LongPollWindow, budget) - askedAt);
            if (
                !finalRead
                && longPolling
                && hold >= MinLongPollHold
                && LongPollPermits.Wait(0, cancellationToken)
            )
            {
                attempted = true;
                try
                {
                    job = await longPoll(hold, cancellationToken).ConfigureAwait(false);
                    answered = true;
                    // Answered before the interval passed: wait out the rest of it.
                    pause = interval - (clock.Elapsed - askedAt);
                }
                catch (Exception)
                {
                    // A cancelled wait ends here. Any other error switches to plain polling.
                    cancellationToken.ThrowIfCancellationRequested();
                    longPolling = false;
                }
                finally
                {
                    LongPollPermits.Release();
                }
            }
            if (!answered)
            {
                if (!finalRead)
                {
                    var elapsedBefore = clock.Elapsed;
                    if (attempted && elapsedBefore >= budget)
                    {
                        throw new LlamaCloudPollingTimeoutException(
                            jobID,
                            elapsedBefore,
                            options.Timeout
                        );
                    }
                    finalRead = await SleepWithinBudget(interval, clock, budget, cancellationToken)
                        .ConfigureAwait(false);
                }
                job = finalRead
                    ? await FinalRead(jobID, finalGet, clock, options, cancellationToken)
                        .ConfigureAwait(false)
                    : await get(cancellationToken).ConfigureAwait(false);
                attempted = true;
            }

            var state = outcome(job);
            if (state == JobOutcome.Completed)
            {
                return job;
            }
            if (state == JobOutcome.Failed)
            {
                throw new LlamaCloudPollingException(jobID, status(job), errorMessage(job));
            }

            var elapsed = clock.Elapsed;
            if (finalRead || elapsed >= budget)
            {
                throw new LlamaCloudPollingTimeoutException(jobID, elapsed, options.Timeout);
            }

            finalRead = await SleepWithinBudget(pause, clock, budget, cancellationToken)
                .ConfigureAwait(false);
            // Grows by a second up to maxInterval, without overflowing near TimeSpan.MaxValue.
            interval =
                maxInterval - interval <= TimeSpan.FromSeconds(1)
                    ? maxInterval
                    : interval + TimeSpan.FromSeconds(1);
        }
    }

    /// <summary>
    /// The last read at the end of the budget. A failure another read could fix throws
    /// <see cref="LlamaCloudPollingTimeoutException"/> with the error as its inner exception.
    /// The caller's cancellation and errors in <see cref="IsPermanent"/> propagate as they are.
    /// </summary>
    static async Task<T> FinalRead<T>(
        string jobID,
        Func<CancellationToken, Task<T>> finalGet,
        Stopwatch clock,
        PollingOptions options,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await finalGet(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception e) when (!IsPermanent(e))
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new LlamaCloudPollingTimeoutException(jobID, clock.Elapsed, options.Timeout, e);
        }
    }

    /// <summary>
    /// Whether another read won't fix the error: a 4xx response other than 408 and 429 (such
    /// as not found, unauthorized or bad request), or a response the SDK can't use.
    /// </summary>
    static bool IsPermanent(Exception e) =>
        e is LlamaCloudInvalidDataException
        || (
            e is LlamaCloudApiException api
            && (int)api.StatusCode is >= 400 and < 500 and not 408 and not 429
        );

    /// <summary>
    /// Checks <paramref name="pollingOptions"/> and returns the wait budget.
    /// <see cref="Timeout.InfiniteTimeSpan"/> becomes <see cref="TimeSpan.MaxValue"/>, a
    /// budget that never runs out.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">An interval is negative, or the timeout
    /// is negative and not <see cref="Timeout.InfiniteTimeSpan"/>.</exception>
    static TimeSpan Budget(PollingOptions pollingOptions)
    {
        if (pollingOptions.Interval < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pollingOptions),
                pollingOptions.Interval,
                "PollingOptions.Interval must not be negative."
            );
        }
        if (pollingOptions.MaxInterval < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pollingOptions),
                pollingOptions.MaxInterval,
                "PollingOptions.MaxInterval must not be negative."
            );
        }
        if (pollingOptions.Timeout == Timeout.InfiniteTimeSpan)
        {
            return TimeSpan.MaxValue;
        }
        if (pollingOptions.Timeout < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pollingOptions),
                pollingOptions.Timeout,
                "PollingOptions.Timeout must not be negative, except Timeout.InfiniteTimeSpan."
            );
        }
        return pollingOptions.Timeout;
    }

    /// <summary>
    /// Sleeps for <paramref name="delay"/> (none if it is zero or negative), cut short where
    /// the budget ends, in steps of at most <see cref="MaxDelay"/>. Returns whether the sleep
    /// reached the end of a finite budget: it was cut short there, or by the clock a late
    /// timer ended it past the budget.
    /// </summary>
    static async Task<bool> SleepWithinBudget(
        TimeSpan delay,
        Stopwatch clock,
        TimeSpan budget,
        CancellationToken cancellationToken
    )
    {
        var left = budget - clock.Elapsed;
        var sleep = Min(delay, left);
        while (sleep > TimeSpan.Zero)
        {
            var step = Min(sleep, MaxDelay);
            await Sleep(step, cancellationToken).ConfigureAwait(false);
            sleep -= step;
        }
        return budget != TimeSpan.MaxValue && (delay >= left || clock.Elapsed >= budget);
    }

    static TimeSpan Min(TimeSpan a, TimeSpan b) => a < b ? a : b;

    static TimeSpan Max(TimeSpan a, TimeSpan b) => a > b ? a : b;
}
