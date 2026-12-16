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
/// A user who holds a grant.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<UserPrincipal, UserPrincipalFromRaw>))]
public sealed record class UserPrincipal : JsonModel
{
    /// <summary>
    /// The user's ID.
    /// </summary>
    public required string UserID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("user_id");
        }
        init { this._rawData.Set("user_id", value); }
    }

    /// <summary>
    /// The user's email address, when known.
    /// </summary>
    public string? Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("email");
        }
        init { this._rawData.Set("email", value); }
    }

    /// <summary>
    /// Always `user`.
    /// </summary>
    public ApiEnum<string, UserPrincipalType>? Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, UserPrincipalType>>("type");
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
        _ = this.UserID;
        _ = this.Email;
        this.Type?.Validate();
    }

    public UserPrincipal() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UserPrincipal(UserPrincipal userPrincipal)
        : base(userPrincipal) { }
#pragma warning restore CS8618

    public UserPrincipal(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UserPrincipal(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="UserPrincipalFromRaw.FromRawUnchecked"/>
    public static UserPrincipal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public UserPrincipal(string userID)
        : this()
    {
        this.UserID = userID;
    }
}

class UserPrincipalFromRaw : IFromRawJson<UserPrincipal>
{
    /// <inheritdoc/>
    public UserPrincipal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        UserPrincipal.FromRawUnchecked(rawData);
}

/// <summary>
/// Always `user`.
/// </summary>
[JsonConverter(typeof(UserPrincipalTypeConverter))]
public enum UserPrincipalType
{
    User,
}

sealed class UserPrincipalTypeConverter : JsonConverter<UserPrincipalType>
{
    public override UserPrincipalType Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "user" => UserPrincipalType.User,
            _ => (UserPrincipalType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        UserPrincipalType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                UserPrincipalType.User => "user",
                _ => throw new LlamaCloudInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
