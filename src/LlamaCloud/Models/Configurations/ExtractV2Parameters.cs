using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;

namespace LlamaCloud.Models.Configurations;

/// <summary>
/// Typed parameters for an *extract v2* product configuration.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ExtractV2Parameters, ExtractV2ParametersFromRaw>))]
public sealed record class ExtractV2Parameters : JsonModel
{
    /// <summary>
    /// JSON Schema defining the fields to extract. Validate with the /schema/validate
    /// endpoint first.
    /// </summary>
    public required IReadOnlyDictionary<string, DataSchema?> DataSchema
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, DataSchema?>>(
                "data_schema"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, DataSchema?>>(
                "data_schema",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Product type.
    /// </summary>
    public JsonElement ProductType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("product_type");
        }
        init { this._rawData.Set("product_type", value); }
    }

    /// <summary>
    /// More precise citation bounding boxes. Set to false for faster extraction with
    /// less precise boxes.
    /// </summary>
    public bool? AdvancedCitations
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("advanced_citations");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("advanced_citations", value);
        }
    }

    /// <summary>
    /// Include citations in results. Returned under `extract_metadata` when you read
    /// the job with `expand=extract_metadata`. Text-level on `turbo` (no bounding boxes).
    /// </summary>
    public bool? CiteSources
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("cite_sources");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("cite_sources", value);
        }
    }

    /// <summary>
    /// Include confidence scores in results. Returned under `extract_metadata` when
    /// you read the job with `expand=extract_metadata`.
    /// </summary>
    public bool? ConfidenceScores
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("confidence_scores");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("confidence_scores", value);
        }
    }

    /// <summary>
    /// Disable reuse and storage of Extract results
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
    /// Use 'max' for additional processing effort on agentic_plus. Priced by the
    /// processing each document needs, with the page price as the minimum. Omit or
    /// set to null for the tier's default behavior.
    /// </summary>
    public ApiEnum<string, Effort>? Effort
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Effort>>("effort");
        }
        init { this._rawData.Set("effort", value); }
    }

    /// <summary>
    /// Deprecated. Define repeating items as an array in data_schema instead of using
    /// per_page or per_table_row.
    /// </summary>
    [Obsolete("deprecated")]
    public ApiEnum<string, ExtractionTarget>? ExtractionTarget
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ExtractionTarget>>(
                "extraction_target"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("extraction_target", value);
        }
    }

    /// <summary>
    /// The most Extract credits a Max effort job may bill per page, page price included.
    /// Requires effort 'max' on agentic_plus.
    /// </summary>
    public long? MaxCreditsPerPage
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("max_credits_per_page");
        }
        init { this._rawData.Set("max_credits_per_page", value); }
    }

    /// <summary>
    /// Maximum number of pages to process. Omit for no limit.
    /// </summary>
    public long? MaxPages
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<long>("max_pages");
        }
        init { this._rawData.Set("max_pages", value); }
    }

    /// <summary>
    /// Saved parse configuration ID to control how the document is parsed before
    /// extraction. Turbo extract does not support parse configuration or produce
    /// a parse output; use another tier if your workflow requires parsed text.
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
    /// Parse tier to use before extraction. Defaults to the extract tier if not specified.
    /// Turbo extract does not support parse configuration or produce a parse output;
    /// use another tier if your workflow requires parsed text.
    /// </summary>
    public ApiEnum<string, ParseTier>? ParseTier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ParseTier>>("parse_tier");
        }
        init { this._rawData.Set("parse_tier", value); }
    }

    /// <summary>
    /// Optional worksheet names to extract when spreadsheet_mode is on. Overrides
    /// target_pages for spreadsheets; omit to extract every sheet. Names are matched
    /// exactly (case-sensitive) — pass them as a list, e.g. ["Sheet 1", "My Sheet"].
    /// </summary>
    public IReadOnlyList<string>? SheetNames
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<string>>("sheet_names");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>?>(
                "sheet_names",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Extract structured data directly from spreadsheet cells (.xlsx/.xls/.csv).
    /// Billed at the standard per-page Extract rate, with page count derived from
    /// workbook size.
    /// </summary>
    public bool? SpreadsheetMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("spreadsheet_mode");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("spreadsheet_mode", value);
        }
    }

    /// <summary>
    /// Custom system prompt to guide extraction behavior
    /// </summary>
    public string? SystemPrompt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("system_prompt");
        }
        init { this._rawData.Set("system_prompt", value); }
    }

    /// <summary>
    /// Comma-separated page numbers or ranges to process (1-based). Omit to process
    /// all pages.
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
    /// Extract tier: cost_effective (5 credits/page), agentic (15 credits/page),
    /// agentic_plus (50 credits/page), or turbo (10 credits/page)
    /// </summary>
    public ApiEnum<string, ExtractV2ParametersTier>? Tier
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ExtractV2ParametersTier>>("tier");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("tier", value);
        }
    }

    /// <summary>
    /// Extract version name, such as '2.5'. Use 'latest' for the newest compatible
    /// release for the selected tier. Dates (YYYY-MM-DD) are also supported, which
    /// will use the latest version on or before the specified date.
    /// </summary>
    public string? Version
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("version");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("version", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.DataSchema.Values)
        {
            item?.Validate();
        }
        if (
            !JsonElement.DeepEquals(
                this.ProductType,
                JsonSerializer.SerializeToElement("extract_v2")
            )
        )
        {
            throw new LlamaCloudInvalidDataException("Invalid value given for constant");
        }
        _ = this.AdvancedCitations;
        _ = this.CiteSources;
        _ = this.ConfidenceScores;
        _ = this.DisableCache;
        this.Effort?.Validate();
        this.ExtractionTarget?.Validate();
        _ = this.MaxCreditsPerPage;
        _ = this.MaxPages;
        _ = this.ParseConfigID;
        this.ParseTier?.Validate();
        _ = this.SheetNames;
        _ = this.SpreadsheetMode;
        _ = this.SystemPrompt;
        _ = this.TargetPages;
        this.Tier?.Validate();
        _ = this.Version;
    }

    public ExtractV2Parameters()
    {
        this.ProductType = JsonSerializer.SerializeToElement("extract_v2");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ExtractV2Parameters(ExtractV2Parameters extractV2Parameters)
        : base(extractV2Parameters) { }
#pragma warning restore CS8618

    public ExtractV2Parameters(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.ProductType = JsonSerializer.SerializeToElement("extract_v2");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ExtractV2Parameters(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ExtractV2ParametersFromRaw.FromRawUnchecked"/>
    public static ExtractV2Parameters FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ExtractV2Parameters(IReadOnlyDictionary<string, DataSchema?> dataSchema)
        : this()
    {
        this.DataSchema = dataSchema;
    }
}

class ExtractV2ParametersFromRaw : IFromRawJson<ExtractV2Parameters>
{
    /// <inheritdoc/>
    public ExtractV2Parameters FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ExtractV2Parameters.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(DataSchemaConverter))]
public record class DataSchema : ModelBase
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

    public DataSchema(IReadOnlyDictionary<string, JsonElement> value, JsonElement? element = null)
    {
        this.Value = FrozenDictionary.ToFrozenDictionary(value);
        this._element = element;
    }

    public DataSchema(IReadOnlyList<JsonElement> value, JsonElement? element = null)
    {
        this.Value = ImmutableArray.ToImmutableArray(value);
        this._element = element;
    }

    public DataSchema(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public DataSchema(double value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public DataSchema(bool value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public DataSchema(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="Dictionary{Key, Value}"/> with a <c>Key</c> of <c>string</c> and a <c>Value</c> of <c>JsonElement</c>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickJsonElements(out var value)) {
    ///     // `value` is of type `IReadOnlyDictionary&lt;string, JsonElement&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickJsonElements(
        [NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value
    )
    {
        value = this.Value as IReadOnlyDictionary<string, JsonElement>;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="List{T}"/> where <c>T</c> is a <c>JsonElement</c>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickJsonElements1(out var value)) {
    ///     // `value` is of type `IReadOnlyList&lt;JsonElement&gt;`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickJsonElements1([NotNullWhen(true)] out IReadOnlyList<JsonElement>? value)
    {
        value = this.Value as IReadOnlyList<JsonElement>;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="string"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickString(out var value)) {
    ///     // `value` is of type `string`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickString([NotNullWhen(true)] out string? value)
    {
        value = this.Value as string;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="double"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickDouble(out var value)) {
    ///     // `value` is of type `double`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickDouble([NotNullWhen(true)] out double? value)
    {
        value = this.Value as double?;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="bool"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickBool(out var value)) {
    ///     // `value` is of type `bool`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickBool([NotNullWhen(true)] out bool? value)
    {
        value = this.Value as bool?;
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
    ///     (IReadOnlyDictionary&lt;string, JsonElement&gt; value) =&gt; {...},
    ///     (IReadOnlyList&lt;JsonElement&gt; value) =&gt; {...},
    ///     (string value) =&gt; {...},
    ///     (double value) =&gt; {...},
    ///     (bool value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        Action<IReadOnlyDictionary<string, JsonElement>> jsonElements,
        Action<IReadOnlyList<JsonElement>> jsonElements1,
        Action<string> @string,
        Action<double> @double,
        Action<bool> @bool
    )
    {
        switch (this.Value)
        {
            case IReadOnlyDictionary<string, JsonElement> value:
                jsonElements(value);
                break;
            case IReadOnlyList<JsonElement> value:
                jsonElements1(value);
                break;
            case string value:
                @string(value);
                break;
            case double value:
                @double(value);
                break;
            case bool value:
                @bool(value);
                break;
            default:
                throw new LlamaCloudInvalidDataException(
                    "Data did not match any variant of DataSchema"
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
    ///     (IReadOnlyDictionary&lt;string, JsonElement&gt; value) =&gt; {...},
    ///     (IReadOnlyList&lt;JsonElement&gt; value) =&gt; {...},
    ///     (string value) =&gt; {...},
    ///     (double value) =&gt; {...},
    ///     (bool value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        Func<IReadOnlyDictionary<string, JsonElement>, T> jsonElements,
        Func<IReadOnlyList<JsonElement>, T> jsonElements1,
        Func<string, T> @string,
        Func<double, T> @double,
        Func<bool, T> @bool
    )
    {
        return this.Value switch
        {
            IReadOnlyDictionary<string, JsonElement> value => jsonElements(value),
            IReadOnlyList<JsonElement> value => jsonElements1(value),
            string value => @string(value),
            double value => @double(value),
            bool value => @bool(value),
            _ => throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of DataSchema"
            ),
        };
    }

    public static implicit operator DataSchema(Dictionary<string, JsonElement> value) =>
        new((IReadOnlyDictionary<string, JsonElement>)value);

    public static implicit operator DataSchema(List<JsonElement> value) =>
        new((IReadOnlyList<JsonElement>)value);

    public static implicit operator DataSchema(string value) => new(value);

    public static implicit operator DataSchema(double value) => new(value);

    public static implicit operator DataSchema(bool value) => new(value);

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
                "Data did not match any variant of DataSchema"
            );
        }
    }

    public virtual bool Equals(DataSchema? other) =>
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
            IReadOnlyDictionary<string, JsonElement> _ => 0,
            IReadOnlyList<JsonElement> _ => 1,
            string _ => 2,
            double _ => 3,
            bool _ => 4,
            _ => -1,
        };
    }
}

sealed class DataSchemaConverter : JsonConverter<DataSchema?>
{
    public override DataSchema? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                element,
                options
            );
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<List<JsonElement>>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<double>(element, options), element);
        }
        catch (Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<bool>(element, options), element);
        }
        catch (Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        DataSchema? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

/// <summary>
/// Use 'max' for additional processing effort on agentic_plus. Priced by the processing
/// each document needs, with the page price as the minimum. Omit or set to null for
/// the tier's default behavior.
/// </summary>
[JsonConverter(typeof(EffortConverter))]
public enum Effort
{
    Max,
}

sealed class EffortConverter : JsonConverter<Effort>
{
    public override Effort Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "max" => Effort.Max,
            _ => (Effort)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Effort value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Effort.Max => "max",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Deprecated. Define repeating items as an array in data_schema instead of using
/// per_page or per_table_row.
/// </summary>
[Obsolete("deprecated")]
[JsonConverter(typeof(ExtractionTargetConverter))]
public enum ExtractionTarget
{
    PerDoc,
    PerPage,
    PerTableRow,
}

sealed class ExtractionTargetConverter : JsonConverter<ExtractionTarget>
{
    public override ExtractionTarget Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "per_doc" => ExtractionTarget.PerDoc,
            "per_page" => ExtractionTarget.PerPage,
            "per_table_row" => ExtractionTarget.PerTableRow,
            _ => (ExtractionTarget)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ExtractionTarget value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ExtractionTarget.PerDoc => "per_doc",
                ExtractionTarget.PerPage => "per_page",
                ExtractionTarget.PerTableRow => "per_table_row",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Parse tier to use before extraction. Defaults to the extract tier if not specified.
/// Turbo extract does not support parse configuration or produce a parse output;
/// use another tier if your workflow requires parsed text.
/// </summary>
[JsonConverter(typeof(ParseTierConverter))]
public enum ParseTier
{
    Agentic,
    AgenticPlus,
    CostEffective,
    Fast,
}

sealed class ParseTierConverter : JsonConverter<ParseTier>
{
    public override ParseTier Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agentic" => ParseTier.Agentic,
            "agentic_plus" => ParseTier.AgenticPlus,
            "cost_effective" => ParseTier.CostEffective,
            "fast" => ParseTier.Fast,
            _ => (ParseTier)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ParseTier value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ParseTier.Agentic => "agentic",
                ParseTier.AgenticPlus => "agentic_plus",
                ParseTier.CostEffective => "cost_effective",
                ParseTier.Fast => "fast",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Extract tier: cost_effective (5 credits/page), agentic (15 credits/page), agentic_plus
/// (50 credits/page), or turbo (10 credits/page)
/// </summary>
[JsonConverter(typeof(ExtractV2ParametersTierConverter))]
public enum ExtractV2ParametersTier
{
    Agentic,
    AgenticPlus,
    CostEffective,
    Turbo,
}

sealed class ExtractV2ParametersTierConverter : JsonConverter<ExtractV2ParametersTier>
{
    public override ExtractV2ParametersTier Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "agentic" => ExtractV2ParametersTier.Agentic,
            "agentic_plus" => ExtractV2ParametersTier.AgenticPlus,
            "cost_effective" => ExtractV2ParametersTier.CostEffective,
            "turbo" => ExtractV2ParametersTier.Turbo,
            _ => (ExtractV2ParametersTier)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ExtractV2ParametersTier value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ExtractV2ParametersTier.Agentic => "agentic",
                ExtractV2ParametersTier.AgenticPlus => "agentic_plus",
                ExtractV2ParametersTier.CostEffective => "cost_effective",
                ExtractV2ParametersTier.Turbo => "turbo",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
