using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Models.Organizations.Grants;

public class UserPrincipalTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Email = "email",
            Type = UserPrincipalType.User,
        };

        string expectedUserID = "user_id";
        string expectedEmail = "email";
        ApiEnum<string, UserPrincipalType> expectedType = UserPrincipalType.User;

        Assert.Equal(expectedUserID, model.UserID);
        Assert.Equal(expectedEmail, model.Email);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Email = "email",
            Type = UserPrincipalType.User,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserPrincipal>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Email = "email",
            Type = UserPrincipalType.User,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<UserPrincipal>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedUserID = "user_id";
        string expectedEmail = "email";
        ApiEnum<string, UserPrincipalType> expectedType = UserPrincipalType.User;

        Assert.Equal(expectedUserID, deserialized.UserID);
        Assert.Equal(expectedEmail, deserialized.Email);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Email = "email",
            Type = UserPrincipalType.User,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UserPrincipal { UserID = "user_id", Email = "email" };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new UserPrincipal { UserID = "user_id", Email = "email" };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Email = "email",

            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Email = "email",

            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new UserPrincipal { UserID = "user_id", Type = UserPrincipalType.User };

        Assert.Null(model.Email);
        Assert.False(model.RawData.ContainsKey("email"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new UserPrincipal { UserID = "user_id", Type = UserPrincipalType.User };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Type = UserPrincipalType.User,

            Email = null,
        };

        Assert.Null(model.Email);
        Assert.True(model.RawData.ContainsKey("email"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Type = UserPrincipalType.User,

            Email = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new UserPrincipal
        {
            UserID = "user_id",
            Email = "email",
            Type = UserPrincipalType.User,
        };

        UserPrincipal copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class UserPrincipalTypeTest : TestBase
{
    [Theory]
    [InlineData(UserPrincipalType.User)]
    public void Validation_Works(UserPrincipalType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UserPrincipalType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UserPrincipalType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(UserPrincipalType.User)]
    public void SerializationRoundtrip_Works(UserPrincipalType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, UserPrincipalType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UserPrincipalType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, UserPrincipalType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, UserPrincipalType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
