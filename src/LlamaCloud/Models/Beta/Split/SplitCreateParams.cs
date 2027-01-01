using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;

namespace LlamaCloud.Models.Beta.Split;

/// <summary>
/// Create a document split job.
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class SplitCreateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    /// <summary>
    /// Document to be split.
    /// </summary>
    public required SplitDocumentInput DocumentInput
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<SplitDocumentInput>("document_input");
        }
        init { this._rawBodyData.Set("document_input", value); }
    }

    public string? OrganizationID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("organization_id");
        }
        init { this._rawQueryData.Set("organization_id", value); }
    }

    public string? ProjectID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("project_id");
        }
        init { this._rawQueryData.Set("project_id", value); }
    }

    /// <summary>
    /// Split configuration with categories and splitting strategy.
    /// </summary>
    public Configuration? Configuration
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<Configuration>("configuration");
        }
        init { this._rawBodyData.Set("configuration", value); }
    }

    /// <summary>
    /// Saved split configuration ID.
    /// </summary>
    public string? ConfigurationID
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<string>("configuration_id");
        }
        init { this._rawBodyData.Set("configuration_id", value); }
    }

    public SplitCreateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SplitCreateParams(SplitCreateParams splitCreateParams)
        : base(splitCreateParams)
    {
        this._rawBodyData = new(splitCreateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public SplitCreateParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SplitCreateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static SplitCreateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(SplitCreateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/api/v1/beta/split/jobs")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override HttpContent? BodyContent()
    {
        return new StringContent(
            JsonSerializer.Serialize(this.RawBodyData, ModelBase.SerializerOptions),
            Encoding.UTF8,
            "application/json"
        );
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}

/// <summary>
/// Split configuration with categories and splitting strategy.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Configuration, ConfigurationFromRaw>))]
public sealed record class Configuration : JsonModel
{
    /// <summary>
    /// Categories to split documents into. Names must be unique; 'uncategorized'
    /// is reserved unless allow_uncategorized is 'forbid'.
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
    /// Disable reuse and storage of Split results.
    /// </summary>
    public bool? DisableCache
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("disable_cache");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("disable_cache", value);
        }
    }

    /// <summary>
    /// Strategy for splitting documents.
    /// </summary>
    public SplittingStrategy? SplittingStrategy
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<SplittingStrategy>("splitting_strategy");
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
    /// Split version to run. Omit for the current release. Preview versions are
    /// selectable by name and never resolved automatically.
    /// </summary>
    public string? Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("version");
        }
        init { this._rawData.Set("version", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Categories)
        {
            item.Validate();
        }
        _ = this.DisableCache;
        this.SplittingStrategy?.Validate();
        _ = this.Version;
    }

    public Configuration() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Configuration(Configuration configuration)
        : base(configuration) { }
#pragma warning restore CS8618

    public Configuration(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Configuration(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ConfigurationFromRaw.FromRawUnchecked"/>
    public static Configuration FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Configuration(IReadOnlyList<SplitCategory> categories)
        : this()
    {
        this.Categories = categories;
    }
}

class ConfigurationFromRaw : IFromRawJson<Configuration>
{
    /// <inheritdoc/>
    public Configuration FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Configuration.FromRawUnchecked(rawData);
}

/// <summary>
/// Strategy for splitting documents.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<SplittingStrategy, SplittingStrategyFromRaw>))]
public sealed record class SplittingStrategy : JsonModel
{
    /// <summary>
    /// Controls handling of pages that don't match any category. 'include': pages
    /// can be grouped as 'uncategorized' and included in results. 'forbid': all
    /// pages must be assigned to a defined category. 'omit': pages can be classified
    /// as 'uncategorized' but are excluded from results.
    /// </summary>
    public ApiEnum<string, AllowUncategorized>? AllowUncategorized
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, AllowUncategorized>>(
                "allow_uncategorized"
            );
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
    public ApiEnum<string, SegmentBoundary>? SegmentBoundary
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, SegmentBoundary>>(
                "segment_boundary"
            );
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

    public SplittingStrategy() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public SplittingStrategy(SplittingStrategy splittingStrategy)
        : base(splittingStrategy) { }
#pragma warning restore CS8618

    public SplittingStrategy(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    SplittingStrategy(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="SplittingStrategyFromRaw.FromRawUnchecked"/>
    public static SplittingStrategy FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class SplittingStrategyFromRaw : IFromRawJson<SplittingStrategy>
{
    /// <inheritdoc/>
    public SplittingStrategy FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        SplittingStrategy.FromRawUnchecked(rawData);
}

/// <summary>
/// Controls handling of pages that don't match any category. 'include': pages can
/// be grouped as 'uncategorized' and included in results. 'forbid': all pages must
/// be assigned to a defined category. 'omit': pages can be classified as 'uncategorized'
/// but are excluded from results.
/// </summary>
[JsonConverter(typeof(AllowUncategorizedConverter))]
public enum AllowUncategorized
{
    Forbid,
    Include,
    Omit,
}

sealed class AllowUncategorizedConverter : JsonConverter<AllowUncategorized>
{
    public override AllowUncategorized Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "forbid" => AllowUncategorized.Forbid,
            "include" => AllowUncategorized.Include,
            "omit" => AllowUncategorized.Omit,
            _ => (AllowUncategorized)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AllowUncategorized value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AllowUncategorized.Forbid => "forbid",
                AllowUncategorized.Include => "include",
                AllowUncategorized.Omit => "omit",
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
[JsonConverter(typeof(SegmentBoundaryConverter))]
public enum SegmentBoundary
{
    Category,
    Document,
}

sealed class SegmentBoundaryConverter : JsonConverter<SegmentBoundary>
{
    public override SegmentBoundary Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "category" => SegmentBoundary.Category,
            "document" => SegmentBoundary.Document,
            _ => (SegmentBoundary)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SegmentBoundary value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                SegmentBoundary.Category => "category",
                SegmentBoundary.Document => "document",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
