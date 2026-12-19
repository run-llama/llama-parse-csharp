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
[JsonConverter(typeof(JsonModelConverter<ClassifyGetResponse, ClassifyGetResponseFromRaw>))]
public sealed record class ClassifyGetResponse : JsonModel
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
    public required ApiEnum<string, ClassifyGetResponseDocumentInputType> DocumentInputType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, ClassifyGetResponseDocumentInputType>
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
    public required ApiEnum<string, ClassifyGetResponseStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ClassifyGetResponseStatus>>(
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
    public ClassifyGetResponseUsage? Usage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ClassifyGetResponseUsage>("usage");
        }
        init { this._rawData.Set("usage", value); }
    }

    /// <summary>
    /// Advisory findings about the rules this job uses; empty when none.
    /// </summary>
    public IReadOnlyList<ClassifyGetResponseWarning>? Warnings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ClassifyGetResponseWarning>>(
                "warnings"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<ClassifyGetResponseWarning>?>(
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

    public ClassifyGetResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyGetResponse(ClassifyGetResponse classifyGetResponse)
        : base(classifyGetResponse) { }
#pragma warning restore CS8618

    public ClassifyGetResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyGetResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyGetResponseFromRaw.FromRawUnchecked"/>
    public static ClassifyGetResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyGetResponseFromRaw : IFromRawJson<ClassifyGetResponse>
{
    /// <inheritdoc/>
    public ClassifyGetResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ClassifyGetResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether the input was a file or parse job (FILE or PARSE_JOB)
/// </summary>
[JsonConverter(typeof(ClassifyGetResponseDocumentInputTypeConverter))]
public enum ClassifyGetResponseDocumentInputType
{
    FileID,
    ParseJobID,
    Url,
}

sealed class ClassifyGetResponseDocumentInputTypeConverter
    : JsonConverter<ClassifyGetResponseDocumentInputType>
{
    public override ClassifyGetResponseDocumentInputType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "file_id" => ClassifyGetResponseDocumentInputType.FileID,
            "parse_job_id" => ClassifyGetResponseDocumentInputType.ParseJobID,
            "url" => ClassifyGetResponseDocumentInputType.Url,
            _ => (ClassifyGetResponseDocumentInputType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyGetResponseDocumentInputType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyGetResponseDocumentInputType.FileID => "file_id",
                ClassifyGetResponseDocumentInputType.ParseJobID => "parse_job_id",
                ClassifyGetResponseDocumentInputType.Url => "url",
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
[JsonConverter(typeof(ClassifyGetResponseStatusConverter))]
public enum ClassifyGetResponseStatus
{
    Cancelled,
    Completed,
    Failed,
    Pending,
    Running,
}

sealed class ClassifyGetResponseStatusConverter : JsonConverter<ClassifyGetResponseStatus>
{
    public override ClassifyGetResponseStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CANCELLED" => ClassifyGetResponseStatus.Cancelled,
            "COMPLETED" => ClassifyGetResponseStatus.Completed,
            "FAILED" => ClassifyGetResponseStatus.Failed,
            "PENDING" => ClassifyGetResponseStatus.Pending,
            "RUNNING" => ClassifyGetResponseStatus.Running,
            _ => (ClassifyGetResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyGetResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyGetResponseStatus.Cancelled => "CANCELLED",
                ClassifyGetResponseStatus.Completed => "COMPLETED",
                ClassifyGetResponseStatus.Failed => "FAILED",
                ClassifyGetResponseStatus.Pending => "PENDING",
                ClassifyGetResponseStatus.Running => "RUNNING",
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
    typeof(JsonModelConverter<ClassifyGetResponseUsage, ClassifyGetResponseUsageFromRaw>)
)]
public sealed record class ClassifyGetResponseUsage : JsonModel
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

    public ClassifyGetResponseUsage() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyGetResponseUsage(ClassifyGetResponseUsage classifyGetResponseUsage)
        : base(classifyGetResponseUsage) { }
#pragma warning restore CS8618

    public ClassifyGetResponseUsage(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyGetResponseUsage(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyGetResponseUsageFromRaw.FromRawUnchecked"/>
    public static ClassifyGetResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyGetResponseUsageFromRaw : IFromRawJson<ClassifyGetResponseUsage>
{
    /// <inheritdoc/>
    public ClassifyGetResponseUsage FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyGetResponseUsage.FromRawUnchecked(rawData);
}

/// <summary>
/// Advisory finding about classify rules; the job still runs.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<ClassifyGetResponseWarning, ClassifyGetResponseWarningFromRaw>)
)]
public sealed record class ClassifyGetResponseWarning : JsonModel
{
    /// <summary>
    /// Rule that produced the warning.
    /// </summary>
    public required ApiEnum<string, ClassifyGetResponseWarningCode> Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ClassifyGetResponseWarningCode>>(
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

    public ClassifyGetResponseWarning() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ClassifyGetResponseWarning(ClassifyGetResponseWarning classifyGetResponseWarning)
        : base(classifyGetResponseWarning) { }
#pragma warning restore CS8618

    public ClassifyGetResponseWarning(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ClassifyGetResponseWarning(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ClassifyGetResponseWarningFromRaw.FromRawUnchecked"/>
    public static ClassifyGetResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ClassifyGetResponseWarningFromRaw : IFromRawJson<ClassifyGetResponseWarning>
{
    /// <inheritdoc/>
    public ClassifyGetResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ClassifyGetResponseWarning.FromRawUnchecked(rawData);
}

/// <summary>
/// Rule that produced the warning.
/// </summary>
[JsonConverter(typeof(ClassifyGetResponseWarningCodeConverter))]
public enum ClassifyGetResponseWarningCode
{
    CatchAllRule,
    NearDuplicateDescription,
    NearDuplicateType,
}

sealed class ClassifyGetResponseWarningCodeConverter : JsonConverter<ClassifyGetResponseWarningCode>
{
    public override ClassifyGetResponseWarningCode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "catch_all_rule" => ClassifyGetResponseWarningCode.CatchAllRule,
            "near_duplicate_description" => ClassifyGetResponseWarningCode.NearDuplicateDescription,
            "near_duplicate_type" => ClassifyGetResponseWarningCode.NearDuplicateType,
            _ => (ClassifyGetResponseWarningCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ClassifyGetResponseWarningCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ClassifyGetResponseWarningCode.CatchAllRule => "catch_all_rule",
                ClassifyGetResponseWarningCode.NearDuplicateDescription =>
                    "near_duplicate_description",
                ClassifyGetResponseWarningCode.NearDuplicateType => "near_duplicate_type",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
