using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using System = System;

namespace LlamaCloud.Models.Organizations.Grants;

/// <summary>
/// Change the role a grant holds.
///
/// <para>Needs the `admin` role on the organization: other members get 404, as if
/// it didn't exist, and a project-scoped API key gets 403.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class GrantUpdateParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public required string OrganizationID { get; init; }

    public string? GrantID { get; init; }

    /// <summary>
    /// The new role.
    /// </summary>
    public required ApiEnum<string, GrantUpdateParamsRole> Role
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNotNullClass<ApiEnum<string, GrantUpdateParamsRole>>(
                "role"
            );
        }
        init { this._rawBodyData.Set("role", value); }
    }

    public GrantUpdateParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public GrantUpdateParams(GrantUpdateParams grantUpdateParams)
        : base(grantUpdateParams)
    {
        this.OrganizationID = grantUpdateParams.OrganizationID;
        this.GrantID = grantUpdateParams.GrantID;

        this._rawBodyData = new(grantUpdateParams._rawBodyData);
    }
#pragma warning restore CS8618

    public GrantUpdateParams(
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
    GrantUpdateParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string organizationID,
        string grantID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.OrganizationID = organizationID;
        this.GrantID = grantID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static GrantUpdateParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string organizationID,
        string grantID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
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
                    ["BodyData"] = FriendlyJsonPrinter.PrintValue(this._rawBodyData.Freeze()),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(GrantUpdateParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.OrganizationID.Equals(other.OrganizationID)
            && (this.GrantID?.Equals(other.GrantID) ?? other.GrantID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override System::Uri Url(ClientOptions options)
    {
        return new System::UriBuilder(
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
/// The new role.
/// </summary>
[JsonConverter(typeof(GrantUpdateParamsRoleConverter))]
public enum GrantUpdateParamsRole
{
    Admin,
    ViewerV2,
}

sealed class GrantUpdateParamsRoleConverter : JsonConverter<GrantUpdateParamsRole>
{
    public override GrantUpdateParamsRole Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "admin" => GrantUpdateParamsRole.Admin,
            "viewer_v2" => GrantUpdateParamsRole.ViewerV2,
            _ => (GrantUpdateParamsRole)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        GrantUpdateParamsRole value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                GrantUpdateParamsRole.Admin => "admin",
                GrantUpdateParamsRole.ViewerV2 => "viewer_v2",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
