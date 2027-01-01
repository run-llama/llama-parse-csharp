using System;
using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Organizations.Users;

namespace LlamaCloud.Tests.Models.Organizations.Users;

public class UserSetAccessParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UserSetAccessParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UserID = "user_id",
            OrganizationRole = OrganizationRole.ViewerV2,
            ProjectRoles =
            [
                new() { ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d", Role = Role.Admin },
            ],
        };

        string expectedOrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedUserID = "user_id";
        ApiEnum<string, OrganizationRole> expectedOrganizationRole = OrganizationRole.ViewerV2;
        List<ProjectRole> expectedProjectRoles =
        [
            new() { ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d", Role = Role.Admin },
        ];

        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedUserID, parameters.UserID);
        Assert.Equal(expectedOrganizationRole, parameters.OrganizationRole);
        Assert.NotNull(parameters.ProjectRoles);
        Assert.Equal(expectedProjectRoles.Count, parameters.ProjectRoles.Count);
        for (int i = 0; i < expectedProjectRoles.Count; i++)
        {
            Assert.Equal(expectedProjectRoles[i], parameters.ProjectRoles[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new UserSetAccessParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UserID = "user_id",
            OrganizationRole = OrganizationRole.ViewerV2,
        };

        Assert.Null(parameters.ProjectRoles);
        Assert.False(parameters.RawBodyData.ContainsKey("project_roles"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new UserSetAccessParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UserID = "user_id",
            OrganizationRole = OrganizationRole.ViewerV2,

            // Null should be interpreted as omitted for these properties
            ProjectRoles = null,
        };

        Assert.Null(parameters.ProjectRoles);
        Assert.False(parameters.RawBodyData.ContainsKey("project_roles"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new UserSetAccessParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UserID = "user_id",
            ProjectRoles =
            [
                new() { ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d", Role = Role.Admin },
            ],
        };

        Assert.Null(parameters.OrganizationRole);
        Assert.False(parameters.RawBodyData.ContainsKey("organization_role"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new UserSetAccessParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UserID = "user_id",
            ProjectRoles =
            [
                new() { ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d", Role = Role.Admin },
            ],

            OrganizationRole = null,
        };

        Assert.Null(parameters.OrganizationRole);
        Assert.True(parameters.RawBodyData.ContainsKey("organization_role"));
    }

    [Fact]
    public void Url_Works()
    {
        UserSetAccessParams parameters = new()
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UserID = "user_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.cloud.llamaindex.ai/api/v2/organizations/182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e/users/user_id/access"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UserSetAccessParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            UserID = "user_id",
            OrganizationRole = OrganizationRole.ViewerV2,
            ProjectRoles =
            [
                new() { ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d", Role = Role.Admin },
            ],
        };

        UserSetAccessParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class OrganizationRoleTest : TestBase
{
    [Theory]
    [InlineData(OrganizationRole.Admin)]
    [InlineData(OrganizationRole.ViewerV2)]
    public void Validation_Works(OrganizationRole rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OrganizationRole> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OrganizationRole>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(OrganizationRole.Admin)]
    [InlineData(OrganizationRole.ViewerV2)]
    public void SerializationRoundtrip_Works(OrganizationRole rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OrganizationRole> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OrganizationRole>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OrganizationRole>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OrganizationRole>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ProjectRoleTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ProjectRole
        {
            ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d",
            Role = Role.ViewerV2,
        };

        string expectedProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d";
        ApiEnum<string, Role> expectedRole = Role.ViewerV2;

        Assert.Equal(expectedProjectID, model.ProjectID);
        Assert.Equal(expectedRole, model.Role);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ProjectRole
        {
            ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d",
            Role = Role.ViewerV2,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProjectRole>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ProjectRole
        {
            ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d",
            Role = Role.ViewerV2,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ProjectRole>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d";
        ApiEnum<string, Role> expectedRole = Role.ViewerV2;

        Assert.Equal(expectedProjectID, deserialized.ProjectID);
        Assert.Equal(expectedRole, deserialized.Role);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ProjectRole
        {
            ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d",
            Role = Role.ViewerV2,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ProjectRole
        {
            ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d",
            Role = Role.ViewerV2,
        };

        ProjectRole copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RoleTest : TestBase
{
    [Theory]
    [InlineData(Role.Admin)]
    [InlineData(Role.ViewerV2)]
    public void Validation_Works(Role rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Role> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Role>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Role.Admin)]
    [InlineData(Role.ViewerV2)]
    public void SerializationRoundtrip_Works(Role rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Role> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Role>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Role>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Role>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
