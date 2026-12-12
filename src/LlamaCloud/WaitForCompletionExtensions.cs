// File manually added for the WaitForCompletion helpers. Stainless does not generate it.
// See CONTRIBUTING.md ("Modifying/Adding code").

using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Classify;
using LlamaCloud.Models.Extract;
using LlamaCloud.Models.Parsing;
using LlamaCloud.Models.Split;
using LlamaCloud.Services;

namespace LlamaCloud;

/// <summary>
/// Waits for a Parse, Extract, Classify or Split job to finish.
///
/// <para>For its first minute a wait asks the product's <c>/completion</c> route, which
/// holds each request open (up to 25 seconds) until the job ends. If that route errors,
/// for example on a server without it, or the minute passes, the wait polls the job
/// instead, at the intervals in <see cref="PollingOptions"/>.</para>
///
/// <para>At most 16 held requests run at once per process, or one fewer than
/// <c>ServicePointManager.DefaultConnectionLimit</c> on runtimes that cap connections per
/// host, such as .NET Framework and Mono. A wait beyond that polls plainly until one frees
/// up. A custom HttpClient whose handler sets its own per-server cap isn't detected.</para>
/// </summary>
public static class WaitForCompletionExtensions
{
    /// <summary>
    /// Waits for a parse job to complete and returns it.
    /// </summary>
    /// <param name="service">The Parse service.</param>
    /// <param name="jobID">The ID of the parse job.</param>
    /// <param name="parameters">The query for each status request, such as
    /// <see cref="ParsingGetParams.Expand"/>. The completed job is returned with it.</param>
    /// <param name="pollingOptions">Polling intervals and the wait budget.</param>
    /// <param name="cancellationToken">Ends the wait with an
    /// <see cref="System.OperationCanceledException"/>.</param>
    /// <exception cref="LlamaCloudPollingException">The job failed or was cancelled.</exception>
    /// <exception cref="LlamaCloudPollingTimeoutException">The job did not finish within
    /// <see cref="PollingOptions.Timeout"/>.</exception>
    public static Task<ParsingGetResponse> WaitForCompletion(
        this IParsingService service,
        string jobID,
        ParsingGetParams? parameters = null,
        PollingOptions? pollingOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();
        return JobPoller.WaitForCompletion(
            jobID,
            async (hold, token) =>
            {
                var job = await service
                    .WithOptions(options => JobPoller.LongPollOptions(options, hold))
                    .GetCompletion(
                        new ParsingGetCompletionParams(
                            parameters.RawHeaderData,
                            parameters.RawQueryData
                        )
                        {
                            JobID = jobID,
                            TimeoutSeconds = hold.TotalSeconds,
                        },
                        token
                    )
                    .ConfigureAwait(false);
                return ParsingGetResponse.FromRawUnchecked(job.RawData);
            },
            token => service.Get(jobID, parameters, token),
            token => service.WithOptions(JobPoller.FinalReadOptions).Get(jobID, parameters, token),
            response =>
                response.Job.Status.Value() switch
                {
                    JobStatus.Completed => JobOutcome.Completed,
                    JobStatus.Failed or JobStatus.Cancelled => JobOutcome.Failed,
                    _ => JobOutcome.InProgress,
                },
            response => response.Job.Status.Raw(),
            response => response.Job.ErrorMessage,
            pollingOptions,
            cancellationToken
        );
    }

    /// <summary>
    /// Waits for an extract job to complete and returns it.
    /// </summary>
    /// <param name="service">The Extract service.</param>
    /// <param name="jobID">The ID of the extract job.</param>
    /// <param name="parameters">The query for each status request, such as
    /// <see cref="ExtractGetParams.Expand"/>.</param>
    /// <param name="pollingOptions">Polling intervals and the wait budget.</param>
    /// <param name="cancellationToken">Ends the wait with an
    /// <see cref="System.OperationCanceledException"/>.</param>
    /// <exception cref="LlamaCloudPollingException">The job failed or was cancelled.</exception>
    /// <exception cref="LlamaCloudPollingTimeoutException">The job did not finish within
    /// <see cref="PollingOptions.Timeout"/>.</exception>
    public static Task<ExtractV2Job> WaitForCompletion(
        this IExtractService service,
        string jobID,
        ExtractGetParams? parameters = null,
        PollingOptions? pollingOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();
        return JobPoller.WaitForCompletion(
            jobID,
            (hold, token) =>
                service
                    .WithOptions(options => JobPoller.LongPollOptions(options, hold))
                    .GetCompletion(
                        new ExtractGetCompletionParams(
                            parameters.RawHeaderData,
                            parameters.RawQueryData
                        )
                        {
                            JobID = jobID,
                            TimeoutSeconds = hold.TotalSeconds,
                        },
                        token
                    ),
            token => service.Get(jobID, parameters, token),
            token => service.WithOptions(JobPoller.FinalReadOptions).Get(jobID, parameters, token),
            job =>
                job.Status switch
                {
                    "COMPLETED" => JobOutcome.Completed,
                    "FAILED" or "CANCELLED" => JobOutcome.Failed,
                    _ => JobOutcome.InProgress,
                },
            job => job.Status,
            job => job.ErrorMessage,
            pollingOptions,
            cancellationToken
        );
    }

