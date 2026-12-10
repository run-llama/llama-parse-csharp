using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using System = System;

namespace LlamaCloud.Models.Parsing;

/// <summary>
/// Parse result response with job status and optional content or metadata.
///
/// <para>The job field is always included. Other fields are included based on expand parameters.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ParsingGetCompletionResponse, ParsingGetCompletionResponseFromRaw>)
)]
public sealed record class ParsingGetCompletionResponse : JsonModel
{
    /// <summary>
    /// Parse job status and metadata
    /// </summary>
    public required ParsingGetCompletionResponseJob Job
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ParsingGetCompletionResponseJob>("job");
        }
        init { this._rawData.Set("job", value); }
    }

    /// <summary>
    /// Beta: per-page form analysis results; node types the calling SDK predates
    /// are left out.
    /// </summary>
    public ParsingGetCompletionResponseForms? Forms
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseForms>("forms");
        }
        init { this._rawData.Set("forms", value); }
    }

    /// <summary>
    /// Metadata for all extracted images.
    /// </summary>
    public ParsingGetCompletionResponseImagesContentMetadata? ImagesContentMetadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseImagesContentMetadata>(
                "images_content_metadata"
            );
        }
        init { this._rawData.Set("images_content_metadata", value); }
    }

    /// <summary>
    /// Structured JSON result (if requested)
    /// </summary>
    public ParsingGetCompletionResponseItems? Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseItems>("items");
        }
        init { this._rawData.Set("items", value); }
    }

    /// <summary>
    /// Job execution metadata (if requested)
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? JobMetadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "job_metadata"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "job_metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Markdown result (if requested)
    /// </summary>
    public ParsingGetCompletionResponseMarkdown? Markdown
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseMarkdown>("markdown");
        }
        init { this._rawData.Set("markdown", value); }
    }

    /// <summary>
    /// Full raw markdown content (if requested)
    /// </summary>
    public string? MarkdownFull
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("markdown_full");
        }
        init { this._rawData.Set("markdown_full", value); }
    }

    /// <summary>
    /// Result containing metadata (page level and general) for the parsed document.
    /// </summary>
    public ParsingGetCompletionResponseMetadata? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseMetadata>("metadata");
        }
        init { this._rawData.Set("metadata", value); }
    }

    public IReadOnlyDictionary<string, JsonElement>? RawParameters
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, JsonElement>>(
                "raw_parameters"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, JsonElement>?>(
                "raw_parameters",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Metadata including size, existence, and presigned URLs for result files
    /// </summary>
    public IReadOnlyDictionary<
        string,
        ParsingGetCompletionResponseResultContentMetadataItem
    >? ResultContentMetadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                FrozenDictionary<string, ParsingGetCompletionResponseResultContentMetadataItem>
            >("result_content_metadata");
        }
        init
        {
            this._rawData.Set<FrozenDictionary<
                string,
                ParsingGetCompletionResponseResultContentMetadataItem
            >?>(
                "result_content_metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Plain text result (if requested)
    /// </summary>
    public ParsingGetCompletionResponseText? Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseText>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    /// <summary>
    /// Full raw text content (if requested)
    /// </summary>
    public string? TextFull
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("text_full");
        }
        init { this._rawData.Set("text_full", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Job.Validate();
        this.Forms?.Validate();
        this.ImagesContentMetadata?.Validate();
        this.Items?.Validate();
        _ = this.JobMetadata;
        this.Markdown?.Validate();
        _ = this.MarkdownFull;
        this.Metadata?.Validate();
        _ = this.RawParameters;
        if (this.ResultContentMetadata != null)
        {
            foreach (var item in this.ResultContentMetadata.Values)
            {
                item.Validate();
            }
        }
        this.Text?.Validate();
        _ = this.TextFull;
    }

    public ParsingGetCompletionResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponse(ParsingGetCompletionResponse parsingGetCompletionResponse)
        : base(parsingGetCompletionResponse) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponse(ParsingGetCompletionResponseJob job)
        : this()
    {
        this.Job = job;
    }
}

class ParsingGetCompletionResponseFromRaw : IFromRawJson<ParsingGetCompletionResponse>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Parse job status and metadata
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseJob,
        ParsingGetCompletionResponseJobFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseJob : JsonModel
{
    /// <summary>
    /// Unique parse job identifier
    /// </summary>
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Project this job belongs to
    /// </summary>
    public required string ProjectID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("project_id");
        }
        init { this._rawData.Set("project_id", value); }
    }

    /// <summary>
    /// Current job status: PENDING, RUNNING, COMPLETED, FAILED, or CANCELLED
    /// </summary>
    public required ApiEnum<string, ParsingGetCompletionResponseJobStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ParsingGetCompletionResponseJobStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Creation datetime
    /// </summary>
    public System::DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Machine-readable failure reason when status is FAILED; null if it has no code
    /// </summary>
    public ApiEnum<string, ParsingGetCompletionResponseJobErrorCode>? ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ParsingGetCompletionResponseJobErrorCode>
            >("error_code");
        }
        init { this._rawData.Set("error_code", value); }
    }

    /// <summary>
    /// Error details when status is FAILED
    /// </summary>
    public string? ErrorMessage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("error_message");
        }
        init { this._rawData.Set("error_message", value); }
    }

    /// <summary>
    /// Optional display name for this parse job
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Parsing tier used for this job
    /// </summary>
    public string? Tier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("tier");
        }
        init { this._rawData.Set("tier", value); }
    }

    /// <summary>
    /// Update datetime
    /// </summary>
    public System::DateTimeOffset? UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<System::DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Usage recorded against a job.
    /// </summary>
    public ParsingGetCompletionResponseJobUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseJobUsage>("usage");
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <summary>
    /// Key/value tags associated with this job.
    /// </summary>
    public IReadOnlyDictionary<string, string>? UserMetadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FrozenDictionary<string, string>>(
                "user_metadata"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, string>?>(
                "user_metadata",
                value == null ? null : FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.ProjectID;
        this.Status.Validate();
        _ = this.CreatedAt;
        this.ErrorCode?.Raw();
        _ = this.ErrorMessage;
        _ = this.Name;
        _ = this.Tier;
        _ = this.UpdatedAt;
        this.Usage?.Validate();
        _ = this.UserMetadata;
    }

    public ParsingGetCompletionResponseJob() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseJob(
        ParsingGetCompletionResponseJob parsingGetCompletionResponseJob
    )
        : base(parsingGetCompletionResponseJob) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseJob(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseJob(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseJobFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseJob FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseJobFromRaw : IFromRawJson<ParsingGetCompletionResponseJob>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseJob FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseJob.FromRawUnchecked(rawData);
}

/// <summary>
/// Current job status: PENDING, RUNNING, COMPLETED, FAILED, or CANCELLED
/// </summary>
[JsonConverter(typeof(ParsingGetCompletionResponseJobStatusConverter))]
public enum ParsingGetCompletionResponseJobStatus
{
    Cancelled,
    Completed,
    Failed,
    Pending,
    Running,
}

sealed class ParsingGetCompletionResponseJobStatusConverter
    : JsonConverter<ParsingGetCompletionResponseJobStatus>
{
    public override ParsingGetCompletionResponseJobStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CANCELLED" => ParsingGetCompletionResponseJobStatus.Cancelled,
            "COMPLETED" => ParsingGetCompletionResponseJobStatus.Completed,
            "FAILED" => ParsingGetCompletionResponseJobStatus.Failed,
            "PENDING" => ParsingGetCompletionResponseJobStatus.Pending,
            "RUNNING" => ParsingGetCompletionResponseJobStatus.Running,
            _ => (ParsingGetCompletionResponseJobStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseJobStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParsingGetCompletionResponseJobStatus.Cancelled => "CANCELLED",
                ParsingGetCompletionResponseJobStatus.Completed => "COMPLETED",
                ParsingGetCompletionResponseJobStatus.Failed => "FAILED",
                ParsingGetCompletionResponseJobStatus.Pending => "PENDING",
                ParsingGetCompletionResponseJobStatus.Running => "RUNNING",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Machine-readable failure reason when status is FAILED; null if it has no code
/// </summary>
[JsonConverter(typeof(ParsingGetCompletionResponseJobErrorCodeConverter))]
public enum ParsingGetCompletionResponseJobErrorCode
{
    AutoModeAndCostOptimizerConflict,
    ContentPolicyRefusal,
    DocumentConversionError,
    DocumentConversionTimeout,
    DocumentTooLarge,
    FileIsCorrupt,
    FileIsEmpty,
    InputFileNotFound,
    InternalError,
    InvalidPageRange,
    InvalidTierVersionCombination,
    JobExpire,
    NoDataFoundInFile,
    OfficeFileIsBroken,
    PageFailureToleranceExceeded,
    PdfIsBroken,
    PdfIsProtected,
    ProcessingSizeLimitExceeded,
    SpreadsheetProcessingError,
    Timeout,
    UnsupportedFileType,
    UnsupportedImageFormat,
    UrlAccessForbidden,
    UrlBadRequest,
    UrlClientError,
    UrlConnectionError,
    UrlDnsError,
    UrlFetchTimeout,
    UrlGone,
    UrlNotFound,
    UrlRateLimited,
    UrlRequiresAuth,
    UrlServerError,
    UrlTlsError,
    WorkerCrash,
}

sealed class ParsingGetCompletionResponseJobErrorCodeConverter
    : JsonConverter<ParsingGetCompletionResponseJobErrorCode>
{
    public override ParsingGetCompletionResponseJobErrorCode Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT" =>
                ParsingGetCompletionResponseJobErrorCode.AutoModeAndCostOptimizerConflict,
            "CONTENT_POLICY_REFUSAL" =>
                ParsingGetCompletionResponseJobErrorCode.ContentPolicyRefusal,
            "DOCUMENT_CONVERSION_ERROR" =>
                ParsingGetCompletionResponseJobErrorCode.DocumentConversionError,
            "DOCUMENT_CONVERSION_TIMEOUT" =>
                ParsingGetCompletionResponseJobErrorCode.DocumentConversionTimeout,
            "DOCUMENT_TOO_LARGE" => ParsingGetCompletionResponseJobErrorCode.DocumentTooLarge,
            "FILE_IS_CORRUPT" => ParsingGetCompletionResponseJobErrorCode.FileIsCorrupt,
            "FILE_IS_EMPTY" => ParsingGetCompletionResponseJobErrorCode.FileIsEmpty,
            "INPUT_FILE_NOT_FOUND" => ParsingGetCompletionResponseJobErrorCode.InputFileNotFound,
            "INTERNAL_ERROR" => ParsingGetCompletionResponseJobErrorCode.InternalError,
            "INVALID_PAGE_RANGE" => ParsingGetCompletionResponseJobErrorCode.InvalidPageRange,
            "INVALID_TIER_VERSION_COMBINATION" =>
                ParsingGetCompletionResponseJobErrorCode.InvalidTierVersionCombination,
            "JOB_EXPIRE" => ParsingGetCompletionResponseJobErrorCode.JobExpire,
            "NO_DATA_FOUND_IN_FILE" => ParsingGetCompletionResponseJobErrorCode.NoDataFoundInFile,
            "OFFICE_FILE_IS_BROKEN" => ParsingGetCompletionResponseJobErrorCode.OfficeFileIsBroken,
            "PAGE_FAILURE_TOLERANCE_EXCEEDED" =>
                ParsingGetCompletionResponseJobErrorCode.PageFailureToleranceExceeded,
            "PDF_IS_BROKEN" => ParsingGetCompletionResponseJobErrorCode.PdfIsBroken,
            "PDF_IS_PROTECTED" => ParsingGetCompletionResponseJobErrorCode.PdfIsProtected,
            "PROCESSING_SIZE_LIMIT_EXCEEDED" =>
                ParsingGetCompletionResponseJobErrorCode.ProcessingSizeLimitExceeded,
            "SPREADSHEET_PROCESSING_ERROR" =>
                ParsingGetCompletionResponseJobErrorCode.SpreadsheetProcessingError,
            "TIMEOUT" => ParsingGetCompletionResponseJobErrorCode.Timeout,
            "UNSUPPORTED_FILE_TYPE" => ParsingGetCompletionResponseJobErrorCode.UnsupportedFileType,
            "UNSUPPORTED_IMAGE_FORMAT" =>
                ParsingGetCompletionResponseJobErrorCode.UnsupportedImageFormat,
            "URL_ACCESS_FORBIDDEN" => ParsingGetCompletionResponseJobErrorCode.UrlAccessForbidden,
            "URL_BAD_REQUEST" => ParsingGetCompletionResponseJobErrorCode.UrlBadRequest,
            "URL_CLIENT_ERROR" => ParsingGetCompletionResponseJobErrorCode.UrlClientError,
            "URL_CONNECTION_ERROR" => ParsingGetCompletionResponseJobErrorCode.UrlConnectionError,
            "URL_DNS_ERROR" => ParsingGetCompletionResponseJobErrorCode.UrlDnsError,
            "URL_FETCH_TIMEOUT" => ParsingGetCompletionResponseJobErrorCode.UrlFetchTimeout,
            "URL_GONE" => ParsingGetCompletionResponseJobErrorCode.UrlGone,
            "URL_NOT_FOUND" => ParsingGetCompletionResponseJobErrorCode.UrlNotFound,
            "URL_RATE_LIMITED" => ParsingGetCompletionResponseJobErrorCode.UrlRateLimited,
            "URL_REQUIRES_AUTH" => ParsingGetCompletionResponseJobErrorCode.UrlRequiresAuth,
            "URL_SERVER_ERROR" => ParsingGetCompletionResponseJobErrorCode.UrlServerError,
            "URL_TLS_ERROR" => ParsingGetCompletionResponseJobErrorCode.UrlTlsError,
            "WORKER_CRASH" => ParsingGetCompletionResponseJobErrorCode.WorkerCrash,
            _ => (ParsingGetCompletionResponseJobErrorCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseJobErrorCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParsingGetCompletionResponseJobErrorCode.AutoModeAndCostOptimizerConflict =>
                    "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT",
                ParsingGetCompletionResponseJobErrorCode.ContentPolicyRefusal =>
                    "CONTENT_POLICY_REFUSAL",
                ParsingGetCompletionResponseJobErrorCode.DocumentConversionError =>
                    "DOCUMENT_CONVERSION_ERROR",
                ParsingGetCompletionResponseJobErrorCode.DocumentConversionTimeout =>
                    "DOCUMENT_CONVERSION_TIMEOUT",
                ParsingGetCompletionResponseJobErrorCode.DocumentTooLarge => "DOCUMENT_TOO_LARGE",
                ParsingGetCompletionResponseJobErrorCode.FileIsCorrupt => "FILE_IS_CORRUPT",
                ParsingGetCompletionResponseJobErrorCode.FileIsEmpty => "FILE_IS_EMPTY",
                ParsingGetCompletionResponseJobErrorCode.InputFileNotFound =>
                    "INPUT_FILE_NOT_FOUND",
                ParsingGetCompletionResponseJobErrorCode.InternalError => "INTERNAL_ERROR",
                ParsingGetCompletionResponseJobErrorCode.InvalidPageRange => "INVALID_PAGE_RANGE",
                ParsingGetCompletionResponseJobErrorCode.InvalidTierVersionCombination =>
                    "INVALID_TIER_VERSION_COMBINATION",
                ParsingGetCompletionResponseJobErrorCode.JobExpire => "JOB_EXPIRE",
                ParsingGetCompletionResponseJobErrorCode.NoDataFoundInFile =>
                    "NO_DATA_FOUND_IN_FILE",
                ParsingGetCompletionResponseJobErrorCode.OfficeFileIsBroken =>
                    "OFFICE_FILE_IS_BROKEN",
                ParsingGetCompletionResponseJobErrorCode.PageFailureToleranceExceeded =>
                    "PAGE_FAILURE_TOLERANCE_EXCEEDED",
                ParsingGetCompletionResponseJobErrorCode.PdfIsBroken => "PDF_IS_BROKEN",
                ParsingGetCompletionResponseJobErrorCode.PdfIsProtected => "PDF_IS_PROTECTED",
                ParsingGetCompletionResponseJobErrorCode.ProcessingSizeLimitExceeded =>
                    "PROCESSING_SIZE_LIMIT_EXCEEDED",
                ParsingGetCompletionResponseJobErrorCode.SpreadsheetProcessingError =>
                    "SPREADSHEET_PROCESSING_ERROR",
                ParsingGetCompletionResponseJobErrorCode.Timeout => "TIMEOUT",
                ParsingGetCompletionResponseJobErrorCode.UnsupportedFileType =>
                    "UNSUPPORTED_FILE_TYPE",
                ParsingGetCompletionResponseJobErrorCode.UnsupportedImageFormat =>
                    "UNSUPPORTED_IMAGE_FORMAT",
                ParsingGetCompletionResponseJobErrorCode.UrlAccessForbidden =>
                    "URL_ACCESS_FORBIDDEN",
                ParsingGetCompletionResponseJobErrorCode.UrlBadRequest => "URL_BAD_REQUEST",
                ParsingGetCompletionResponseJobErrorCode.UrlClientError => "URL_CLIENT_ERROR",
                ParsingGetCompletionResponseJobErrorCode.UrlConnectionError =>
                    "URL_CONNECTION_ERROR",
                ParsingGetCompletionResponseJobErrorCode.UrlDnsError => "URL_DNS_ERROR",
                ParsingGetCompletionResponseJobErrorCode.UrlFetchTimeout => "URL_FETCH_TIMEOUT",
                ParsingGetCompletionResponseJobErrorCode.UrlGone => "URL_GONE",
                ParsingGetCompletionResponseJobErrorCode.UrlNotFound => "URL_NOT_FOUND",
                ParsingGetCompletionResponseJobErrorCode.UrlRateLimited => "URL_RATE_LIMITED",
                ParsingGetCompletionResponseJobErrorCode.UrlRequiresAuth => "URL_REQUIRES_AUTH",
                ParsingGetCompletionResponseJobErrorCode.UrlServerError => "URL_SERVER_ERROR",
                ParsingGetCompletionResponseJobErrorCode.UrlTlsError => "URL_TLS_ERROR",
                ParsingGetCompletionResponseJobErrorCode.WorkerCrash => "WORKER_CRASH",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Usage recorded against a job.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseJobUsage,
        ParsingGetCompletionResponseJobUsageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseJobUsage : JsonModel
{
    /// <summary>
    /// Total credits billed against this job. Null until billing has recorded it.
    /// </summary>
    public double? Credits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("credits");
        }
        init { this._rawData.Set("credits", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Credits;
    }

    public ParsingGetCompletionResponseJobUsage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseJobUsage(
        ParsingGetCompletionResponseJobUsage parsingGetCompletionResponseJobUsage
    )
        : base(parsingGetCompletionResponseJobUsage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseJobUsage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseJobUsage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseJobUsageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseJobUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseJobUsageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseJobUsage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseJobUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseJobUsage.FromRawUnchecked(rawData);
}

/// <summary>
/// Beta: per-page form analysis results; node types the calling SDK predates are
/// left out.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseForms,
        ParsingGetCompletionResponseFormsFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseForms : JsonModel
{
    /// <summary>
    /// List of form pages or failed page entries
    /// </summary>
    public required IReadOnlyList<ParsingGetCompletionResponseFormsPage> Pages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ParsingGetCompletionResponseFormsPage>
            >("pages");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseFormsPage>>(
                "pages",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Pages)
        {
            item.Validate();
        }
    }

    public ParsingGetCompletionResponseForms() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseForms(
        ParsingGetCompletionResponseForms parsingGetCompletionResponseForms
    )
        : base(parsingGetCompletionResponseForms) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseForms(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseForms(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseFormsFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseForms FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponseForms(
        IReadOnlyList<ParsingGetCompletionResponseFormsPage> pages
    )
        : this()
    {
        this.Pages = pages;
    }
}

class ParsingGetCompletionResponseFormsFromRaw : IFromRawJson<ParsingGetCompletionResponseForms>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseForms FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseForms.FromRawUnchecked(rawData);
}

/// <summary>
/// Forms found on one page. Pages without form content have an empty forms list.
/// </summary>
[JsonConverter(typeof(ParsingGetCompletionResponseFormsPageConverter))]
public record class ParsingGetCompletionResponseFormsPage : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public long PageNumber
    {
        get { return Match(formsResult: (x) => x.PageNumber, failedForms: (x) => x.PageNumber); }
    }

    public JsonElement Success
    {
        get { return Match(formsResult: (x) => x.Success, failedForms: (x) => x.Success); }
    }

    public ParsingGetCompletionResponseFormsPage(
        ParsingGetCompletionResponseFormsPageFormsResultPage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseFormsPage(
        ParsingGetCompletionResponseFormsPageFailedFormsPage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseFormsPage(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ParsingGetCompletionResponseFormsPageFormsResultPage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFormsResult(out var value)) {
    ///     // `value` is of type `ParsingGetCompletionResponseFormsPageFormsResultPage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFormsResult(
        [NotNullWhen(true)] out ParsingGetCompletionResponseFormsPageFormsResultPage? value
    )
    {
        value = this.Value as ParsingGetCompletionResponseFormsPageFormsResultPage;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ParsingGetCompletionResponseFormsPageFailedFormsPage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFailedForms(out var value)) {
    ///     // `value` is of type `ParsingGetCompletionResponseFormsPageFailedFormsPage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFailedForms(
        [NotNullWhen(true)] out ParsingGetCompletionResponseFormsPageFailedFormsPage? value
    )
    {
        value = this.Value as ParsingGetCompletionResponseFormsPageFailedFormsPage;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (ParsingGetCompletionResponseFormsPageFormsResultPage value) =&gt; {...},
    ///     (ParsingGetCompletionResponseFormsPageFailedFormsPage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ParsingGetCompletionResponseFormsPageFormsResultPage> formsResult,
        System::Action<ParsingGetCompletionResponseFormsPageFailedFormsPage> failedForms
    )
    {
        switch (this.Value)
        {
            case ParsingGetCompletionResponseFormsPageFormsResultPage value:
                formsResult(value);
                break;
            case ParsingGetCompletionResponseFormsPageFailedFormsPage value:
                failedForms(value);
                break;
            default:
                throw new LlamaCloudInvalidDataException(
                    "Data did not match any variant of ParsingGetCompletionResponseFormsPage"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (ParsingGetCompletionResponseFormsPageFormsResultPage value) =&gt; {...},
    ///     (ParsingGetCompletionResponseFormsPageFailedFormsPage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ParsingGetCompletionResponseFormsPageFormsResultPage, T> formsResult,
        System::Func<ParsingGetCompletionResponseFormsPageFailedFormsPage, T> failedForms
    )
    {
        return this.Value switch
        {
            ParsingGetCompletionResponseFormsPageFormsResultPage value => formsResult(value),
            ParsingGetCompletionResponseFormsPageFailedFormsPage value => failedForms(value),
            _ => throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseFormsPage"
            ),
        };
    }

    public static implicit operator ParsingGetCompletionResponseFormsPage(
        ParsingGetCompletionResponseFormsPageFormsResultPage value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseFormsPage(
        ParsingGetCompletionResponseFormsPageFailedFormsPage value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseFormsPage"
            );
        }
        this.Switch(
            (formsResult) => formsResult.Validate(),
            (failedForms) => failedForms.Validate()
        );
    }

    public virtual bool Equals(ParsingGetCompletionResponseFormsPage? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            ParsingGetCompletionResponseFormsPageFormsResultPage _ => 0,
            ParsingGetCompletionResponseFormsPageFailedFormsPage _ => 1,
            _ => -1,
        };
    }
}

sealed class ParsingGetCompletionResponseFormsPageConverter
    : JsonConverter<ParsingGetCompletionResponseFormsPage>
{
    public override ParsingGetCompletionResponseFormsPage? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<ParsingGetCompletionResponseFormsPageFormsResultPage>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized =
                JsonSerializer.Deserialize<ParsingGetCompletionResponseFormsPageFailedFormsPage>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseFormsPage value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Forms found on one page. Pages without form content have an empty forms list.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseFormsPageFormsResultPage,
        ParsingGetCompletionResponseFormsPageFormsResultPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseFormsPageFormsResultPage : JsonModel
{
    /// <summary>
    /// Forms detected on the page
    /// </summary>
    public required IReadOnlyList<Form> Forms
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Form>>("forms");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Form>>(
                "forms",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Success indicator
    /// </summary>
    public JsonElement Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <summary>
    /// Form types detected on the page (e.g. 'w2', 'other'), or null if not a form
    /// </summary>
    public IReadOnlyList<string>? DetectedFormTypes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("detected_form_types");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "detected_form_types",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Height of the page in points
    /// </summary>
    public double? PageHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("page_height");
        }
        init { this._rawData.Set("page_height", value); }
    }

    /// <summary>
    /// Width of the page in points
    /// </summary>
    public double? PageWidth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("page_width");
        }
        init { this._rawData.Set("page_width", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Forms)
        {
            item.Validate();
        }
        _ = this.PageNumber;
        if (!JsonElement.DeepEquals(this.Success, JsonSerializer.SerializeToElement(true)))
        {
            throw new LlamaCloudInvalidDataException("Invalid value given for constant");
        }
        _ = this.DetectedFormTypes;
        _ = this.PageHeight;
        _ = this.PageWidth;
    }

    public ParsingGetCompletionResponseFormsPageFormsResultPage()
    {
        this.Success = JsonSerializer.SerializeToElement(true);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseFormsPageFormsResultPage(
        ParsingGetCompletionResponseFormsPageFormsResultPage parsingGetCompletionResponseFormsPageFormsResultPage
    )
        : base(parsingGetCompletionResponseFormsPageFormsResultPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseFormsPageFormsResultPage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Success = JsonSerializer.SerializeToElement(true);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseFormsPageFormsResultPage(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseFormsPageFormsResultPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseFormsPageFormsResultPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseFormsPageFormsResultPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseFormsPageFormsResultPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseFormsPageFormsResultPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseFormsPageFormsResultPage.FromRawUnchecked(rawData);
}

/// <summary>
/// A page whose processing failed.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseFormsPageFailedFormsPage,
        ParsingGetCompletionResponseFormsPageFailedFormsPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseFormsPageFailedFormsPage : JsonModel
{
    /// <summary>
    /// Error message describing the failure
    /// </summary>
    public required string Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("error");
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Failure indicator
    /// </summary>
    public JsonElement Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Error;
        _ = this.PageNumber;
        if (!JsonElement.DeepEquals(this.Success, JsonSerializer.SerializeToElement(false)))
        {
            throw new LlamaCloudInvalidDataException("Invalid value given for constant");
        }
    }

    public ParsingGetCompletionResponseFormsPageFailedFormsPage()
    {
        this.Success = JsonSerializer.SerializeToElement(false);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseFormsPageFailedFormsPage(
        ParsingGetCompletionResponseFormsPageFailedFormsPage parsingGetCompletionResponseFormsPageFailedFormsPage
    )
        : base(parsingGetCompletionResponseFormsPageFailedFormsPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseFormsPageFailedFormsPage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Success = JsonSerializer.SerializeToElement(false);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseFormsPageFailedFormsPage(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseFormsPageFailedFormsPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseFormsPageFailedFormsPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseFormsPageFailedFormsPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseFormsPageFailedFormsPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseFormsPageFailedFormsPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseFormsPageFailedFormsPage.FromRawUnchecked(rawData);
}

/// <summary>
/// Metadata for all extracted images.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseImagesContentMetadata,
        ParsingGetCompletionResponseImagesContentMetadataFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseImagesContentMetadata : JsonModel
{
    /// <summary>
    /// List of image metadata with presigned URLs
    /// </summary>
    public required IReadOnlyList<ParsingGetCompletionResponseImagesContentMetadataImage> Images
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ParsingGetCompletionResponseImagesContentMetadataImage>
            >("images");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<ParsingGetCompletionResponseImagesContentMetadataImage>
            >("images", ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// Total number of extracted images
    /// </summary>
    public required long TotalCount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("total_count");
        }
        init { this._rawData.Set("total_count", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Images)
        {
            item.Validate();
        }
        _ = this.TotalCount;
    }

    public ParsingGetCompletionResponseImagesContentMetadata() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseImagesContentMetadata(
        ParsingGetCompletionResponseImagesContentMetadata parsingGetCompletionResponseImagesContentMetadata
    )
        : base(parsingGetCompletionResponseImagesContentMetadata) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseImagesContentMetadata(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseImagesContentMetadata(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseImagesContentMetadataFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseImagesContentMetadata FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseImagesContentMetadataFromRaw
    : IFromRawJson<ParsingGetCompletionResponseImagesContentMetadata>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseImagesContentMetadata FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseImagesContentMetadata.FromRawUnchecked(rawData);
}

/// <summary>
/// Metadata for a single extracted image.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseImagesContentMetadataImage,
        ParsingGetCompletionResponseImagesContentMetadataImageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseImagesContentMetadataImage : JsonModel
{
    /// <summary>
    /// Image filename (e.g., 'image_0.png')
    /// </summary>
    public required string Filename
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("filename");
        }
        init { this._rawData.Set("filename", value); }
    }

    /// <summary>
    /// Index of the image in the extraction order
    /// </summary>
    public required long Index
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("index");
        }
        init { this._rawData.Set("index", value); }
    }

    /// <summary>
    /// Bounding box for an image on its page.
    /// </summary>
    public ParsingGetCompletionResponseImagesContentMetadataImageBbox? Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseImagesContentMetadataImageBbox>(
                "bbox"
            );
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// Image category: 'screenshot' (full page), 'embedded' (images in document),
    /// or 'layout' (cropped from layout detection)
    /// </summary>
    public ApiEnum<string, ParsingGetCompletionResponseImagesContentMetadataImageCategory>? Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, ParsingGetCompletionResponseImagesContentMetadataImageCategory>
            >("category");
        }
        init { this._rawData.Set("category", value); }
    }

    /// <summary>
    /// MIME type of the image
    /// </summary>
    public string? ContentType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("content_type");
        }
        init { this._rawData.Set("content_type", value); }
    }

    /// <summary>
    /// Layout class of the region a layout image was cut from: 'chart', 'table',
    /// 'image' or 'seal'. Null for other images.
    /// </summary>
    public string? Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    /// <summary>
    /// Presigned URL to download the image
    /// </summary>
    public string? PresignedUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("presigned_url");
        }
        init { this._rawData.Set("presigned_url", value); }
    }

    /// <summary>
    /// Deprecated: always returns None. Will be removed in a future release.
    /// </summary>
    [System::Obsolete("deprecated")]
    public long? SizeBytes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("size_bytes");
        }
        init { this._rawData.Set("size_bytes", value); }
    }

    /// <summary>
    /// Figure classes of the region a layout image was cut from, e.g. ['line_chart']
    /// or ['logo']; empty when the region has no figure classification. Null for
    /// other images.
    /// </summary>
    public IReadOnlyList<string>? Sublabels
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("sublabels");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "sublabels",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Filename;
        _ = this.Index;
        this.Bbox?.Validate();
        this.Category?.Validate();
        _ = this.ContentType;
        _ = this.Label;
        _ = this.PresignedUrl;
        _ = this.SizeBytes;
        _ = this.Sublabels;
    }

    public ParsingGetCompletionResponseImagesContentMetadataImage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseImagesContentMetadataImage(
        ParsingGetCompletionResponseImagesContentMetadataImage parsingGetCompletionResponseImagesContentMetadataImage
    )
        : base(parsingGetCompletionResponseImagesContentMetadataImage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseImagesContentMetadataImage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseImagesContentMetadataImage(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseImagesContentMetadataImageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseImagesContentMetadataImage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseImagesContentMetadataImageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseImagesContentMetadataImage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseImagesContentMetadataImage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseImagesContentMetadataImage.FromRawUnchecked(rawData);
}

/// <summary>
/// Bounding box for an image on its page.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseImagesContentMetadataImageBbox,
        ParsingGetCompletionResponseImagesContentMetadataImageBboxFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseImagesContentMetadataImageBbox : JsonModel
{
    /// <summary>
    /// Height of the bounding box
    /// </summary>
    public required long H
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("h");
        }
        init { this._rawData.Set("h", value); }
    }

    /// <summary>
    /// Width of the bounding box
    /// </summary>
    public required long W
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("w");
        }
        init { this._rawData.Set("w", value); }
    }

    /// <summary>
    /// X coordinate of the bounding box
    /// </summary>
    public required long X
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("x");
        }
        init { this._rawData.Set("x", value); }
    }

    /// <summary>
    /// Y coordinate of the bounding box
    /// </summary>
    public required long Y
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("y");
        }
        init { this._rawData.Set("y", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.H;
        _ = this.W;
        _ = this.X;
        _ = this.Y;
    }

    public ParsingGetCompletionResponseImagesContentMetadataImageBbox() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseImagesContentMetadataImageBbox(
        ParsingGetCompletionResponseImagesContentMetadataImageBbox parsingGetCompletionResponseImagesContentMetadataImageBbox
    )
        : base(parsingGetCompletionResponseImagesContentMetadataImageBbox) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseImagesContentMetadataImageBbox(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseImagesContentMetadataImageBbox(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseImagesContentMetadataImageBboxFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseImagesContentMetadataImageBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseImagesContentMetadataImageBboxFromRaw
    : IFromRawJson<ParsingGetCompletionResponseImagesContentMetadataImageBbox>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseImagesContentMetadataImageBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseImagesContentMetadataImageBbox.FromRawUnchecked(rawData);
}

/// <summary>
/// Image category: 'screenshot' (full page), 'embedded' (images in document), or
/// 'layout' (cropped from layout detection)
/// </summary>
[JsonConverter(typeof(ParsingGetCompletionResponseImagesContentMetadataImageCategoryConverter))]
public enum ParsingGetCompletionResponseImagesContentMetadataImageCategory
{
    Embedded,
    Layout,
    Screenshot,
}

sealed class ParsingGetCompletionResponseImagesContentMetadataImageCategoryConverter
    : JsonConverter<ParsingGetCompletionResponseImagesContentMetadataImageCategory>
{
    public override ParsingGetCompletionResponseImagesContentMetadataImageCategory Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "embedded" => ParsingGetCompletionResponseImagesContentMetadataImageCategory.Embedded,
            "layout" => ParsingGetCompletionResponseImagesContentMetadataImageCategory.Layout,
            "screenshot" =>
                ParsingGetCompletionResponseImagesContentMetadataImageCategory.Screenshot,
            _ => (ParsingGetCompletionResponseImagesContentMetadataImageCategory)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseImagesContentMetadataImageCategory value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParsingGetCompletionResponseImagesContentMetadataImageCategory.Embedded =>
                    "embedded",
                ParsingGetCompletionResponseImagesContentMetadataImageCategory.Layout => "layout",
                ParsingGetCompletionResponseImagesContentMetadataImageCategory.Screenshot =>
                    "screenshot",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Structured JSON result (if requested)
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItems,
        ParsingGetCompletionResponseItemsFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItems : JsonModel
{
    /// <summary>
    /// List of structured pages or failed page entries
    /// </summary>
    public required IReadOnlyList<ParsingGetCompletionResponseItemsPage> Pages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ParsingGetCompletionResponseItemsPage>
            >("pages");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseItemsPage>>(
                "pages",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Pages)
        {
            item.Validate();
        }
    }

    public ParsingGetCompletionResponseItems() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItems(
        ParsingGetCompletionResponseItems parsingGetCompletionResponseItems
    )
        : base(parsingGetCompletionResponseItems) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItems(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItems(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItems FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItems(
        IReadOnlyList<ParsingGetCompletionResponseItemsPage> pages
    )
        : this()
    {
        this.Pages = pages;
    }
}

class ParsingGetCompletionResponseItemsFromRaw : IFromRawJson<ParsingGetCompletionResponseItems>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItems FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseItems.FromRawUnchecked(rawData);
}

/// <summary>
/// Successfully parsed page in structured items output.
/// </summary>
[JsonConverter(typeof(ParsingGetCompletionResponseItemsPageConverter))]
public record class ParsingGetCompletionResponseItemsPage : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public long PageNumber
    {
        get
        {
            return Match(
                structuredResult: (x) => x.PageNumber,
                failedStructured: (x) => x.PageNumber
            );
        }
    }

    public JsonElement Success
    {
        get
        {
            return Match(structuredResult: (x) => x.Success, failedStructured: (x) => x.Success);
        }
    }

    public ParsingGetCompletionResponseItemsPage(
        ParsingGetCompletionResponseItemsPageStructuredResultPage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPage(
        ParsingGetCompletionResponseItemsPageFailedStructuredPage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPage(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ParsingGetCompletionResponseItemsPageStructuredResultPage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickStructuredResult(out var value)) {
    ///     // `value` is of type `ParsingGetCompletionResponseItemsPageStructuredResultPage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickStructuredResult(
        [NotNullWhen(true)] out ParsingGetCompletionResponseItemsPageStructuredResultPage? value
    )
    {
        value = this.Value as ParsingGetCompletionResponseItemsPageStructuredResultPage;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ParsingGetCompletionResponseItemsPageFailedStructuredPage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFailedStructured(out var value)) {
    ///     // `value` is of type `ParsingGetCompletionResponseItemsPageFailedStructuredPage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFailedStructured(
        [NotNullWhen(true)] out ParsingGetCompletionResponseItemsPageFailedStructuredPage? value
    )
    {
        value = this.Value as ParsingGetCompletionResponseItemsPageFailedStructuredPage;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (ParsingGetCompletionResponseItemsPageStructuredResultPage value) =&gt; {...},
    ///     (ParsingGetCompletionResponseItemsPageFailedStructuredPage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ParsingGetCompletionResponseItemsPageStructuredResultPage> structuredResult,
        System::Action<ParsingGetCompletionResponseItemsPageFailedStructuredPage> failedStructured
    )
    {
        switch (this.Value)
        {
            case ParsingGetCompletionResponseItemsPageStructuredResultPage value:
                structuredResult(value);
                break;
            case ParsingGetCompletionResponseItemsPageFailedStructuredPage value:
                failedStructured(value);
                break;
            default:
                throw new LlamaCloudInvalidDataException(
                    "Data did not match any variant of ParsingGetCompletionResponseItemsPage"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (ParsingGetCompletionResponseItemsPageStructuredResultPage value) =&gt; {...},
    ///     (ParsingGetCompletionResponseItemsPageFailedStructuredPage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ParsingGetCompletionResponseItemsPageStructuredResultPage, T> structuredResult,
        System::Func<ParsingGetCompletionResponseItemsPageFailedStructuredPage, T> failedStructured
    )
    {
        return this.Value switch
        {
            ParsingGetCompletionResponseItemsPageStructuredResultPage value => structuredResult(
                value
            ),
            ParsingGetCompletionResponseItemsPageFailedStructuredPage value => failedStructured(
                value
            ),
            _ => throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseItemsPage"
            ),
        };
    }

    public static implicit operator ParsingGetCompletionResponseItemsPage(
        ParsingGetCompletionResponseItemsPageStructuredResultPage value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPage(
        ParsingGetCompletionResponseItemsPageFailedStructuredPage value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseItemsPage"
            );
        }
        this.Switch(
            (structuredResult) => structuredResult.Validate(),
            (failedStructured) => failedStructured.Validate()
        );
    }

    public virtual bool Equals(ParsingGetCompletionResponseItemsPage? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            ParsingGetCompletionResponseItemsPageStructuredResultPage _ => 0,
            ParsingGetCompletionResponseItemsPageFailedStructuredPage _ => 1,
            _ => -1,
        };
    }
}

sealed class ParsingGetCompletionResponseItemsPageConverter
    : JsonConverter<ParsingGetCompletionResponseItemsPage>
{
    public override ParsingGetCompletionResponseItemsPage? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<ParsingGetCompletionResponseItemsPageStructuredResultPage>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized =
                JsonSerializer.Deserialize<ParsingGetCompletionResponseItemsPageFailedStructuredPage>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseItemsPage value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

/// <summary>
/// Successfully parsed page in structured items output.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageStructuredResultPage,
        ParsingGetCompletionResponseItemsPageStructuredResultPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageStructuredResultPage : JsonModel
{
    /// <summary>
    /// List of structured items on the page
    /// </summary>
    public required IReadOnlyList<ParsingGetCompletionResponseItemsPageStructuredResultPageItem> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageItem>
            >("items");
        }
        init
        {
            this._rawData.Set<
                ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageItem>
            >("items", ImmutableArray.ToImmutableArray(value));
        }
    }

    /// <summary>
    /// Height of the page in points
    /// </summary>
    public required double PageHeight
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("page_height");
        }
        init { this._rawData.Set("page_height", value); }
    }

    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Width of the page in points
    /// </summary>
    public required double PageWidth
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("page_width");
        }
        init { this._rawData.Set("page_width", value); }
    }

    /// <summary>
    /// Success indicator
    /// </summary>
    public JsonElement Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <summary>
    /// Quality concerns about page content outside any table (e.g. struck_text_not_marked,
    /// page_rows_not_in_output); absent when none were found
    /// </summary>
    public IReadOnlyList<ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern>? ParseConcerns
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern>
            >("parse_concerns");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern>?>(
                "parse_concerns",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Extracted revisions and comments on the page
    /// </summary>
    public IReadOnlyList<ParsingGetCompletionResponseItemsPageStructuredResultPageRevision>? Revisions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageRevision>
            >("revisions");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageRevision>?>(
                "revisions",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Items)
        {
            item.Validate();
        }
        _ = this.PageHeight;
        _ = this.PageNumber;
        _ = this.PageWidth;
        if (!JsonElement.DeepEquals(this.Success, JsonSerializer.SerializeToElement(true)))
        {
            throw new LlamaCloudInvalidDataException("Invalid value given for constant");
        }
        foreach (var item in this.ParseConcerns ?? [])
        {
            item.Validate();
        }
        foreach (var item in this.Revisions ?? [])
        {
            item.Validate();
        }
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPage()
    {
        this.Success = JsonSerializer.SerializeToElement(true);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageStructuredResultPage(
        ParsingGetCompletionResponseItemsPageStructuredResultPage parsingGetCompletionResponseItemsPageStructuredResultPage
    )
        : base(parsingGetCompletionResponseItemsPageStructuredResultPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageStructuredResultPage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Success = JsonSerializer.SerializeToElement(true);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageStructuredResultPage(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageStructuredResultPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageStructuredResultPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageStructuredResultPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageStructuredResultPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageStructuredResultPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseItemsPageStructuredResultPage.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ParsingGetCompletionResponseItemsPageStructuredResultPageItemConverter))]
public record class ParsingGetCompletionResponseItemsPageStructuredResultPageItem : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public string Md
    {
        get
        {
            return Match(
                code: (x) => x.Md,
                footer: (x) => x.Md,
                header: (x) => x.Md,
                heading: (x) => x.Md,
                image: (x) => x.Md,
                link: (x) => x.Md,
                list: (x) => x.Md,
                table: (x) => x.Md,
                text: (x) => x.Md
            );
        }
    }

    public string? ValueValue
    {
        get
        {
            return Match<string?>(
                code: (x) => x.ValueValue,
                footer: (_) => null,
                header: (_) => null,
                heading: (x) => x.Value,
                image: (_) => null,
                link: (_) => null,
                list: (_) => null,
                table: (_) => null,
                text: (x) => x.Value
            );
        }
    }

    public string? Description
    {
        get
        {
            return Match<string?>(
                code: (x) => x.Description,
                footer: (_) => null,
                header: (_) => null,
                heading: (_) => null,
                image: (x) => x.Description,
                link: (_) => null,
                list: (_) => null,
                table: (x) => x.Description,
                text: (_) => null
            );
        }
    }

    public string? Url
    {
        get
        {
            return Match<string?>(
                code: (_) => null,
                footer: (_) => null,
                header: (_) => null,
                heading: (_) => null,
                image: (x) => x.Url,
                link: (x) => x.Url,
                list: (_) => null,
                table: (_) => null,
                text: (_) => null
            );
        }
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        CodeItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        FooterItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        HeaderItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        HeadingItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        ImageItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        LinkItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        ListItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        TableItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        TextItem value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageItem(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="CodeItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickCode(out var value)) {
    ///     // `value` is of type `CodeItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickCode([NotNullWhen(true)] out CodeItem? value)
    {
        value = this.Value as CodeItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="FooterItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFooter(out var value)) {
    ///     // `value` is of type `FooterItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFooter([NotNullWhen(true)] out FooterItem? value)
    {
        value = this.Value as FooterItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="HeaderItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickHeader(out var value)) {
    ///     // `value` is of type `HeaderItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickHeader([NotNullWhen(true)] out HeaderItem? value)
    {
        value = this.Value as HeaderItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="HeadingItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickHeading(out var value)) {
    ///     // `value` is of type `HeadingItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickHeading([NotNullWhen(true)] out HeadingItem? value)
    {
        value = this.Value as HeadingItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ImageItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickImage(out var value)) {
    ///     // `value` is of type `ImageItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickImage([NotNullWhen(true)] out ImageItem? value)
    {
        value = this.Value as ImageItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="LinkItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickLink(out var value)) {
    ///     // `value` is of type `LinkItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickLink([NotNullWhen(true)] out LinkItem? value)
    {
        value = this.Value as LinkItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ListItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickList(out var value)) {
    ///     // `value` is of type `ListItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickList([NotNullWhen(true)] out ListItem? value)
    {
        value = this.Value as ListItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TableItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickTable(out var value)) {
    ///     // `value` is of type `TableItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickTable([NotNullWhen(true)] out TableItem? value)
    {
        value = this.Value as TableItem;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="TextItem"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickText(out var value)) {
    ///     // `value` is of type `TextItem`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickText([NotNullWhen(true)] out TextItem? value)
    {
        value = this.Value as TextItem;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (CodeItem value) =&gt; {...},
    ///     (FooterItem value) =&gt; {...},
    ///     (HeaderItem value) =&gt; {...},
    ///     (HeadingItem value) =&gt; {...},
    ///     (ImageItem value) =&gt; {...},
    ///     (LinkItem value) =&gt; {...},
    ///     (ListItem value) =&gt; {...},
    ///     (TableItem value) =&gt; {...},
    ///     (TextItem value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<CodeItem> code,
        System::Action<FooterItem> footer,
        System::Action<HeaderItem> header,
        System::Action<HeadingItem> heading,
        System::Action<ImageItem> image,
        System::Action<LinkItem> link,
        System::Action<ListItem> list,
        System::Action<TableItem> table,
        System::Action<TextItem> text
    )
    {
        switch (this.Value)
        {
            case CodeItem value:
                code(value);
                break;
            case FooterItem value:
                footer(value);
                break;
            case HeaderItem value:
                header(value);
                break;
            case HeadingItem value:
                heading(value);
                break;
            case ImageItem value:
                image(value);
                break;
            case LinkItem value:
                link(value);
                break;
            case ListItem value:
                list(value);
                break;
            case TableItem value:
                table(value);
                break;
            case TextItem value:
                text(value);
                break;
            default:
                throw new LlamaCloudInvalidDataException(
                    "Data did not match any variant of ParsingGetCompletionResponseItemsPageStructuredResultPageItem"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (CodeItem value) =&gt; {...},
    ///     (FooterItem value) =&gt; {...},
    ///     (HeaderItem value) =&gt; {...},
    ///     (HeadingItem value) =&gt; {...},
    ///     (ImageItem value) =&gt; {...},
    ///     (LinkItem value) =&gt; {...},
    ///     (ListItem value) =&gt; {...},
    ///     (TableItem value) =&gt; {...},
    ///     (TextItem value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<CodeItem, T> code,
        System::Func<FooterItem, T> footer,
        System::Func<HeaderItem, T> header,
        System::Func<HeadingItem, T> heading,
        System::Func<ImageItem, T> image,
        System::Func<LinkItem, T> link,
        System::Func<ListItem, T> list,
        System::Func<TableItem, T> table,
        System::Func<TextItem, T> text
    )
    {
        return this.Value switch
        {
            CodeItem value => code(value),
            FooterItem value => footer(value),
            HeaderItem value => header(value),
            HeadingItem value => heading(value),
            ImageItem value => image(value),
            LinkItem value => link(value),
            ListItem value => list(value),
            TableItem value => table(value),
            TextItem value => text(value),
            _ => throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseItemsPageStructuredResultPageItem"
            ),
        };
    }

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        CodeItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        FooterItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        HeaderItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        HeadingItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        ImageItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        LinkItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        ListItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        TableItem value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseItemsPageStructuredResultPageItem(
        TextItem value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseItemsPageStructuredResultPageItem"
            );
        }
        this.Switch(
            (code) => code.Validate(),
            (footer) => footer.Validate(),
            (header) => header.Validate(),
            (heading) => heading.Validate(),
            (image) => image.Validate(),
            (link) => link.Validate(),
            (list) => list.Validate(),
            (table) => table.Validate(),
            (text) => text.Validate()
        );
    }

    public virtual bool Equals(
        ParsingGetCompletionResponseItemsPageStructuredResultPageItem? other
    ) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            CodeItem _ => 0,
            FooterItem _ => 1,
            HeaderItem _ => 2,
            HeadingItem _ => 3,
            ImageItem _ => 4,
            LinkItem _ => 5,
            ListItem _ => 6,
            TableItem _ => 7,
            TextItem _ => 8,
            _ => -1,
        };
    }
}

sealed class ParsingGetCompletionResponseItemsPageStructuredResultPageItemConverter
    : JsonConverter<ParsingGetCompletionResponseItemsPageStructuredResultPageItem>
{
    public override ParsingGetCompletionResponseItemsPageStructuredResultPageItem? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "code":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<CodeItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "footer":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<FooterItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "header":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<HeaderItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "heading":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<HeadingItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "image":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ImageItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "link":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<LinkItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "list":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<ListItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "table":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<TableItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<TextItem>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new ParsingGetCompletionResponseItemsPageStructuredResultPageItem(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseItemsPageStructuredResultPageItem value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern,
        ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcernFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern
    : JsonModel
{
    /// <summary>
    /// Human-readable details about the concern
    /// </summary>
    public required string Details
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("details");
        }
        init { this._rawData.Set("details", value); }
    }

    /// <summary>
    /// Type of parse concern (e.g. header_value_type_mismatch, inconsistent_row_cell_count)
    /// </summary>
    public required string Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Details;
        _ = this.Type;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern(
        ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern parsingGetCompletionResponseItemsPageStructuredResultPageParseConcern
    )
        : base(parsingGetCompletionResponseItemsPageStructuredResultPageParseConcern) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcernFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcernFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        ParsingGetCompletionResponseItemsPageStructuredResultPageParseConcern.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// One extracted document revision linked to page content.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevision,
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageStructuredResultPageRevision
    : JsonModel
{
    /// <summary>
    /// Revision or comment content
    /// </summary>
    public required string Content
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("content");
        }
        init { this._rawData.Set("content", value); }
    }

    /// <summary>
    /// Bounding box of the printed revision balloon
    /// </summary>
    public required ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox RevisionBbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox>(
                "revision_bbox"
            );
        }
        init { this._rawData.Set("revision_bbox", value); }
    }

    /// <summary>
    /// Best available target text in the page content
    /// </summary>
    public required string Target
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("target");
        }
        init { this._rawData.Set("target", value); }
    }

    /// <summary>
    /// Union bounding box of the target spans
    /// </summary>
    public required ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox TargetBbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox>(
                "target_bbox"
            );
        }
        init { this._rawData.Set("target_bbox", value); }
    }

    /// <summary>
    /// Type of revision
    /// </summary>
    public required ApiEnum<
        string,
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType
    > Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<
                    string,
                    ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType
                >
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Revision author, when available
    /// </summary>
    public string? Author
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("author");
        }
        init { this._rawData.Set("author", value); }
    }

    /// <summary>
    /// Exclusive end offset in final page markdown
    /// </summary>
    public long? EndIndex
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("end_index");
        }
        init { this._rawData.Set("end_index", value); }
    }

    /// <summary>
    /// Inclusive start offset in final page markdown
    /// </summary>
    public long? StartIndex
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("start_index");
        }
        init { this._rawData.Set("start_index", value); }
    }

    /// <summary>
    /// Disconnected target spans, when present
    /// </summary>
    public IReadOnlyList<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan>? TargetSpans
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan>
            >("target_spans");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan>?>(
                "target_spans",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Content;
        this.RevisionBbox.Validate();
        _ = this.Target;
        this.TargetBbox.Validate();
        this.Type.Validate();
        _ = this.Author;
        _ = this.EndIndex;
        _ = this.StartIndex;
        foreach (var item in this.TargetSpans ?? [])
        {
            item.Validate();
        }
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevision() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevision(
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevision parsingGetCompletionResponseItemsPageStructuredResultPageRevision
    )
        : base(parsingGetCompletionResponseItemsPageStructuredResultPageRevision) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevision(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageStructuredResultPageRevision(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageStructuredResultPageRevision FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageStructuredResultPageRevision>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevision FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevision.FromRawUnchecked(rawData);
}

/// <summary>
/// Bounding box of the printed revision balloon
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox,
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBboxFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox
    : JsonModel
{
    /// <summary>
    /// Height of the bounding box
    /// </summary>
    public required double H
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("h");
        }
        init { this._rawData.Set("h", value); }
    }

    /// <summary>
    /// Width of the bounding box
    /// </summary>
    public required double W
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("w");
        }
        init { this._rawData.Set("w", value); }
    }

    /// <summary>
    /// X coordinate of the bounding box
    /// </summary>
    public required double X
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("x");
        }
        init { this._rawData.Set("x", value); }
    }

    /// <summary>
    /// Y coordinate of the bounding box
    /// </summary>
    public required double Y
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("y");
        }
        init { this._rawData.Set("y", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.H;
        _ = this.W;
        _ = this.X;
        _ = this.Y;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox(
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox parsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox
    )
        : base(parsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBboxFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBboxFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionRevisionBbox.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Union bounding box of the target spans
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox,
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBboxFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox
    : JsonModel
{
    /// <summary>
    /// Height of the bounding box
    /// </summary>
    public required double H
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("h");
        }
        init { this._rawData.Set("h", value); }
    }

    /// <summary>
    /// Width of the bounding box
    /// </summary>
    public required double W
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("w");
        }
        init { this._rawData.Set("w", value); }
    }

    /// <summary>
    /// X coordinate of the bounding box
    /// </summary>
    public required double X
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("x");
        }
        init { this._rawData.Set("x", value); }
    }

    /// <summary>
    /// Y coordinate of the bounding box
    /// </summary>
    public required double Y
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("y");
        }
        init { this._rawData.Set("y", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.H;
        _ = this.W;
        _ = this.X;
        _ = this.Y;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox(
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox parsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox
    )
        : base(parsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBboxFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBboxFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetBbox.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Type of revision
/// </summary>
[JsonConverter(
    typeof(ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTypeConverter)
)]
public enum ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType
{
    Comment,
    Deleted,
    Formatted,
    Inserted,
    MovedFrom,
    MovedTo,
}

sealed class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTypeConverter
    : JsonConverter<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType>
{
    public override ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "comment" =>
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Comment,
            "deleted" =>
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Deleted,
            "formatted" =>
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Formatted,
            "inserted" =>
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Inserted,
            "moved_from" =>
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.MovedFrom,
            "moved_to" =>
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.MovedTo,
            _ => (ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Comment =>
                    "comment",
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Deleted =>
                    "deleted",
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Formatted =>
                    "formatted",
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.Inserted =>
                    "inserted",
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.MovedFrom =>
                    "moved_from",
                ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionType.MovedTo =>
                    "moved_to",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// One contiguous target span linked to a document revision.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan,
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan
    : JsonModel
{
    /// <summary>
    /// Text covered by this target span
    /// </summary>
    public required string Target
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("target");
        }
        init { this._rawData.Set("target", value); }
    }

    /// <summary>
    /// Bounding box of this target span
    /// </summary>
    public required ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox TargetBbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox>(
                "target_bbox"
            );
        }
        init { this._rawData.Set("target_bbox", value); }
    }

    /// <summary>
    /// Exclusive end offset in final page markdown
    /// </summary>
    public long? EndIndex
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("end_index");
        }
        init { this._rawData.Set("end_index", value); }
    }

    /// <summary>
    /// Inclusive start offset in final page markdown
    /// </summary>
    public long? StartIndex
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("start_index");
        }
        init { this._rawData.Set("start_index", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Target;
        this.TargetBbox.Validate();
        _ = this.EndIndex;
        _ = this.StartIndex;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan(
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan parsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan
    )
        : base(parsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpan.FromRawUnchecked(
            rawData
        );
}

/// <summary>
/// Bounding box of this target span
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox,
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBboxFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox
    : JsonModel
{
    /// <summary>
    /// Height of the bounding box
    /// </summary>
    public required double H
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("h");
        }
        init { this._rawData.Set("h", value); }
    }

    /// <summary>
    /// Width of the bounding box
    /// </summary>
    public required double W
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("w");
        }
        init { this._rawData.Set("w", value); }
    }

    /// <summary>
    /// X coordinate of the bounding box
    /// </summary>
    public required double X
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("x");
        }
        init { this._rawData.Set("x", value); }
    }

    /// <summary>
    /// Y coordinate of the bounding box
    /// </summary>
    public required double Y
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("y");
        }
        init { this._rawData.Set("y", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.H;
        _ = this.W;
        _ = this.X;
        _ = this.Y;
    }

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox()
    { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox(
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox parsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox
    )
        : base(
            parsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox
        ) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBboxFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBboxFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        ParsingGetCompletionResponseItemsPageStructuredResultPageRevisionTargetSpanTargetBbox.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseItemsPageFailedStructuredPage,
        ParsingGetCompletionResponseItemsPageFailedStructuredPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseItemsPageFailedStructuredPage : JsonModel
{
    /// <summary>
    /// Error message describing the failure
    /// </summary>
    public required string Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("error");
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Failure indicator
    /// </summary>
    public JsonElement Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Error;
        _ = this.PageNumber;
        if (!JsonElement.DeepEquals(this.Success, JsonSerializer.SerializeToElement(false)))
        {
            throw new LlamaCloudInvalidDataException("Invalid value given for constant");
        }
    }

    public ParsingGetCompletionResponseItemsPageFailedStructuredPage()
    {
        this.Success = JsonSerializer.SerializeToElement(false);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseItemsPageFailedStructuredPage(
        ParsingGetCompletionResponseItemsPageFailedStructuredPage parsingGetCompletionResponseItemsPageFailedStructuredPage
    )
        : base(parsingGetCompletionResponseItemsPageFailedStructuredPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseItemsPageFailedStructuredPage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Success = JsonSerializer.SerializeToElement(false);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseItemsPageFailedStructuredPage(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseItemsPageFailedStructuredPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseItemsPageFailedStructuredPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseItemsPageFailedStructuredPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseItemsPageFailedStructuredPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseItemsPageFailedStructuredPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseItemsPageFailedStructuredPage.FromRawUnchecked(rawData);
}

/// <summary>
/// Markdown result (if requested)
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMarkdown,
        ParsingGetCompletionResponseMarkdownFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMarkdown : JsonModel
{
    /// <summary>
    /// List of markdown pages or failed page entries
    /// </summary>
    public required IReadOnlyList<ParsingGetCompletionResponseMarkdownPage> Pages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ParsingGetCompletionResponseMarkdownPage>
            >("pages");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseMarkdownPage>>(
                "pages",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Pages)
        {
            item.Validate();
        }
    }

    public ParsingGetCompletionResponseMarkdown() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMarkdown(
        ParsingGetCompletionResponseMarkdown parsingGetCompletionResponseMarkdown
    )
        : base(parsingGetCompletionResponseMarkdown) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMarkdown(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMarkdown(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMarkdownFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMarkdown FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMarkdown(
        IReadOnlyList<ParsingGetCompletionResponseMarkdownPage> pages
    )
        : this()
    {
        this.Pages = pages;
    }
}

class ParsingGetCompletionResponseMarkdownFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMarkdown>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMarkdown FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseMarkdown.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(ParsingGetCompletionResponseMarkdownPageConverter))]
public record class ParsingGetCompletionResponseMarkdownPage : ModelBase
{
    public object? Value { get; } = null;

    JsonElement? _element = null;

    public JsonElement Json
    {
        get
        {
            return this._element ??= JsonSerializer.SerializeToElement(
                this.Value,
                ModelBase.SerializerOptions
            );
        }
    }

    public long PageNumber
    {
        get
        {
            return Match(markdownResult: (x) => x.PageNumber, failedMarkdown: (x) => x.PageNumber);
        }
    }

    public JsonElement Success
    {
        get { return Match(markdownResult: (x) => x.Success, failedMarkdown: (x) => x.Success); }
    }

    public ParsingGetCompletionResponseMarkdownPage(
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseMarkdownPage(
        ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage value,
        JsonElement? element = null
    )
    {
        this.Value = value;
        this._element = element;
    }

    public ParsingGetCompletionResponseMarkdownPage(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ParsingGetCompletionResponseMarkdownPageMarkdownResultPage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickMarkdownResult(out var value)) {
    ///     // `value` is of type `ParsingGetCompletionResponseMarkdownPageMarkdownResultPage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickMarkdownResult(
        [NotNullWhen(true)] out ParsingGetCompletionResponseMarkdownPageMarkdownResultPage? value
    )
    {
        value = this.Value as ParsingGetCompletionResponseMarkdownPageMarkdownResultPage;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFailedMarkdown(out var value)) {
    ///     // `value` is of type `ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFailedMarkdown(
        [NotNullWhen(true)] out ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage? value
    )
    {
        value = this.Value as ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage;
        return value != null;
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Match"/>
    /// if you need your function parameters to return something.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// instance.Switch(
    ///     (ParsingGetCompletionResponseMarkdownPageMarkdownResultPage value) =&gt; {...},
    ///     (ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<ParsingGetCompletionResponseMarkdownPageMarkdownResultPage> markdownResult,
        System::Action<ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage> failedMarkdown
    )
    {
        switch (this.Value)
        {
            case ParsingGetCompletionResponseMarkdownPageMarkdownResultPage value:
                markdownResult(value);
                break;
            case ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage value:
                failedMarkdown(value);
                break;
            default:
                throw new LlamaCloudInvalidDataException(
                    "Data did not match any variant of ParsingGetCompletionResponseMarkdownPage"
                );
        }
    }

    /// <summary>
    /// Calls the function parameter corresponding to the variant the instance was constructed with and
    /// returns its result.
    ///
    /// <para>Use the <c>TryPick</c> method(s) if you don't need to handle every variant, or <see cref="Switch"/>
    /// if you don't need your function parameters to return a value.</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance was constructed with an unknown variant (e.g. deserialized from raw data
    /// that doesn't match any variant's expected shape).
    /// </exception>
    ///
    /// <example>
    /// <code>
    /// var result = instance.Match(
    ///     (ParsingGetCompletionResponseMarkdownPageMarkdownResultPage value) =&gt; {...},
    ///     (ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<ParsingGetCompletionResponseMarkdownPageMarkdownResultPage, T> markdownResult,
        System::Func<ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage, T> failedMarkdown
    )
    {
        return this.Value switch
        {
            ParsingGetCompletionResponseMarkdownPageMarkdownResultPage value => markdownResult(
                value
            ),
            ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage value => failedMarkdown(
                value
            ),
            _ => throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseMarkdownPage"
            ),
        };
    }

    public static implicit operator ParsingGetCompletionResponseMarkdownPage(
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPage value
    ) => new(value);

    public static implicit operator ParsingGetCompletionResponseMarkdownPage(
        ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage value
    ) => new(value);

    /// <summary>
    /// Validates that the instance was constructed with a known variant and that this variant is valid
    /// (based on its own <c>Validate</c> method).
    ///
    /// <para>This is useful for instances constructed from raw JSON data (e.g. deserialized from an API response).</para>
    ///
    /// <exception cref="LlamaCloudInvalidDataException">
    /// Thrown when the instance does not pass validation.
    /// </exception>
    /// </summary>
    public override void Validate()
    {
        if (this.Value == null)
        {
            throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ParsingGetCompletionResponseMarkdownPage"
            );
        }
        this.Switch(
            (markdownResult) => markdownResult.Validate(),
            (failedMarkdown) => failedMarkdown.Validate()
        );
    }

    public virtual bool Equals(ParsingGetCompletionResponseMarkdownPage? other) =>
        other != null
        && this.VariantIndex() == other.VariantIndex()
        && JsonElement.DeepEquals(this.Json, other.Json);

    public override int GetHashCode()
    {
        return 0;
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(this.Json),
            ModelBase.ToStringSerializerOptions
        );

    int VariantIndex()
    {
        return this.Value switch
        {
            ParsingGetCompletionResponseMarkdownPageMarkdownResultPage _ => 0,
            ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage _ => 1,
            _ => -1,
        };
    }
}

sealed class ParsingGetCompletionResponseMarkdownPageConverter
    : JsonConverter<ParsingGetCompletionResponseMarkdownPage>
{
    public override ParsingGetCompletionResponseMarkdownPage? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized =
                JsonSerializer.Deserialize<ParsingGetCompletionResponseMarkdownPageMarkdownResultPage>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized =
                JsonSerializer.Deserialize<ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage>(
                    element,
                    options
                );
            if (deserialized != null)
            {
                deserialized.Validate();
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingGetCompletionResponseMarkdownPage value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}

[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPage,
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMarkdownPageMarkdownResultPage : JsonModel
{
    /// <summary>
    /// Markdown content of the page
    /// </summary>
    public required string Markdown
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("markdown");
        }
        init { this._rawData.Set("markdown", value); }
    }

    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Success indicator
    /// </summary>
    public JsonElement Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <summary>
    /// Footer of the page in markdown
    /// </summary>
    public string? Footer
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("footer");
        }
        init { this._rawData.Set("footer", value); }
    }

    /// <summary>
    /// Header of the page in markdown
    /// </summary>
    public string? Header
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("header");
        }
        init { this._rawData.Set("header", value); }
    }

    /// <summary>
    /// Printed line numbers linked to final page markdown
    /// </summary>
    public IReadOnlyList<ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber>? LineNumbers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber>
            >("line_numbers");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber>?>(
                "line_numbers",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Markdown;
        _ = this.PageNumber;
        if (!JsonElement.DeepEquals(this.Success, JsonSerializer.SerializeToElement(true)))
        {
            throw new LlamaCloudInvalidDataException("Invalid value given for constant");
        }
        _ = this.Footer;
        _ = this.Header;
        foreach (var item in this.LineNumbers ?? [])
        {
            item.Validate();
        }
    }

    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPage()
    {
        this.Success = JsonSerializer.SerializeToElement(true);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPage(
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPage parsingGetCompletionResponseMarkdownPageMarkdownResultPage
    )
        : base(parsingGetCompletionResponseMarkdownPageMarkdownResultPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Success = JsonSerializer.SerializeToElement(true);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMarkdownPageMarkdownResultPage(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMarkdownPageMarkdownResultPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMarkdownPageMarkdownResultPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseMarkdownPageMarkdownResultPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMarkdownPageMarkdownResultPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseMarkdownPageMarkdownResultPage.FromRawUnchecked(rawData);
}

/// <summary>
/// Source line number linked to final page markdown.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber,
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumberFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber
    : JsonModel
{
    /// <summary>
    /// Zero-based exclusive UTF-16 code-unit offset in final page markdown
    /// </summary>
    public required long EndIndex
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("end_index");
        }
        init { this._rawData.Set("end_index", value); }
    }

    /// <summary>
    /// Printed source line number
    /// </summary>
    public required string LineNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("line_number");
        }
        init { this._rawData.Set("line_number", value); }
    }

    /// <summary>
    /// Zero-based inclusive UTF-16 code-unit offset in final page markdown
    /// </summary>
    public required long StartIndex
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("start_index");
        }
        init { this._rawData.Set("start_index", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.EndIndex;
        _ = this.LineNumber;
        _ = this.StartIndex;
    }

    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber(
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber parsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber
    )
        : base(parsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumberFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumberFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) =>
        ParsingGetCompletionResponseMarkdownPageMarkdownResultPageLineNumber.FromRawUnchecked(
            rawData
        );
}

