using System;
using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Beta.Split;
using LlamaCloud.Models.Split;

namespace LlamaCloud.Tests.Models.Split;

public class SplitGetCompletionResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],
        };

        string expectedID = "id";
        List<SplitCategory> expectedCategories = [new() { Name = "x", Description = "x" }];
        ApiEnum<string, SplitGetCompletionResponseDocumentInputType> expectedDocumentInputType =
            SplitGetCompletionResponseDocumentInputType.FileID;
        string expectedFileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
        string expectedProjectID = "project_id";
        string expectedStatus = "status";
        string expectedUserID = "user_id";
        string expectedVersion = "1.1.0";
        string expectedConfigurationID = "configuration_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedErrorMessage = "error_message";
        string expectedParseConfigID = "parse_config_id";
        string expectedParseTier = "parse_tier";
        SplitResultResponse expectedResult = new(
            [
                new()
                {
                    Category = "category",
                    ConfidenceCategory = "confidence_category",
                    Pages = [0],
                    Confidence = 0,
                },
            ]
        );
        SplitGetCompletionResponseSplittingStrategy expectedSplittingStrategy = new()
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            CustomInstructions = "Start a new segment at every signature page.",
            MinPagesPerSplit = 1,
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };
        string expectedTargetPages = "target_pages";
        string expectedTransactionID = "transaction_id";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<SplitGetCompletionResponseWarning> expectedWarnings =
        [
            new()
            {
                CategoryNames = ["string"],
                Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                Message = "message",
            },
        ];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedCategories.Count, model.Categories.Count);
        for (int i = 0; i < expectedCategories.Count; i++)
        {
            Assert.Equal(expectedCategories[i], model.Categories[i]);
        }
        Assert.Equal(expectedDocumentInputType, model.DocumentInputType);
        Assert.Equal(expectedFileInput, model.FileInput);
        Assert.Equal(expectedProjectID, model.ProjectID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUserID, model.UserID);
        Assert.Equal(expectedVersion, model.Version);
        Assert.Equal(expectedConfigurationID, model.ConfigurationID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedErrorMessage, model.ErrorMessage);
        Assert.Equal(expectedParseConfigID, model.ParseConfigID);
        Assert.Equal(expectedParseTier, model.ParseTier);
        Assert.Equal(expectedResult, model.Result);
        Assert.Equal(expectedSplittingStrategy, model.SplittingStrategy);
        Assert.Equal(expectedTargetPages, model.TargetPages);
        Assert.Equal(expectedTransactionID, model.TransactionID);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.NotNull(model.Warnings);
        Assert.Equal(expectedWarnings.Count, model.Warnings.Count);
        for (int i = 0; i < expectedWarnings.Count; i++)
        {
            Assert.Equal(expectedWarnings[i], model.Warnings[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SplitGetCompletionResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SplitGetCompletionResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        List<SplitCategory> expectedCategories = [new() { Name = "x", Description = "x" }];
        ApiEnum<string, SplitGetCompletionResponseDocumentInputType> expectedDocumentInputType =
            SplitGetCompletionResponseDocumentInputType.FileID;
        string expectedFileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
        string expectedProjectID = "project_id";
        string expectedStatus = "status";
        string expectedUserID = "user_id";
        string expectedVersion = "1.1.0";
        string expectedConfigurationID = "configuration_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedErrorMessage = "error_message";
        string expectedParseConfigID = "parse_config_id";
        string expectedParseTier = "parse_tier";
        SplitResultResponse expectedResult = new(
            [
                new()
                {
                    Category = "category",
                    ConfidenceCategory = "confidence_category",
                    Pages = [0],
                    Confidence = 0,
                },
            ]
        );
        SplitGetCompletionResponseSplittingStrategy expectedSplittingStrategy = new()
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            CustomInstructions = "Start a new segment at every signature page.",
            MinPagesPerSplit = 1,
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };
        string expectedTargetPages = "target_pages";
        string expectedTransactionID = "transaction_id";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<SplitGetCompletionResponseWarning> expectedWarnings =
        [
            new()
            {
                CategoryNames = ["string"],
                Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                Message = "message",
            },
        ];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedCategories.Count, deserialized.Categories.Count);
        for (int i = 0; i < expectedCategories.Count; i++)
        {
            Assert.Equal(expectedCategories[i], deserialized.Categories[i]);
        }
        Assert.Equal(expectedDocumentInputType, deserialized.DocumentInputType);
        Assert.Equal(expectedFileInput, deserialized.FileInput);
        Assert.Equal(expectedProjectID, deserialized.ProjectID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUserID, deserialized.UserID);
        Assert.Equal(expectedVersion, deserialized.Version);
        Assert.Equal(expectedConfigurationID, deserialized.ConfigurationID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedErrorMessage, deserialized.ErrorMessage);
        Assert.Equal(expectedParseConfigID, deserialized.ParseConfigID);
        Assert.Equal(expectedParseTier, deserialized.ParseTier);
        Assert.Equal(expectedResult, deserialized.Result);
        Assert.Equal(expectedSplittingStrategy, deserialized.SplittingStrategy);
        Assert.Equal(expectedTargetPages, deserialized.TargetPages);
        Assert.Equal(expectedTransactionID, deserialized.TransactionID);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.NotNull(deserialized.Warnings);
        Assert.Equal(expectedWarnings.Count, deserialized.Warnings.Count);
        for (int i = 0; i < expectedWarnings.Count; i++)
        {
            Assert.Equal(expectedWarnings[i], deserialized.Warnings[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        Assert.Null(model.SplittingStrategy);
        Assert.False(model.RawData.ContainsKey("splitting_strategy"));
        Assert.Null(model.Warnings);
        Assert.False(model.RawData.ContainsKey("warnings"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            SplittingStrategy = null,
            Warnings = null,
        };

        Assert.Null(model.SplittingStrategy);
        Assert.False(model.RawData.ContainsKey("splitting_strategy"));
        Assert.Null(model.Warnings);
        Assert.False(model.RawData.ContainsKey("warnings"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),

            // Null should be interpreted as omitted for these properties
            SplittingStrategy = null,
            Warnings = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],
        };

        Assert.Null(model.ConfigurationID);
        Assert.False(model.RawData.ContainsKey("configuration_id"));
        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ErrorMessage);
        Assert.False(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.ParseConfigID);
        Assert.False(model.RawData.ContainsKey("parse_config_id"));
        Assert.Null(model.ParseTier);
        Assert.False(model.RawData.ContainsKey("parse_tier"));
        Assert.Null(model.Result);
        Assert.False(model.RawData.ContainsKey("result"));
        Assert.Null(model.TargetPages);
        Assert.False(model.RawData.ContainsKey("target_pages"));
        Assert.Null(model.TransactionID);
        Assert.False(model.RawData.ContainsKey("transaction_id"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],

            ConfigurationID = null,
            CreatedAt = null,
            ErrorMessage = null,
            ParseConfigID = null,
            ParseTier = null,
            Result = null,
            TargetPages = null,
            TransactionID = null,
            UpdatedAt = null,
        };

        Assert.Null(model.ConfigurationID);
        Assert.True(model.RawData.ContainsKey("configuration_id"));
        Assert.Null(model.CreatedAt);
        Assert.True(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ErrorMessage);
        Assert.True(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.ParseConfigID);
        Assert.True(model.RawData.ContainsKey("parse_config_id"));
        Assert.Null(model.ParseTier);
        Assert.True(model.RawData.ContainsKey("parse_tier"));
        Assert.Null(model.Result);
        Assert.True(model.RawData.ContainsKey("result"));
        Assert.Null(model.TargetPages);
        Assert.True(model.RawData.ContainsKey("target_pages"));
        Assert.Null(model.TransactionID);
        Assert.True(model.RawData.ContainsKey("transaction_id"));
        Assert.Null(model.UpdatedAt);
        Assert.True(model.RawData.ContainsKey("updated_at"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],

            ConfigurationID = null,
            CreatedAt = null,
            ErrorMessage = null,
            ParseConfigID = null,
            ParseTier = null,
            Result = null,
            TargetPages = null,
            TransactionID = null,
            UpdatedAt = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SplitGetCompletionResponse
        {
            ID = "id",
            Categories = [new() { Name = "x", Description = "x" }],
            DocumentInputType = SplitGetCompletionResponseDocumentInputType.FileID,
            FileInput = "dfl-aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
            ProjectID = "project_id",
            Status = "status",
            UserID = "user_id",
            Version = "1.1.0",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseConfigID = "parse_config_id",
            ParseTier = "parse_tier",
            Result = new(
                [
                    new()
                    {
                        Category = "category",
                        ConfidenceCategory = "confidence_category",
                        Pages = [0],
                        Confidence = 0,
                    },
                ]
            ),
            SplittingStrategy = new()
            {
                AllowUncategorized =
                    SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
                CustomInstructions = "Start a new segment at every signature page.",
                MinPagesPerSplit = 1,
                SegmentBoundary =
                    SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
            },
            TargetPages = "target_pages",
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Warnings =
            [
                new()
                {
                    CategoryNames = ["string"],
                    Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
                    Message = "message",
                },
            ],
        };

        SplitGetCompletionResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SplitGetCompletionResponseDocumentInputTypeTest : TestBase
{
    [Theory]
    [InlineData(SplitGetCompletionResponseDocumentInputType.FileID)]
    [InlineData(SplitGetCompletionResponseDocumentInputType.ParseJobID)]
    [InlineData(SplitGetCompletionResponseDocumentInputType.Url)]
    public void Validation_Works(SplitGetCompletionResponseDocumentInputType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseDocumentInputType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseDocumentInputType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SplitGetCompletionResponseDocumentInputType.FileID)]
    [InlineData(SplitGetCompletionResponseDocumentInputType.ParseJobID)]
    [InlineData(SplitGetCompletionResponseDocumentInputType.Url)]
    public void SerializationRoundtrip_Works(SplitGetCompletionResponseDocumentInputType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseDocumentInputType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseDocumentInputType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseDocumentInputType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseDocumentInputType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SplitGetCompletionResponseSplittingStrategyTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            CustomInstructions = "Start a new segment at every signature page.",
            MinPagesPerSplit = 1,
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };

        ApiEnum<
            string,
            SplitGetCompletionResponseSplittingStrategyAllowUncategorized
        > expectedAllowUncategorized =
            SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid;
        string expectedCustomInstructions = "Start a new segment at every signature page.";
        long expectedMinPagesPerSplit = 1;
        ApiEnum<
            string,
            SplitGetCompletionResponseSplittingStrategySegmentBoundary
        > expectedSegmentBoundary =
            SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category;

        Assert.Equal(expectedAllowUncategorized, model.AllowUncategorized);
        Assert.Equal(expectedCustomInstructions, model.CustomInstructions);
        Assert.Equal(expectedMinPagesPerSplit, model.MinPagesPerSplit);
        Assert.Equal(expectedSegmentBoundary, model.SegmentBoundary);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            CustomInstructions = "Start a new segment at every signature page.",
            MinPagesPerSplit = 1,
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SplitGetCompletionResponseSplittingStrategy>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            CustomInstructions = "Start a new segment at every signature page.",
            MinPagesPerSplit = 1,
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SplitGetCompletionResponseSplittingStrategy>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<
            string,
            SplitGetCompletionResponseSplittingStrategyAllowUncategorized
        > expectedAllowUncategorized =
            SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid;
        string expectedCustomInstructions = "Start a new segment at every signature page.";
        long expectedMinPagesPerSplit = 1;
        ApiEnum<
            string,
            SplitGetCompletionResponseSplittingStrategySegmentBoundary
        > expectedSegmentBoundary =
            SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category;

        Assert.Equal(expectedAllowUncategorized, deserialized.AllowUncategorized);
        Assert.Equal(expectedCustomInstructions, deserialized.CustomInstructions);
        Assert.Equal(expectedMinPagesPerSplit, deserialized.MinPagesPerSplit);
        Assert.Equal(expectedSegmentBoundary, deserialized.SegmentBoundary);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            CustomInstructions = "Start a new segment at every signature page.",
            MinPagesPerSplit = 1,
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            CustomInstructions = "Start a new segment at every signature page.",
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };

        Assert.Null(model.AllowUncategorized);
        Assert.False(model.RawData.ContainsKey("allow_uncategorized"));
        Assert.Null(model.MinPagesPerSplit);
        Assert.False(model.RawData.ContainsKey("min_pages_per_split"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            CustomInstructions = "Start a new segment at every signature page.",
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            CustomInstructions = "Start a new segment at every signature page.",
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,

            // Null should be interpreted as omitted for these properties
            AllowUncategorized = null,
            MinPagesPerSplit = null,
        };

        Assert.Null(model.AllowUncategorized);
        Assert.False(model.RawData.ContainsKey("allow_uncategorized"));
        Assert.Null(model.MinPagesPerSplit);
        Assert.False(model.RawData.ContainsKey("min_pages_per_split"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            CustomInstructions = "Start a new segment at every signature page.",
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,

            // Null should be interpreted as omitted for these properties
            AllowUncategorized = null,
            MinPagesPerSplit = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            MinPagesPerSplit = 1,
        };

        Assert.Null(model.CustomInstructions);
        Assert.False(model.RawData.ContainsKey("custom_instructions"));
        Assert.Null(model.SegmentBoundary);
        Assert.False(model.RawData.ContainsKey("segment_boundary"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            MinPagesPerSplit = 1,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            MinPagesPerSplit = 1,

            CustomInstructions = null,
            SegmentBoundary = null,
        };

        Assert.Null(model.CustomInstructions);
        Assert.True(model.RawData.ContainsKey("custom_instructions"));
        Assert.Null(model.SegmentBoundary);
        Assert.True(model.RawData.ContainsKey("segment_boundary"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            MinPagesPerSplit = 1,

            CustomInstructions = null,
            SegmentBoundary = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SplitGetCompletionResponseSplittingStrategy
        {
            AllowUncategorized =
                SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid,
            CustomInstructions = "Start a new segment at every signature page.",
            MinPagesPerSplit = 1,
            SegmentBoundary = SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category,
        };

        SplitGetCompletionResponseSplittingStrategy copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SplitGetCompletionResponseSplittingStrategyAllowUncategorizedTest : TestBase
{
    [Theory]
    [InlineData(SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid)]
    [InlineData(SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Include)]
    [InlineData(SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Omit)]
    public void Validation_Works(
        SplitGetCompletionResponseSplittingStrategyAllowUncategorized rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseSplittingStrategyAllowUncategorized> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategyAllowUncategorized>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Forbid)]
    [InlineData(SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Include)]
    [InlineData(SplitGetCompletionResponseSplittingStrategyAllowUncategorized.Omit)]
    public void SerializationRoundtrip_Works(
        SplitGetCompletionResponseSplittingStrategyAllowUncategorized rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseSplittingStrategyAllowUncategorized> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategyAllowUncategorized>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategyAllowUncategorized>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategyAllowUncategorized>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SplitGetCompletionResponseSplittingStrategySegmentBoundaryTest : TestBase
{
    [Theory]
    [InlineData(SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category)]
    [InlineData(SplitGetCompletionResponseSplittingStrategySegmentBoundary.Document)]
    public void Validation_Works(
        SplitGetCompletionResponseSplittingStrategySegmentBoundary rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseSplittingStrategySegmentBoundary> value =
            rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategySegmentBoundary>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SplitGetCompletionResponseSplittingStrategySegmentBoundary.Category)]
    [InlineData(SplitGetCompletionResponseSplittingStrategySegmentBoundary.Document)]
    public void SerializationRoundtrip_Works(
        SplitGetCompletionResponseSplittingStrategySegmentBoundary rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseSplittingStrategySegmentBoundary> value =
            rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategySegmentBoundary>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategySegmentBoundary>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseSplittingStrategySegmentBoundary>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class SplitGetCompletionResponseWarningTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SplitGetCompletionResponseWarning
        {
            CategoryNames = ["string"],
            Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
            Message = "message",
        };

        List<string> expectedCategoryNames = ["string"];
        ApiEnum<string, SplitGetCompletionResponseWarningCode> expectedCode =
            SplitGetCompletionResponseWarningCode.CatchAllCategory;
        string expectedMessage = "message";

        Assert.Equal(expectedCategoryNames.Count, model.CategoryNames.Count);
        for (int i = 0; i < expectedCategoryNames.Count; i++)
        {
            Assert.Equal(expectedCategoryNames[i], model.CategoryNames[i]);
        }
        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedMessage, model.Message);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SplitGetCompletionResponseWarning
        {
            CategoryNames = ["string"],
            Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
            Message = "message",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SplitGetCompletionResponseWarning>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SplitGetCompletionResponseWarning
        {
            CategoryNames = ["string"],
            Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
            Message = "message",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SplitGetCompletionResponseWarning>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<string> expectedCategoryNames = ["string"];
        ApiEnum<string, SplitGetCompletionResponseWarningCode> expectedCode =
            SplitGetCompletionResponseWarningCode.CatchAllCategory;
        string expectedMessage = "message";

        Assert.Equal(expectedCategoryNames.Count, deserialized.CategoryNames.Count);
        for (int i = 0; i < expectedCategoryNames.Count; i++)
        {
            Assert.Equal(expectedCategoryNames[i], deserialized.CategoryNames[i]);
        }
        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedMessage, deserialized.Message);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SplitGetCompletionResponseWarning
        {
            CategoryNames = ["string"],
            Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
            Message = "message",
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SplitGetCompletionResponseWarning
        {
            CategoryNames = ["string"],
            Code = SplitGetCompletionResponseWarningCode.CatchAllCategory,
            Message = "message",
        };

        SplitGetCompletionResponseWarning copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class SplitGetCompletionResponseWarningCodeTest : TestBase
{
    [Theory]
    [InlineData(SplitGetCompletionResponseWarningCode.CatchAllCategory)]
    [InlineData(SplitGetCompletionResponseWarningCode.MissingDescription)]
    [InlineData(SplitGetCompletionResponseWarningCode.NearDuplicateDescription)]
    [InlineData(SplitGetCompletionResponseWarningCode.NearDuplicateName)]
    public void Validation_Works(SplitGetCompletionResponseWarningCode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseWarningCode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseWarningCode>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(SplitGetCompletionResponseWarningCode.CatchAllCategory)]
    [InlineData(SplitGetCompletionResponseWarningCode.MissingDescription)]
    [InlineData(SplitGetCompletionResponseWarningCode.NearDuplicateDescription)]
    [InlineData(SplitGetCompletionResponseWarningCode.NearDuplicateName)]
    public void SerializationRoundtrip_Works(SplitGetCompletionResponseWarningCode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, SplitGetCompletionResponseWarningCode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseWarningCode>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseWarningCode>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, SplitGetCompletionResponseWarningCode>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
