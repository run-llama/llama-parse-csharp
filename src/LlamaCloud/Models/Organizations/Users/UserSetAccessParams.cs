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

namespace LlamaCloud.Models.Organizations.Users;

/// <summary>
/// Set every role a member holds in the organization, replacing the ones they hold now.
///
/// <para>The changes apply together or not at all. Returns the member's grants afterwards.
/// Needs the `admin` role on the organization: other members get 404, as if it didn't
/// exist, and a project-scoped API key gets 403.</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class UserSetAccessParams : ParamsBase
{
    readonly JsonDictionary _rawBodyData = new();
    public IReadOnlyDictionary<string, JsonElement> RawBodyData
    {
        get { return this._rawBodyData.Freeze(); }
    }

    public required string OrganizationID { get; init; }

    public string? UserID { get; init; }

    /// <summary>
    /// The member's role on the organization, which covers its projects as the role
    /// allows. Omit it to give project roles only.
    /// </summary>
    public ApiEnum<string, OrganizationRole>? OrganizationRole
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableClass<ApiEnum<string, OrganizationRole>>(
                "organization_role"
            );
        }
        init { this._rawBodyData.Set("organization_role", value); }
    }

    /// <summary>
    /// The member's role on each project, beside any organization role.
    /// </summary>
    public IReadOnlyList<ProjectRole>? ProjectRoles
    {
        get
        {
            this._rawBodyData.Freeze();
            return this._rawBodyData.GetNullableStruct<ImmutableArray<ProjectRole>>(
                "project_roles"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawBodyData.Set<ImmutableArray<ProjectRole>?>(
                "project_roles",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public UserSetAccessParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UserSetAccessParams(UserSetAccessParams userSetAccessParams)
        : base(userSetAccessParams)
    {
        this.OrganizationID = userSetAccessParams.OrganizationID;
        this.UserID = userSetAccessParams.UserID;

        this._rawBodyData = new(userSetAccessParams._rawBodyData);
    }
#pragma warning restore CS8618

    public UserSetAccessParams(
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
    UserSetAccessParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData,
        FrozenDictionary<string, JsonElement> rawBodyData,
        string organizationID,
        string userID
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
        this._rawBodyData = new(rawBodyData);
        this.OrganizationID = organizationID;
        this.UserID = userID;
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static UserSetAccessParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData,
        IReadOnlyDictionary<string, JsonElement> rawBodyData,
        string organizationID,
        string userID
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData),
            FrozenDictionary.ToFrozenDictionary(rawBodyData),
            organizationID,
            userID
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["OrganizationID"] = JsonSerializer.SerializeToElement(this.OrganizationID),
                    ["UserID"] = JsonSerializer.SerializeToElement(this.UserID),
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

    public virtual bool Equals(UserSetAccessParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this.OrganizationID.Equals(other.OrganizationID)
            && (this.UserID?.Equals(other.UserID) ?? other.UserID == null)
            && this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData)
            && this._rawBodyData.Equals(other._rawBodyData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(
            options.BaseUrl.ToString().TrimEnd('/')
                + string.Format(
                    "/api/v2/organizations/{0}/users/{1}/access",
                    this.OrganizationID,
                    this.UserID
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
/// The member's role on the organization, which covers its projects as the role allows.
/// Omit it to give project roles only.
/// </summary>
[JsonConverter(typeof(OrganizationRoleConverter))]
public enum OrganizationRole
{
    Admin,
    ViewerV2,
}

sealed class OrganizationRoleConverter : JsonConverter<OrganizationRole>
{
    public override OrganizationRole Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "admin" => OrganizationRole.Admin,
            "viewer_v2" => OrganizationRole.ViewerV2,
            _ => (OrganizationRole)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        OrganizationRole value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                OrganizationRole.Admin => "admin",
                OrganizationRole.ViewerV2 => "viewer_v2",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// A member's role on one project.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ProjectRole, ProjectRoleFromRaw>))]
public sealed record class ProjectRole : JsonModel
{
    /// <summary>
    /// The project's ID.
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
    /// The role on that project.
    /// </summary>
    public required ApiEnum<string, Role> Role
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Role>>("role");
        }
        init { this._rawData.Set("role", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ProjectID;
        this.Role.Validate();
    }

    public ProjectRole() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProjectRole(ProjectRole projectRole)
        : base(projectRole) { }
#pragma warning restore CS8618

    public ProjectRole(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProjectRole(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProjectRoleFromRaw.FromRawUnchecked"/>
    public static ProjectRole FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ProjectRoleFromRaw : IFromRawJson<ProjectRole>
{
    /// <inheritdoc/>
    public ProjectRole FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ProjectRole.FromRawUnchecked(rawData);
}

/// <summary>
/// The role on that project.
/// </summary>
[JsonConverter(typeof(RoleConverter))]
public enum Role
{
    Admin,
    ViewerV2,
}

sealed class RoleConverter : JsonConverter<Role>
{
    public override Role Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "admin" => Role.Admin,
            "viewer_v2" => Role.ViewerV2,
            _ => (Role)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Role value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Role.Admin => "admin",
                Role.ViewerV2 => "viewer_v2",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