[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage,
        ParsingGetCompletionResponseMarkdownPageFailedMarkdownPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage : JsonModel
{
    /// <summary>
    /// Error message describing the failure
    /// </summary>
    public required string Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("error");
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Failure indicator
    /// </summary>
    public JsonElement Success
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("success");
        }
        init { this._rawData.Set("success", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Error;
        _ = this.PageNumber;
        if (!JsonElement.DeepEquals(this.Success, JsonSerializer.SerializeToElement(false)))
        {
            throw new LlamaCloudInvalidDataException("Invalid value given for constant");
        }
    }

    public ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage()
    {
        this.Success = JsonSerializer.SerializeToElement(false);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage(
        ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage parsingGetCompletionResponseMarkdownPageFailedMarkdownPage
    )
        : base(parsingGetCompletionResponseMarkdownPageFailedMarkdownPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);

        this.Success = JsonSerializer.SerializeToElement(false);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMarkdownPageFailedMarkdownPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseMarkdownPageFailedMarkdownPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseMarkdownPageFailedMarkdownPage.FromRawUnchecked(rawData);
}

/// <summary>
/// Result containing metadata (page level and general) for the parsed document.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMetadata,
        ParsingGetCompletionResponseMetadataFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMetadata : JsonModel
{
    /// <summary>
    /// List of page metadata entries
    /// </summary>
    public required IReadOnlyList<ParsingGetCompletionResponseMetadataPage> Pages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ParsingGetCompletionResponseMetadataPage>
            >("pages");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseMetadataPage>>(
                "pages",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Document-level metadata information.
    /// </summary>
    public ParsingGetCompletionResponseMetadataDocument? Document
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseMetadataDocument>(
                "document"
            );
        }
        init { this._rawData.Set("document", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Pages)
        {
            item.Validate();
        }
        this.Document?.Validate();
    }

    public ParsingGetCompletionResponseMetadata() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMetadata(
        ParsingGetCompletionResponseMetadata parsingGetCompletionResponseMetadata
    )
        : base(parsingGetCompletionResponseMetadata) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMetadata(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMetadata(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMetadataFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMetadata FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMetadata(
        IReadOnlyList<ParsingGetCompletionResponseMetadataPage> pages
    )
        : this()
    {
        this.Pages = pages;
    }
}

class ParsingGetCompletionResponseMetadataFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMetadata>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMetadata FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseMetadata.FromRawUnchecked(rawData);
}

/// <summary>
/// Page-level metadata including confidence scores and presentation-specific data.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMetadataPage,
        ParsingGetCompletionResponseMetadataPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMetadataPage : JsonModel
{
    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Confidence score for the page parsing (0-1)
    /// </summary>
    public double? Confidence
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("confidence");
        }
        init { this._rawData.Set("confidence", value); }
    }

    /// <summary>
    /// Whether cost-optimized parsing was used for the page
    /// </summary>
    public bool? CostOptimized
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("cost_optimized");
        }
        init { this._rawData.Set("cost_optimized", value); }
    }

    /// <summary>
    /// Original orientation angle of the page in degrees
    /// </summary>
    public long? OriginalOrientationAngle
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("original_orientation_angle");
        }
        init { this._rawData.Set("original_orientation_angle", value); }
    }

    /// <summary>
    /// Printed page number as it appears in the document
    /// </summary>
    public string? PrintedPageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("printed_page_number");
        }
        init { this._rawData.Set("printed_page_number", value); }
    }

    /// <summary>
    /// Section name from presentation slides
    /// </summary>
    public string? SlideSectionName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("slide_section_name");
        }
        init { this._rawData.Set("slide_section_name", value); }
    }

    /// <summary>
    /// Speaker notes from presentation slides
    /// </summary>
    public string? SpeakerNotes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("speaker_notes");
        }
        init { this._rawData.Set("speaker_notes", value); }
    }

    /// <summary>
    /// Whether auto mode was triggered for the page
    /// </summary>
    public bool? TriggeredAutoMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("triggered_auto_mode");
        }
        init { this._rawData.Set("triggered_auto_mode", value); }
    }

    /// <summary>
    /// Watermark text detected on the page (e.g., 'CONFIDENTIAL'). Only reported
    /// on version 2026-09-28 or later of the cost_effective, agentic, and agentic_plus tiers
    /// </summary>
    public string? Watermark
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("watermark");
        }
        init { this._rawData.Set("watermark", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PageNumber;
        _ = this.Confidence;
        _ = this.CostOptimized;
        _ = this.OriginalOrientationAngle;
        _ = this.PrintedPageNumber;
        _ = this.SlideSectionName;
        _ = this.SpeakerNotes;
        _ = this.TriggeredAutoMode;
        _ = this.Watermark;
    }

    public ParsingGetCompletionResponseMetadataPage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMetadataPage(
        ParsingGetCompletionResponseMetadataPage parsingGetCompletionResponseMetadataPage
    )
        : base(parsingGetCompletionResponseMetadataPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMetadataPage(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMetadataPage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMetadataPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMetadataPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMetadataPage(long pageNumber)
        : this()
    {
        this.PageNumber = pageNumber;
    }
}

class ParsingGetCompletionResponseMetadataPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMetadataPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMetadataPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseMetadataPage.FromRawUnchecked(rawData);
}

/// <summary>
/// Document-level metadata information.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMetadataDocument,
        ParsingGetCompletionResponseMetadataDocumentFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMetadataDocument : JsonModel
{
    /// <summary>
    /// Mean confidence score across pages scored by the high-effort confidence judge (0-1)
    /// </summary>
    public double? Confidence
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("confidence");
        }
        init { this._rawData.Set("confidence", value); }
    }

    /// <summary>
    /// Coverage and worst-page details for document confidence.
    /// </summary>
    public ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown? ConfidenceBreakdown
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown>(
                "confidence_breakdown"
            );
        }
        init { this._rawData.Set("confidence_breakdown", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Confidence;
        this.ConfidenceBreakdown?.Validate();
    }

    public ParsingGetCompletionResponseMetadataDocument() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMetadataDocument(
        ParsingGetCompletionResponseMetadataDocument parsingGetCompletionResponseMetadataDocument
    )
        : base(parsingGetCompletionResponseMetadataDocument) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMetadataDocument(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMetadataDocument(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMetadataDocumentFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMetadataDocument FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseMetadataDocumentFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMetadataDocument>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMetadataDocument FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseMetadataDocument.FromRawUnchecked(rawData);
}

/// <summary>
/// Coverage and worst-page details for document confidence.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown,
        ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdownFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown
    : JsonModel
{
    /// <summary>
    /// Lowest confidence score among pages scored by the high-effort confidence judge
    /// </summary>
    public required double MinPageScore
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<double>("min_page_score");
        }
        init { this._rawData.Set("min_page_score", value); }
    }

    /// <summary>
    /// Number of pages successfully scored by the high-effort confidence judge
    /// </summary>
    public required long ScoredPages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("scored_pages");
        }
        init { this._rawData.Set("scored_pages", value); }
    }

    /// <summary>
    /// Total number of pages in the parsed document
    /// </summary>
    public required long TotalPages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("total_pages");
        }
        init { this._rawData.Set("total_pages", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.MinPageScore;
        _ = this.ScoredPages;
        _ = this.TotalPages;
    }

    public ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown(
        ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown parsingGetCompletionResponseMetadataDocumentConfidenceBreakdown
    )
        : base(parsingGetCompletionResponseMetadataDocumentConfidenceBreakdown) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdownFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdownFromRaw
    : IFromRawJson<ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseMetadataDocumentConfidenceBreakdown.FromRawUnchecked(rawData);
}

