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
[JsonConverter(typeof(JsonModelConverter<ParsingCreateResponse, ParsingCreateResponseFromRaw>))]
public sealed record class ParsingCreateResponse : JsonModel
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
    public required ApiEnum<string, ParsingCreateResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ParsingCreateResponseStatus>>(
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
    public ApiEnum<string, ErrorCode>? ErrorCode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ErrorCode>>("error_code");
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
    public Usage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Usage>("usage");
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

    public ParsingCreateResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingCreateResponse(ParsingCreateResponse parsingCreateResponse)
        : base(parsingCreateResponse) { }
#pragma warning restore CS8618

    public ParsingCreateResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingCreateResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ParsingCreateResponseFromRaw.FromRawUnchecked"/>
    public static ParsingCreateResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ParsingCreateResponseFromRaw : IFromRawJson<ParsingCreateResponse>
{
    /// <inheritdoc/>
    public ParsingCreateResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ParsingCreateResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Current job status: PENDING, RUNNING, COMPLETED, FAILED, or CANCELLED
/// </summary>
[JsonConverter(typeof(ParsingCreateResponseStatusConverter))]
public enum ParsingCreateResponseStatus
{
    Cancelled,
    Completed,
    Failed,
    Pending,
    Running,
}

sealed class ParsingCreateResponseStatusConverter : JsonConverter<ParsingCreateResponseStatus>
{
    public override ParsingCreateResponseStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CANCELLED" => ParsingCreateResponseStatus.Cancelled,
            "COMPLETED" => ParsingCreateResponseStatus.Completed,
            "FAILED" => ParsingCreateResponseStatus.Failed,
            "PENDING" => ParsingCreateResponseStatus.Pending,
            "RUNNING" => ParsingCreateResponseStatus.Running,
            _ => (ParsingCreateResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParsingCreateResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParsingCreateResponseStatus.Cancelled => "CANCELLED",
                ParsingCreateResponseStatus.Completed => "COMPLETED",
                ParsingCreateResponseStatus.Failed => "FAILED",
                ParsingCreateResponseStatus.Pending => "PENDING",
                ParsingCreateResponseStatus.Running => "RUNNING",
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
[JsonConverter(typeof(ErrorCodeConverter))]
public enum ErrorCode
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

sealed class ErrorCodeConverter : JsonConverter<ErrorCode>
{
    public override ErrorCode Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT" => ErrorCode.AutoModeAndCostOptimizerConflict,
            "CONTENT_POLICY_REFUSAL" => ErrorCode.ContentPolicyRefusal,
            "DOCUMENT_CONVERSION_ERROR" => ErrorCode.DocumentConversionError,
            "DOCUMENT_CONVERSION_TIMEOUT" => ErrorCode.DocumentConversionTimeout,
            "DOCUMENT_TOO_LARGE" => ErrorCode.DocumentTooLarge,
            "FILE_IS_CORRUPT" => ErrorCode.FileIsCorrupt,
            "FILE_IS_EMPTY" => ErrorCode.FileIsEmpty,
            "INPUT_FILE_NOT_FOUND" => ErrorCode.InputFileNotFound,
            "INTERNAL_ERROR" => ErrorCode.InternalError,
            "INVALID_PAGE_RANGE" => ErrorCode.InvalidPageRange,
            "INVALID_TIER_VERSION_COMBINATION" => ErrorCode.InvalidTierVersionCombination,
            "JOB_EXPIRE" => ErrorCode.JobExpire,
            "NO_DATA_FOUND_IN_FILE" => ErrorCode.NoDataFoundInFile,
            "OFFICE_FILE_IS_BROKEN" => ErrorCode.OfficeFileIsBroken,
            "PAGE_FAILURE_TOLERANCE_EXCEEDED" => ErrorCode.PageFailureToleranceExceeded,
            "PDF_IS_BROKEN" => ErrorCode.PdfIsBroken,
            "PDF_IS_PROTECTED" => ErrorCode.PdfIsProtected,
            "PROCESSING_SIZE_LIMIT_EXCEEDED" => ErrorCode.ProcessingSizeLimitExceeded,
            "SPREADSHEET_PROCESSING_ERROR" => ErrorCode.SpreadsheetProcessingError,
            "TIMEOUT" => ErrorCode.Timeout,
            "UNSUPPORTED_FILE_TYPE" => ErrorCode.UnsupportedFileType,
            "UNSUPPORTED_IMAGE_FORMAT" => ErrorCode.UnsupportedImageFormat,
            "URL_ACCESS_FORBIDDEN" => ErrorCode.UrlAccessForbidden,
            "URL_BAD_REQUEST" => ErrorCode.UrlBadRequest,
            "URL_CLIENT_ERROR" => ErrorCode.UrlClientError,
            "URL_CONNECTION_ERROR" => ErrorCode.UrlConnectionError,
            "URL_DNS_ERROR" => ErrorCode.UrlDnsError,
            "URL_FETCH_TIMEOUT" => ErrorCode.UrlFetchTimeout,
            "URL_GONE" => ErrorCode.UrlGone,
            "URL_NOT_FOUND" => ErrorCode.UrlNotFound,
            "URL_RATE_LIMITED" => ErrorCode.UrlRateLimited,
            "URL_REQUIRES_AUTH" => ErrorCode.UrlRequiresAuth,
            "URL_SERVER_ERROR" => ErrorCode.UrlServerError,
            "URL_TLS_ERROR" => ErrorCode.UrlTlsError,
            "WORKER_CRASH" => ErrorCode.WorkerCrash,
            _ => (ErrorCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ErrorCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ErrorCode.AutoModeAndCostOptimizerConflict =>
                    "AUTO_MODE_AND_COST_OPTIMIZER_CONFLICT",
                ErrorCode.ContentPolicyRefusal => "CONTENT_POLICY_REFUSAL",
                ErrorCode.DocumentConversionError => "DOCUMENT_CONVERSION_ERROR",
                ErrorCode.DocumentConversionTimeout => "DOCUMENT_CONVERSION_TIMEOUT",
                ErrorCode.DocumentTooLarge => "DOCUMENT_TOO_LARGE",
                ErrorCode.FileIsCorrupt => "FILE_IS_CORRUPT",
                ErrorCode.FileIsEmpty => "FILE_IS_EMPTY",
                ErrorCode.InputFileNotFound => "INPUT_FILE_NOT_FOUND",
                ErrorCode.InternalError => "INTERNAL_ERROR",
                ErrorCode.InvalidPageRange => "INVALID_PAGE_RANGE",
                ErrorCode.InvalidTierVersionCombination => "INVALID_TIER_VERSION_COMBINATION",
                ErrorCode.JobExpire => "JOB_EXPIRE",
                ErrorCode.NoDataFoundInFile => "NO_DATA_FOUND_IN_FILE",
                ErrorCode.OfficeFileIsBroken => "OFFICE_FILE_IS_BROKEN",
                ErrorCode.PageFailureToleranceExceeded => "PAGE_FAILURE_TOLERANCE_EXCEEDED",
                ErrorCode.PdfIsBroken => "PDF_IS_BROKEN",
                ErrorCode.PdfIsProtected => "PDF_IS_PROTECTED",
                ErrorCode.ProcessingSizeLimitExceeded => "PROCESSING_SIZE_LIMIT_EXCEEDED",
                ErrorCode.SpreadsheetProcessingError => "SPREADSHEET_PROCESSING_ERROR",
                ErrorCode.Timeout => "TIMEOUT",
                ErrorCode.UnsupportedFileType => "UNSUPPORTED_FILE_TYPE",
                ErrorCode.UnsupportedImageFormat => "UNSUPPORTED_IMAGE_FORMAT",
                ErrorCode.UrlAccessForbidden => "URL_ACCESS_FORBIDDEN",
                ErrorCode.UrlBadRequest => "URL_BAD_REQUEST",
                ErrorCode.UrlClientError => "URL_CLIENT_ERROR",
                ErrorCode.UrlConnectionError => "URL_CONNECTION_ERROR",
                ErrorCode.UrlDnsError => "URL_DNS_ERROR",
                ErrorCode.UrlFetchTimeout => "URL_FETCH_TIMEOUT",
                ErrorCode.UrlGone => "URL_GONE",
                ErrorCode.UrlNotFound => "URL_NOT_FOUND",
                ErrorCode.UrlRateLimited => "URL_RATE_LIMITED",
                ErrorCode.UrlRequiresAuth => "URL_REQUIRES_AUTH",
                ErrorCode.UrlServerError => "URL_SERVER_ERROR",
                ErrorCode.UrlTlsError => "URL_TLS_ERROR",
                ErrorCode.WorkerCrash => "WORKER_CRASH",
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
[JsonConverter(typeof(JsonModelConverter<Usage, UsageFromRaw>))]
public sealed record class Usage : JsonModel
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

    public Usage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Usage(Usage usage)
        : base(usage) { }
#pragma warning restore CS8618

    public Usage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Usage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UsageFromRaw.FromRawUnchecked"/>
    public static Usage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class UsageFromRaw : IFromRawJson<Usage>
{
    /// <inheritdoc/>
    public Usage FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Usage.FromRawUnchecked(rawData);
}
