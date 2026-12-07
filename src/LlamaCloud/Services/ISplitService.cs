using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using LlamaCloud.Core;
using LlamaCloud.Models.Split;

namespace LlamaCloud.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ISplitService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ISplitServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISplitService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Create a split job.
    ///
    /// <para>## Document input</para>
    ///
    /// <para>Set `file_input` to a file ID or a completed parse job ID (`pjb-...`).
    /// Supplying a parse job reuses its output instead of reading the document again.</para>
    ///
    /// <para>## Page selection</para>
    ///
    /// <para>`configuration.target_pages` selects which pages of a supplied parse job
    /// to split (1-based; `1-50`, `1,3,5-7`). Pages are read in ascending document
    /// order, and each segment's `pages` are the parse job's own page numbers, so
    /// segments map straight back to the original document. Requires a parse job as
    /// `file_input`; passing it with a file ID returns 400.</para>
    ///
    /// <para>## Parse settings</para>
    ///
    /// <para>`configuration.parse_tier` and `configuration.parse_config_id` control how
    /// the document is read before splitting; both are ignored when a parse job is
    /// supplied. A parse configuration restricted to a page subset (`target_pages` or
    /// `max_pages`) is rejected, since split results always number pages relative to
    /// the full document.</para>
    ///
    /// <para>The job runs asynchronously. Poll `GET /split/jobs/{split_job_id}` or
    /// register a webhook to monitor completion.</para>
    /// </summary>
    Task<SplitCreateResponse> Create(
        SplitCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List document split jobs.
    /// </summary>
    Task<SplitListPage> List(
        SplitListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a split job and its results. A job that is not in a terminal state is
    /// refused with 409; cancel it first.
    /// </summary>
    Task<JsonElement> Delete(
        SplitDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(SplitDeleteParams, CancellationToken)"/>
    Task<JsonElement> Delete(
        string splitJobID,
        SplitDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Cancel a running split job.
    ///
    /// <para>Requests cancellation; the job transitions to CANCELLED asynchronously
    /// once processing stops. Returns the job, which may still be in its current
    /// non-terminal state. Jobs already in a terminal state (COMPLETED, FAILED,
    /// CANCELLED) cannot be cancelled.</para>
    /// </summary>
    Task<SplitCancelResponse> Cancel(
        SplitCancelParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Cancel(SplitCancelParams, CancellationToken)"/>
    Task<SplitCancelResponse> Cancel(
        string splitJobID,
        SplitCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a document split job.
    /// </summary>
    Task<SplitGetResponse> Get(
        SplitGetParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Get(SplitGetParams, CancellationToken)"/>
    Task<SplitGetResponse> Get(
        string splitJobID,
        SplitGetParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a split job once it reaches a status (long-polling).
    ///
    /// <para>The request stays open until the job reaches `condition` or
    /// `timeout_seconds` passes, then returns the job as `GET
    /// /split/jobs/{split_job_id}` does. `terminal` (the default) waits for completed,
    /// failed or cancelled; `processing` returns once the job has started or finished.</para>
    ///
    /// <para>The `X-Wait-Outcome` header says why the request ended: `met` when the job
    /// reached the condition, `timeout` when the wait ended before the job got there
    /// (send the request again to keep waiting), and `skipped` when the server answered
    /// without waiting (pause a second or two before asking again).</para>
    /// </summary>
    Task<SplitGetCompletionResponse> GetCompletion(
        SplitGetCompletionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="GetCompletion(SplitGetCompletionParams, CancellationToken)"/>
    Task<SplitGetCompletionResponse> GetCompletion(
        string splitJobID,
        SplitGetCompletionParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ISplitService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ISplitServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISplitServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /api/v1/split/jobs</c>, but is otherwise the
    /// same as <see cref="ISplitService.Create(SplitCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SplitCreateResponse>> Create(
        SplitCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /api/v1/split/jobs</c>, but is otherwise the
    /// same as <see cref="ISplitService.List(SplitListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SplitListPage>> List(
        SplitListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /api/v1/split/jobs/{split_job_id}</c>, but is otherwise the
    /// same as <see cref="ISplitService.Delete(SplitDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<JsonElement>> Delete(
        SplitDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(SplitDeleteParams, CancellationToken)"/>
    Task<HttpResponse<JsonElement>> Delete(
        string splitJobID,
        SplitDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /api/v1/split/jobs/{split_job_id}/cancel</c>, but is otherwise the
    /// same as <see cref="ISplitService.Cancel(SplitCancelParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SplitCancelResponse>> Cancel(
        SplitCancelParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Cancel(SplitCancelParams, CancellationToken)"/>
    Task<HttpResponse<SplitCancelResponse>> Cancel(
        string splitJobID,
        SplitCancelParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /api/v1/split/jobs/{split_job_id}</c>, but is otherwise the
    /// same as <see cref="ISplitService.Get(SplitGetParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SplitGetResponse>> Get(
        SplitGetParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Get(SplitGetParams, CancellationToken)"/>
    Task<HttpResponse<SplitGetResponse>> Get(
        string splitJobID,
        SplitGetParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /api/v1/split/jobs/{split_job_id}/completion</c>, but is otherwise the
    /// same as <see cref="ISplitService.GetCompletion(SplitGetCompletionParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SplitGetCompletionResponse>> GetCompletion(
        SplitGetCompletionParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="GetCompletion(SplitGetCompletionParams, CancellationToken)"/>
    Task<HttpResponse<SplitGetCompletionResponse>> GetCompletion(
        string splitJobID,
        SplitGetCompletionParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
