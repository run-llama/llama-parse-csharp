using System;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Split;

namespace LlamaCloud.Tests.Models.Split;

public class SplitGetCompletionParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SplitGetCompletionParams
        {
            SplitJobID = "split_job_id",
            Condition = Condition.Processing,
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        string expectedSplitJobID = "split_job_id";
        ApiEnum<string, Condition> expectedCondition = Condition.Processing;
        string expectedOrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        double expectedTimeoutSeconds = 0;

        Assert.Equal(expectedSplitJobID, parameters.SplitJobID);
        Assert.Equal(expectedCondition, parameters.Condition);
        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedProjectID, parameters.ProjectID);
        Assert.Equal(expectedTimeoutSeconds, parameters.TimeoutSeconds);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SplitGetCompletionParams
        {
            SplitJobID = "split_job_id",
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        Assert.Null(parameters.Condition);
        Assert.False(parameters.RawQueryData.ContainsKey("condition"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SplitGetCompletionParams
        {
            SplitJobID = "split_job_id",
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,

            // Null should be interpreted as omitted for these properties
            Condition = null,
        };

        Assert.Null(parameters.Condition);
        Assert.False(parameters.RawQueryData.ContainsKey("condition"));
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new SplitGetCompletionParams
        {
            SplitJobID = "split_job_id",
            Condition = Condition.Processing,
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
        var parameters = new SplitGetCompletionParams
        {
            SplitJobID = "split_job_id",
            Condition = Condition.Processing,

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
        SplitGetCompletionParams parameters = new()
        {
            SplitJobID = "split_job_id",
            Condition = Condition.Processing,
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.cloud.llamaindex.ai/api/v1/split/jobs/split_job_id/completion?condition=processing&organization_id=182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e&project_id=182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e&timeout_seconds=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SplitGetCompletionParams
        {
            SplitJobID = "split_job_id",
            Condition = Condition.Processing,
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ProjectID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            TimeoutSeconds = 0,
        };

        SplitGetCompletionParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ConditionTest : TestBase
{
    [Theory]
    [InlineData(Condition.Processing)]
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
    [InlineData(Condition.Processing)]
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
