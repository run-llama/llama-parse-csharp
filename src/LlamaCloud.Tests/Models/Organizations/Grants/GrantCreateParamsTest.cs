using System;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Models.Organizations.Grants;

public class GrantCreateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GrantCreateParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Role = Role.ViewerV2,
            Email = "teammate@example.com",
            ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d",
            UserID = "user_2abc",
        };

        string expectedOrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        ApiEnum<string, Role> expectedRole = Role.ViewerV2;
        string expectedEmail = "teammate@example.com";
        string expectedProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d";
        string expectedUserID = "user_2abc";

        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedRole, parameters.Role);
        Assert.Equal(expectedEmail, parameters.Email);
        Assert.Equal(expectedProjectID, parameters.ProjectID);
        Assert.Equal(expectedUserID, parameters.UserID);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new GrantCreateParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Role = Role.ViewerV2,
        };

        Assert.Null(parameters.Email);
        Assert.False(parameters.RawBodyData.ContainsKey("email"));
        Assert.Null(parameters.ProjectID);
        Assert.False(parameters.RawBodyData.ContainsKey("project_id"));
        Assert.Null(parameters.UserID);
        Assert.False(parameters.RawBodyData.ContainsKey("user_id"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new GrantCreateParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Role = Role.ViewerV2,

            Email = null,
            ProjectID = null,
            UserID = null,
        };

        Assert.Null(parameters.Email);
        Assert.True(parameters.RawBodyData.ContainsKey("email"));
        Assert.Null(parameters.ProjectID);
        Assert.True(parameters.RawBodyData.ContainsKey("project_id"));
        Assert.Null(parameters.UserID);
        Assert.True(parameters.RawBodyData.ContainsKey("user_id"));
    }

    [Fact]
    public void Url_Works()
    {
        GrantCreateParams parameters = new()
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Role = Role.ViewerV2,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.cloud.llamaindex.ai/api/v2/organizations/182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e/grants"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GrantCreateParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Role = Role.ViewerV2,
            Email = "teammate@example.com",
            ProjectID = "9b1f2c3d-4e5f-4a6b-8c7d-0e1f2a3b4c5d",
            UserID = "user_2abc",
        };

        GrantCreateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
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
