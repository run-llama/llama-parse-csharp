// File manually added for the WaitForCompletion helpers. Stainless does not generate it.
// See CONTRIBUTING.md ("Modifying/Adding code").

using System;
using System.Globalization;

namespace LlamaCloud.Exceptions;

/// <summary>
/// Thrown by a <c>WaitForCompletion</c> helper when the job has not finished within the
/// wait's <see cref="PollingOptions.Timeout"/>. The job itself keeps running.
///
/// <para>When the last read at the end of the budget fails, its error is the
/// <see cref="Exception.InnerException"/>.</para>
/// </summary>
public class LlamaCloudPollingTimeoutException : LlamaCloudException
{
    /// <summary>The ID of the job.</summary>
    public string JobID { get; }

    /// <summary>The wait budget that ran out.</summary>
    public TimeSpan Timeout { get; }

    public LlamaCloudPollingTimeoutException(
        string jobID,
        TimeSpan elapsed,
        TimeSpan timeout,
        Exception? innerException = null
    )
        : base(
            string.Format(
                CultureInfo.InvariantCulture,
                "Polling job {0} timed out after {1:F1}s (timeout: {2}s)",
                jobID,
                elapsed.TotalSeconds,
                timeout.TotalSeconds
            ),
            innerException
        )
    {
        JobID = jobID;
        Timeout = timeout;
    }
}
