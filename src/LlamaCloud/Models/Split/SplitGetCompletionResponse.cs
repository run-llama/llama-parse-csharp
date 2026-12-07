using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Beta.Split;

namespace LlamaCloud.Models.Split;

/// <summary>
/// A split job.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<SplitGetCompletionResponse, SplitGetCompletionResponseFromRaw>)
)]
public sealed record class SplitGetCompletionResponse : JsonModel
{
    /// <summary>
    /// Unique identifier for the split job.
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
    /// Categories used for splitting.
    /// </summary>
    public required IReadOnlyList<SplitCategory> Categories
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<SplitCategory>>("categories");
        }
        init
        {
            this._rawData.Set<ImmutableArray<SplitCategory>>(
                "categories",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether the input was a file or parse job
    /// </summary>
    public required ApiEnum<string, SplitGetCompletionResponseDocumentInputType> DocumentInputType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SplitGetCompletionResponseDocumentInputType>
            >("document_input_type");
        }
        init { this._rawData.Set("document_input_type", value); }
    }

    /// <summary>
    /// File ID or parse job ID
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
    /// Project this job belongs to.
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
    /// Current job status. Valid values are: pending, processing, completed, failed, cancelled.
    /// </summary>
    public required string Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// User who created this job.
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
    /// Split version used for this job.
    /// </summary>
    public required string Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <summary>
    /// Split configuration ID used for this job.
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
    /// Error message if the job failed.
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
    /// Saved parse configuration ID requested for this job, if any.
    /// </summary>
    public string? ParseConfigID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("parse_config_id");
        }
        init { this._rawData.Set("parse_config_id", value); }
    }

    /// <summary>
    /// Parse tier requested for this job, if any.
    /// </summary>
    public string? ParseTier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("parse_tier");
        }
        init { this._rawData.Set("parse_tier", value); }
    }

    /// <summary>
    /// Result of a completed split job.
    /// </summary>
    public SplitResultResponse? Result
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SplitResultResponse>("result");
        }
        init { this._rawData.Set("result", value); }
    }

    /// <summary>
    /// Strategy used for splitting.
    /// </summary>
    public SplitGetCompletionResponseSplittingStrategy? SplittingStrategy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SplitGetCompletionResponseSplittingStrategy>(
                "splitting_strategy"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("splitting_strategy", value);
        }
    }

    /// <summary>
    /// Page selection requested for this job, if any.
    /// </summary>
    public string? TargetPages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("target_pages");
        }
        init { this._rawData.Set("target_pages", value); }
    }

    /// <summary>
    /// Idempotency key scoped to the project, if one was provided.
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
    /// Advisory findings about the categories this job uses; empty when none.
    /// </summary>
    public IReadOnlyList<SplitGetCompletionResponseWarning>? Warnings
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<
                ImmutableArray<SplitGetCompletionResponseWarning>
            >("warnings");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<SplitGetCompletionResponseWarning>?>(
                "warnings",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        foreach (var item in this.Categories)
        {
            item.Validate();
        }
        this.DocumentInputType.Validate();
        _ = this.FileInput;
        _ = this.ProjectID;
        _ = this.Status;
        _ = this.UserID;
        _ = this.Version;
        _ = this.ConfigurationID;
        _ = this.CreatedAt;
        _ = this.ErrorMessage;
        _ = this.ParseConfigID;
        _ = this.ParseTier;
        this.Result?.Validate();
        this.SplittingStrategy?.Validate();
        _ = this.TargetPages;
        _ = this.TransactionID;
        _ = this.UpdatedAt;
        foreach (var item in this.Warnings ?? [])
        {
            item.Validate();
        }
    }

    public SplitGetCompletionResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SplitGetCompletionResponse(SplitGetCompletionResponse splitGetCompletionResponse)
        : base(splitGetCompletionResponse) { }
#pragma warning restore CS8618

    public SplitGetCompletionResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SplitGetCompletionResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SplitGetCompletionResponseFromRaw.FromRawUnchecked"/>
    public static SplitGetCompletionResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SplitGetCompletionResponseFromRaw : IFromRawJson<SplitGetCompletionResponse>
{
    /// <inheritdoc/>
    public SplitGetCompletionResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SplitGetCompletionResponse.FromRawUnchecked(rawData);
}

/// <summary>
/// Whether the input was a file or parse job
/// </summary>
[JsonConverter(typeof(SplitGetCompletionResponseDocumentInputTypeConverter))]
public enum SplitGetCompletionResponseDocumentInputType
{
    FileID,
    ParseJobID,
    Url,
}

