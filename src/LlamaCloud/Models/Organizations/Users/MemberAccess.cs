using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using LlamaCloud.Core;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Models.Organizations.Users;

/// <summary>
/// The grants a member holds in an organization after their access was set.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<MemberAccess, MemberAccessFromRaw>))]
public sealed record class MemberAccess : JsonModel
{
    /// <summary>
    /// The member's grants, newest first: one per role in the request, so at most 1001.
    /// </summary>
    public required IReadOnlyList<Grant> Grants
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Grant>>("grants");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Grant>>(
                "grants",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The member's user ID.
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

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Grants)
        {
            item.Validate();
        }
        _ = this.UserID;
    }

    public MemberAccess() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public MemberAccess(MemberAccess memberAccess)
        : base(memberAccess) { }
#pragma warning restore CS8618

    public MemberAccess(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    MemberAccess(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="MemberAccessFromRaw.FromRawUnchecked"/>
    public static MemberAccess FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class MemberAccessFromRaw : IFromRawJson<MemberAccess>
{
    /// <inheritdoc/>
    public MemberAccess FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        MemberAccess.FromRawUnchecked(rawData);
}
