using System;
using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Models.Organizations.Users;
using Grants = LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Models.Organizations.Users;

public class MemberAccessTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new MemberAccess
        {
            Grants =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Principal = new Grants::InvitePrincipal()
                    {
                        Email = "email",
                        Type = Grants::Type.Invite,
                    },
                    Role = Grants::GrantRole.Admin,
                    Scope = new Grants::OrganizationScope()
                    {
                        OrganizationID = "organization_id",
                        Type = Grants::OrganizationScopeType.Organization,
                    },
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            UserID = "user_id",
        };

        List<Grants::Grant> expectedGrants =
        [
            new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Principal = new Grants::InvitePrincipal()
                {
                    Email = "email",
                    Type = Grants::Type.Invite,
                },
                Role = Grants::GrantRole.Admin,
                Scope = new Grants::OrganizationScope()
                {
                    OrganizationID = "organization_id",
                    Type = Grants::OrganizationScopeType.Organization,
                },
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];
        string expectedUserID = "user_id";

        Assert.Equal(expectedGrants.Count, model.Grants.Count);
        for (int i = 0; i < expectedGrants.Count; i++)
        {
            Assert.Equal(expectedGrants[i], model.Grants[i]);
        }
        Assert.Equal(expectedUserID, model.UserID);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new MemberAccess
        {
            Grants =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Principal = new Grants::InvitePrincipal()
                    {
                        Email = "email",
                        Type = Grants::Type.Invite,
                    },
                    Role = Grants::GrantRole.Admin,
                    Scope = new Grants::OrganizationScope()
                    {
                        OrganizationID = "organization_id",
                        Type = Grants::OrganizationScopeType.Organization,
                    },
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            UserID = "user_id",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemberAccess>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new MemberAccess
        {
            Grants =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Principal = new Grants::InvitePrincipal()
                    {
                        Email = "email",
                        Type = Grants::Type.Invite,
                    },
                    Role = Grants::GrantRole.Admin,
                    Scope = new Grants::OrganizationScope()
                    {
                        OrganizationID = "organization_id",
                        Type = Grants::OrganizationScopeType.Organization,
                    },
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            UserID = "user_id",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<MemberAccess>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Grants::Grant> expectedGrants =
        [
            new()
            {
                ID = "id",
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Principal = new Grants::InvitePrincipal()
                {
                    Email = "email",
                    Type = Grants::Type.Invite,
                },
                Role = Grants::GrantRole.Admin,
                Scope = new Grants::OrganizationScope()
                {
                    OrganizationID = "organization_id",
                    Type = Grants::OrganizationScopeType.Organization,
                },
                UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            },
        ];
        string expectedUserID = "user_id";

        Assert.Equal(expectedGrants.Count, deserialized.Grants.Count);
        for (int i = 0; i < expectedGrants.Count; i++)
        {
            Assert.Equal(expectedGrants[i], deserialized.Grants[i]);
        }
        Assert.Equal(expectedUserID, deserialized.UserID);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new MemberAccess
        {
            Grants =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Principal = new Grants::InvitePrincipal()
                    {
                        Email = "email",
                        Type = Grants::Type.Invite,
                    },
                    Role = Grants::GrantRole.Admin,
                    Scope = new Grants::OrganizationScope()
                    {
                        OrganizationID = "organization_id",
                        Type = Grants::OrganizationScopeType.Organization,
                    },
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            UserID = "user_id",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new MemberAccess
        {
            Grants =
            [
                new()
                {
                    ID = "id",
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Principal = new Grants::InvitePrincipal()
                    {
                        Email = "email",
                        Type = Grants::Type.Invite,
                    },
                    Role = Grants::GrantRole.Admin,
                    Scope = new Grants::OrganizationScope()
                    {
                        OrganizationID = "organization_id",
                        Type = Grants::OrganizationScopeType.Organization,
                    },
                    UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                },
            ],
            UserID = "user_id",
        };

        MemberAccess copied = new(model);

        Assert.Equal(model, copied);
    }
}
