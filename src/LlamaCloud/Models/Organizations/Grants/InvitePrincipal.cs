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
/// A pending invitation that holds a grant until someone accepts it.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<InvitePrincipal, InvitePrincipalFromRaw>))]
public sealed record class InvitePrincipal : JsonModel
{
    /// <summary>
    /// The email address the invitation was sent to.
    /// </summary>
    public required string Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("email");
        }
        init { this._rawData.Set("email", value); }
    }

    /// <summary>
    /// Always `invite`.
    /// </summary>
    public ApiEnum<string, global::LlamaCloud.Models.Organizations.Grants.Type>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<
                ApiEnum<string, global::LlamaCloud.Models.Organizations.Grants.Type>
            >("type");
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
        _ = this.Email;
        this.Type?.Validate();
    }

    public InvitePrincipal() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public InvitePrincipal(InvitePrincipal invitePrincipal)
        : base(invitePrincipal) { }
#pragma warning restore CS8618

    public InvitePrincipal(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    InvitePrincipal(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="InvitePrincipalFromRaw.FromRawUnchecked"/>
    public static InvitePrincipal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public InvitePrincipal(string email)
        : this()
    {
        this.Email = email;
    }
}

class InvitePrincipalFromRaw : IFromRawJson<InvitePrincipal>
{
    /// <inheritdoc/>
    public InvitePrincipal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        InvitePrincipal.FromRawUnchecked(rawData);
}

/// <summary>
/// Always `invite`.
/// </summary>
[JsonConverter(typeof(TypeConverter))]
public enum Type
{
    Invite,
}

sealed class TypeConverter : JsonConverter<global::LlamaCloud.Models.Organizations.Grants.Type>
{
    public override global::LlamaCloud.Models.Organizations.Grants.Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "invite" => global::LlamaCloud.Models.Organizations.Grants.Type.Invite,
            _ => (global::LlamaCloud.Models.Organizations.Grants.Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::LlamaCloud.Models.Organizations.Grants.Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                global::LlamaCloud.Models.Organizations.Grants.Type.Invite => "invite",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
