using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using LlamaCloud.Core;

namespace LlamaCloud.Models.Organizations.Grants;

/// <summary>
/// Delete a grant.
///
/// <para>Returns 409 when it is the member's last grant in the organization; remove
/// the member instead. Needs the `admin` role on the organization: other members
/// get 404, as if it didn't exist, and a project-scoped API key gets 403.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class GrantDeleteParams : ParamsBase
{
    public required string OrganizationID { get; init; }

    public string? GrantID { get; init; }

    public GrantDeleteParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GrantDeleteParams(GrantDeleteParams grantDeleteParams)
        : base(grantDeleteParams)
    {
        this.OrganizationID = grantDeleteParams.OrganizationID;
        this.GrantID = grantDeleteParams.GrantID;
    }
#pragma warning restore CS8618

    public GrantDeleteParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    GrantDeleteParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        string organizationID,
        string grantID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this.OrganizationID = organizationID;
        this.GrantID = grantID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static GrantDeleteParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        string organizationID,
        string grantID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            organizationID,
            grantID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["OrganizationID"] = JsonSerializer.SerializeToElement(this.OrganizationID),
                    ["GrantID"] = JsonSerializer.SerializeToElement(this.GrantID),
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

    public virtual bool Equals(GrantDeleteParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.OrganizationID.Equals(other.OrganizationID)
            && (this.GrantID?.Equals(other.GrantID) ?? other.GrantID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/api/v2/organizations/{0}/grants/{1}",
                    this.OrganizationID,
                    this.GrantID
                )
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
