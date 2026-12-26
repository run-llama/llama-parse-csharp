using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Models.Classify;

namespace LlamaCloud.Tests.Models.Classify;

public class ClassifyResultTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
            Truncated = true,
        };

        double expectedConfidence = 0;
        string expectedReasoning = "reasoning";
        string expectedType = "type";
        bool expectedTruncated = true;

        Assert.Equal(expectedConfidence, model.Confidence);
        Assert.Equal(expectedReasoning, model.Reasoning);
        Assert.Equal(expectedType, model.Type);
        Assert.Equal(expectedTruncated, model.Truncated);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
            Truncated = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyResult>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
            Truncated = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyResult>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        double expectedConfidence = 0;
        string expectedReasoning = "reasoning";
        string expectedType = "type";
        bool expectedTruncated = true;

        Assert.Equal(expectedConfidence, deserialized.Confidence);
        Assert.Equal(expectedReasoning, deserialized.Reasoning);
        Assert.Equal(expectedType, deserialized.Type);
        Assert.Equal(expectedTruncated, deserialized.Truncated);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
            Truncated = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
        };

        Assert.Null(model.Truncated);
        Assert.False(model.RawData.ContainsKey("truncated"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",

            Truncated = null,
        };

        Assert.Null(model.Truncated);
        Assert.True(model.RawData.ContainsKey("truncated"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",

            Truncated = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ClassifyResult
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
            Truncated = true,
        };

        ClassifyResult copied = new(model);

        Assert.Equal(model, copied);
    }
}
