using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;

namespace LlamaCloud.Models.Classify;

/// <summary>
/// Response for a classify job.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ClassifyListResponse, ClassifyListResponseFromRaw>))]
public sealed record class ClassifyListResponse : JsonModel
{
    /// <summary>
    /// Unique identifier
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
    /// Classify configuration used for this job
    /// </summary>
    public required ClassifyConfiguration Configuration
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ClassifyConfiguration>("configuration");
        }
        init { this._rawData.Set("configuration", value); }
    }

    /// <summary>
    /// Whether the input was a file or parse job (FILE or PARSE_JOB)
    /// </summary>
    public required ApiEnum<string, ClassifyListResponseDocumentInputType> DocumentInputType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ClassifyListResponseDocumentInputType>
            >("document_input_type");
        }
        init { this._rawData.Set("document_input_type", value); }
    }

    /// <summary>
    /// ID of the input file or parse job
    /// </summary>
    public required string FileInput
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("file_input");
        }
        init { this._rawData.Set("file_input", value); }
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
    public required ApiEnum<string, ClassifyListResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ClassifyListResponseStatus>>(
                "status"
            );
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// User who created this job
    /// </summary>
    public required string UserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("user_id");
        }
        init { this._rawData.Set("user_id", value); }
    }

    /// <summary>
    /// Product configuration ID
    /// </summary>
    public string? ConfigurationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("configuration_id");
        }
        init { this._rawData.Set("configuration_id", value); }
    }

    /// <summary>
    /// Creation datetime
    /// </summary>
    public DateTimeOffset? CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Error message if job failed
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
    /// Associated parse job ID
    /// </summary>
    public string? ParseJobID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("parse_job_id");
        }
        init { this._rawData.Set("parse_job_id", value); }
    }

    /// <summary>
    /// Result of classifying a document.
    /// </summary>
    public ClassifyResult? Result
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ClassifyResult>("result");
        }
        init { this._rawData.Set("result", value); }
    }

    /// <summary>
    /// Idempotency key
    /// </summary>
    public string? TransactionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("transaction_id");
        }
        init { this._rawData.Set("transaction_id", value); }
    }

    /// <summary>
    /// Update datetime
    /// </summary>
    public DateTimeOffset? UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    /// <summary>
    /// Usage recorded against a classify job.
    ///
    /// <para>A job on a file input totals the classification and the parse job Classify
    /// ran; ``credits`` stays null until both are recorded. A job run on a parse
    /// job you created bills only the classification: ``parse_credits`` is null.</para>
    /// </summary>
    public ClassifyListResponseUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ClassifyListResponseUsage>("usage");
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <summary>
    /// Advisory findings about the rules this job uses; empty when none.
    /// </summary>
    public IReadOnlyList<ClassifyListResponseWarning>? Warnings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ClassifyListResponseWarning>>(
                "warnings"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ClassifyListResponseWarning>?>(
                "warnings",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        this.Configuration.Validate();
        this.DocumentInputType.Validate();
        _ = this.FileInput;
        _ = this.ProjectID;
        this.Status.Validate();
        _ = this.UserID;
        _ = this.ConfigurationID;
        _ = this.CreatedAt;
        _ = this.ErrorMessage;
        _ = this.ParseJobID;
        this.Result?.Validate();
        _ = this.TransactionID;
        _ = this.UpdatedAt;
        this.Usage?.Validate();
        foreach (var item in this.Warnings ?? [])
        {
            item.Validate();
        }
    }

    public ClassifyListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyListResponse(ClassifyListResponse classifyListResponse)
        : base(classifyListResponse) { }
#pragma warning restore CS8618

    public ClassifyListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyListResponseFromRaw.FromRawUnchecked"/>
    public static ClassifyListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyListResponseFromRaw : IFromRawJson<ClassifyListResponse>
{
    /// <inheritdoc/>
    public ClassifyListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyListResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether the input was a file or parse job (FILE or PARSE_JOB)
/// </summary>
[JsonConverter(typeof(ClassifyListResponseDocumentInputTypeConverter))]
public enum ClassifyListResponseDocumentInputType
{
    FileID,
    ParseJobID,
    Url,
}

sealed class ClassifyListResponseDocumentInputTypeConverter
    : JsonConverter<ClassifyListResponseDocumentInputType>
{
    public override ClassifyListResponseDocumentInputType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "file_id" => ClassifyListResponseDocumentInputType.FileID,
            "parse_job_id" => ClassifyListResponseDocumentInputType.ParseJobID,
            "url" => ClassifyListResponseDocumentInputType.Url,
            _ => (ClassifyListResponseDocumentInputType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyListResponseDocumentInputType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyListResponseDocumentInputType.FileID => "file_id",
                ClassifyListResponseDocumentInputType.ParseJobID => "parse_job_id",
                ClassifyListResponseDocumentInputType.Url => "url",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Current job status: PENDING, RUNNING, COMPLETED, FAILED, or CANCELLED
/// </summary>
[JsonConverter(typeof(ClassifyListResponseStatusConverter))]
public enum ClassifyListResponseStatus
{
    Cancelled,
    Completed,
    Failed,
    Pending,
    Running,
}

sealed class ClassifyListResponseStatusConverter : JsonConverter<ClassifyListResponseStatus>
{
    public override ClassifyListResponseStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CANCELLED" => ClassifyListResponseStatus.Cancelled,
            "COMPLETED" => ClassifyListResponseStatus.Completed,
            "FAILED" => ClassifyListResponseStatus.Failed,
            "PENDING" => ClassifyListResponseStatus.Pending,
            "RUNNING" => ClassifyListResponseStatus.Running,
            _ => (ClassifyListResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyListResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyListResponseStatus.Cancelled => "CANCELLED",
                ClassifyListResponseStatus.Completed => "COMPLETED",
                ClassifyListResponseStatus.Failed => "FAILED",
                ClassifyListResponseStatus.Pending => "PENDING",
                ClassifyListResponseStatus.Running => "RUNNING",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Usage recorded against a classify job.
///
/// <para>A job on a file input totals the classification and the parse job Classify
/// ran; ``credits`` stays null until both are recorded. A job run on a parse job
/// you created bills only the classification: ``parse_credits`` is null.</para>
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ClassifyListResponseUsage, ClassifyListResponseUsageFromRaw>)
)]
public sealed record class ClassifyListResponseUsage : JsonModel
{
    /// <summary>
    /// Credits billed for the classification itself. 0 when not charged; null until recorded.
    /// </summary>
    public double? ClassifyCredits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("classify_credits");
        }
        init { this._rawData.Set("classify_credits", value); }
    }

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

    /// <summary>
    /// Credits billed against the parse job Classify ran on the input file
    /// </summary>
    public double? ParseCredits
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("parse_credits");
        }
        init { this._rawData.Set("parse_credits", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ClassifyCredits;
        _ = this.Credits;
        _ = this.ParseCredits;
    }

    public ClassifyListResponseUsage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyListResponseUsage(ClassifyListResponseUsage classifyListResponseUsage)
        : base(classifyListResponseUsage) { }
#pragma warning restore CS8618

    public ClassifyListResponseUsage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyListResponseUsage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyListResponseUsageFromRaw.FromRawUnchecked"/>
    public static ClassifyListResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyListResponseUsageFromRaw : IFromRawJson<ClassifyListResponseUsage>
{
    /// <inheritdoc/>
    public ClassifyListResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyListResponseUsage.FromRawUnchecked(rawData);
}

/// <summary>
/// Advisory finding about classify rules; the job still runs.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ClassifyListResponseWarning, ClassifyListResponseWarningFromRaw>)
)]
public sealed record class ClassifyListResponseWarning : JsonModel
{
    /// <summary>
    /// Rule that produced the warning.
    /// </summary>
    public required ApiEnum<string, ClassifyListResponseWarningCode> Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ClassifyListResponseWarningCode>>(
                "code"
            );
        }
        init { this._rawData.Set("code", value); }
    }

    /// <summary>
    /// What is ambiguous and how to fix it.
    /// </summary>
    public required string Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("message");
        }
        init { this._rawData.Set("message", value); }
    }

    /// <summary>
    /// Types of the classify rules the warning concerns.
    /// </summary>
    public required IReadOnlyList<string> RuleTypes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("rule_types");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "rule_types",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Code.Validate();
        _ = this.Message;
        _ = this.RuleTypes;
    }

    public ClassifyListResponseWarning() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyListResponseWarning(ClassifyListResponseWarning classifyListResponseWarning)
        : base(classifyListResponseWarning) { }
