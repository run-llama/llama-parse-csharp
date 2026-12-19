using System;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Models.Organizations.Grants;

public class GrantUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GrantUpdateParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            GrantID = "grant_id",
            Role = GrantUpdateParamsRole.Admin,
        };

        string expectedOrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedGrantID = "grant_id";
        ApiEnum<string, GrantUpdateParamsRole> expectedRole = GrantUpdateParamsRole.Admin;

        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedGrantID, parameters.GrantID);
        Assert.Equal(expectedRole, parameters.Role);
    }

    [Fact]
    public void Url_Works()
    {
        GrantUpdateParams parameters = new()
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            GrantID = "grant_id",
            Role = GrantUpdateParamsRole.Admin,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.cloud.llamaindex.ai/api/v2/organizations/182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e/grants/grant_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GrantUpdateParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            GrantID = "grant_id",
            Role = GrantUpdateParamsRole.Admin,
        };

        GrantUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class GrantUpdateParamsRoleTest : TestBase
{
    [Theory]
    [InlineData(GrantUpdateParamsRole.Admin)]
    [InlineData(GrantUpdateParamsRole.ViewerV2)]
    public void Validation_Works(GrantUpdateParamsRole rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, GrantUpdateParamsRole> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, GrantUpdateParamsRole>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(GrantUpdateParamsRole.Admin)]
    [InlineData(GrantUpdateParamsRole.ViewerV2)]
    public void SerializationRoundtrip_Works(GrantUpdateParamsRole rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, GrantUpdateParamsRole> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, GrantUpdateParamsRole>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, GrantUpdateParamsRole>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, GrantUpdateParamsRole>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
