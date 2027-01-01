using System;
using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Parsing;

namespace LlamaCloud.Tests.Models.Parsing;

public class ParsingCreateResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = ErrorCode.PdfIsProtected,
            ErrorMessage = "error_message",
            Name = "Q4 Financial Report",
            Tier = "fast",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new() { Credits = 30 },
            UserMetadata = new Dictionary<string, string>()
            {
                { "owner", "jerry" },
                { "team", "research" },
            },
        };

        string expectedID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
        string expectedProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
        ApiEnum<string, ParsingCreateResponseStatus> expectedStatus =
            ParsingCreateResponseStatus.Cancelled;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, ErrorCode> expectedErrorCode = ErrorCode.PdfIsProtected;
        string expectedErrorMessage = "error_message";
        string expectedName = "Q4 Financial Report";
        string expectedTier = "fast";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Usage expectedUsage = new() { Credits = 30 };
        Dictionary<string, string> expectedUserMetadata = new()
        {
            { "owner", "jerry" },
            { "team", "research" },
        };

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedProjectID, model.ProjectID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedErrorCode, model.ErrorCode);
        Assert.Equal(expectedErrorMessage, model.ErrorMessage);
        Assert.Equal(expectedName, model.Name);
        Assert.Equal(expectedTier, model.Tier);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedUsage, model.Usage);
        Assert.NotNull(model.UserMetadata);
        Assert.Equal(expectedUserMetadata.Count, model.UserMetadata.Count);
        foreach (var item in expectedUserMetadata)
        {
            Assert.True(model.UserMetadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, model.UserMetadata[item.Key]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = ErrorCode.PdfIsProtected,
            ErrorMessage = "error_message",
            Name = "Q4 Financial Report",
            Tier = "fast",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new() { Credits = 30 },
            UserMetadata = new Dictionary<string, string>()
            {
                { "owner", "jerry" },
                { "team", "research" },
            },
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ParsingCreateResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = ErrorCode.PdfIsProtected,
            ErrorMessage = "error_message",
            Name = "Q4 Financial Report",
            Tier = "fast",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new() { Credits = 30 },
            UserMetadata = new Dictionary<string, string>()
            {
                { "owner", "jerry" },
                { "team", "research" },
            },
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ParsingCreateResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
        string expectedProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
        ApiEnum<string, ParsingCreateResponseStatus> expectedStatus =
            ParsingCreateResponseStatus.Cancelled;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, ErrorCode> expectedErrorCode = ErrorCode.PdfIsProtected;
        string expectedErrorMessage = "error_message";
        string expectedName = "Q4 Financial Report";
        string expectedTier = "fast";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        Usage expectedUsage = new() { Credits = 30 };
        Dictionary<string, string> expectedUserMetadata = new()
        {
            { "owner", "jerry" },
            { "team", "research" },
        };

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedProjectID, deserialized.ProjectID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedErrorCode, deserialized.ErrorCode);
        Assert.Equal(expectedErrorMessage, deserialized.ErrorMessage);
        Assert.Equal(expectedName, deserialized.Name);
        Assert.Equal(expectedTier, deserialized.Tier);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedUsage, deserialized.Usage);
        Assert.NotNull(deserialized.UserMetadata);
        Assert.Equal(expectedUserMetadata.Count, deserialized.UserMetadata.Count);
        foreach (var item in expectedUserMetadata)
        {
            Assert.True(deserialized.UserMetadata.TryGetValue(item.Key, out var value));

            Assert.Equal(value, deserialized.UserMetadata[item.Key]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = ErrorCode.PdfIsProtected,
            ErrorMessage = "error_message",
            Name = "Q4 Financial Report",
            Tier = "fast",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new() { Credits = 30 },
            UserMetadata = new Dictionary<string, string>()
            {
                { "owner", "jerry" },
                { "team", "research" },
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,
        };

        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ErrorCode);
        Assert.False(model.RawData.ContainsKey("error_code"));
        Assert.Null(model.ErrorMessage);
        Assert.False(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.Name);
        Assert.False(model.RawData.ContainsKey("name"));
        Assert.Null(model.Tier);
        Assert.False(model.RawData.ContainsKey("tier"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
        Assert.Null(model.Usage);
        Assert.False(model.RawData.ContainsKey("usage"));
        Assert.Null(model.UserMetadata);
        Assert.False(model.RawData.ContainsKey("user_metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,

            CreatedAt = null,
            ErrorCode = null,
            ErrorMessage = null,
            Name = null,
            Tier = null,
            UpdatedAt = null,
            Usage = null,
            UserMetadata = null,
        };

        Assert.Null(model.CreatedAt);
        Assert.True(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ErrorCode);
        Assert.True(model.RawData.ContainsKey("error_code"));
        Assert.Null(model.ErrorMessage);
        Assert.True(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.Name);
        Assert.True(model.RawData.ContainsKey("name"));
        Assert.Null(model.Tier);
        Assert.True(model.RawData.ContainsKey("tier"));
        Assert.Null(model.UpdatedAt);
        Assert.True(model.RawData.ContainsKey("updated_at"));
        Assert.Null(model.Usage);
        Assert.True(model.RawData.ContainsKey("usage"));
        Assert.Null(model.UserMetadata);
        Assert.True(model.RawData.ContainsKey("user_metadata"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,

            CreatedAt = null,
            ErrorCode = null,
            ErrorMessage = null,
            Name = null,
            Tier = null,
            UpdatedAt = null,
            Usage = null,
            UserMetadata = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ParsingCreateResponse
        {
            ID = "pjb-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "prj-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            Status = ParsingCreateResponseStatus.Cancelled,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorCode = ErrorCode.PdfIsProtected,
            ErrorMessage = "error_message",
            Name = "Q4 Financial Report",
            Tier = "fast",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new() { Credits = 30 },
            UserMetadata = new Dictionary<string, string>()
            {
                { "owner", "jerry" },
                { "team", "research" },
            },
        };

        ParsingCreateResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ParsingCreateResponseStatusTest : TestBase
{
    [Theory]
    [InlineData(ParsingCreateResponseStatus.Cancelled)]
    [InlineData(ParsingCreateResponseStatus.Completed)]
    [InlineData(ParsingCreateResponseStatus.Failed)]
    [InlineData(ParsingCreateResponseStatus.Pending)]
    [InlineData(ParsingCreateResponseStatus.Running)]
    public void Validation_Works(ParsingCreateResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ParsingCreateResponseStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ParsingCreateResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ParsingCreateResponseStatus.Cancelled)]
    [InlineData(ParsingCreateResponseStatus.Completed)]
    [InlineData(ParsingCreateResponseStatus.Failed)]
    [InlineData(ParsingCreateResponseStatus.Pending)]
    [InlineData(ParsingCreateResponseStatus.Running)]
    public void SerializationRoundtrip_Works(ParsingCreateResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ParsingCreateResponseStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ParsingCreateResponseStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ParsingCreateResponseStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ParsingCreateResponseStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class ErrorCodeTest : TestBase
{
    [Theory]
    [InlineData(ErrorCode.AutoModeAndCostOptimizerConflict)]
    [InlineData(ErrorCode.ContentPolicyRefusal)]
    [InlineData(ErrorCode.DocumentConversionError)]
    [InlineData(ErrorCode.DocumentConversionTimeout)]
    [InlineData(ErrorCode.DocumentTooLarge)]
    [InlineData(ErrorCode.FileIsCorrupt)]
    [InlineData(ErrorCode.FileIsEmpty)]
    [InlineData(ErrorCode.InputFileNotFound)]
    [InlineData(ErrorCode.InternalError)]
    [InlineData(ErrorCode.InvalidPageRange)]
    [InlineData(ErrorCode.InvalidTierVersionCombination)]
    [InlineData(ErrorCode.JobExpire)]
    [InlineData(ErrorCode.NoDataFoundInFile)]
    [InlineData(ErrorCode.OfficeFileIsBroken)]
    [InlineData(ErrorCode.PageFailureToleranceExceeded)]
    [InlineData(ErrorCode.PdfIsBroken)]
    [InlineData(ErrorCode.PdfIsProtected)]
    [InlineData(ErrorCode.ProcessingSizeLimitExceeded)]
    [InlineData(ErrorCode.SpreadsheetProcessingError)]
    [InlineData(ErrorCode.Timeout)]
    [InlineData(ErrorCode.UnsupportedFileType)]
    [InlineData(ErrorCode.UnsupportedImageFormat)]
    [InlineData(ErrorCode.UrlAccessForbidden)]
    [InlineData(ErrorCode.UrlBadRequest)]
    [InlineData(ErrorCode.UrlClientError)]
    [InlineData(ErrorCode.UrlConnectionError)]
    [InlineData(ErrorCode.UrlDnsError)]
    [InlineData(ErrorCode.UrlFetchTimeout)]
    [InlineData(ErrorCode.UrlGone)]
    [InlineData(ErrorCode.UrlNotFound)]
    [InlineData(ErrorCode.UrlRateLimited)]
    [InlineData(ErrorCode.UrlRequiresAuth)]
    [InlineData(ErrorCode.UrlServerError)]
    [InlineData(ErrorCode.UrlTlsError)]
    [InlineData(ErrorCode.WorkerCrash)]
    public void Validation_Works(ErrorCode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ErrorCode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ErrorCode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ErrorCode.AutoModeAndCostOptimizerConflict)]
    [InlineData(ErrorCode.ContentPolicyRefusal)]
    [InlineData(ErrorCode.DocumentConversionError)]
    [InlineData(ErrorCode.DocumentConversionTimeout)]
    [InlineData(ErrorCode.DocumentTooLarge)]
    [InlineData(ErrorCode.FileIsCorrupt)]
    [InlineData(ErrorCode.FileIsEmpty)]
    [InlineData(ErrorCode.InputFileNotFound)]
    [InlineData(ErrorCode.InternalError)]
    [InlineData(ErrorCode.InvalidPageRange)]
    [InlineData(ErrorCode.InvalidTierVersionCombination)]
    [InlineData(ErrorCode.JobExpire)]
    [InlineData(ErrorCode.NoDataFoundInFile)]
    [InlineData(ErrorCode.OfficeFileIsBroken)]
    [InlineData(ErrorCode.PageFailureToleranceExceeded)]
    [InlineData(ErrorCode.PdfIsBroken)]
    [InlineData(ErrorCode.PdfIsProtected)]
    [InlineData(ErrorCode.ProcessingSizeLimitExceeded)]
    [InlineData(ErrorCode.SpreadsheetProcessingError)]
    [InlineData(ErrorCode.Timeout)]
    [InlineData(ErrorCode.UnsupportedFileType)]
    [InlineData(ErrorCode.UnsupportedImageFormat)]
    [InlineData(ErrorCode.UrlAccessForbidden)]
    [InlineData(ErrorCode.UrlBadRequest)]
    [InlineData(ErrorCode.UrlClientError)]
    [InlineData(ErrorCode.UrlConnectionError)]
    [InlineData(ErrorCode.UrlDnsError)]
    [InlineData(ErrorCode.UrlFetchTimeout)]
    [InlineData(ErrorCode.UrlGone)]
    [InlineData(ErrorCode.UrlNotFound)]
    [InlineData(ErrorCode.UrlRateLimited)]
    [InlineData(ErrorCode.UrlRequiresAuth)]
    [InlineData(ErrorCode.UrlServerError)]
    [InlineData(ErrorCode.UrlTlsError)]
    [InlineData(ErrorCode.WorkerCrash)]
    public void SerializationRoundtrip_Works(ErrorCode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ErrorCode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ErrorCode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ErrorCode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ErrorCode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class UsageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Usage { Credits = 30 };

        double expectedCredits = 30;

        Assert.Equal(expectedCredits, model.Credits);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Usage { Credits = 30 };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Usage>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Usage { Credits = 30 };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Usage>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        double expectedCredits = 30;

        Assert.Equal(expectedCredits, deserialized.Credits);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Usage { Credits = 30 };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Usage { };

        Assert.Null(model.Credits);
        Assert.False(model.RawData.ContainsKey("credits"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Usage { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Usage { Credits = null };

        Assert.Null(model.Credits);
        Assert.True(model.RawData.ContainsKey("credits"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Usage { Credits = null };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Usage { Credits = 30 };

        Usage copied = new(model);

        Assert.Equal(model, copied);
    }
}
