using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using System = System;

namespace LlamaCloud.Models.Parsing;

/// <summary>
/// A parse job.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ParsingListResponse, ParsingListResponseFromRaw>))]
public sealed record class ParsingListResponse : JsonModel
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
    public required ApiEnum<string, ParsingListResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ParsingListResponseStatus>>(
                "status"
            );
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
    public ApiEnum<string, ParsingListResponseErrorCode>? ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ParsingListResponseErrorCode>>(
                "error_code"
            );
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
    public ParsingListResponseUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ParsingListResponseUsage>("usage");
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

    public ParsingListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingListResponse(ParsingListResponse parsingListResponse)
        : base(parsingListResponse) { }
#pragma warning restore CS8618

    public ParsingListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingListResponseFromRaw.FromRawUnchecked"/>
    public static ParsingListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingListResponseFromRaw : IFromRawJson<ParsingListResponse>
{
    /// <inheritdoc/>
    public ParsingListResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ParsingListResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Current job status: PENDING, RUNNING, COMPLETED, FAILED, or CANCELLED
/// </summary>
[JsonConverter(typeof(ParsingListResponseStatusConverter))]
public enum ParsingListResponseStatus
{
    Cancelled,
    Completed,
    Failed,
    Pending,
    Running,
}

sealed class ParsingListResponseStatusConverter : JsonConverter<ParsingListResponseStatus>
{
    public override ParsingListResponseStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CANCELLED" => ParsingListResponseStatus.Cancelled,
            "COMPLETED" => ParsingListResponseStatus.Completed,
            "FAILED" => ParsingListResponseStatus.Failed,
            "PENDING" => ParsingListResponseStatus.Pending,
            "RUNNING" => ParsingListResponseStatus.Running,
            _ => (ParsingListResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingListResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParsingListResponseStatus.Cancelled => "CANCELLED",
                ParsingListResponseStatus.Completed => "COMPLETED",
                ParsingListResponseStatus.Failed => "FAILED",
                ParsingListResponseStatus.Pending => "PENDING",
                ParsingListResponseStatus.Running => "RUNNING",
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
[JsonConverter(typeof(ParsingListResponseErrorCodeConverter))]
public enum ParsingListResponseErrorCode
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

sealed class ParsingListResponseErrorCodeConverter : JsonConverter<ParsingListResponseErrorCode>
{
    public override ParsingListResponseErrorCode Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT" =>
                ParsingListResponseErrorCode.AutoModeAndCostOptimizerConflict,
            "CONTENT_POLICY_REFUSAL" => ParsingListResponseErrorCode.ContentPolicyRefusal,
            "DOCUMENT_CONVERSION_ERROR" => ParsingListResponseErrorCode.DocumentConversionError,
            "DOCUMENT_CONVERSION_TIMEOUT" => ParsingListResponseErrorCode.DocumentConversionTimeout,
            "DOCUMENT_TOO_LARGE" => ParsingListResponseErrorCode.DocumentTooLarge,
            "FILE_IS_CORRUPT" => ParsingListResponseErrorCode.FileIsCorrupt,
            "FILE_IS_EMPTY" => ParsingListResponseErrorCode.FileIsEmpty,
            "INPUT_FILE_NOT_FOUND" => ParsingListResponseErrorCode.InputFileNotFound,
            "INTERNAL_ERROR" => ParsingListResponseErrorCode.InternalError,
            "INVALID_PAGE_RANGE" => ParsingListResponseErrorCode.InvalidPageRange,
            "INVALID_TIER_VERSION_COMBINATION" =>
                ParsingListResponseErrorCode.InvalidTierVersionCombination,
            "JOB_EXPIRE" => ParsingListResponseErrorCode.JobExpire,
            "NO_DATA_FOUND_IN_FILE" => ParsingListResponseErrorCode.NoDataFoundInFile,
            "OFFICE_FILE_IS_BROKEN" => ParsingListResponseErrorCode.OfficeFileIsBroken,
            "PAGE_FAILURE_TOLERANCE_EXCEEDED" =>
                ParsingListResponseErrorCode.PageFailureToleranceExceeded,
            "PDF_IS_BROKEN" => ParsingListResponseErrorCode.PdfIsBroken,
            "PDF_IS_PROTECTED" => ParsingListResponseErrorCode.PdfIsProtected,
            "PROCESSING_SIZE_LIMIT_EXCEEDED" =>
                ParsingListResponseErrorCode.ProcessingSizeLimitExceeded,
            "SPREADSHEET_PROCESSING_ERROR" =>
                ParsingListResponseErrorCode.SpreadsheetProcessingError,
            "TIMEOUT" => ParsingListResponseErrorCode.Timeout,
            "UNSUPPORTED_FILE_TYPE" => ParsingListResponseErrorCode.UnsupportedFileType,
            "UNSUPPORTED_IMAGE_FORMAT" => ParsingListResponseErrorCode.UnsupportedImageFormat,
            "URL_ACCESS_FORBIDDEN" => ParsingListResponseErrorCode.UrlAccessForbidden,
            "URL_BAD_REQUEST" => ParsingListResponseErrorCode.UrlBadRequest,
            "URL_CLIENT_ERROR" => ParsingListResponseErrorCode.UrlClientError,
            "URL_CONNECTION_ERROR" => ParsingListResponseErrorCode.UrlConnectionError,
            "URL_DNS_ERROR" => ParsingListResponseErrorCode.UrlDnsError,
            "URL_FETCH_TIMEOUT" => ParsingListResponseErrorCode.UrlFetchTimeout,
            "URL_GONE" => ParsingListResponseErrorCode.UrlGone,
            "URL_NOT_FOUND" => ParsingListResponseErrorCode.UrlNotFound,
            "URL_RATE_LIMITED" => ParsingListResponseErrorCode.UrlRateLimited,
            "URL_REQUIRES_AUTH" => ParsingListResponseErrorCode.UrlRequiresAuth,
            "URL_SERVER_ERROR" => ParsingListResponseErrorCode.UrlServerError,
            "URL_TLS_ERROR" => ParsingListResponseErrorCode.UrlTlsError,
            "WORKER_CRASH" => ParsingListResponseErrorCode.WorkerCrash,
            _ => (ParsingListResponseErrorCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingListResponseErrorCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParsingListResponseErrorCode.AutoModeAndCostOptimizerConflict =>
                    "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT",
                ParsingListResponseErrorCode.ContentPolicyRefusal => "CONTENT_POLICY_REFUSAL",
                ParsingListResponseErrorCode.DocumentConversionError => "DOCUMENT_CONVERSION_ERROR",
                ParsingListResponseErrorCode.DocumentConversionTimeout =>
                    "DOCUMENT_CONVERSION_TIMEOUT",
                ParsingListResponseErrorCode.DocumentTooLarge => "DOCUMENT_TOO_LARGE",
                ParsingListResponseErrorCode.FileIsCorrupt => "FILE_IS_CORRUPT",
                ParsingListResponseErrorCode.FileIsEmpty => "FILE_IS_EMPTY",
                ParsingListResponseErrorCode.InputFileNotFound => "INPUT_FILE_NOT_FOUND",
                ParsingListResponseErrorCode.InternalError => "INTERNAL_ERROR",
                ParsingListResponseErrorCode.InvalidPageRange => "INVALID_PAGE_RANGE",
                ParsingListResponseErrorCode.InvalidTierVersionCombination =>
                    "INVALID_TIER_VERSION_COMBINATION",
                ParsingListResponseErrorCode.JobExpire => "JOB_EXPIRE",
                ParsingListResponseErrorCode.NoDataFoundInFile => "NO_DATA_FOUND_IN_FILE",
                ParsingListResponseErrorCode.OfficeFileIsBroken => "OFFICE_FILE_IS_BROKEN",
                ParsingListResponseErrorCode.PageFailureToleranceExceeded =>
                    "PAGE_FAILURE_TOLERANCE_EXCEEDED",
                ParsingListResponseErrorCode.PdfIsBroken => "PDF_IS_BROKEN",
                ParsingListResponseErrorCode.PdfIsProtected => "PDF_IS_PROTECTED",
                ParsingListResponseErrorCode.ProcessingSizeLimitExceeded =>
                    "PROCESSING_SIZE_LIMIT_EXCEEDED",
                ParsingListResponseErrorCode.SpreadsheetProcessingError =>
                    "SPREADSHEET_PROCESSING_ERROR",
                ParsingListResponseErrorCode.Timeout => "TIMEOUT",
                ParsingListResponseErrorCode.UnsupportedFileType => "UNSUPPORTED_FILE_TYPE",
                ParsingListResponseErrorCode.UnsupportedImageFormat => "UNSUPPORTED_IMAGE_FORMAT",
                ParsingListResponseErrorCode.UrlAccessForbidden => "URL_ACCESS_FORBIDDEN",
                ParsingListResponseErrorCode.UrlBadRequest => "URL_BAD_REQUEST",
                ParsingListResponseErrorCode.UrlClientError => "URL_CLIENT_ERROR",
                ParsingListResponseErrorCode.UrlConnectionError => "URL_CONNECTION_ERROR",
                ParsingListResponseErrorCode.UrlDnsError => "URL_DNS_ERROR",
                ParsingListResponseErrorCode.UrlFetchTimeout => "URL_FETCH_TIMEOUT",
                ParsingListResponseErrorCode.UrlGone => "URL_GONE",
                ParsingListResponseErrorCode.UrlNotFound => "URL_NOT_FOUND",
                ParsingListResponseErrorCode.UrlRateLimited => "URL_RATE_LIMITED",
                ParsingListResponseErrorCode.UrlRequiresAuth => "URL_REQUIRES_AUTH",
                ParsingListResponseErrorCode.UrlServerError => "URL_SERVER_ERROR",
                ParsingListResponseErrorCode.UrlTlsError => "URL_TLS_ERROR",
                ParsingListResponseErrorCode.WorkerCrash => "WORKER_CRASH",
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
    typeof(JsonModelConverter<ParsingListResponseUsage, ParsingListResponseUsageFromRaw>)
)]
public sealed record class ParsingListResponseUsage : JsonModel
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

    public ParsingListResponseUsage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingListResponseUsage(ParsingListResponseUsage parsingListResponseUsage)
        : base(parsingListResponseUsage) { }
#pragma warning restore CS8618

    public ParsingListResponseUsage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingListResponseUsage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingListResponseUsageFromRaw.FromRawUnchecked"/>
    public static ParsingListResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingListResponseUsageFromRaw : IFromRawJson<ParsingListResponseUsage>
{
    /// <inheritdoc/>
    public ParsingListResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingListResponseUsage.FromRawUnchecked(rawData);
}
