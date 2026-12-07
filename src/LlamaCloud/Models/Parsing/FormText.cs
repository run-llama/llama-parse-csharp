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
/// Printed text that is not part of a field, section heading or table: a title, an
/// instruction, a note. With it the form JSON holds every printed word of its region.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<FormText, FormTextFromRaw>))]
public sealed record class FormText : JsonModel
{
    /// <summary>
    /// The printed text, verbatim
    /// </summary>
    public required string Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <summary>
    /// Bounding boxes of the text on the page, if attributed.
    /// </summary>
    public IReadOnlyList<BBox>? Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<BBox>>("bbox");
        }
        init
        {
            this._rawData.Set<ImmutableArray<BBox>?>(
                "bbox",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional grounding for a field's printed text; boolean states have no text spans.
    /// </summary>
    public GroundingModel? Grounding
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<GroundingModel>("grounding");
        }
        init { this._rawData.Set("grounding", value); }
    }

    /// <summary>
    /// Form text node
    /// </summary>
    public ApiEnum<string, FormTextType>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, FormTextType>>("type");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("type", value);
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Value;
        foreach (var item in this.Bbox ?? [])
        {
            item.Validate();
        }
        this.Grounding?.Validate();
        this.Type?.Validate();
    }

    public FormText() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public FormText(FormText formText)
        : base(formText) { }
#pragma warning restore CS8618

    public FormText(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    FormText(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FormTextFromRaw.FromRawUnchecked"/>
    public static FormText FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public FormText(string value)
        : this()
    {
        this.Value = value;
    }
}

class FormTextFromRaw : IFromRawJson<FormText>
{
    /// <inheritdoc/>
    public FormText FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        FormText.FromRawUnchecked(rawData);
}

/// <summary>
/// Optional grounding for a field's printed text; boolean states have no text spans.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<GroundingModel, GroundingModelFromRaw>))]
public sealed record class GroundingModel : JsonModel
{
    /// <summary>
    /// Supported text with half-open UTF-8 byte spans into the complete property string.
    /// </summary>
    public GroundingModelID? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<GroundingModelID>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Supported text with half-open UTF-8 byte spans into the complete property string.
    /// </summary>
    public GroundingModelLabel? Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<GroundingModelLabel>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    /// <summary>
    /// Supported text with half-open UTF-8 byte spans into the complete property string.
    /// </summary>
    public GroundingModelValue? Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<GroundingModelValue>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.ID?.Validate();
        this.Label?.Validate();
        this.Value?.Validate();
    }

    public GroundingModel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModel(GroundingModel groundingModel)
        : base(groundingModel) { }
#pragma warning restore CS8618

    public GroundingModel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelFromRaw.FromRawUnchecked"/>
    public static GroundingModel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelFromRaw : IFromRawJson<GroundingModel>
{
    /// <inheritdoc/>
    public GroundingModel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        GroundingModel.FromRawUnchecked(rawData);
}

/// <summary>
/// Supported text with half-open UTF-8 byte spans into the complete property string.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<GroundingModelID, GroundingModelIDFromRaw>))]
public sealed record class GroundingModelID : JsonModel
{
    /// <summary>
    /// Supported lines. Word requests include supported words; gaps are valid. Boxes
    /// use final page coordinates and optional local rotation r.
    /// </summary>
    public required IReadOnlyList<GroundingModelIDLine> Lines
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<GroundingModelIDLine>>("lines");
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelIDLine>>(
                "lines",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Bounding box with coordinates and optional metadata.
    /// </summary>
    public BBox? Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Lines)
        {
            item.Validate();
        }
        this.Bbox?.Validate();
    }

    public GroundingModelID() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelID(GroundingModelID groundingModelID)
        : base(groundingModelID) { }
#pragma warning restore CS8618

    public GroundingModelID(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelID(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelIDFromRaw.FromRawUnchecked"/>
    public static GroundingModelID FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public GroundingModelID(IReadOnlyList<GroundingModelIDLine> lines)
        : this()
    {
        this.Lines = lines;
    }
}

class GroundingModelIDFromRaw : IFromRawJson<GroundingModelID>
{
    /// <inheritdoc/>
    public GroundingModelID FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        GroundingModelID.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded line of text with an optional per-word breakdown.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<GroundingModelIDLine, GroundingModelIDLineFromRaw>))]
