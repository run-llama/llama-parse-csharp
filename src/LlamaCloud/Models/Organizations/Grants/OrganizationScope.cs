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
/// A grant held on an organization, which covers its projects as its role allows.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<OrganizationScope, OrganizationScopeFromRaw>))]
public sealed record class OrganizationScope : JsonModel
{
    /// <summary>
    /// The organization's ID.
    /// </summary>
    public required string OrganizationID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("organization_id");
        }
        init { this._rawData.Set("organization_id", value); }
    }

    /// <summary>
    /// Always `organization`.
    /// </summary>
    public ApiEnum<string, OrganizationScopeType>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, OrganizationScopeType>>("type");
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
        _ = this.OrganizationID;
        this.Type?.Validate();
    }

    public OrganizationScope() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public OrganizationScope(OrganizationScope organizationScope)
        : base(organizationScope) { }
#pragma warning restore CS8618

    public OrganizationScope(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    OrganizationScope(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="OrganizationScopeFromRaw.FromRawUnchecked"/>
    public static OrganizationScope FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public OrganizationScope(string organizationID)
        : this()
    {
        this.OrganizationID = organizationID;
    }
}

class OrganizationScopeFromRaw : IFromRawJson<OrganizationScope>
{
    /// <inheritdoc/>
    public OrganizationScope FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        OrganizationScope.FromRawUnchecked(rawData);
}

/// <summary>
/// Always `organization`.
/// </summary>
[JsonConverter(typeof(OrganizationScopeTypeConverter))]
public enum OrganizationScopeType
{
    Organization,
}

sealed class OrganizationScopeTypeConverter : JsonConverter<OrganizationScopeType>
{
    public override OrganizationScopeType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "organization" => OrganizationScopeType.Organization,
            _ => (OrganizationScopeType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        OrganizationScopeType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                OrganizationScopeType.Organization => "organization",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
