using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;

namespace LlamaCloud.Models.Roles;

/// <summary>
/// A role a grant can hold at one scope, and what it allows.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<RoleDefinition, RoleDefinitionFromRaw>))]
public sealed record class RoleDefinition : JsonModel
{
    /// <summary>
    /// Whether new grants may use this role. Older roles are reported but not assignable.
    /// </summary>
    public required bool Assignable
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("assignable");
        }
        init { this._rawData.Set("assignable", value); }
    }

    /// <summary>
    /// The role's name.
    /// </summary>
    public required ApiEnum<string, Name> Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Name>>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// What a holder of this role may do at this scope.
    /// </summary>
    public required IReadOnlyList<ApiEnum<string, Permission>> Permissions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<ApiEnum<string, Permission>>>(
                "permissions"
            );
        }
        init
        {
            this._rawData.Set<ImmutableArray<ApiEnum<string, Permission>>>(
                "permissions",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Whether the role is held on an organization or a project.
    /// </summary>
    public required ApiEnum<string, ScopeType> ScopeType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, ScopeType>>("scope_type");
        }
        init { this._rawData.Set("scope_type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Assignable;
        this.Name.Validate();
        foreach (var item in this.Permissions)
        {
            item.Validate();
        }
        this.ScopeType.Validate();
    }

    public RoleDefinition() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public RoleDefinition(RoleDefinition roleDefinition)
        : base(roleDefinition) { }
#pragma warning restore CS8618

    public RoleDefinition(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    RoleDefinition(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RoleDefinitionFromRaw.FromRawUnchecked"/>
    public static RoleDefinition FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class RoleDefinitionFromRaw : IFromRawJson<RoleDefinition>
{
    /// <inheritdoc/>
    public RoleDefinition FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        RoleDefinition.FromRawUnchecked(rawData);
}

/// <summary>
/// The role's name.
/// </summary>
[JsonConverter(typeof(NameConverter))]
public enum Name
{
    Admin,
    AgentViewer,
    Viewer,
    ViewerV2,
}

sealed class NameConverter : JsonConverter<Name>
{
    public override Name Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "admin" => Name.Admin,
            "agent_viewer" => Name.AgentViewer,
            "viewer" => Name.Viewer,
            "viewer_v2" => Name.ViewerV2,
            _ => (Name)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Name value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Name.Admin => "admin",
                Name.AgentViewer => "agent_viewer",
                Name.Viewer => "viewer",
                Name.ViewerV2 => "viewer_v2",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(PermissionConverter))]
public enum Permission
{
    OrgMemberManage,
    OrgRead,
    OrgWrite,
    ProjectApiKeyManage,
    ProjectCreate,
    ProjectExtractManage,
    ProjectJobWrite,
    ProjectRead,
    ProjectWrite,
    TokenVaultAppManage,
}

sealed class PermissionConverter : JsonConverter<Permission>
{
    public override Permission Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "org:member:manage" => Permission.OrgMemberManage,
            "org:read" => Permission.OrgRead,
            "org:write" => Permission.OrgWrite,
            "project:api_key:manage" => Permission.ProjectApiKeyManage,
            "project:create" => Permission.ProjectCreate,
            "project:extract:manage" => Permission.ProjectExtractManage,
            "project:job:write" => Permission.ProjectJobWrite,
            "project:read" => Permission.ProjectRead,
            "project:write" => Permission.ProjectWrite,
            "token_vault_app:manage" => Permission.TokenVaultAppManage,
            _ => (Permission)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        Permission value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Permission.OrgMemberManage => "org:member:manage",
                Permission.OrgRead => "org:read",
                Permission.OrgWrite => "org:write",
                Permission.ProjectApiKeyManage => "project:api_key:manage",
                Permission.ProjectCreate => "project:create",
                Permission.ProjectExtractManage => "project:extract:manage",
                Permission.ProjectJobWrite => "project:job:write",
                Permission.ProjectRead => "project:read",
                Permission.ProjectWrite => "project:write",
                Permission.TokenVaultAppManage => "token_vault_app:manage",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Whether the role is held on an organization or a project.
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
        Type typeToConvert,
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