public sealed record class GroundingModelIDLine : JsonModel
{
    /// <summary>
    /// Line bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Per-word grounding within the line, when available
    /// </summary>
    public IReadOnlyList<GroundingModelIDLineWord>? Words
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<GroundingModelIDLineWord>>(
                "words"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelIDLineWord>?>(
                "words",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
        foreach (var item in this.Words ?? [])
        {
            item.Validate();
        }
    }

    public GroundingModelIDLine() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelIDLine(GroundingModelIDLine groundingModelIDLine)
        : base(groundingModelIDLine) { }
#pragma warning restore CS8618

    public GroundingModelIDLine(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelIDLine(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelIDLineFromRaw.FromRawUnchecked"/>
    public static GroundingModelIDLine FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelIDLineFromRaw : IFromRawJson<GroundingModelIDLine>
{
    /// <inheritdoc/>
    public GroundingModelIDLine FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelIDLine.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded word: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<GroundingModelIDLineWord, GroundingModelIDLineWordFromRaw>)
)]
public sealed record class GroundingModelIDLineWord : JsonModel
{
    /// <summary>
    /// Word bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Set to 'glyph_advances' when supplied glyph advances positioned every character
    /// box. An absent marker leaves the positioning method unknown. Older outputs
    /// can omit it, and joined words can combine glyph-positioned and interpolated boxes.
    /// </summary>
    public ApiEnum<string, GroundingModelIDLineWordCharGeometry>? CharGeometry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, GroundingModelIDLineWordCharGeometry>
            >("char_geometry");
        }
        init { this._rawData.Set("char_geometry", value); }
    }