sealed class SplitGetCompletionResponseDocumentInputTypeConverter
    : JsonConverter<SplitGetCompletionResponseDocumentInputType>
{
    public override SplitGetCompletionResponseDocumentInputType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "file_id" => SplitGetCompletionResponseDocumentInputType.FileID,
            "parse_job_id" => SplitGetCompletionResponseDocumentInputType.ParseJobID,
            "url" => SplitGetCompletionResponseDocumentInputType.Url,
            _ => (SplitGetCompletionResponseDocumentInputType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SplitGetCompletionResponseDocumentInputType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SplitGetCompletionResponseDocumentInputType.FileID => "file_id",
                SplitGetCompletionResponseDocumentInputType.ParseJobID => "parse_job_id",
                SplitGetCompletionResponseDocumentInputType.Url => "url",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Strategy used for splitting.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SplitGetCompletionResponseSplittingStrategy,
        SplitGetCompletionResponseSplittingStrategyFromRaw
    >)
)]
public sealed record class SplitGetCompletionResponseSplittingStrategy : JsonModel
{
    /// <summary>
    /// Controls handling of pages that don't match any category. 'include': pages
    /// can be grouped as 'uncategorized' and included in results. 'forbid': all
    /// pages must be assigned to a defined category. 'omit': pages can be classified
    /// as 'uncategorized' but are excluded from results.
    /// </summary>
    public ApiEnum<
        string,
        SplitGetCompletionResponseSplittingStrategyAllowUncategorized
    >? AllowUncategorized
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, SplitGetCompletionResponseSplittingStrategyAllowUncategorized>
            >("allow_uncategorized");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("allow_uncategorized", value);
        }
    }

    /// <summary>
    /// Free-form guidance for where segment boundaries are placed.
    /// </summary>
    public string? CustomInstructions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("custom_instructions");
        }
        init { this._rawData.Set("custom_instructions", value); }
    }

    /// <summary>
    /// Minimum pages per segment. Shorter segments are merged into an adjacent segment;
    /// 1 disables merging.
    /// </summary>
    public long? MinPagesPerSplit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("min_pages_per_split");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("min_pages_per_split", value);
        }
    }

    /// <summary>
    /// Where a new segment starts: document at each new document, category wherever
    /// the category changes. Unset means document. category requires version 1.3.0
    /// or later.
    /// </summary>
    public ApiEnum<
        string,
        SplitGetCompletionResponseSplittingStrategySegmentBoundary
    >? SegmentBoundary
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, SplitGetCompletionResponseSplittingStrategySegmentBoundary>
            >("segment_boundary");
        }
        init { this._rawData.Set("segment_boundary", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.AllowUncategorized?.Validate();
        _ = this.CustomInstructions;
        _ = this.MinPagesPerSplit;
        this.SegmentBoundary?.Validate();
    }

    public SplitGetCompletionResponseSplittingStrategy() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SplitGetCompletionResponseSplittingStrategy(
        SplitGetCompletionResponseSplittingStrategy splitGetCompletionResponseSplittingStrategy
    )
        : base(splitGetCompletionResponseSplittingStrategy) { }
#pragma warning restore CS8618

    public SplitGetCompletionResponseSplittingStrategy(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SplitGetCompletionResponseSplittingStrategy(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SplitGetCompletionResponseSplittingStrategyFromRaw.FromRawUnchecked"/>
    public static SplitGetCompletionResponseSplittingStrategy FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SplitGetCompletionResponseSplittingStrategyFromRaw
    : IFromRawJson<SplitGetCompletionResponseSplittingStrategy>
{
    /// <inheritdoc/>
    public SplitGetCompletionResponseSplittingStrategy FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SplitGetCompletionResponseSplittingStrategy.FromRawUnchecked(rawData);
}

/// <summary>
/// Controls handling of pages that don't match any category. 'include': pages can
/// be grouped as 'uncategorized' and included in results. 'forbid': all pages must
/// be assigned to a defined category. 'omit': pages can be classified as 'uncategorized'
/// but are excluded from results.
/// </summary>
[JsonConverter(typeof(SplitGetCompletionResponseSplittingStrategyAllowUncategorizedConverter))]
public enum SplitGetCompletionResponseSplittingStrategyAllowUncategorized
{
    Forbid,
    Include,
    Omit,
}

sealed class SplitGetCompletionResponseSplittingStrategyAllowUncategorizedConverter
    : JsonConverter<SplitGetCompletionResponseSplittingStrategyAllowUncategorized>
{
    public override SplitGetCompletionResponseSplittingStrategyAllowUncategorized Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "forbid" => SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            "include" => SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Include,
            "omit" => SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Omit,
            _ => (SplitGetCompletionResponseSplittingStrategyAllowUncategorized)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SplitGetCompletionResponseSplittingStrategyAllowUncategorized value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid => "forbid",
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Include => "include",
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Omit => "omit",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Where a new segment starts: document at each new document, category wherever
/// the category changes. Unset means document. category requires version 1.3.0 or later.
/// </summary>
[JsonConverter(typeof(SplitGetCompletionResponseSplittingStrategySegmentBoundaryConverter))]
public enum SplitGetCompletionResponseSplittingStrategySegmentBoundary
{
    Category,
    Document,
}

sealed class SplitGetCompletionResponseSplittingStrategySegmentBoundaryConverter
    : JsonConverter<SplitGetCompletionResponseSplittingStrategySegmentBoundary>
{
    public override SplitGetCompletionResponseSplittingStrategySegmentBoundary Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "category" => SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            "document" => SplitGetCompletionResponseSplittingStrategySegmentBoundary.Document,
            _ => (SplitGetCompletionResponseSplittingStrategySegmentBoundary)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SplitGetCompletionResponseSplittingStrategySegmentBoundary value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category => "category",
                SplitGetCompletionResponseSplittingStrategySegmentBoundary.Document => "document",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Advisory finding about split categories; the job still runs.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        SplitGetCompletionResponseWarning,
        SplitGetCompletionResponseWarningFromRaw
    >)
)]
public sealed record class SplitGetCompletionResponseWarning : JsonModel
{
    /// <summary>
    /// Names of the categories the warning concerns.
    /// </summary>
    public required IReadOnlyList<string> CategoryNames
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("category_names");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "category_names",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Rule that produced the warning.
    /// </summary>
    public required ApiEnum<string, SplitGetCompletionResponseWarningCode> Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, SplitGetCompletionResponseWarningCode>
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

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.CategoryNames;
        this.Code.Validate();
        _ = this.Message;
    }

    public SplitGetCompletionResponseWarning() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SplitGetCompletionResponseWarning(
        SplitGetCompletionResponseWarning splitGetCompletionResponseWarning
    )
        : base(splitGetCompletionResponseWarning) { }
#pragma warning restore CS8618

    public SplitGetCompletionResponseWarning(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SplitGetCompletionResponseWarning(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SplitGetCompletionResponseWarningFromRaw.FromRawUnchecked"/>
    public static SplitGetCompletionResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SplitGetCompletionResponseWarningFromRaw : IFromRawJson<SplitGetCompletionResponseWarning>
{
    /// <inheritdoc/>
    public SplitGetCompletionResponseWarning FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => SplitGetCompletionResponseWarning.FromRawUnchecked(rawData);
}

/// <summary>
/// Rule that produced the warning.
/// </summary>
[JsonConverter(typeof(SplitGetCompletionResponseWarningCodeConverter))]
public enum SplitGetCompletionResponseWarningCode
{
    CatchAllCategory,
    MissingDescription,
    NearDuplicateDescription,
    NearDuplicateName,
}

sealed class SplitGetCompletionResponseWarningCodeConverter
    : JsonConverter<SplitGetCompletionResponseWarningCode>
{
    public override SplitGetCompletionResponseWarningCode Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "catch_all_category" => SplitGetCompletionResponseWarningCode.CatchAllCategory,
            "missing_description" => SplitGetCompletionResponseWarningCode.MissingDescription,
            "near_duplicate_description" =>
                SplitGetCompletionResponseWarningCode.NearDuplicateDescription,
            "near_duplicate_name" => SplitGetCompletionResponseWarningCode.NearDuplicateName,
            _ => (SplitGetCompletionResponseWarningCode)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SplitGetCompletionResponseWarningCode value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SplitGetCompletionResponseWarningCode.CatchAllCategory => "catch_all_category",
                SplitGetCompletionResponseWarningCode.MissingDescription => "missing_description",
                SplitGetCompletionResponseWarningCode.NearDuplicateDescription =>
                    "near_duplicate_description",
                SplitGetCompletionResponseWarningCode.NearDuplicateName => "near_duplicate_name",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
