using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using System = System;

namespace LlamaCloud.Models.Pipelines;

/// <summary>
/// A pipeline in a project.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<PipelineListPaginatedResponse, PipelineListPaginatedResponseFromRaw>)
)]
public sealed record class PipelineListPaginatedResponse : JsonModel
{
    /// <summary>
    /// The pipeline's unique identifier.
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
    /// The pipeline's display name.
    /// </summary>
    public required string Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// The pipeline's type.
    /// </summary>
    public required ApiEnum<string, PipelineListPaginatedResponsePipelineType> PipelineType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PipelineListPaginatedResponsePipelineType>
            >("pipeline_type");
        }
        init { this._rawData.Set("pipeline_type", value); }
    }

    /// <summary>
    /// The project the pipeline belongs to.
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
    /// Progress of the current deletion while the pipeline still exists.
    /// </summary>
    public PipelineListPaginatedResponseDeletionStatus? DeletionStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<PipelineListPaginatedResponseDeletionStatus>(
                "deletion_status"
            );
        }
        init { this._rawData.Set("deletion_status", value); }
    }

    /// <summary>
    /// The pipeline's current status.
    /// </summary>
    public ApiEnum<string, PipelineListPaginatedResponseStatus>? Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, PipelineListPaginatedResponseStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Name;
        this.PipelineType.Validate();
        _ = this.ProjectID;
        _ = this.CreatedAt;
        this.DeletionStatus?.Validate();
        this.Status?.Validate();
        _ = this.UpdatedAt;
    }

    public PipelineListPaginatedResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PipelineListPaginatedResponse(
        PipelineListPaginatedResponse pipelineListPaginatedResponse
    )
        : base(pipelineListPaginatedResponse) { }
