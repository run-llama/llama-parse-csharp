using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using System = System;

namespace LlamaCloud.Models.Organizations.Grants;

/// <summary>
/// A grant held on one project.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<ProjectScope, ProjectScopeFromRaw>))]
public sealed record class ProjectScope : JsonModel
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
    /// Always `project`.
    /// </summary>
    public ApiEnum<string, ProjectScopeType>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, ProjectScopeType>>("type");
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
        _ = this.ProjectID;
        this.Type?.Validate();
    }

    public ProjectScope() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ProjectScope(ProjectScope projectScope)
        : base(projectScope) { }
#pragma warning restore CS8618

    public ProjectScope(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ProjectScope(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ProjectScopeFromRaw.FromRawUnchecked"/>
    public static ProjectScope FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public ProjectScope(string projectID)
        : this()
    {
        this.ProjectID = projectID;
    }
}

class ProjectScopeFromRaw : IFromRawJson<ProjectScope>
{
    /// <inheritdoc/>
    public ProjectScope FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        ProjectScope.FromRawUnchecked(rawData);
}

/// <summary>
/// Always `project`.
/// </summary>
[JsonConverter(typeof(ProjectScopeTypeConverter))]
public enum ProjectScopeType
{
    Project,
}

sealed class ProjectScopeTypeConverter : JsonConverter<ProjectScopeType>
{
    public override ProjectScopeType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "project" => ProjectScopeType.Project,
            _ => (ProjectScopeType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        ProjectScopeType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                ProjectScopeType.Project => "project",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
