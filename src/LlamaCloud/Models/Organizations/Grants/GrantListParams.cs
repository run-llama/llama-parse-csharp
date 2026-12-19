using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using System = System;

namespace LlamaCloud.Models.Organizations.Grants;

/// <summary>
/// List the grants on an organization and its projects, newest first.
///
/// <para>Anyone in the organization can list their own grants (`user_id` set to
/// their ID, no `email`). Listing anyone else's needs a role on the organization.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class GrantListParams : ParamsBase
{
    public string? OrganizationID { get; init; }

    /// <summary>
    /// Only this pending invitation's grants.
    /// </summary>
    public string? Email
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("email");
        }
        init { this._rawQueryData.Set("email", value); }
    }

    /// <summary>
    /// Include `total_size`, the count of matching items. Adds latency, so leave
    /// it off unless you need it.
    /// </summary>
    public bool? IncludeTotal
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<bool>("include_total");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("include_total", value);
        }
    }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public long? PageSize
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<long>("page_size");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("page_size", value);
        }
    }

    /// <summary>
    /// Cursor from the previous page's `next_page_token`.
    /// </summary>
    public string? PageToken
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("page_token");
        }
        init { this._rawQueryData.Set("page_token", value); }
    }

    /// <summary>
    /// Only grants on this project.
    /// </summary>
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
    /// Only grants on the organization, or only grants on its projects.
    /// </summary>
    public ApiEnum<string, ScopeType>? ScopeType
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<ApiEnum<string, ScopeType>>("scope_type");
        }
        init { this._rawQueryData.Set("scope_type", value); }
    }

    /// <summary>
    /// Only this user's grants.
    /// </summary>
    public string? UserID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("user_id");
        }
        init { this._rawQueryData.Set("user_id", value); }
    }

    public GrantListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GrantListParams(GrantListParams grantListParams)
        : base(grantListParams)
    {
        this.OrganizationID = grantListParams.OrganizationID;
    }
#pragma warning restore CS8618

    public GrantListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GrantListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string organizationID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.OrganizationID = organizationID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static GrantListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string organizationID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            organizationID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["OrganizationID"] = JsonSerializer.SerializeToElement(this.OrganizationID),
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

    public virtual bool Equals(GrantListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return (this.OrganizationID?.Equals(other.OrganizationID) ?? other.OrganizationID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format("/api/v2/organizations/{0}/grants", this.OrganizationID)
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
/// Only grants on the organization, or only grants on its projects.
/// </summary>
[JsonConverter(typeof(ScopeTypeConverter))]
public enum ScopeType
{
    Organization,
    Project,
}

sealed class ScopeTypeConverter : JsonConverter<ScopeType>
{
    public override ScopeType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => ScopeType.Organization,
            "project" => ScopeType.Project,
            _ => (ScopeType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ScopeType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ScopeType.Organization => "organization",
                ScopeType.Project => "project",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