#pragma warning restore CS8618

    public PipelineListPaginatedResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PipelineListPaginatedResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PipelineListPaginatedResponseFromRaw.FromRawUnchecked"/>
    public static PipelineListPaginatedResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class PipelineListPaginatedResponseFromRaw : IFromRawJson<PipelineListPaginatedResponse>
{
    /// <inheritdoc/>
    public PipelineListPaginatedResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PipelineListPaginatedResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// The pipeline's type.
/// </summary>
[JsonConverter(typeof(PipelineListPaginatedResponsePipelineTypeConverter))]
public enum PipelineListPaginatedResponsePipelineType
{
    Managed,
    Playground,
}

sealed class PipelineListPaginatedResponsePipelineTypeConverter
    : JsonConverter<PipelineListPaginatedResponsePipelineType>
{
    public override PipelineListPaginatedResponsePipelineType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "MANAGED" => PipelineListPaginatedResponsePipelineType.Managed,
            "PLAYGROUND" => PipelineListPaginatedResponsePipelineType.Playground,
            _ => (PipelineListPaginatedResponsePipelineType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PipelineListPaginatedResponsePipelineType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PipelineListPaginatedResponsePipelineType.Managed => "MANAGED",
                PipelineListPaginatedResponsePipelineType.Playground => "PLAYGROUND",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Progress of the current deletion while the pipeline still exists.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        PipelineListPaginatedResponseDeletionStatus,
        PipelineListPaginatedResponseDeletionStatusFromRaw
    >)
)]
public sealed record class PipelineListPaginatedResponseDeletionStatus : JsonModel
{
    /// <summary>
    /// Deletion is in progress, retrying automatically, or blocked.
    /// </summary>
    public required ApiEnum<string, PipelineListPaginatedResponseDeletionStatusState> State
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, PipelineListPaginatedResponseDeletionStatusState>
            >("state");
        }
        init { this._rawData.Set("state", value); }
    }

    /// <summary>
    /// Why deletion stopped, or null while deletion is in progress.
    /// </summary>
    public ApiEnum<string, PipelineListPaginatedResponseDeletionStatusReason>? Reason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, PipelineListPaginatedResponseDeletionStatusReason>
            >("reason");
        }
        init { this._rawData.Set("reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.State.Validate();
        this.Reason?.Validate();
    }

    public PipelineListPaginatedResponseDeletionStatus() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public PipelineListPaginatedResponseDeletionStatus(
        PipelineListPaginatedResponseDeletionStatus pipelineListPaginatedResponseDeletionStatus
    )
        : base(pipelineListPaginatedResponseDeletionStatus) { }
#pragma warning restore CS8618

    public PipelineListPaginatedResponseDeletionStatus(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    PipelineListPaginatedResponseDeletionStatus(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="PipelineListPaginatedResponseDeletionStatusFromRaw.FromRawUnchecked"/>
    public static PipelineListPaginatedResponseDeletionStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public PipelineListPaginatedResponseDeletionStatus(
        ApiEnum<string, PipelineListPaginatedResponseDeletionStatusState> state
    )
        : this()
    {
        this.State = state;
    }
}

class PipelineListPaginatedResponseDeletionStatusFromRaw
    : IFromRawJson<PipelineListPaginatedResponseDeletionStatus>
{
    /// <inheritdoc/>
    public PipelineListPaginatedResponseDeletionStatus FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => PipelineListPaginatedResponseDeletionStatus.FromRawUnchecked(rawData);
}

/// <summary>
/// Deletion is in progress, retrying automatically, or blocked.
/// </summary>
[JsonConverter(typeof(PipelineListPaginatedResponseDeletionStatusStateConverter))]
public enum PipelineListPaginatedResponseDeletionStatusState
{
    Deleting,
    Failed,
    Retrying,
}

sealed class PipelineListPaginatedResponseDeletionStatusStateConverter
    : JsonConverter<PipelineListPaginatedResponseDeletionStatusState>
{
    public override PipelineListPaginatedResponseDeletionStatusState Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "DELETING" => PipelineListPaginatedResponseDeletionStatusState.Deleting,
            "FAILED" => PipelineListPaginatedResponseDeletionStatusState.Failed,
            "RETRYING" => PipelineListPaginatedResponseDeletionStatusState.Retrying,
            _ => (PipelineListPaginatedResponseDeletionStatusState)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PipelineListPaginatedResponseDeletionStatusState value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PipelineListPaginatedResponseDeletionStatusState.Deleting => "DELETING",
                PipelineListPaginatedResponseDeletionStatusState.Failed => "FAILED",
                PipelineListPaginatedResponseDeletionStatusState.Retrying => "RETRYING",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Why deletion stopped, or null while deletion is in progress.
/// </summary>
[JsonConverter(typeof(PipelineListPaginatedResponseDeletionStatusReasonConverter))]
public enum PipelineListPaginatedResponseDeletionStatusReason
{
    StoreAccess,
    StoreConnection,
    Unknown,
}

sealed class PipelineListPaginatedResponseDeletionStatusReasonConverter
    : JsonConverter<PipelineListPaginatedResponseDeletionStatusReason>
{
    public override PipelineListPaginatedResponseDeletionStatusReason Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "STORE_ACCESS" => PipelineListPaginatedResponseDeletionStatusReason.StoreAccess,
            "STORE_CONNECTION" => PipelineListPaginatedResponseDeletionStatusReason.StoreConnection,
            "UNKNOWN" => PipelineListPaginatedResponseDeletionStatusReason.Unknown,
            _ => (PipelineListPaginatedResponseDeletionStatusReason)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PipelineListPaginatedResponseDeletionStatusReason value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PipelineListPaginatedResponseDeletionStatusReason.StoreAccess => "STORE_ACCESS",
                PipelineListPaginatedResponseDeletionStatusReason.StoreConnection =>
                    "STORE_CONNECTION",
                PipelineListPaginatedResponseDeletionStatusReason.Unknown => "UNKNOWN",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The pipeline's current status.
/// </summary>
[JsonConverter(typeof(PipelineListPaginatedResponseStatusConverter))]
public enum PipelineListPaginatedResponseStatus
{
    Created,
    Deleting,
}

sealed class PipelineListPaginatedResponseStatusConverter
    : JsonConverter<PipelineListPaginatedResponseStatus>
{
    public override PipelineListPaginatedResponseStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "CREATED" => PipelineListPaginatedResponseStatus.Created,
            "DELETING" => PipelineListPaginatedResponseStatus.Deleting,
            _ => (PipelineListPaginatedResponseStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        PipelineListPaginatedResponseStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                PipelineListPaginatedResponseStatus.Created => "CREATED",
                PipelineListPaginatedResponseStatus.Deleting => "DELETING",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
