using System;
using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Classify;

namespace LlamaCloud.Tests.Models.Classify;

public class ClassifyGetCompletionParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ClassifyGetCompletionParams
        {
            JobID = "job_id",
            Condition = Condition.Running,
            Expand = ["string"],
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        string expectedJobID = "job_id";
        ApiEnum<string, Condition> expectedCondition = Condition.Running;
        List<string> expectedExpand = ["string"];
        string expectedOrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        double expectedTimeoutSeconds = 0;

        Assert.Equal(expectedJobID, parameters.JobID);
        Assert.Equal(expectedCondition, parameters.Condition);
        Assert.NotNull(parameters.Expand);
        Assert.Equal(expectedExpand.Count, parameters.Expand.Count);
        for (int i = 0; i < expectedExpand.Count; i++)
        {
            Assert.Equal(expectedExpand[i], parameters.Expand[i]);
        }
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedProjectID, parameters.ProjectID);
        Assert.Equal(expectedTimeoutSeconds, parameters.TimeoutSeconds);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ClassifyGetCompletionParams
        {
            JobID = "job_id",
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        Assert.Null(parameters.Condition);
        Assert.False(parameters.RawQueryData.ContainsKey("condition"));
        Assert.Null(parameters.Expand);
        Assert.False(parameters.RawQueryData.ContainsKey("expand"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new ClassifyGetCompletionParams
        {
            JobID = "job_id",
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,

            // Null should be interpreted as omitted for these properties
            Condition = null,
            Expand = null,
        };

        Assert.Null(parameters.Condition);
        Assert.False(parameters.RawQueryData.ContainsKey("condition"));
        Assert.Null(parameters.Expand);
        Assert.False(parameters.RawQueryData.ContainsKey("expand"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new ClassifyGetCompletionParams
        {
            JobID = "job_id",
            Condition = Condition.Running,
            Expand = ["string"],
        };

        Assert.Null(parameters.OrganizationID);
        Assert.False(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.ProjectID);
        Assert.False(parameters.RawQueryData.ContainsKey("project_id"));
        Assert.Null(parameters.TimeoutSeconds);
        Assert.False(parameters.RawQueryData.ContainsKey("timeout_seconds"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new ClassifyGetCompletionParams
        {
            JobID = "job_id",
            Condition = Condition.Running,
            Expand = ["string"],

            OrganizationID = null,
            ProjectID = null,
            TimeoutSeconds = null,
        };

        Assert.Null(parameters.OrganizationID);
        Assert.True(parameters.RawQueryData.ContainsKey("organization_id"));
        Assert.Null(parameters.ProjectID);
        Assert.True(parameters.RawQueryData.ContainsKey("project_id"));
        Assert.Null(parameters.TimeoutSeconds);
        Assert.True(parameters.RawQueryData.ContainsKey("timeout_seconds"));
    }

    [Fact]
    public void Url_Works()
    {
        ClassifyGetCompletionParams parameters = new()
        {
            JobID = "job_id",
            Condition = Condition.Running,
            Expand = ["string"],
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.cloud.llamaindex.ai/api/v2/classify/job_id/completion?condition=running&expand=string&organization_id=182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e&project_id=182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e&timeout_seconds=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ClassifyGetCompletionParams
        {
            JobID = "job_id",
            Condition = Condition.Running,
            Expand = ["string"],
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        ClassifyGetCompletionParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ConditionTest : TestBase
{
    [Theory]
    [InlineData(Condition.Running)]
    [InlineData(Condition.Terminal)]
    public void Validation_Works(Condition rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Condition> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Condition>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Condition.Running)]
    [InlineData(Condition.Terminal)]
    public void SerializationRoundtrip_Works(Condition rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Condition> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Condition>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Condition>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Condition>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
