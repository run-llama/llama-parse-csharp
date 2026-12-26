// File manually added for the WaitForCompletion helpers. Stainless does not generate it.
// See CONTRIBUTING.md ("Modifying/Adding code").

namespace LlamaCloud.Exceptions;

/// <summary>
/// Thrown by a <c>WaitForCompletion</c> helper when the job ends without completing: it
/// failed or was cancelled.
/// </summary>
public class LlamaCloudPollingException : LlamaCloudException
{
    /// <summary>The ID of the job.</summary>
    public string JobID { get; }

    /// <summary>
    /// The job's final status as the API sent it, such as <c>FAILED</c> or <c>cancelled</c>.
    /// </summary>
    public string Status { get; }

    /// <summary>The job's error message, if the API sent one.</summary>
    public string? ErrorMessage { get; }

    public LlamaCloudPollingException(string jobID, string status, string? errorMessage)
        : base(
            string.IsNullOrEmpty(errorMessage)
                ? string.Format("Job {0} failed with status: {1}", jobID, status)
                : string.Format(
                    "Job {0} failed with status: {1} | Error: {2}",
                    jobID,
                    status,
                    errorMessage
                )
        )
    {
        JobID = jobID;
        Status = status;
        ErrorMessage = errorMessage;
    }
}