/// <summary>
/// Metadata about a specific result type stored in S3.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseResultContentMetadataItem,
        ParsingGetCompletionResponseResultContentMetadataItemFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseResultContentMetadataItem : JsonModel
{
    /// <summary>
    /// Size of the result file in bytes
    /// </summary>
    public required long SizeBytes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("size_bytes");
        }
        init { this._rawData.Set("size_bytes", value); }
    }

    /// <summary>
    /// Whether the result file exists in S3
    /// </summary>
    public bool? Exists
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("exists");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("exists", value);
        }
    }

    /// <summary>
    /// Presigned URL to download the result file
    /// </summary>
    public string? PresignedUrl
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("presigned_url");
        }
        init { this._rawData.Set("presigned_url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.SizeBytes;
        _ = this.Exists;
        _ = this.PresignedUrl;
    }

    public ParsingGetCompletionResponseResultContentMetadataItem() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseResultContentMetadataItem(
        ParsingGetCompletionResponseResultContentMetadataItem parsingGetCompletionResponseResultContentMetadataItem
    )
        : base(parsingGetCompletionResponseResultContentMetadataItem) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseResultContentMetadataItem(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseResultContentMetadataItem(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseResultContentMetadataItemFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseResultContentMetadataItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponseResultContentMetadataItem(long sizeBytes)
        : this()
    {
        this.SizeBytes = sizeBytes;
    }
}

class ParsingGetCompletionResponseResultContentMetadataItemFromRaw
    : IFromRawJson<ParsingGetCompletionResponseResultContentMetadataItem>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseResultContentMetadataItem FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseResultContentMetadataItem.FromRawUnchecked(rawData);
}

/// <summary>
/// Plain text result (if requested)
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseText,
        ParsingGetCompletionResponseTextFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseText : JsonModel
{
    /// <summary>
    /// List of text pages
    /// </summary>
    public required IReadOnlyList<ParsingGetCompletionResponseTextPage> Pages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<ParsingGetCompletionResponseTextPage>
            >("pages");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ParsingGetCompletionResponseTextPage>>(
                "pages",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Pages)
        {
            item.Validate();
        }
    }

    public ParsingGetCompletionResponseText() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseText(
        ParsingGetCompletionResponseText parsingGetCompletionResponseText
    )
        : base(parsingGetCompletionResponseText) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseText(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseText(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseTextFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseText FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ParsingGetCompletionResponseText(
        IReadOnlyList<ParsingGetCompletionResponseTextPage> pages
    )
        : this()
    {
        this.Pages = pages;
    }
}

class ParsingGetCompletionResponseTextFromRaw : IFromRawJson<ParsingGetCompletionResponseText>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseText FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseText.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        ParsingGetCompletionResponseTextPage,
        ParsingGetCompletionResponseTextPageFromRaw
    >)
)]
public sealed record class ParsingGetCompletionResponseTextPage : JsonModel
{
    /// <summary>
    /// Page number of the document
    /// </summary>
    public required long PageNumber
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("page_number");
        }
        init { this._rawData.Set("page_number", value); }
    }

    /// <summary>
    /// Plain text content of the page
    /// </summary>
    public required string Text
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("text");
        }
        init { this._rawData.Set("text", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.PageNumber;
        _ = this.Text;
    }

    public ParsingGetCompletionResponseTextPage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionResponseTextPage(
        ParsingGetCompletionResponseTextPage parsingGetCompletionResponseTextPage
    )
        : base(parsingGetCompletionResponseTextPage) { }
#pragma warning restore CS8618

    public ParsingGetCompletionResponseTextPage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionResponseTextPage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingGetCompletionResponseTextPageFromRaw.FromRawUnchecked"/>
    public static ParsingGetCompletionResponseTextPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingGetCompletionResponseTextPageFromRaw
    : IFromRawJson<ParsingGetCompletionResponseTextPage>
{
    /// <inheritdoc/>
    public ParsingGetCompletionResponseTextPage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingGetCompletionResponseTextPage.FromRawUnchecked(rawData);
}