#pragma warning restore CS8618

    public ClassifyListResponseWarning(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyListResponseWarning(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyListResponseWarningFromRaw.FromRawUnchecked"/>
    public static ClassifyListResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyListResponseWarningFromRaw : IFromRawJson<ClassifyListResponseWarning>
{
    /// <inheritdoc/>
    public ClassifyListResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyListResponseWarning.FromRawUnchecked(rawData);
}

/// <summary>
/// Rule that produced the warning.
/// </summary>
[JsonConverter(typeof(ClassifyListResponseWarningCodeConverter))]
public enum ClassifyListResponseWarningCode
{
    CatchAllRule,
    NearDuplicateDescription,
    NearDuplicateType,
}

sealed class ClassifyListResponseWarningCodeConverter
    : JsonConverter<ClassifyListResponseWarningCode>
{
    public override ClassifyListResponseWarningCode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "catch_all_rule" => ClassifyListResponseWarningCode.CatchAllRule,
            "near_duplicate_description" =>
                ClassifyListResponseWarningCode.NearDuplicateDescription,
            "near_duplicate_type" => ClassifyListResponseWarningCode.NearDuplicateType,
            _ => (ClassifyListResponseWarningCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyListResponseWarningCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyListResponseWarningCode.CatchAllRule => "catch_all_rule",
                ClassifyListResponseWarningCode.NearDuplicateDescription =>
                    "near_duplicate_description",
                ClassifyListResponseWarningCode.NearDuplicateType => "near_duplicate_type",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
