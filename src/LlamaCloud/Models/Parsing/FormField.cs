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
/// One labeled form entry: a text input, checkbox, select group, or signature line.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<FormField, FormFieldFromRaw>))]
public sealed record class FormField : JsonModel
{
    /// <summary>
    /// Kind of entry: text (any free-text input), checkbox, single_select, multi_select,
    /// or signature
    /// </summary>
    public required ApiEnum<string, Field> Field
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Field>>("field");
        }
        init { this._rawData.Set("field", value); }
    }

    /// <summary>
    /// Field number/letter printed on the form (e.g. '1a'), if any
    /// </summary>
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Bounding boxes of the field's fillable area on the page.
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
    public Grounding? Grounding
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Grounding>("grounding");
        }
        init { this._rawData.Set("grounding", value); }
    }

    /// <summary>
    /// True for a printed-but-blank text field (mutually exclusive with value)
    /// </summary>
    public bool? IsEmpty
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("isEmpty");
        }
        init { this._rawData.Set("isEmpty", value); }
    }

    /// <summary>
    /// Printed field caption, if any
    /// </summary>
    public string? Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte offsets of the field's printed caption (a table
    /// cell's column header) in its page's `markdown` string, on some Agentic Plus
    /// jobs from version 2026-11-19. Absent on other jobs and when it has no place
    /// in the markdown
    /// </summary>
    public IReadOnlyList<JsonElement>? LabelMarkdownSpan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<JsonElement>>(
                "label_markdown_span"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>?>(
                "label_markdown_span",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// `[start, end)` UTF-8 byte offsets of the field's value in its page's `markdown`
    /// string, on some Agentic Plus jobs from version 2026-11-19. A checkbox covers
    /// its `[x]` or `[ ]`, and a blank table cell covers the whole cell. Absent
    /// on other jobs and when the value has no place in the markdown
    /// </summary>
    public IReadOnlyList<JsonElement>? MarkdownSpan
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<JsonElement>>("markdown_span");
        }
        init
        {
            this._rawData.Set<ImmutableArray<JsonElement>?>(
                "markdown_span",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Form field node
    /// </summary>
    public ApiEnum<string, FormFieldType>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, FormFieldType>>("type");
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

    /// <summary>
    /// Entered content: verbatim text for text fields, or a boolean for checkbox
    /// (checked) and signature (signed). Absent on blank text fields and on select groups
    /// </summary>
    public FormFieldValue? Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<FormFieldValue>("value");
        }
        init { this._rawData.Set("value", value); }
    }

    /// <summary>
    /// Options of a single_select/multi_select group (only on select fields)
    /// </summary>
    public IReadOnlyList<ValueItem>? ValueItems
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ValueItem>>("valueItems");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ValueItem>?>(
                "valueItems",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Field.Validate();
        _ = this.ID;
        foreach (var item in this.Bbox ?? [])
        {
            item.Validate();
        }
        this.Grounding?.Validate();
        _ = this.IsEmpty;
        _ = this.Label;
        _ = this.LabelMarkdownSpan;
        _ = this.MarkdownSpan;
        this.Type?.Validate();
        this.Value?.Validate();
        foreach (var item in this.ValueItems ?? [])
        {
            item.Validate();
        }
    }

    public FormField() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public FormField(FormField formField)
        : base(formField) { }
#pragma warning restore CS8618

    public FormField(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    FormField(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="FormFieldFromRaw.FromRawUnchecked"/>
    public static FormField FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public FormField(ApiEnum<string, Field> field)
        : this()
    {
        this.Field = field;
    }
}

class FormFieldFromRaw : IFromRawJson<FormField>
{
    /// <inheritdoc/>
    public FormField FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        FormField.FromRawUnchecked(rawData);
}

/// <summary>
/// Kind of entry: text (any free-text input), checkbox, single_select, multi_select,
/// or signature
/// </summary>
[JsonConverter(typeof(FieldConverter))]
public enum Field
{
    Checkbox,
    MultiSelect,
    Signature,
    SingleSelect,
    Text,
}

sealed class FieldConverter : JsonConverter<Field>
{
    public override Field Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "checkbox" => Field.Checkbox,
            "multi_select" => Field.MultiSelect,
            "signature" => Field.Signature,
            "single_select" => Field.SingleSelect,
            "text" => Field.Text,
            _ => (Field)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Field value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Field.Checkbox => "checkbox",
                Field.MultiSelect => "multi_select",
                Field.Signature => "signature",
                Field.SingleSelect => "single_select",
                Field.Text => "text",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Optional grounding for a field's printed text; boolean states have no text spans.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Grounding, GroundingFromRaw>))]
public sealed record class Grounding : JsonModel
{
    /// <summary>
    /// Supported text with half-open UTF-8 byte spans into the complete property string.
    /// </summary>
    public ID? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ID>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Supported text with half-open UTF-8 byte spans into the complete property string.
    /// </summary>
    public Label? Label
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Label>("label");
        }
        init { this._rawData.Set("label", value); }
    }

    /// <summary>
    /// Supported text with half-open UTF-8 byte spans into the complete property string.
    /// </summary>
    public Value? Value
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Value>("value");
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

    public Grounding() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Grounding(Grounding grounding)
        : base(grounding) { }
#pragma warning restore CS8618

    public Grounding(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Grounding(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="GroundingFromRaw.FromRawUnchecked"/>
    public static Grounding FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class GroundingFromRaw : IFromRawJson<Grounding>
{
    /// <inheritdoc/>
    public Grounding FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Grounding.FromRawUnchecked(rawData);
}

/// <summary>
/// Supported text with half-open UTF-8 byte spans into the complete property string.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ID, IDFromRaw>))]
public sealed record class ID : JsonModel
{
    /// <summary>
    /// Supported lines. Word requests include supported words; gaps are valid. Boxes
    /// use final page coordinates and optional local rotation r.
    /// </summary>
    public required IReadOnlyList<Line> Lines
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Line>>("lines");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Line>>(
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

    public ID() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ID(ID id)
        : base(id) { }
#pragma warning restore CS8618

    public ID(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ID(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IDFromRaw.FromRawUnchecked"/>
    public static ID FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ID(IReadOnlyList<Line> lines)
        : this()
    {
        this.Lines = lines;
    }
}

class IDFromRaw : IFromRawJson<ID>
{
    /// <inheritdoc/>
    public ID FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ID.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded line of text with an optional per-word breakdown.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Line, LineFromRaw>))]
public sealed record class Line : JsonModel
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
    public IReadOnlyList<Word>? Words
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Word>>("words");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Word>?>(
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

    public Line() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Line(Line line)
        : base(line) { }
#pragma warning restore CS8618

    public Line(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Line(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LineFromRaw.FromRawUnchecked"/>
    public static Line FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LineFromRaw : IFromRawJson<Line>
{
    /// <inheritdoc/>
    public Line FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Line.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded word: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Word, WordFromRaw>))]
public sealed record class Word : JsonModel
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
    public ApiEnum<string, CharGeometry>? CharGeometry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CharGeometry>>("char_geometry");
        }
        init { this._rawData.Set("char_geometry", value); }
    }

    /// <summary>
    /// Per-character grounding within the word, present when `granular_bboxes` includes
    /// 'char' (Agentic Plus only). Boxes follow the glyph advances when available,
    /// otherwise they divide the word box evenly.
    /// </summary>
    public IReadOnlyList<Char>? Chars
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<Char>>("chars");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Char>?>(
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

    public Word() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Word(Word word)
        : base(word) { }
#pragma warning restore CS8618

    public Word(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Word(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WordFromRaw.FromRawUnchecked"/>
    public static Word FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WordFromRaw : IFromRawJson<Word>
{
    /// <inheritdoc/>
    public Word FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Word.FromRawUnchecked(rawData);
}

/// <summary>
/// Set to 'glyph_advances' when supplied glyph advances positioned every character
/// box. An absent marker leaves the positioning method unknown. Older outputs can
/// omit it, and joined words can combine glyph-positioned and interpolated boxes.
/// </summary>
[JsonConverter(typeof(CharGeometryConverter))]
public enum CharGeometry
{
    GlyphAdvances,
}

sealed class CharGeometryConverter : JsonConverter<CharGeometry>
{
    public override CharGeometry Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "glyph_advances" => CharGeometry.GlyphAdvances,
            _ => (CharGeometry)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CharGeometry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CharGeometry.GlyphAdvances => "glyph_advances",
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
[JsonConverter(typeof(JsonModelConverter<Char, CharFromRaw>))]
public sealed record class Char : JsonModel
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

    public Char() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Char(Char char_)
        : base(char_) { }
#pragma warning restore CS8618

    public Char(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Char(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CharFromRaw.FromRawUnchecked"/>
    public static Char FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CharFromRaw : IFromRawJson<Char>
{
    /// <inheritdoc/>
    public Char FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Char.FromRawUnchecked(rawData);
}

/// <summary>
/// Supported text with half-open UTF-8 byte spans into the complete property string.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Label, LabelFromRaw>))]
public sealed record class Label : JsonModel
{
    /// <summary>
    /// Supported lines. Word requests include supported words; gaps are valid. Boxes
    /// use final page coordinates and optional local rotation r.
    /// </summary>
    public required IReadOnlyList<LabelLine> Lines
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<LabelLine>>("lines");
        }
        init
        {
            this._rawData.Set<ImmutableArray<LabelLine>>(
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

    public Label() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Label(Label label)
        : base(label) { }
#pragma warning restore CS8618

    public Label(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Label(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LabelFromRaw.FromRawUnchecked"/>
    public static Label FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Label(IReadOnlyList<LabelLine> lines)
        : this()
    {
        this.Lines = lines;
    }
}

class LabelFromRaw : IFromRawJson<Label>
{
    /// <inheritdoc/>
    public Label FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Label.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded line of text with an optional per-word breakdown.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<LabelLine, LabelLineFromRaw>))]
public sealed record class LabelLine : JsonModel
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
    public IReadOnlyList<LabelLineWord>? Words
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<LabelLineWord>>("words");
        }
        init
        {
            this._rawData.Set<ImmutableArray<LabelLineWord>?>(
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

    public LabelLine() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LabelLine(LabelLine labelLine)
        : base(labelLine) { }
#pragma warning restore CS8618

    public LabelLine(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LabelLine(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LabelLineFromRaw.FromRawUnchecked"/>
    public static LabelLine FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LabelLineFromRaw : IFromRawJson<LabelLine>
{
    /// <inheritdoc/>
    public LabelLine FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        LabelLine.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded word: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<LabelLineWord, LabelLineWordFromRaw>))]
public sealed record class LabelLineWord : JsonModel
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
    public ApiEnum<string, LabelLineWordCharGeometry>? CharGeometry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, LabelLineWordCharGeometry>>(
                "char_geometry"
            );
        }
        init { this._rawData.Set("char_geometry", value); }
    }

    /// <summary>
    /// Per-character grounding within the word, present when `granular_bboxes` includes
    /// 'char' (Agentic Plus only). Boxes follow the glyph advances when available,
    /// otherwise they divide the word box evenly.
    /// </summary>
    public IReadOnlyList<LabelLineWordChar>? Chars
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<LabelLineWordChar>>("chars");
        }
        init
        {
            this._rawData.Set<ImmutableArray<LabelLineWordChar>?>(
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

    public LabelLineWord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LabelLineWord(LabelLineWord labelLineWord)
        : base(labelLineWord) { }
#pragma warning restore CS8618

    public LabelLineWord(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LabelLineWord(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LabelLineWordFromRaw.FromRawUnchecked"/>
    public static LabelLineWord FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LabelLineWordFromRaw : IFromRawJson<LabelLineWord>
{
    /// <inheritdoc/>
    public LabelLineWord FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        LabelLineWord.FromRawUnchecked(rawData);
}

/// <summary>
/// Set to 'glyph_advances' when supplied glyph advances positioned every character
/// box. An absent marker leaves the positioning method unknown. Older outputs can
/// omit it, and joined words can combine glyph-positioned and interpolated boxes.
/// </summary>
[JsonConverter(typeof(LabelLineWordCharGeometryConverter))]
public enum LabelLineWordCharGeometry
{
    GlyphAdvances,
}

sealed class LabelLineWordCharGeometryConverter : JsonConverter<LabelLineWordCharGeometry>
{
    public override LabelLineWordCharGeometry Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "glyph_advances" => LabelLineWordCharGeometry.GlyphAdvances,
            _ => (LabelLineWordCharGeometry)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        LabelLineWordCharGeometry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                LabelLineWordCharGeometry.GlyphAdvances => "glyph_advances",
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
[JsonConverter(typeof(JsonModelConverter<LabelLineWordChar, LabelLineWordCharFromRaw>))]
public sealed record class LabelLineWordChar : JsonModel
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

    public LabelLineWordChar() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public LabelLineWordChar(LabelLineWordChar labelLineWordChar)
        : base(labelLineWordChar) { }
#pragma warning restore CS8618

    public LabelLineWordChar(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    LabelLineWordChar(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="LabelLineWordCharFromRaw.FromRawUnchecked"/>
    public static LabelLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class LabelLineWordCharFromRaw : IFromRawJson<LabelLineWordChar>
{
    /// <inheritdoc/>
    public LabelLineWordChar FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        LabelLineWordChar.FromRawUnchecked(rawData);
}

/// <summary>
/// Supported text with half-open UTF-8 byte spans into the complete property string.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Value, ValueFromRaw>))]
public sealed record class Value : JsonModel
{
    /// <summary>
    /// Supported lines. Word requests include supported words; gaps are valid. Boxes
    /// use final page coordinates and optional local rotation r.
    /// </summary>
    public required IReadOnlyList<ValueLine> Lines
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ValueLine>>("lines");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ValueLine>>(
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

    public Value() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Value(Value value)
        : base(value) { }
#pragma warning restore CS8618

    public Value(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Value(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ValueFromRaw.FromRawUnchecked"/>
    public static Value FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Value(IReadOnlyList<ValueLine> lines)
        : this()
    {
        this.Lines = lines;
    }
}

class ValueFromRaw : IFromRawJson<Value>
{
    /// <inheritdoc/>
    public Value FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Value.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded line of text with an optional per-word breakdown.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ValueLine, ValueLineFromRaw>))]
public sealed record class ValueLine : JsonModel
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
    public IReadOnlyList<ValueLineWord>? Words
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ValueLineWord>>("words");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ValueLineWord>?>(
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

    public ValueLine() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ValueLine(ValueLine valueLine)
        : base(valueLine) { }
#pragma warning restore CS8618

    public ValueLine(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ValueLine(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ValueLineFromRaw.FromRawUnchecked"/>
    public static ValueLine FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ValueLineFromRaw : IFromRawJson<ValueLine>
{
    /// <inheritdoc/>
    public ValueLine FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ValueLine.FromRawUnchecked(rawData);
}

/// <summary>
/// One grounded word: a `[start, end)` span in the source text and its bbox.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ValueLineWord, ValueLineWordFromRaw>))]
public sealed record class ValueLineWord : JsonModel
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
    public ApiEnum<string, ValueLineWordCharGeometry>? CharGeometry
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ValueLineWordCharGeometry>>(
                "char_geometry"
            );
        }
        init { this._rawData.Set("char_geometry", value); }
    }

    /// <summary>
    /// Per-character grounding within the word, present when `granular_bboxes` includes
    /// 'char' (Agentic Plus only). Boxes follow the glyph advances when available,
    /// otherwise they divide the word box evenly.
    /// </summary>
    public IReadOnlyList<ValueLineWordChar>? Chars
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<ValueLineWordChar>>("chars");
        }
        init
        {
            this._rawData.Set<ImmutableArray<ValueLineWordChar>?>(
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

    public ValueLineWord() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ValueLineWord(ValueLineWord valueLineWord)
        : base(valueLineWord) { }
#pragma warning restore CS8618

    public ValueLineWord(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ValueLineWord(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ValueLineWordFromRaw.FromRawUnchecked"/>
    public static ValueLineWord FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ValueLineWordFromRaw : IFromRawJson<ValueLineWord>
{
    /// <inheritdoc/>
    public ValueLineWord FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ValueLineWord.FromRawUnchecked(rawData);
}

/// <summary>
/// Set to 'glyph_advances' when supplied glyph advances positioned every character
/// box. An absent marker leaves the positioning method unknown. Older outputs can
/// omit it, and joined words can combine glyph-positioned and interpolated boxes.
/// </summary>
[JsonConverter(typeof(ValueLineWordCharGeometryConverter))]
public enum ValueLineWordCharGeometry
{
    GlyphAdvances,
}

sealed class ValueLineWordCharGeometryConverter : JsonConverter<ValueLineWordCharGeometry>
{
    public override ValueLineWordCharGeometry Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "glyph_advances" => ValueLineWordCharGeometry.GlyphAdvances,
            _ => (ValueLineWordCharGeometry)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ValueLineWordCharGeometry value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ValueLineWordCharGeometry.GlyphAdvances => "glyph_advances",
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
[JsonConverter(typeof(JsonModelConverter<ValueLineWordChar, ValueLineWordCharFromRaw>))]
public sealed record class ValueLineWordChar : JsonModel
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

    public ValueLineWordChar() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ValueLineWordChar(ValueLineWordChar valueLineWordChar)
        : base(valueLineWordChar) { }
#pragma warning restore CS8618

    public ValueLineWordChar(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ValueLineWordChar(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ValueLineWordCharFromRaw.FromRawUnchecked"/>
    public static ValueLineWordChar FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ValueLineWordCharFromRaw : IFromRawJson<ValueLineWordChar>
{
    /// <inheritdoc/>
    public ValueLineWordChar FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ValueLineWordChar.FromRawUnchecked(rawData);
}

/// <summary>
/// Form field node
/// </summary>
[JsonConverter(typeof(FormFieldTypeConverter))]
public enum FormFieldType
{
    Field,
}

sealed class FormFieldTypeConverter : JsonConverter<FormFieldType>
{
    public override FormFieldType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "field" => FormFieldType.Field,
            _ => (FormFieldType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        FormFieldType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                FormFieldType.Field => "field",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Entered content: verbatim text for text fields, or a boolean for checkbox (checked)
/// and signature (signed). Absent on blank text fields and on select groups
/// </summary>
[JsonConverter(typeof(FormFieldValueConverter))]
public record class FormFieldValue : ModelBase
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

    public FormFieldValue(string value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public FormFieldValue(bool value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public FormFieldValue(JsonElement element)
    {
        this._element = element;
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
    ///     (string value) =&gt; {...},
    ///     (bool value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(System::Action<string> @string, System::Action<bool> @bool)
    {
        switch (this.Value)
        {
            case string value:
                @string(value);
                break;
            case bool value:
                @bool(value);
                break;
            default:
                throw new LlamaCloudInvalidDataException(
                    "Data did not match any variant of FormFieldValue"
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
    ///     (string value) =&gt; {...},
    ///     (bool value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(System::Func<string, T> @string, System::Func<bool, T> @bool)
    {
        return this.Value switch
        {
            string value => @string(value),
            bool value => @bool(value),
            _ => throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of FormFieldValue"
            ),
        };
    }

    public static implicit operator FormFieldValue(string value) => new(value);

    public static implicit operator FormFieldValue(bool value) => new(value);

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
                "Data did not match any variant of FormFieldValue"
            );
        }
    }

    public virtual bool Equals(FormFieldValue? other) =>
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
            string _ => 0,
            bool _ => 1,
            _ => -1,
        };
    }
}

sealed class FormFieldValueConverter : JsonConverter<FormFieldValue?>
{
    public override FormFieldValue? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        try
        {
            var deserialized = JsonSerializer.Deserialize<string>(element, options);
            if (deserialized != null)
            {
                return new(deserialized, element);
            }
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        try
        {
            return new(JsonSerializer.Deserialize<bool>(element, options), element);
        }
        catch (System::Exception e) when (e is JsonException || e is LlamaCloudInvalidDataException)
        {
            // ignore
        }

        return new(element);
    }

    public override void Write(
        Utf8JsonWriter writer,
        FormFieldValue? value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value?.Json, options);
    }
}

/// <summary>
/// One labeled form entry: a text input, checkbox, select group, or signature line.
/// </summary>
[JsonConverter(typeof(ValueItemConverter))]
public record class ValueItem : ModelBase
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

    public string? ID
    {
        get
        {
            return Match<string?>(
                formField: (x) => x.ID,
                formSection: (x) => x.ID,
                formTable: (x) => x.ID,
                formText: (_) => null
            );
        }
    }

    public string? Label
    {
        get
        {
            return Match<string?>(
                formField: (x) => x.Label,
                formSection: (x) => x.Label,
                formTable: (x) => x.Label,
                formText: (_) => null
            );
        }
    }

    public ValueItem(FormField value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ValueItem(FormSection value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ValueItem(FormTable value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ValueItem(FormText value, JsonElement? element = null)
    {
        this.Value = value;
        this._element = element;
    }

    public ValueItem(JsonElement element)
    {
        this._element = element;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="FormField"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFormField(out var value)) {
    ///     // `value` is of type `FormField`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFormField([NotNullWhen(true)] out FormField? value)
    {
        value = this.Value as FormField;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="FormSection"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFormSection(out var value)) {
    ///     // `value` is of type `FormSection`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFormSection([NotNullWhen(true)] out FormSection? value)
    {
        value = this.Value as FormSection;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="FormTable"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFormTable(out var value)) {
    ///     // `value` is of type `FormTable`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFormTable([NotNullWhen(true)] out FormTable? value)
    {
        value = this.Value as FormTable;
        return value != null;
    }

    /// <summary>
    /// Returns true and sets the <c>out</c> parameter if the instance was constructed with a variant of
    /// type <see cref="FormText"/>.
    ///
    /// <para>Consider using <see cref="Switch"/> or <see cref="Match"/> if you need to handle every variant.</para>
    ///
    /// <example>
    /// <code>
    /// if (instance.TryPickFormText(out var value)) {
    ///     // `value` is of type `FormText`
    ///     Console.WriteLine(value);
    /// }
    /// </code>
    /// </example>
    /// </summary>
    public bool TryPickFormText([NotNullWhen(true)] out FormText? value)
    {
        value = this.Value as FormText;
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
    ///     (FormField value) =&gt; {...},
    ///     (FormSection value) =&gt; {...},
    ///     (FormTable value) =&gt; {...},
    ///     (FormText value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public void Switch(
        System::Action<FormField> formField,
        System::Action<FormSection> formSection,
        System::Action<FormTable> formTable,
        System::Action<FormText> formText
    )
    {
        switch (this.Value)
        {
            case FormField value:
                formField(value);
                break;
            case FormSection value:
                formSection(value);
                break;
            case FormTable value:
                formTable(value);
                break;
            case FormText value:
                formText(value);
                break;
            default:
                throw new LlamaCloudInvalidDataException(
                    "Data did not match any variant of ValueItem"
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
    ///     (FormField value) =&gt; {...},
    ///     (FormSection value) =&gt; {...},
    ///     (FormTable value) =&gt; {...},
    ///     (FormText value) =&gt; {...}
    /// );
    /// </code>
    /// </example>
    /// </summary>
    public T Match<T>(
        System::Func<FormField, T> formField,
        System::Func<FormSection, T> formSection,
        System::Func<FormTable, T> formTable,
        System::Func<FormText, T> formText
    )
    {
        return this.Value switch
        {
            FormField value => formField(value),
            FormSection value => formSection(value),
            FormTable value => formTable(value),
            FormText value => formText(value),
            _ => throw new LlamaCloudInvalidDataException(
                "Data did not match any variant of ValueItem"
            ),
        };
    }

    public static implicit operator ValueItem(FormField value) => new(value);

    public static implicit operator ValueItem(FormSection value) => new(value);

    public static implicit operator ValueItem(FormTable value) => new(value);

    public static implicit operator ValueItem(FormText value) => new(value);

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
            throw new LlamaCloudInvalidDataException("Data did not match any variant of ValueItem");
        }
        this.Switch(
            (formField) => formField.Validate(),
            (formSection) => formSection.Validate(),
            (formTable) => formTable.Validate(),
            (formText) => formText.Validate()
        );
    }

    public virtual bool Equals(ValueItem? other) =>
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
            FormField _ => 0,
            FormSection _ => 1,
            FormTable _ => 2,
            FormText _ => 3,
            _ => -1,
        };
    }
}

sealed class ValueItemConverter : JsonConverter<ValueItem>
{
    public override ValueItem? Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        var element = JsonSerializer.Deserialize<JsonElement>(ref reader, options);
        string? type;
        try
        {
            type = element.GetProperty("type").GetString();
        }
        catch
        {
            type = null;
        }

        switch (type)
        {
            case "field":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<FormField>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "section":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<FormSection>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "table":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<FormTable>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            case "text":
            {
                try
                {
                    var deserialized = JsonSerializer.Deserialize<FormText>(element, options);
                    if (deserialized != null)
                    {
                        return new(deserialized, element);
                    }
                }
                catch (JsonException)
                {
                    // ignore
                }

                return new(element);
            }
            default:
            {
                return new ValueItem(element);
            }
        }
    }

    public override void Write(
        Utf8JsonWriter writer,
        ValueItem value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(writer, value.Json, options);
    }
}
