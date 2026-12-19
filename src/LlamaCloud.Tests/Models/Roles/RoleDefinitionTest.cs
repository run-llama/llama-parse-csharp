using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Roles;

namespace LlamaCloud.Tests.Models.Roles;

public class RoleDefinitionTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new RoleDefinition
        {
            Assignable = true,
            Name = Name.Admin,
            Permissions = [Permission.OrgMemberManage],
            ScopeType = ScopeType.Organization,
        };

        bool expectedAssignable = true;
        ApiEnum<string, Name> expectedName = Name.Admin;
        List<ApiEnum<string, Permission>> expectedPermissions = [Permission.OrgMemberManage];
        ApiEnum<string, ScopeType> expectedScopeType = ScopeType.Organization;

        Assert.Equal(expectedAssignable, model.Assignable);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedPermissions.Count, model.Permissions.Count);
        for (int i = 0; i < expectedPermissions.Count; i++)
        {
            Assert.Equal(expectedPermissions[i], model.Permissions[i]);
        }
        Assert.Equal(expectedScopeType, model.ScopeType);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new RoleDefinition
        {
            Assignable = true,
            Name = Name.Admin,
            Permissions = [Permission.OrgMemberManage],
            ScopeType = ScopeType.Organization,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RoleDefinition>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new RoleDefinition
        {
            Assignable = true,
            Name = Name.Admin,
            Permissions = [Permission.OrgMemberManage],
            ScopeType = ScopeType.Organization,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<RoleDefinition>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedAssignable = true;
        ApiEnum<string, Name> expectedName = Name.Admin;
        List<ApiEnum<string, Permission>> expectedPermissions = [Permission.OrgMemberManage];
        ApiEnum<string, ScopeType> expectedScopeType = ScopeType.Organization;

        Assert.Equal(expectedAssignable, deserialized.Assignable);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedPermissions.Count, deserialized.Permissions.Count);
        for (int i = 0; i < expectedPermissions.Count; i++)
        {
            Assert.Equal(expectedPermissions[i], deserialized.Permissions[i]);
        }
        Assert.Equal(expectedScopeType, deserialized.ScopeType);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new RoleDefinition
        {
            Assignable = true,
            Name = Name.Admin,
            Permissions = [Permission.OrgMemberManage],
            ScopeType = ScopeType.Organization,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new RoleDefinition
        {
            Assignable = true,
            Name = Name.Admin,
            Permissions = [Permission.OrgMemberManage],
            ScopeType = ScopeType.Organization,
        };

        RoleDefinition copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class NameTest : TestBase
{
    [Theory]
    [InlineData(Name.Admin)]
    [InlineData(Name.AgentViewer)]
    [InlineData(Name.Viewer)]
    [InlineData(Name.ViewerV2)]
    public void Validation_Works(Name rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Name> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Name>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Name.Admin)]
    [InlineData(Name.AgentViewer)]
    [InlineData(Name.Viewer)]
    [InlineData(Name.ViewerV2)]
    public void SerializationRoundtrip_Works(Name rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Name> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Name>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Name>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Name>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class PermissionTest : TestBase
{
    [Theory]
    [InlineData(Permission.OrgMemberManage)]
    [InlineData(Permission.OrgRead)]
    [InlineData(Permission.OrgWrite)]
    [InlineData(Permission.ProjectApiKeyManage)]
    [InlineData(Permission.ProjectCreate)]
    [InlineData(Permission.ProjectExtractManage)]
    [InlineData(Permission.ProjectJobWrite)]
    [InlineData(Permission.ProjectRead)]
    [InlineData(Permission.ProjectWrite)]
    [InlineData(Permission.TokenVaultAppManage)]
    public void Validation_Works(Permission rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Permission> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Permission.OrgMemberManage)]
    [InlineData(Permission.OrgRead)]
    [InlineData(Permission.OrgWrite)]
    [InlineData(Permission.ProjectApiKeyManage)]
    [InlineData(Permission.ProjectCreate)]
    [InlineData(Permission.ProjectExtractManage)]
    [InlineData(Permission.ProjectJobWrite)]
    [InlineData(Permission.ProjectRead)]
    [InlineData(Permission.ProjectWrite)]
    [InlineData(Permission.TokenVaultAppManage)]
    public void SerializationRoundtrip_Works(Permission rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Permission> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Permission>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ScopeTypeTest : TestBase
{
    [Theory]
    [InlineData(ScopeType.Organization)]
    [InlineData(ScopeType.Project)]
    public void Validation_Works(ScopeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ScopeType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ScopeType.Organization)]
    [InlineData(ScopeType.Project)]
    public void SerializationRoundtrip_Works(ScopeType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ScopeType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ScopeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ScopeType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ScopeType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