    /// <summary>
    /// Waits for a classify job to complete and returns it.
    /// </summary>
    /// <param name="service">The Classify service.</param>
    /// <param name="jobID">The ID of the classify job.</param>
    /// <param name="parameters">The query for each status request, such as
    /// <see cref="ClassifyGetParams.Expand"/>.</param>
    /// <param name="pollingOptions">Polling intervals and the wait budget.</param>
    /// <param name="cancellationToken">Ends the wait with an
    /// <see cref="System.OperationCanceledException"/>.</param>
    /// <exception cref="LlamaCloudPollingException">The job failed or was cancelled.</exception>
    /// <exception cref="LlamaCloudPollingTimeoutException">The job did not finish within
    /// <see cref="PollingOptions.Timeout"/>.</exception>
    public static Task<ClassifyGetResponse> WaitForCompletion(
        this IClassifyService service,
        string jobID,
        ClassifyGetParams? parameters = null,
        PollingOptions? pollingOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();
        return JobPoller.WaitForCompletion(
            jobID,
            async (hold, token) =>
            {
                var job = await service
                    .WithOptions(options => JobPoller.LongPollOptions(options, hold))
                    .GetCompletion(
                        new ClassifyGetCompletionParams(
                            parameters.RawHeaderData,
                            parameters.RawQueryData
                        )
                        {
                            JobID = jobID,
                            TimeoutSeconds = hold.TotalSeconds,
                        },
                        token
                    )
                    .ConfigureAwait(false);
                return ClassifyGetResponse.FromRawUnchecked(job.RawData);
            },
            token => service.Get(jobID, parameters, token),
            token => service.WithOptions(JobPoller.FinalReadOptions).Get(jobID, parameters, token),
            job =>
                job.Status.Value() switch
                {
                    ClassifyGetResponseStatus.Completed => JobOutcome.Completed,
                    ClassifyGetResponseStatus.Failed or ClassifyGetResponseStatus.Cancelled =>
                        JobOutcome.Failed,
                    _ => JobOutcome.InProgress,
                },
            job => job.Status.Raw(),
            job => job.ErrorMessage,
            pollingOptions,
            cancellationToken
        );
    }

    /// <summary>
    /// Waits for a split job to complete and returns it. Split statuses are lowercase.
    /// </summary>
    /// <param name="service">The Split service.</param>
    /// <param name="splitJobID">The ID of the split job.</param>
    /// <param name="parameters">The query for each status request.</param>
    /// <param name="pollingOptions">Polling intervals and the wait budget.</param>
    /// <param name="cancellationToken">Ends the wait with an
    /// <see cref="System.OperationCanceledException"/>.</param>
    /// <exception cref="LlamaCloudPollingException">The job failed or was cancelled.</exception>
    /// <exception cref="LlamaCloudPollingTimeoutException">The job did not finish within
    /// <see cref="PollingOptions.Timeout"/>.</exception>
    public static Task<SplitGetResponse> WaitForCompletion(
        this ISplitService service,
        string splitJobID,
        SplitGetParams? parameters = null,
        PollingOptions? pollingOptions = null,
        CancellationToken cancellationToken = default
    )
    {
        parameters ??= new();
        return JobPoller.WaitForCompletion(
            splitJobID,
            async (hold, token) =>
            {
                var job = await service
                    .WithOptions(options => JobPoller.LongPollOptions(options, hold))
                    .GetCompletion(
                        new SplitGetCompletionParams(
                            parameters.RawHeaderData,
                            parameters.RawQueryData
                        )
                        {
                            SplitJobID = splitJobID,
                            TimeoutSeconds = hold.TotalSeconds,
                        },
                        token
                    )
                    .ConfigureAwait(false);
                return SplitGetResponse.FromRawUnchecked(job.RawData);
            },
            token => service.Get(splitJobID, parameters, token),
            token =>
                service.WithOptions(JobPoller.FinalReadOptions).Get(splitJobID, parameters, token),
            job =>
                job.Status switch
                {
                    "completed" => JobOutcome.Completed,
                    "failed" or "cancelled" => JobOutcome.Failed,
                    _ => JobOutcome.InProgress,
                },
            job => job.Status,
            job => job.ErrorMessage,
            pollingOptions,
            cancellationToken
        );
    }
}