    /// <summary>
    /// Per-character grounding within the word, present when `granular_bboxes` includes
    /// 'char' (Agentic Plus only). Boxes follow the glyph advances when available,
    /// otherwise they divide the word box evenly.
    /// </summary>
    public IReadOnlyList<GroundingModelIDLineWordChar>? Chars
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<GroundingModelIDLineWordChar>>(
                "chars"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelIDLineWordChar>?>(
                "chars",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
        this.CharGeometry?.Validate();
        foreach (var item in this.Chars ?? [])
        {
            item.Validate();
        }
    }

    public GroundingModelIDLineWord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelIDLineWord(GroundingModelIDLineWord groundingModelIDLineWord)
        : base(groundingModelIDLineWord) { }
#pragma warning restore CS8618

    public GroundingModelIDLineWord(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelIDLineWord(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelIDLineWordFromRaw.FromRawUnchecked"/>
    public static GroundingModelIDLineWord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelIDLineWordFromRaw : IFromRawJson<GroundingModelIDLineWord>
{
    /// <inheritdoc/>
    public GroundingModelIDLineWord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelIDLineWord.FromRawUnchecked(rawData);
}

/// <summary>
/// Set to 'glyph_advances' when supplied glyph advances positioned every character
/// box. An absent marker leaves the positioning method unknown. Older outputs can
/// omit it, and joined words can combine glyph-positioned and interpolated boxes.
/// </summary>
[JsonConverter(typeof(GroundingModelIDLineWordCharGeometryConverter))]
public enum GroundingModelIDLineWordCharGeometry
{
    GlyphAdvances,
}

sealed class GroundingModelIDLineWordCharGeometryConverter
    : JsonConverter<GroundingModelIDLineWordCharGeometry>
{
    public override GroundingModelIDLineWordCharGeometry Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "glyph_advances" => GroundingModelIDLineWordCharGeometry.GlyphAdvances,
            _ => (GroundingModelIDLineWordCharGeometry)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GroundingModelIDLineWordCharGeometry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GroundingModelIDLineWordCharGeometry.GlyphAdvances => "glyph_advances",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// One grounded character: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<GroundingModelIDLineWordChar, GroundingModelIDLineWordCharFromRaw>)
)]
public sealed record class GroundingModelIDLineWordChar : JsonModel
{
    /// <summary>
    /// Character bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
    }

    public GroundingModelIDLineWordChar() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelIDLineWordChar(GroundingModelIDLineWordChar groundingModelIDLineWordChar)
        : base(groundingModelIDLineWordChar) { }
#pragma warning restore CS8618

    public GroundingModelIDLineWordChar(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelIDLineWordChar(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelIDLineWordCharFromRaw.FromRawUnchecked"/>
    public static GroundingModelIDLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelIDLineWordCharFromRaw : IFromRawJson<GroundingModelIDLineWordChar>
{
    /// <inheritdoc/>
    public GroundingModelIDLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelIDLineWordChar.FromRawUnchecked(rawData);
}

/// <summary>
/// Supported text with half-open UTF-8 byte spans into the complete property string.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<GroundingModelLabel, GroundingModelLabelFromRaw>))]
public sealed record class GroundingModelLabel : JsonModel
{
    /// <summary>
    /// Supported lines. Word requests include supported words; gaps are valid. Boxes
    /// use final page coordinates and optional local rotation r.
    /// </summary>
    public required IReadOnlyList<GroundingModelLabelLine> Lines
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<GroundingModelLabelLine>>("lines");
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelLabelLine>>(
                "lines",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Bounding box with coordinates and optional metadata.
    /// </summary>
    public BBox? Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Lines)
        {
            item.Validate();
        }
        this.Bbox?.Validate();
    }

    public GroundingModelLabel() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelLabel(GroundingModelLabel groundingModelLabel)
        : base(groundingModelLabel) { }
#pragma warning restore CS8618

    public GroundingModelLabel(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelLabel(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelLabelFromRaw.FromRawUnchecked"/>
    public static GroundingModelLabel FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public GroundingModelLabel(IReadOnlyList<GroundingModelLabelLine> lines)
        : this()
    {
        this.Lines = lines;
    }
}

class GroundingModelLabelFromRaw : IFromRawJson<GroundingModelLabel>
{
    /// <inheritdoc/>
    public GroundingModelLabel FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        GroundingModelLabel.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded line of text with an optional per-word breakdown.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<GroundingModelLabelLine, GroundingModelLabelLineFromRaw>))]
public sealed record class GroundingModelLabelLine : JsonModel
{
    /// <summary>
    /// Line bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Per-word grounding within the line, when available
    /// </summary>
    public IReadOnlyList<GroundingModelLabelLineWord>? Words
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<GroundingModelLabelLineWord>>(
                "words"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelLabelLineWord>?>(
                "words",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
        foreach (var item in this.Words ?? [])
        {
            item.Validate();
        }
    }

    public GroundingModelLabelLine() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelLabelLine(GroundingModelLabelLine groundingModelLabelLine)
        : base(groundingModelLabelLine) { }
#pragma warning restore CS8618

    public GroundingModelLabelLine(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelLabelLine(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelLabelLineFromRaw.FromRawUnchecked"/>
    public static GroundingModelLabelLine FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelLabelLineFromRaw : IFromRawJson<GroundingModelLabelLine>
{
    /// <inheritdoc/>
    public GroundingModelLabelLine FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelLabelLine.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded word: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<GroundingModelLabelLineWord, GroundingModelLabelLineWordFromRaw>)
)]
public sealed record class GroundingModelLabelLineWord : JsonModel
{
    /// <summary>
    /// Word bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Set to 'glyph_advances' when supplied glyph advances positioned every character
    /// box. An absent marker leaves the positioning method unknown. Older outputs
    /// can omit it, and joined words can combine glyph-positioned and interpolated boxes.
    /// </summary>
    public ApiEnum<string, GroundingModelLabelLineWordCharGeometry>? CharGeometry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, GroundingModelLabelLineWordCharGeometry>
            >("char_geometry");
        }
        init { this._rawData.Set("char_geometry", value); }
    }

    /// <summary>
    /// Per-character grounding within the word, present when `granular_bboxes` includes
    /// 'char' (Agentic Plus only). Boxes follow the glyph advances when available,
    /// otherwise they divide the word box evenly.
    /// </summary>
    public IReadOnlyList<GroundingModelLabelLineWordChar>? Chars
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<GroundingModelLabelLineWordChar>>(
                "chars"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelLabelLineWordChar>?>(
                "chars",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
        this.CharGeometry?.Validate();
        foreach (var item in this.Chars ?? [])
        {
            item.Validate();
        }
    }

    public GroundingModelLabelLineWord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelLabelLineWord(GroundingModelLabelLineWord groundingModelLabelLineWord)
        : base(groundingModelLabelLineWord) { }
#pragma warning restore CS8618

    public GroundingModelLabelLineWord(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelLabelLineWord(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelLabelLineWordFromRaw.FromRawUnchecked"/>
    public static GroundingModelLabelLineWord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelLabelLineWordFromRaw : IFromRawJson<GroundingModelLabelLineWord>
{
    /// <inheritdoc/>
    public GroundingModelLabelLineWord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelLabelLineWord.FromRawUnchecked(rawData);
}

/// <summary>
/// Set to 'glyph_advances' when supplied glyph advances positioned every character
/// box. An absent marker leaves the positioning method unknown. Older outputs can
/// omit it, and joined words can combine glyph-positioned and interpolated boxes.
/// </summary>
[JsonConverter(typeof(GroundingModelLabelLineWordCharGeometryConverter))]
public enum GroundingModelLabelLineWordCharGeometry
{
    GlyphAdvances,
}

sealed class GroundingModelLabelLineWordCharGeometryConverter
    : JsonConverter<GroundingModelLabelLineWordCharGeometry>
{
    public override GroundingModelLabelLineWordCharGeometry Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "glyph_advances" => GroundingModelLabelLineWordCharGeometry.GlyphAdvances,
            _ => (GroundingModelLabelLineWordCharGeometry)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GroundingModelLabelLineWordCharGeometry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GroundingModelLabelLineWordCharGeometry.GlyphAdvances => "glyph_advances",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// One grounded character: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        GroundingModelLabelLineWordChar,
        GroundingModelLabelLineWordCharFromRaw
    >)
)]
public sealed record class GroundingModelLabelLineWordChar : JsonModel
{
    /// <summary>
    /// Character bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
    }

    public GroundingModelLabelLineWordChar() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelLabelLineWordChar(
        GroundingModelLabelLineWordChar groundingModelLabelLineWordChar
    )
        : base(groundingModelLabelLineWordChar) { }
#pragma warning restore CS8618

    public GroundingModelLabelLineWordChar(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelLabelLineWordChar(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelLabelLineWordCharFromRaw.FromRawUnchecked"/>
    public static GroundingModelLabelLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelLabelLineWordCharFromRaw : IFromRawJson<GroundingModelLabelLineWordChar>
{
    /// <inheritdoc/>
    public GroundingModelLabelLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelLabelLineWordChar.FromRawUnchecked(rawData);
}

/// <summary>
/// Supported text with half-open UTF-8 byte spans into the complete property string.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<GroundingModelValue, GroundingModelValueFromRaw>))]
public sealed record class GroundingModelValue : JsonModel
{
    /// <summary>
    /// Supported lines. Word requests include supported words; gaps are valid. Boxes
    /// use final page coordinates and optional local rotation r.
    /// </summary>
    public required IReadOnlyList<GroundingModelValueLine> Lines
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<GroundingModelValueLine>>("lines");
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelValueLine>>(
                "lines",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Bounding box with coordinates and optional metadata.
    /// </summary>
    public BBox? Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Lines)
        {
            item.Validate();
        }
        this.Bbox?.Validate();
    }

    public GroundingModelValue() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelValue(GroundingModelValue groundingModelValue)
        : base(groundingModelValue) { }
#pragma warning restore CS8618

    public GroundingModelValue(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelValue(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelValueFromRaw.FromRawUnchecked"/>
    public static GroundingModelValue FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public GroundingModelValue(IReadOnlyList<GroundingModelValueLine> lines)
        : this()
    {
        this.Lines = lines;
    }
}

class GroundingModelValueFromRaw : IFromRawJson<GroundingModelValue>
{
    /// <inheritdoc/>
    public GroundingModelValue FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        GroundingModelValue.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded line of text with an optional per-word breakdown.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<GroundingModelValueLine, GroundingModelValueLineFromRaw>))]
public sealed record class GroundingModelValueLine : JsonModel
{
    /// <summary>
    /// Line bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Per-word grounding within the line, when available
    /// </summary>
    public IReadOnlyList<GroundingModelValueLineWord>? Words
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<GroundingModelValueLineWord>>(
                "words"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelValueLineWord>?>(
                "words",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
        foreach (var item in this.Words ?? [])
        {
            item.Validate();
        }
    }

    public GroundingModelValueLine() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelValueLine(GroundingModelValueLine groundingModelValueLine)
        : base(groundingModelValueLine) { }
#pragma warning restore CS8618

    public GroundingModelValueLine(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelValueLine(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelValueLineFromRaw.FromRawUnchecked"/>
    public static GroundingModelValueLine FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelValueLineFromRaw : IFromRawJson<GroundingModelValueLine>
{
    /// <inheritdoc/>
    public GroundingModelValueLine FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelValueLine.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded word: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<GroundingModelValueLineWord, GroundingModelValueLineWordFromRaw>)
)]
public sealed record class GroundingModelValueLineWord : JsonModel
{
    /// <summary>
    /// Word bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Set to 'glyph_advances' when supplied glyph advances positioned every character
    /// box. An absent marker leaves the positioning method unknown. Older outputs
    /// can omit it, and joined words can combine glyph-positioned and interpolated boxes.
    /// </summary>
    public ApiEnum<string, GroundingModelValueLineWordCharGeometry>? CharGeometry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, GroundingModelValueLineWordCharGeometry>
            >("char_geometry");
        }
        init { this._rawData.Set("char_geometry", value); }
    }

    /// <summary>
    /// Per-character grounding within the word, present when `granular_bboxes` includes
    /// 'char' (Agentic Plus only). Boxes follow the glyph advances when available,
    /// otherwise they divide the word box evenly.
    /// </summary>
    public IReadOnlyList<GroundingModelValueLineWordChar>? Chars
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<GroundingModelValueLineWordChar>>(
                "chars"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<GroundingModelValueLineWordChar>?>(
                "chars",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
        this.CharGeometry?.Validate();
        foreach (var item in this.Chars ?? [])
        {
            item.Validate();
        }
    }

    public GroundingModelValueLineWord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelValueLineWord(GroundingModelValueLineWord groundingModelValueLineWord)
        : base(groundingModelValueLineWord) { }
#pragma warning restore CS8618

    public GroundingModelValueLineWord(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelValueLineWord(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelValueLineWordFromRaw.FromRawUnchecked"/>
    public static GroundingModelValueLineWord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelValueLineWordFromRaw : IFromRawJson<GroundingModelValueLineWord>
{
    /// <inheritdoc/>
    public GroundingModelValueLineWord FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelValueLineWord.FromRawUnchecked(rawData);
}

/// <summary>
/// Set to 'glyph_advances' when supplied glyph advances positioned every character
/// box. An absent marker leaves the positioning method unknown. Older outputs can
/// omit it, and joined words can combine glyph-positioned and interpolated boxes.
/// </summary>
[JsonConverter(typeof(GroundingModelValueLineWordCharGeometryConverter))]
public enum GroundingModelValueLineWordCharGeometry
{
    GlyphAdvances,
}

sealed class GroundingModelValueLineWordCharGeometryConverter
    : JsonConverter<GroundingModelValueLineWordCharGeometry>
{
    public override GroundingModelValueLineWordCharGeometry Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "glyph_advances" => GroundingModelValueLineWordCharGeometry.GlyphAdvances,
            _ => (GroundingModelValueLineWordCharGeometry)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GroundingModelValueLineWordCharGeometry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GroundingModelValueLineWordCharGeometry.GlyphAdvances => "glyph_advances",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// One grounded character: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        GroundingModelValueLineWordChar,
        GroundingModelValueLineWordCharFromRaw
    >)
)]
public sealed record class GroundingModelValueLineWordChar : JsonModel
{
    /// <summary>
    /// Character bounding box
    /// </summary>
    public required BBox Bbox
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<BBox>("bbox");
        }
        init { this._rawData.Set("bbox", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte span in the complete source property string
    /// </summary>
    public required IReadOnlyList<JsonElement> Span
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<JsonElement>>("span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>>(
                "span",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Bbox.Validate();
        _ = this.Span;
    }

    public GroundingModelValueLineWordChar() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GroundingModelValueLineWordChar(
        GroundingModelValueLineWordChar groundingModelValueLineWordChar
    )
        : base(groundingModelValueLineWordChar) { }
#pragma warning restore CS8618

    public GroundingModelValueLineWordChar(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GroundingModelValueLineWordChar(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingModelValueLineWordCharFromRaw.FromRawUnchecked"/>
    public static GroundingModelValueLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingModelValueLineWordCharFromRaw : IFromRawJson<GroundingModelValueLineWordChar>
{
    /// <inheritdoc/>
    public GroundingModelValueLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => GroundingModelValueLineWordChar.FromRawUnchecked(rawData);
}

/// <summary>
/// Form text node
/// </summary>
[JsonConverter(typeof(FormTextTypeConverter))]
public enum FormTextType
{
    Text,
}

sealed class FormTextTypeConverter : JsonConverter<FormTextType>
{
    public override FormTextType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "text" => FormTextType.Text,
            _ => (FormTextType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        FormTextType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                FormTextType.Text => "text",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
