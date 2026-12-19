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
[JsonConverter(
    typeof(JsonModelConverter<ClassifyGetCompletionResponse, ClassifyGetCompletionResponseFromRaw>)
)]
public sealed record class ClassifyGetCompletionResponse : JsonModel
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
    public required ApiEnum<
        string,
        ClassifyGetCompletionResponseDocumentInputType
    > DocumentInputType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType>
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
    public required ApiEnum<string, ClassifyGetCompletionResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ClassifyGetCompletionResponseStatus>
            >("status");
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
    public ClassifyGetCompletionResponseUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ClassifyGetCompletionResponseUsage>("usage");
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <summary>
    /// Advisory findings about the rules this job uses; empty when none.
    /// </summary>
    public IReadOnlyList<ClassifyGetCompletionResponseWarning>? Warnings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<ClassifyGetCompletionResponseWarning>
            >("warnings");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ClassifyGetCompletionResponseWarning>?>(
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

    public ClassifyGetCompletionResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyGetCompletionResponse(
        ClassifyGetCompletionResponse classifyGetCompletionResponse
    )
        : base(classifyGetCompletionResponse) { }
#pragma warning restore CS8618

    public ClassifyGetCompletionResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyGetCompletionResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyGetCompletionResponseFromRaw.FromRawUnchecked"/>
    public static ClassifyGetCompletionResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyGetCompletionResponseFromRaw : IFromRawJson<ClassifyGetCompletionResponse>
{
    /// <inheritdoc/>
    public ClassifyGetCompletionResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyGetCompletionResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether the input was a file or parse job (FILE or PARSE_JOB)
/// </summary>
[JsonConverter(typeof(ClassifyGetCompletionResponseDocumentInputTypeConverter))]
public enum ClassifyGetCompletionResponseDocumentInputType
{
    FileID,
    ParseJobID,
    Url,
}

sealed class ClassifyGetCompletionResponseDocumentInputTypeConverter
    : JsonConverter<ClassifyGetCompletionResponseDocumentInputType>
{
    public override ClassifyGetCompletionResponseDocumentInputType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "file_id" => ClassifyGetCompletionResponseDocumentInputType.FileID,
            "parse_job_id" => ClassifyGetCompletionResponseDocumentInputType.ParseJobID,
            "url" => ClassifyGetCompletionResponseDocumentInputType.Url,
            _ => (ClassifyGetCompletionResponseDocumentInputType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyGetCompletionResponseDocumentInputType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyGetCompletionResponseDocumentInputType.FileID => "file_id",
                ClassifyGetCompletionResponseDocumentInputType.ParseJobID => "parse_job_id",
                ClassifyGetCompletionResponseDocumentInputType.Url => "url",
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
[JsonConverter(typeof(ClassifyGetCompletionResponseStatusConverter))]
public enum ClassifyGetCompletionResponseStatus
{
    Cancelled,
    Completed,
    Failed,
    Pending,
    Running,
}

sealed class ClassifyGetCompletionResponseStatusConverter
    : JsonConverter<ClassifyGetCompletionResponseStatus>
{
    public override ClassifyGetCompletionResponseStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CANCELLED" => ClassifyGetCompletionResponseStatus.Cancelled,
            "COMPLETED" => ClassifyGetCompletionResponseStatus.Completed,
            "FAILED" => ClassifyGetCompletionResponseStatus.Failed,
            "PENDING" => ClassifyGetCompletionResponseStatus.Pending,
            "RUNNING" => ClassifyGetCompletionResponseStatus.Running,
            _ => (ClassifyGetCompletionResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyGetCompletionResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyGetCompletionResponseStatus.Cancelled => "CANCELLED",
                ClassifyGetCompletionResponseStatus.Completed => "COMPLETED",
                ClassifyGetCompletionResponseStatus.Failed => "FAILED",
                ClassifyGetCompletionResponseStatus.Pending => "PENDING",
                ClassifyGetCompletionResponseStatus.Running => "RUNNING",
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
    typeof(JsonModelConverter<
        ClassifyGetCompletionResponseUsage,
        ClassifyGetCompletionResponseUsageFromRaw
    >)
)]
public sealed record class ClassifyGetCompletionResponseUsage : JsonModel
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

    public ClassifyGetCompletionResponseUsage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyGetCompletionResponseUsage(
        ClassifyGetCompletionResponseUsage classifyGetCompletionResponseUsage
    )
        : base(classifyGetCompletionResponseUsage) { }
#pragma warning restore CS8618

    public ClassifyGetCompletionResponseUsage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyGetCompletionResponseUsage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyGetCompletionResponseUsageFromRaw.FromRawUnchecked"/>
    public static ClassifyGetCompletionResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyGetCompletionResponseUsageFromRaw : IFromRawJson<ClassifyGetCompletionResponseUsage>
{
    /// <inheritdoc/>
    public ClassifyGetCompletionResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyGetCompletionResponseUsage.FromRawUnchecked(rawData);
}

/// <summary>
/// Advisory finding about classify rules; the job still runs.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ClassifyGetCompletionResponseWarning,
        ClassifyGetCompletionResponseWarningFromRaw
    >)
)]
public sealed record class ClassifyGetCompletionResponseWarning : JsonModel
{
    /// <summary>
    /// Rule that produced the warning.
    /// </summary>
    public required ApiEnum<string, ClassifyGetCompletionResponseWarningCode> Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ClassifyGetCompletionResponseWarningCode>
            >("code");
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

    public ClassifyGetCompletionResponseWarning() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyGetCompletionResponseWarning(
        ClassifyGetCompletionResponseWarning classifyGetCompletionResponseWarning
    )
        : base(classifyGetCompletionResponseWarning) { }
#pragma warning restore CS8618

    public ClassifyGetCompletionResponseWarning(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyGetCompletionResponseWarning(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyGetCompletionResponseWarningFromRaw.FromRawUnchecked"/>
    public static ClassifyGetCompletionResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyGetCompletionResponseWarningFromRaw
    : IFromRawJson<ClassifyGetCompletionResponseWarning>
{
    /// <inheritdoc/>
    public ClassifyGetCompletionResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyGetCompletionResponseWarning.FromRawUnchecked(rawData);
}

/// <summary>
/// Rule that produced the warning.
/// </summary>
[JsonConverter(typeof(ClassifyGetCompletionResponseWarningCodeConverter))]
public enum ClassifyGetCompletionResponseWarningCode
{
    CatchAllRule,
    NearDuplicateDescription,
    NearDuplicateType,
}

sealed class ClassifyGetCompletionResponseWarningCodeConverter
    : JsonConverter<ClassifyGetCompletionResponseWarningCode>
{
    public override ClassifyGetCompletionResponseWarningCode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "catch_all_rule" => ClassifyGetCompletionResponseWarningCode.CatchAllRule,
            "near_duplicate_description" =>
                ClassifyGetCompletionResponseWarningCode.NearDuplicateDescription,
            "near_duplicate_type" => ClassifyGetCompletionResponseWarningCode.NearDuplicateType,
            _ => (ClassifyGetCompletionResponseWarningCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyGetCompletionResponseWarningCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyGetCompletionResponseWarningCode.CatchAllRule => "catch_all_rule",
                ClassifyGetCompletionResponseWarningCode.NearDuplicateDescription =>
                    "near_duplicate_description",
                ClassifyGetCompletionResponseWarningCode.NearDuplicateType => "near_duplicate_type",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
