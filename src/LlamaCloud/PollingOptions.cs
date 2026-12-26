// File manually added for the WaitForCompletion helpers. Stainless does not generate it.
// See CONTRIBUTING.md ("Modifying/Adding code").

using System;
using LlamaCloud.Exceptions;

namespace LlamaCloud;

/// <summary>
/// How the <c>WaitForCompletion</c> helpers in <see cref="WaitForCompletionExtensions"/>
/// wait for a job.
/// </summary>
public sealed record class PollingOptions
{
    /// <summary>
    /// The first delay between status requests. Each later delay is one second longer, up
    /// to <see cref="MaxInterval"/>. Defaults to 1 second. A negative value makes the wait
    /// throw <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// The longest delay between status requests. Defaults to 5 seconds. A value below
    /// <see cref="Interval"/> is raised to it. A negative value makes the wait throw
    /// <see cref="ArgumentOutOfRangeException"/>.
    /// </summary>
    public TimeSpan MaxInterval { get; init; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// How long to wait for the job before throwing
    /// <see cref="LlamaCloudPollingTimeoutException"/>. Defaults to 2 hours. The job is read
    /// at least once, even with a budget shorter than <see cref="Interval"/>.
    ///
    /// <para><see cref="System.Threading.Timeout.InfiniteTimeSpan"/> waits with no limit.
    /// Long-poll requests are still held for at most 25 seconds each, and only in the
    /// wait's first minute. Any other negative value makes the wait throw
    /// <see cref="ArgumentOutOfRangeException"/>.</para>
    /// </summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromHours(2);
}
