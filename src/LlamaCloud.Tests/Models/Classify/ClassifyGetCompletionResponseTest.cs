using System;
using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Classify;

namespace LlamaCloud.Tests.Models.Classify;

public class ClassifyGetCompletionResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],
        };

        string expectedID = "id";
        ClassifyConfiguration expectedConfiguration = new()
        {
            Rules =
            [
                new()
                {
                    Description = "contains invoice number, line items, and total amount",
                    Type = "invoice",
                },
            ],
            AllowNoMatch = AllowNoMatch.Forbid,
            DisableCache = true,
            Mode = Mode.Fast,
            ParsingConfiguration = new()
            {
                Lang = "en",
                MaxPages = 10,
                TargetPages = "1,3,5-7",
            },
            Version = "latest",
        };
        ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType> expectedDocumentInputType =
            ClassifyGetCompletionResponseDocumentInputType.FileID;
        string expectedFileInput = "file_input";
        string expectedProjectID = "project_id";
        ApiEnum<string, ClassifyGetCompletionResponseStatus> expectedStatus =
            ClassifyGetCompletionResponseStatus.Cancelled;
        string expectedUserID = "user_id";
        string expectedConfigurationID = "configuration_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedErrorMessage = "error_message";
        string expectedParseJobID = "parse_job_id";
        ClassifyResult expectedResult = new()
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
            Truncated = true,
        };
        string expectedTransactionID = "transaction_id";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ClassifyGetCompletionResponseUsage expectedUsage = new()
        {
            ClassifyCredits = 3,
            Credits = 30,
            ParseCredits = 3,
        };
        List<ClassifyGetCompletionResponseWarning> expectedWarnings =
        [
            new()
            {
                Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                Message = "message",
                RuleTypes = ["string"],
            },
        ];

        Assert.Equal(expectedID, model.ID);
        Assert.Equal(expectedConfiguration, model.Configuration);
        Assert.Equal(expectedDocumentInputType, model.DocumentInputType);
        Assert.Equal(expectedFileInput, model.FileInput);
        Assert.Equal(expectedProjectID, model.ProjectID);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedUserID, model.UserID);
        Assert.Equal(expectedConfigurationID, model.ConfigurationID);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedErrorMessage, model.ErrorMessage);
        Assert.Equal(expectedParseJobID, model.ParseJobID);
        Assert.Equal(expectedResult, model.Result);
        Assert.Equal(expectedTransactionID, model.TransactionID);
        Assert.Equal(expectedUpdatedAt, model.UpdatedAt);
        Assert.Equal(expectedUsage, model.Usage);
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
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyGetCompletionResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyGetCompletionResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedID = "id";
        ClassifyConfiguration expectedConfiguration = new()
        {
            Rules =
            [
                new()
                {
                    Description = "contains invoice number, line items, and total amount",
                    Type = "invoice",
                },
            ],
            AllowNoMatch = AllowNoMatch.Forbid,
            DisableCache = true,
            Mode = Mode.Fast,
            ParsingConfiguration = new()
            {
                Lang = "en",
                MaxPages = 10,
                TargetPages = "1,3,5-7",
            },
            Version = "latest",
        };
        ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType> expectedDocumentInputType =
            ClassifyGetCompletionResponseDocumentInputType.FileID;
        string expectedFileInput = "file_input";
        string expectedProjectID = "project_id";
        ApiEnum<string, ClassifyGetCompletionResponseStatus> expectedStatus =
            ClassifyGetCompletionResponseStatus.Cancelled;
        string expectedUserID = "user_id";
        string expectedConfigurationID = "configuration_id";
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedErrorMessage = "error_message";
        string expectedParseJobID = "parse_job_id";
        ClassifyResult expectedResult = new()
        {
            Confidence = 0,
            Reasoning = "reasoning",
            Type = "type",
            Truncated = true,
        };
        string expectedTransactionID = "transaction_id";
        DateTimeOffset expectedUpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ClassifyGetCompletionResponseUsage expectedUsage = new()
        {
            ClassifyCredits = 3,
            Credits = 30,
            ParseCredits = 3,
        };
        List<ClassifyGetCompletionResponseWarning> expectedWarnings =
        [
            new()
            {
                Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                Message = "message",
                RuleTypes = ["string"],
            },
        ];

        Assert.Equal(expectedID, deserialized.ID);
        Assert.Equal(expectedConfiguration, deserialized.Configuration);
        Assert.Equal(expectedDocumentInputType, deserialized.DocumentInputType);
        Assert.Equal(expectedFileInput, deserialized.FileInput);
        Assert.Equal(expectedProjectID, deserialized.ProjectID);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedUserID, deserialized.UserID);
        Assert.Equal(expectedConfigurationID, deserialized.ConfigurationID);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedErrorMessage, deserialized.ErrorMessage);
        Assert.Equal(expectedParseJobID, deserialized.ParseJobID);
        Assert.Equal(expectedResult, deserialized.Result);
        Assert.Equal(expectedTransactionID, deserialized.TransactionID);
        Assert.Equal(expectedUpdatedAt, deserialized.UpdatedAt);
        Assert.Equal(expectedUsage, deserialized.Usage);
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
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },
        };

        Assert.Null(model.Warnings);
        Assert.False(model.RawData.ContainsKey("warnings"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },

            // Null should be interpreted as omitted for these properties
            Warnings = null,
        };

        Assert.Null(model.Warnings);
        Assert.False(model.RawData.ContainsKey("warnings"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },

            // Null should be interpreted as omitted for these properties
            Warnings = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],
        };

        Assert.Null(model.ConfigurationID);
        Assert.False(model.RawData.ContainsKey("configuration_id"));
        Assert.Null(model.CreatedAt);
        Assert.False(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ErrorMessage);
        Assert.False(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.ParseJobID);
        Assert.False(model.RawData.ContainsKey("parse_job_id"));
        Assert.Null(model.Result);
        Assert.False(model.RawData.ContainsKey("result"));
        Assert.Null(model.TransactionID);
        Assert.False(model.RawData.ContainsKey("transaction_id"));
        Assert.Null(model.UpdatedAt);
        Assert.False(model.RawData.ContainsKey("updated_at"));
        Assert.Null(model.Usage);
        Assert.False(model.RawData.ContainsKey("usage"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],

            ConfigurationID = null,
            CreatedAt = null,
            ErrorMessage = null,
            ParseJobID = null,
            Result = null,
            TransactionID = null,
            UpdatedAt = null,
            Usage = null,
        };

        Assert.Null(model.ConfigurationID);
        Assert.True(model.RawData.ContainsKey("configuration_id"));
        Assert.Null(model.CreatedAt);
        Assert.True(model.RawData.ContainsKey("created_at"));
        Assert.Null(model.ErrorMessage);
        Assert.True(model.RawData.ContainsKey("error_message"));
        Assert.Null(model.ParseJobID);
        Assert.True(model.RawData.ContainsKey("parse_job_id"));
        Assert.Null(model.Result);
        Assert.True(model.RawData.ContainsKey("result"));
        Assert.Null(model.TransactionID);
        Assert.True(model.RawData.ContainsKey("transaction_id"));
        Assert.Null(model.UpdatedAt);
        Assert.True(model.RawData.ContainsKey("updated_at"));
        Assert.Null(model.Usage);
        Assert.True(model.RawData.ContainsKey("usage"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],

            ConfigurationID = null,
            CreatedAt = null,
            ErrorMessage = null,
            ParseJobID = null,
            Result = null,
            TransactionID = null,
            UpdatedAt = null,
            Usage = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ClassifyGetCompletionResponse
        {
            ID = "id",
            Configuration = new()
            {
                Rules =
                [
                    new()
                    {
                        Description = "contains invoice number, line items, and total amount",
                        Type = "invoice",
                    },
                ],
                AllowNoMatch = AllowNoMatch.Forbid,
                DisableCache = true,
                Mode = Mode.Fast,
                ParsingConfiguration = new()
                {
                    Lang = "en",
                    MaxPages = 10,
                    TargetPages = "1,3,5-7",
                },
                Version = "latest",
            },
            DocumentInputType = ClassifyGetCompletionResponseDocumentInputType.FileID,
            FileInput = "file_input",
            ProjectID = "project_id",
            Status = ClassifyGetCompletionResponseStatus.Cancelled,
            UserID = "user_id",
            ConfigurationID = "configuration_id",
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            ErrorMessage = "error_message",
            ParseJobID = "parse_job_id",
            Result = new()
            {
                Confidence = 0,
                Reasoning = "reasoning",
                Type = "type",
                Truncated = true,
            },
            TransactionID = "transaction_id",
            UpdatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Usage = new()
            {
                ClassifyCredits = 3,
                Credits = 30,
                ParseCredits = 3,
            },
            Warnings =
            [
                new()
                {
                    Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
                    Message = "message",
                    RuleTypes = ["string"],
                },
            ],
        };

        ClassifyGetCompletionResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ClassifyGetCompletionResponseDocumentInputTypeTest : TestBase
{
    [Theory]
    [InlineData(ClassifyGetCompletionResponseDocumentInputType.FileID)]
    [InlineData(ClassifyGetCompletionResponseDocumentInputType.ParseJobID)]
    [InlineData(ClassifyGetCompletionResponseDocumentInputType.Url)]
    public void Validation_Works(ClassifyGetCompletionResponseDocumentInputType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ClassifyGetCompletionResponseDocumentInputType.FileID)]
    [InlineData(ClassifyGetCompletionResponseDocumentInputType.ParseJobID)]
    [InlineData(ClassifyGetCompletionResponseDocumentInputType.Url)]
    public void SerializationRoundtrip_Works(
        ClassifyGetCompletionResponseDocumentInputType rawValue
    )
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseDocumentInputType>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ClassifyGetCompletionResponseStatusTest : TestBase
{
    [Theory]
    [InlineData(ClassifyGetCompletionResponseStatus.Cancelled)]
    [InlineData(ClassifyGetCompletionResponseStatus.Completed)]
    [InlineData(ClassifyGetCompletionResponseStatus.Failed)]
    [InlineData(ClassifyGetCompletionResponseStatus.Pending)]
    [InlineData(ClassifyGetCompletionResponseStatus.Running)]
    public void Validation_Works(ClassifyGetCompletionResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ClassifyGetCompletionResponseStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ClassifyGetCompletionResponseStatus.Cancelled)]
    [InlineData(ClassifyGetCompletionResponseStatus.Completed)]
    [InlineData(ClassifyGetCompletionResponseStatus.Failed)]
    [InlineData(ClassifyGetCompletionResponseStatus.Pending)]
    [InlineData(ClassifyGetCompletionResponseStatus.Running)]
    public void SerializationRoundtrip_Works(ClassifyGetCompletionResponseStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ClassifyGetCompletionResponseStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseStatus>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseStatus>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}

public class ClassifyGetCompletionResponseUsageTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage
        {
            ClassifyCredits = 3,
            Credits = 30,
            ParseCredits = 3,
        };

        double expectedClassifyCredits = 3;
        double expectedCredits = 30;
        double expectedParseCredits = 3;

        Assert.Equal(expectedClassifyCredits, model.ClassifyCredits);
        Assert.Equal(expectedCredits, model.Credits);
        Assert.Equal(expectedParseCredits, model.ParseCredits);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage
        {
            ClassifyCredits = 3,
            Credits = 30,
            ParseCredits = 3,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyGetCompletionResponseUsage>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage
        {
            ClassifyCredits = 3,
            Credits = 30,
            ParseCredits = 3,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyGetCompletionResponseUsage>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        double expectedClassifyCredits = 3;
        double expectedCredits = 30;
        double expectedParseCredits = 3;

        Assert.Equal(expectedClassifyCredits, deserialized.ClassifyCredits);
        Assert.Equal(expectedCredits, deserialized.Credits);
        Assert.Equal(expectedParseCredits, deserialized.ParseCredits);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage
        {
            ClassifyCredits = 3,
            Credits = 30,
            ParseCredits = 3,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage { };

        Assert.Null(model.ClassifyCredits);
        Assert.False(model.RawData.ContainsKey("classify_credits"));
        Assert.Null(model.Credits);
        Assert.False(model.RawData.ContainsKey("credits"));
        Assert.Null(model.ParseCredits);
        Assert.False(model.RawData.ContainsKey("parse_credits"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage { };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage
        {
            ClassifyCredits = null,
            Credits = null,
            ParseCredits = null,
        };

        Assert.Null(model.ClassifyCredits);
        Assert.True(model.RawData.ContainsKey("classify_credits"));
        Assert.Null(model.Credits);
        Assert.True(model.RawData.ContainsKey("credits"));
        Assert.Null(model.ParseCredits);
        Assert.True(model.RawData.ContainsKey("parse_credits"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage
        {
            ClassifyCredits = null,
            Credits = null,
            ParseCredits = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ClassifyGetCompletionResponseUsage
        {
            ClassifyCredits = 3,
            Credits = 30,
            ParseCredits = 3,
        };

        ClassifyGetCompletionResponseUsage copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ClassifyGetCompletionResponseWarningTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ClassifyGetCompletionResponseWarning
        {
            Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
            Message = "message",
            RuleTypes = ["string"],
        };

        ApiEnum<string, ClassifyGetCompletionResponseWarningCode> expectedCode =
            ClassifyGetCompletionResponseWarningCode.CatchAllRule;
        string expectedMessage = "message";
        List<string> expectedRuleTypes = ["string"];

        Assert.Equal(expectedCode, model.Code);
        Assert.Equal(expectedMessage, model.Message);
        Assert.Equal(expectedRuleTypes.Count, model.RuleTypes.Count);
        for (int i = 0; i < expectedRuleTypes.Count; i++)
        {
            Assert.Equal(expectedRuleTypes[i], model.RuleTypes[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ClassifyGetCompletionResponseWarning
        {
            Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
            Message = "message",
            RuleTypes = ["string"],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyGetCompletionResponseWarning>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ClassifyGetCompletionResponseWarning
        {
            Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
            Message = "message",
            RuleTypes = ["string"],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ClassifyGetCompletionResponseWarning>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        ApiEnum<string, ClassifyGetCompletionResponseWarningCode> expectedCode =
            ClassifyGetCompletionResponseWarningCode.CatchAllRule;
        string expectedMessage = "message";
        List<string> expectedRuleTypes = ["string"];

        Assert.Equal(expectedCode, deserialized.Code);
        Assert.Equal(expectedMessage, deserialized.Message);
        Assert.Equal(expectedRuleTypes.Count, deserialized.RuleTypes.Count);
        for (int i = 0; i < expectedRuleTypes.Count; i++)
        {
            Assert.Equal(expectedRuleTypes[i], deserialized.RuleTypes[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ClassifyGetCompletionResponseWarning
        {
            Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
            Message = "message",
            RuleTypes = ["string"],
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ClassifyGetCompletionResponseWarning
        {
            Code = ClassifyGetCompletionResponseWarningCode.CatchAllRule,
            Message = "message",
            RuleTypes = ["string"],
        };

        ClassifyGetCompletionResponseWarning copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ClassifyGetCompletionResponseWarningCodeTest : TestBase
{
    [Theory]
    [InlineData(ClassifyGetCompletionResponseWarningCode.CatchAllRule)]
    [InlineData(ClassifyGetCompletionResponseWarningCode.NearDuplicateDescription)]
    [InlineData(ClassifyGetCompletionResponseWarningCode.NearDuplicateType)]
    public void Validation_Works(ClassifyGetCompletionResponseWarningCode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ClassifyGetCompletionResponseWarningCode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseWarningCode>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ClassifyGetCompletionResponseWarningCode.CatchAllRule)]
    [InlineData(ClassifyGetCompletionResponseWarningCode.NearDuplicateDescription)]
    [InlineData(ClassifyGetCompletionResponseWarningCode.NearDuplicateType)]
    public void SerializationRoundtrip_Works(ClassifyGetCompletionResponseWarningCode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ClassifyGetCompletionResponseWarningCode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseWarningCode>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseWarningCode>
        >(JsonSerializer.SerializeToElement("invalid value"), ModelBase.SerializerOptions);
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<
            ApiEnum<string, ClassifyGetCompletionResponseWarningCode>
        >(json, ModelBase.SerializerOptions);

        Assert.Equal(value, deserialized);
    }
}
