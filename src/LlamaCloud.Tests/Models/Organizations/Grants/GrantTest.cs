using System;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using Grants = LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Models.Organizations.Grants;

public class GrantTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Grants::Grant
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
        };

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Grants::Principal expectedPrincipal = new Grants::InvitePrincipal()
        {
            Email = "email",
            Type = Grants::Type.Invite,
        };
        ApiEnum<string, Grants::GrantRole> expectedRole = Grants::GrantRole.Admin;
        Grants::Scope expectedScope = new Grants::OrganizationScope()
        {
            OrganizationID = "organization_id",
            Type = Grants::OrganizationScopeType.Organization,
        };
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedPrincipal, model.Principal);
        Assert.Equal(expectedRole, model.Role);
        Assert.Equal(expectedScope, model.Scope);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Grants::Grant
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
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Grants::Grant>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Grants::Grant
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
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Grants::Grant>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Grants::Principal expectedPrincipal = new Grants::InvitePrincipal()
        {
            Email = "email",
            Type = Grants::Type.Invite,
        };
        ApiEnum<string, Grants::GrantRole> expectedRole = Grants::GrantRole.Admin;
        Grants::Scope expectedScope = new Grants::OrganizationScope()
        {
            OrganizationID = "organization_id",
            Type = Grants::OrganizationScopeType.Organization,
        };
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedPrincipal, deserialized.Principal);
        Assert.Equal(expectedRole, deserialized.Role);
        Assert.Equal(expectedScope, deserialized.Scope);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Grants::Grant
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
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Grants::Grant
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
        };

        Grants::Grant copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class PrincipalTest : TestBase
{
    [Fact]
    public void InviteValidationWorks()
    {
        Grants::Principal value = new Grants::InvitePrincipal()
        {
            Email = "email",
            Type = Grants::Type.Invite,
        };
        value.Validate();
    }

    [Fact]
    public void UserValidationWorks()
    {
        Grants::Principal value = new Grants::UserPrincipal()
        {
            UserID = "user_id",
            Email = "email",
            Type = Grants::UserPrincipalType.User,
        };
        value.Validate();
    }

    [Fact]
    public void InviteSerializationRoundtripWorks()
    {
        Grants::Principal value = new Grants::InvitePrincipal()
        {
            Email = "email",
            Type = Grants::Type.Invite,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Grants::Principal>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void UserSerializationRoundtripWorks()
    {
        Grants::Principal value = new Grants::UserPrincipal()
        {
            UserID = "user_id",
            Email = "email",
            Type = Grants::UserPrincipalType.User,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Grants::Principal>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class GrantRoleTest : TestBase
{
    [Theory]
    [InlineData(Grants::GrantRole.Admin)]
    [InlineData(Grants::GrantRole.AgentViewer)]
    [InlineData(Grants::GrantRole.Viewer)]
    [InlineData(Grants::GrantRole.ViewerV2)]
    public void Validation_Works(Grants::GrantRole rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Grants::GrantRole> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Grants::GrantRole>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Grants::GrantRole.Admin)]
    [InlineData(Grants::GrantRole.AgentViewer)]
    [InlineData(Grants::GrantRole.Viewer)]
    [InlineData(Grants::GrantRole.ViewerV2)]
    public void SerializationRoundtrip_Works(Grants::GrantRole rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Grants::GrantRole> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Grants::GrantRole>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Grants::GrantRole>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Grants::GrantRole>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ScopeTest : TestBase
{
    [Fact]
    public void OrganizationValidationWorks()
    {
        Grants::Scope value = new Grants::OrganizationScope()
        {
            OrganizationID = "organization_id",
            Type = Grants::OrganizationScopeType.Organization,
        };
        value.Validate();
    }

    [Fact]
    public void ProjectValidationWorks()
    {
        Grants::Scope value = new Grants::ProjectScope()
        {
            ProjectID = "project_id",
            Type = Grants::ProjectScopeType.Project,
        };
        value.Validate();
    }

    [Fact]
    public void OrganizationSerializationRoundtripWorks()
    {
        Grants::Scope value = new Grants::OrganizationScope()
        {
            OrganizationID = "organization_id",
            Type = Grants::OrganizationScopeType.Organization,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Grants::Scope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void ProjectSerializationRoundtripWorks()
    {
        Grants::Scope value = new Grants::ProjectScope()
        {
            ProjectID = "project_id",
            Type = Grants::ProjectScopeType.Project,
        };
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Grants::Scope>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
