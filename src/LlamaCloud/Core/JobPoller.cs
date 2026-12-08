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
/// <para>Plain polling sleeps before each request, starting at
/// <see cref="PollingOptions.Interval"/> and adding a second per request up to
/// <see cref="PollingOptions.MaxInterval"/>.</para>
///
/// <para>No sleep runs past <see cref="PollingOptions.Timeout"/>: once the budget is spent the
/// wait throws <see cref="LlamaCloudPollingTimeoutException"/> without another request.</para>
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
    /// Waits until <paramref name="outcome"/> reports the job as completed and returns it.
    /// </summary>
    /// <param name="jobID">The job's ID, for exception messages.</param>
    /// <param name="longPoll">Asks the <c>/completion</c> route for the job, holding the
    /// request for up to the given time.</param>
    /// <param name="get">Asks for the job without holding the request.</param>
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
        var longPolling = true;

        while (true)
        {
            T job = default!;
            var answered = false;
            var pause = TimeSpan.Zero;
            var askedAt = clock.Elapsed;
            var hold = Min(LongPollHold, Min(LongPollWindow, budget) - askedAt);
            if (longPolling && hold >= MinLongPollHold)
            {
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
            }
            if (!answered)
            {
                await SleepWithinBudget(jobID, interval, clock, budget, cancellationToken)
                    .ConfigureAwait(false);
                job = await get(cancellationToken).ConfigureAwait(false);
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

            await SleepWithinBudget(jobID, pause, clock, budget, cancellationToken)
                .ConfigureAwait(false);
            interval = Min(interval + TimeSpan.FromSeconds(1), options.MaxInterval);
        }
    }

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
    /// the budget ends, then throws <see cref="LlamaCloudPollingTimeoutException"/> if the
    /// budget is spent.
    /// </summary>
    static async Task SleepWithinBudget(
        string jobID,
        TimeSpan delay,
        Stopwatch clock,
        TimeSpan budget,
        CancellationToken cancellationToken
    )
    {
        var sleep = Min(delay, budget - clock.Elapsed);
        if (sleep > TimeSpan.Zero)
        {
            await Task.Delay(sleep, cancellationToken).ConfigureAwait(false);
        }
        var elapsed = clock.Elapsed;
        if (elapsed >= budget)
        {
            throw new LlamaCloudPollingTimeoutException(jobID, elapsed, budget);
        }
    }

    static TimeSpan Min(TimeSpan a, TimeSpan b) => a < b ? a : b;
}
