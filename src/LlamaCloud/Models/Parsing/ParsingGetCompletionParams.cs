using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using System = System;

namespace LlamaCloud.Models.Parsing;

/// <summary>
/// Retrieve a parse job once it reaches a status (long-polling).
///
/// <para>The request stays open until the job reaches `condition` or `timeout_seconds`
/// passes, then returns the job as `GET /parse/{job_id}` does, `expand` included.
/// `terminal` (the default) waits for COMPLETED, FAILED or CANCELLED; `running`
/// returns once the job has started or finished.</para>
///
/// <para>The `X-Wait-Outcome` header says why the request ended: `met` when the job
/// reached the condition, `timeout` when the wait ended before the job got there
/// (send the request again to keep waiting), and `skipped` when the server answered
/// without waiting (pause a second or two before asking again).</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class ParsingGetCompletionParams : ParamsBase
{
    public string? JobID { get; init; }

    /// <summary>
    /// How far along the job must be for the request to answer.
    /// </summary>
    public ApiEnum<string, Condition>? Condition
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, Condition>>("condition");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("condition", value);
        }
    }

    /// <summary>
    /// Fields to include: text, markdown, items, metadata, forms, job_metadata, usage,
    /// text_content_metadata, markdown_content_metadata, items_content_metadata,
    /// metadata_content_metadata, forms_content_metadata, raw_words_content_metadata,
    /// xlsx_content_metadata, output_pdf_content_metadata, images_content_metadata.
    /// Metadata fields include presigned URLs.
    /// </summary>
    public IReadOnlyList<string>? Expand
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<ImmutableArray<string>>("expand");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set<ImmutableArray<string>?>(
                "expand",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Filter to specific image filenames (optional). Example: image_0.png,image_1.jpg
    /// </summary>
    public string? ImageFilenames
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("image_filenames");
        }
        init { this._rawQueryData.Set("image_filenames", value); }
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
    /// Longest time to hold the request, in seconds. The server may answer sooner.
    /// </summary>
    public double? TimeoutSeconds
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<double>("timeout_seconds");
        }
        init { this._rawQueryData.Set("timeout_seconds", value); }
    }

    public ParsingGetCompletionParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ParsingGetCompletionParams(ParsingGetCompletionParams parsingGetCompletionParams)
        : base(parsingGetCompletionParams)
    {
        this.JobID = parsingGetCompletionParams.JobID;
    }
#pragma warning restore CS8618

    public ParsingGetCompletionParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ParsingGetCompletionParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string jobID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.JobID = jobID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static ParsingGetCompletionParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string jobID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            jobID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["JobID"] = JsonSerializer.SerializeToElement(this.JobID),
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(ParsingGetCompletionParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.JobID?.Equals(other.JobID) ?? other.JobID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/api/v2/parse/{0}/completion", this.JobID)
        )
        {
            Query = this.QueryString(options),
        }.Uri;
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
/// How far along the job must be for the request to answer.
/// </summary>
[JsonConverter(typeof(ConditionConverter))]
public enum Condition
{
    Running,
    Terminal,
}

sealed class ConditionConverter : JsonConverter<Condition>
{
    public override Condition Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "running" => Condition.Running,
            "terminal" => Condition.Terminal,
            _ => (Condition)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Condition value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Condition.Running => "running",
                Condition.Terminal => "terminal",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
