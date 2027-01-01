using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Models.Organizations.Grants;

public class OrganizationScopeTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new OrganizationScope
        {
            OrganizationID = "organization_id",
            Type = OrganizationScopeType.Organization,
        };

        string expectedOrganizationID = "organization_id";
        ApiEnum<string, OrganizationScopeType> expectedType = OrganizationScopeType.Organization;

        Assert.Equal(expectedOrganizationID, model.OrganizationID);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new OrganizationScope
        {
            OrganizationID = "organization_id",
            Type = OrganizationScopeType.Organization,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OrganizationScope>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new OrganizationScope
        {
            OrganizationID = "organization_id",
            Type = OrganizationScopeType.Organization,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<OrganizationScope>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedOrganizationID = "organization_id";
        ApiEnum<string, OrganizationScopeType> expectedType = OrganizationScopeType.Organization;

        Assert.Equal(expectedOrganizationID, deserialized.OrganizationID);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new OrganizationScope
        {
            OrganizationID = "organization_id",
            Type = OrganizationScopeType.Organization,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new OrganizationScope { OrganizationID = "organization_id" };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new OrganizationScope { OrganizationID = "organization_id" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new OrganizationScope
        {
            OrganizationID = "organization_id",

            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new OrganizationScope
        {
            OrganizationID = "organization_id",

            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new OrganizationScope
        {
            OrganizationID = "organization_id",
            Type = OrganizationScopeType.Organization,
        };

        OrganizationScope copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class OrganizationScopeTypeTest : TestBase
{
    [Theory]
    [InlineData(OrganizationScopeType.Organization)]
    public void Validation_Works(OrganizationScopeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OrganizationScopeType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OrganizationScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(OrganizationScopeType.Organization)]
    public void SerializationRoundtrip_Works(OrganizationScopeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, OrganizationScopeType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OrganizationScopeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, OrganizationScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, OrganizationScopeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
