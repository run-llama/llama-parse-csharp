using System.Collections.Generic;
using System.Text.Json;
using LlamaCloud.Core;
using LlamaCloud.Exceptions;
using LlamaCloud.Models.Parsing;

namespace LlamaCloud.Tests.Models.Parsing;

public class TableItemTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],
            Type = TableItemType.Table,
        };

        string expectedCsv = "csv";
        string expectedHtml = "html";
        string expectedMd = "md";
        List<List<TableItemRow?>> expectedRows =
        [
            ["string"],
        ];
        List<BBox> expectedBbox =
        [
            new()
            {
                H = 0,
                W = 0,
                X = 0,
                Y = 0,
                Confidence = 0,
                EndIndex = 0,
                ImageFilename = "image_filename",
                Label = "label",
                R = 0,
                StartIndex = 0,
            },
        ];
        List<CellStyle> expectedCellStyles =
        [
            new()
            {
                Cell = "cell",
                BackgroundColor = "background_color",
                Bold = true,
                Color = "color",
                Italic = true,
                Runs =
                [
                    new()
                    {
                        Text = "text",
                        Bold = true,
                        Color = "color",
                        Italic = true,
                        Strikethrough = true,
                        Underline = true,
                    },
                ],
                Strikethrough = true,
                Underline = true,
            },
        ];
        string expectedDescription = "description";
        List<long> expectedMergedFromPages = [0];
        long expectedMergedIntoPage = 0;
        List<ParseConcern> expectedParseConcerns = [new() { Details = "details", Type = "type" }];
        ApiEnum<string, TableItemType> expectedType = TableItemType.Table;

        Assert.Equal(expectedCsv, model.Csv);
        Assert.Equal(expectedHtml, model.Html);
        Assert.Equal(expectedMd, model.Md);
        Assert.Equal(expectedRows.Count, model.Rows.Count);
        for (int i = 0; i < expectedRows.Count; i++)
        {
            Assert.Equal(expectedRows[i].Count, model.Rows[i].Count);
            for (int i1 = 0; i1 < expectedRows[i].Count; i1++)
            {
                Assert.Equal(expectedRows[i][i1], model.Rows[i][i1]);
            }
        }
        Assert.NotNull(model.Bbox);
        Assert.Equal(expectedBbox.Count, model.Bbox.Count);
        for (int i = 0; i < expectedBbox.Count; i++)
        {
            Assert.Equal(expectedBbox[i], model.Bbox[i]);
        }
        Assert.NotNull(model.CellStyles);
        Assert.Equal(expectedCellStyles.Count, model.CellStyles.Count);
        for (int i = 0; i < expectedCellStyles.Count; i++)
        {
            Assert.Equal(expectedCellStyles[i], model.CellStyles[i]);
        }
        Assert.Equal(expectedDescription, model.Description);
        Assert.NotNull(model.MergedFromPages);
        Assert.Equal(expectedMergedFromPages.Count, model.MergedFromPages.Count);
        for (int i = 0; i < expectedMergedFromPages.Count; i++)
        {
            Assert.Equal(expectedMergedFromPages[i], model.MergedFromPages[i]);
        }
        Assert.Equal(expectedMergedIntoPage, model.MergedIntoPage);
        Assert.NotNull(model.ParseConcerns);
        Assert.Equal(expectedParseConcerns.Count, model.ParseConcerns.Count);
        for (int i = 0; i < expectedParseConcerns.Count; i++)
        {
            Assert.Equal(expectedParseConcerns[i], model.ParseConcerns[i]);
        }
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],
            Type = TableItemType.Table,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TableItem>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],
            Type = TableItemType.Table,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TableItem>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCsv = "csv";
        string expectedHtml = "html";
        string expectedMd = "md";
        List<List<TableItemRow?>> expectedRows =
        [
            ["string"],
        ];
        List<BBox> expectedBbox =
        [
            new()
            {
                H = 0,
                W = 0,
                X = 0,
                Y = 0,
                Confidence = 0,
                EndIndex = 0,
                ImageFilename = "image_filename",
                Label = "label",
                R = 0,
                StartIndex = 0,
            },
        ];
        List<CellStyle> expectedCellStyles =
        [
            new()
            {
                Cell = "cell",
                BackgroundColor = "background_color",
                Bold = true,
                Color = "color",
                Italic = true,
                Runs =
                [
                    new()
                    {
                        Text = "text",
                        Bold = true,
                        Color = "color",
                        Italic = true,
                        Strikethrough = true,
                        Underline = true,
                    },
                ],
                Strikethrough = true,
                Underline = true,
            },
        ];
        string expectedDescription = "description";
        List<long> expectedMergedFromPages = [0];
        long expectedMergedIntoPage = 0;
        List<ParseConcern> expectedParseConcerns = [new() { Details = "details", Type = "type" }];
        ApiEnum<string, TableItemType> expectedType = TableItemType.Table;

        Assert.Equal(expectedCsv, deserialized.Csv);
        Assert.Equal(expectedHtml, deserialized.Html);
        Assert.Equal(expectedMd, deserialized.Md);
        Assert.Equal(expectedRows.Count, deserialized.Rows.Count);
        for (int i = 0; i < expectedRows.Count; i++)
        {
            Assert.Equal(expectedRows[i].Count, deserialized.Rows[i].Count);
            for (int i1 = 0; i1 < expectedRows[i].Count; i1++)
            {
                Assert.Equal(expectedRows[i][i1], deserialized.Rows[i][i1]);
            }
        }
        Assert.NotNull(deserialized.Bbox);
        Assert.Equal(expectedBbox.Count, deserialized.Bbox.Count);
        for (int i = 0; i < expectedBbox.Count; i++)
        {
            Assert.Equal(expectedBbox[i], deserialized.Bbox[i]);
        }
        Assert.NotNull(deserialized.CellStyles);
        Assert.Equal(expectedCellStyles.Count, deserialized.CellStyles.Count);
        for (int i = 0; i < expectedCellStyles.Count; i++)
        {
            Assert.Equal(expectedCellStyles[i], deserialized.CellStyles[i]);
        }
        Assert.Equal(expectedDescription, deserialized.Description);
        Assert.NotNull(deserialized.MergedFromPages);
        Assert.Equal(expectedMergedFromPages.Count, deserialized.MergedFromPages.Count);
        for (int i = 0; i < expectedMergedFromPages.Count; i++)
        {
            Assert.Equal(expectedMergedFromPages[i], deserialized.MergedFromPages[i]);
        }
        Assert.Equal(expectedMergedIntoPage, deserialized.MergedIntoPage);
        Assert.NotNull(deserialized.ParseConcerns);
        Assert.Equal(expectedParseConcerns.Count, deserialized.ParseConcerns.Count);
        for (int i = 0; i < expectedParseConcerns.Count; i++)
        {
            Assert.Equal(expectedParseConcerns[i], deserialized.ParseConcerns[i]);
        }
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],
            Type = TableItemType.Table,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],

            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        Assert.Null(model.Type);
        Assert.False(model.RawData.ContainsKey("type"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],

            // Null should be interpreted as omitted for these properties
            Type = null,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Type = TableItemType.Table,
        };

        Assert.Null(model.Bbox);
        Assert.False(model.RawData.ContainsKey("bbox"));
        Assert.Null(model.CellStyles);
        Assert.False(model.RawData.ContainsKey("cell_styles"));
        Assert.Null(model.Description);
        Assert.False(model.RawData.ContainsKey("description"));
        Assert.Null(model.MergedFromPages);
        Assert.False(model.RawData.ContainsKey("merged_from_pages"));
        Assert.Null(model.MergedIntoPage);
        Assert.False(model.RawData.ContainsKey("merged_into_page"));
        Assert.Null(model.ParseConcerns);
        Assert.False(model.RawData.ContainsKey("parse_concerns"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Type = TableItemType.Table,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Type = TableItemType.Table,

            Bbox = null,
            CellStyles = null,
            Description = null,
            MergedFromPages = null,
            MergedIntoPage = null,
            ParseConcerns = null,
        };

        Assert.Null(model.Bbox);
        Assert.True(model.RawData.ContainsKey("bbox"));
        Assert.Null(model.CellStyles);
        Assert.True(model.RawData.ContainsKey("cell_styles"));
        Assert.Null(model.Description);
        Assert.True(model.RawData.ContainsKey("description"));
        Assert.Null(model.MergedFromPages);
        Assert.True(model.RawData.ContainsKey("merged_from_pages"));
        Assert.Null(model.MergedIntoPage);
        Assert.True(model.RawData.ContainsKey("merged_into_page"));
        Assert.Null(model.ParseConcerns);
        Assert.True(model.RawData.ContainsKey("parse_concerns"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Type = TableItemType.Table,

            Bbox = null,
            CellStyles = null,
            Description = null,
            MergedFromPages = null,
            MergedIntoPage = null,
            ParseConcerns = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new TableItem
        {
            Csv = "csv",
            Html = "html",
            Md = "md",
            Rows =
            [
                ["string"],
            ],
            Bbox =
            [
                new()
                {
                    H = 0,
                    W = 0,
                    X = 0,
                    Y = 0,
                    Confidence = 0,
                    EndIndex = 0,
                    ImageFilename = "image_filename",
                    Label = "label",
                    R = 0,
                    StartIndex = 0,
                },
            ],
            CellStyles =
            [
                new()
                {
                    Cell = "cell",
                    BackgroundColor = "background_color",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Runs =
                    [
                        new()
                        {
                            Text = "text",
                            Bold = true,
                            Color = "color",
                            Italic = true,
                            Strikethrough = true,
                            Underline = true,
                        },
                    ],
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Description = "description",
            MergedFromPages = [0],
            MergedIntoPage = 0,
            ParseConcerns = [new() { Details = "details", Type = "type" }],
            Type = TableItemType.Table,
        };

        TableItem copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TableItemRowTest : TestBase
{
    [Fact]
    public void StringValidationWorks()
    {
        TableItemRow value = "string";
        value.Validate();
    }

    [Fact]
    public void DoubleValidationWorks()
    {
        TableItemRow value = 0;
        value.Validate();
    }

    [Fact]
    public void StringSerializationRoundtripWorks()
    {
        TableItemRow value = "string";
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TableItemRow>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void DoubleSerializationRoundtripWorks()
    {
        TableItemRow value = 0;
        string element = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<TableItemRow>(
            element,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class CellStyleTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new CellStyle
        {
            Cell = "cell",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Italic = true,
            Runs =
            [
                new()
                {
                    Text = "text",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Strikethrough = true,
            Underline = true,
        };

        string expectedCell = "cell";
        string expectedBackgroundColor = "background_color";
        bool expectedBold = true;
        string expectedColor = "color";
        bool expectedItalic = true;
        List<Run> expectedRuns =
        [
            new()
            {
                Text = "text",
                Bold = true,
                Color = "color",
                Italic = true,
                Strikethrough = true,
                Underline = true,
            },
        ];
        bool expectedStrikethrough = true;
        bool expectedUnderline = true;

        Assert.Equal(expectedCell, model.Cell);
        Assert.Equal(expectedBackgroundColor, model.BackgroundColor);
        Assert.Equal(expectedBold, model.Bold);
        Assert.Equal(expectedColor, model.Color);
        Assert.Equal(expectedItalic, model.Italic);
        Assert.NotNull(model.Runs);
        Assert.Equal(expectedRuns.Count, model.Runs.Count);
        for (int i = 0; i < expectedRuns.Count; i++)
        {
            Assert.Equal(expectedRuns[i], model.Runs[i]);
        }
        Assert.Equal(expectedStrikethrough, model.Strikethrough);
        Assert.Equal(expectedUnderline, model.Underline);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new CellStyle
        {
            Cell = "cell",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Italic = true,
            Runs =
            [
                new()
                {
                    Text = "text",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Strikethrough = true,
            Underline = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CellStyle>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new CellStyle
        {
            Cell = "cell",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Italic = true,
            Runs =
            [
                new()
                {
                    Text = "text",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Strikethrough = true,
            Underline = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<CellStyle>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedCell = "cell";
        string expectedBackgroundColor = "background_color";
        bool expectedBold = true;
        string expectedColor = "color";
        bool expectedItalic = true;
        List<Run> expectedRuns =
        [
            new()
            {
                Text = "text",
                Bold = true,
                Color = "color",
                Italic = true,
                Strikethrough = true,
                Underline = true,
            },
        ];
        bool expectedStrikethrough = true;
        bool expectedUnderline = true;

        Assert.Equal(expectedCell, deserialized.Cell);
        Assert.Equal(expectedBackgroundColor, deserialized.BackgroundColor);
        Assert.Equal(expectedBold, deserialized.Bold);
        Assert.Equal(expectedColor, deserialized.Color);
        Assert.Equal(expectedItalic, deserialized.Italic);
        Assert.NotNull(deserialized.Runs);
        Assert.Equal(expectedRuns.Count, deserialized.Runs.Count);
        for (int i = 0; i < expectedRuns.Count; i++)
        {
            Assert.Equal(expectedRuns[i], deserialized.Runs[i]);
        }
        Assert.Equal(expectedStrikethrough, deserialized.Strikethrough);
        Assert.Equal(expectedUnderline, deserialized.Underline);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new CellStyle
        {
            Cell = "cell",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Italic = true,
            Runs =
            [
                new()
                {
                    Text = "text",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Strikethrough = true,
            Underline = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new CellStyle { Cell = "cell" };

        Assert.Null(model.BackgroundColor);
        Assert.False(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.Bold);
        Assert.False(model.RawData.ContainsKey("bold"));
        Assert.Null(model.Color);
        Assert.False(model.RawData.ContainsKey("color"));
        Assert.Null(model.Italic);
        Assert.False(model.RawData.ContainsKey("italic"));
        Assert.Null(model.Runs);
        Assert.False(model.RawData.ContainsKey("runs"));
        Assert.Null(model.Strikethrough);
        Assert.False(model.RawData.ContainsKey("strikethrough"));
        Assert.Null(model.Underline);
        Assert.False(model.RawData.ContainsKey("underline"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new CellStyle { Cell = "cell" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new CellStyle
        {
            Cell = "cell",

            BackgroundColor = null,
            Bold = null,
            Color = null,
            Italic = null,
            Runs = null,
            Strikethrough = null,
            Underline = null,
        };

        Assert.Null(model.BackgroundColor);
        Assert.True(model.RawData.ContainsKey("background_color"));
        Assert.Null(model.Bold);
        Assert.True(model.RawData.ContainsKey("bold"));
        Assert.Null(model.Color);
        Assert.True(model.RawData.ContainsKey("color"));
        Assert.Null(model.Italic);
        Assert.True(model.RawData.ContainsKey("italic"));
        Assert.Null(model.Runs);
        Assert.True(model.RawData.ContainsKey("runs"));
        Assert.Null(model.Strikethrough);
        Assert.True(model.RawData.ContainsKey("strikethrough"));
        Assert.Null(model.Underline);
        Assert.True(model.RawData.ContainsKey("underline"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new CellStyle
        {
            Cell = "cell",

            BackgroundColor = null,
            Bold = null,
            Color = null,
            Italic = null,
            Runs = null,
            Strikethrough = null,
            Underline = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new CellStyle
        {
            Cell = "cell",
            BackgroundColor = "background_color",
            Bold = true,
            Color = "color",
            Italic = true,
            Runs =
            [
                new()
                {
                    Text = "text",
                    Bold = true,
                    Color = "color",
                    Italic = true,
                    Strikethrough = true,
                    Underline = true,
                },
            ],
            Strikethrough = true,
            Underline = true,
        };

        CellStyle copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class RunTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Run
        {
            Text = "text",
            Bold = true,
            Color = "color",
            Italic = true,
            Strikethrough = true,
            Underline = true,
        };

        string expectedText = "text";
        bool expectedBold = true;
        string expectedColor = "color";
        bool expectedItalic = true;
        bool expectedStrikethrough = true;
        bool expectedUnderline = true;

        Assert.Equal(expectedText, model.Text);
        Assert.Equal(expectedBold, model.Bold);
        Assert.Equal(expectedColor, model.Color);
        Assert.Equal(expectedItalic, model.Italic);
        Assert.Equal(expectedStrikethrough, model.Strikethrough);
        Assert.Equal(expectedUnderline, model.Underline);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Run
        {
            Text = "text",
            Bold = true,
            Color = "color",
            Italic = true,
            Strikethrough = true,
            Underline = true,
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Run>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Run
        {
            Text = "text",
            Bold = true,
            Color = "color",
            Italic = true,
            Strikethrough = true,
            Underline = true,
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Run>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedText = "text";
        bool expectedBold = true;
        string expectedColor = "color";
        bool expectedItalic = true;
        bool expectedStrikethrough = true;
        bool expectedUnderline = true;

        Assert.Equal(expectedText, deserialized.Text);
        Assert.Equal(expectedBold, deserialized.Bold);
        Assert.Equal(expectedColor, deserialized.Color);
        Assert.Equal(expectedItalic, deserialized.Italic);
        Assert.Equal(expectedStrikethrough, deserialized.Strikethrough);
        Assert.Equal(expectedUnderline, deserialized.Underline);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Run
        {
            Text = "text",
            Bold = true,
            Color = "color",
            Italic = true,
            Strikethrough = true,
            Underline = true,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Run { Text = "text" };

        Assert.Null(model.Bold);
        Assert.False(model.RawData.ContainsKey("bold"));
        Assert.Null(model.Color);
        Assert.False(model.RawData.ContainsKey("color"));
        Assert.Null(model.Italic);
        Assert.False(model.RawData.ContainsKey("italic"));
        Assert.Null(model.Strikethrough);
        Assert.False(model.RawData.ContainsKey("strikethrough"));
        Assert.Null(model.Underline);
        Assert.False(model.RawData.ContainsKey("underline"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Run { Text = "text" };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Run
        {
            Text = "text",

            Bold = null,
            Color = null,
            Italic = null,
            Strikethrough = null,
            Underline = null,
        };

        Assert.Null(model.Bold);
        Assert.True(model.RawData.ContainsKey("bold"));
        Assert.Null(model.Color);
        Assert.True(model.RawData.ContainsKey("color"));
        Assert.Null(model.Italic);
        Assert.True(model.RawData.ContainsKey("italic"));
        Assert.Null(model.Strikethrough);
        Assert.True(model.RawData.ContainsKey("strikethrough"));
        Assert.Null(model.Underline);
        Assert.True(model.RawData.ContainsKey("underline"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Run
        {
            Text = "text",

            Bold = null,
            Color = null,
            Italic = null,
            Strikethrough = null,
            Underline = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Run
        {
            Text = "text",
            Bold = true,
            Color = "color",
            Italic = true,
            Strikethrough = true,
            Underline = true,
        };

        Run copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class ParseConcernTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new ParseConcern { Details = "details", Type = "type" };

        string expectedDetails = "details";
        string expectedType = "type";

        Assert.Equal(expectedDetails, model.Details);
        Assert.Equal(expectedType, model.Type);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new ParseConcern { Details = "details", Type = "type" };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ParseConcern>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new ParseConcern { Details = "details", Type = "type" };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ParseConcern>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        string expectedDetails = "details";
        string expectedType = "type";

        Assert.Equal(expectedDetails, deserialized.Details);
        Assert.Equal(expectedType, deserialized.Type);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new ParseConcern { Details = "details", Type = "type" };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new ParseConcern { Details = "details", Type = "type" };

        ParseConcern copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class TableItemTypeTest : TestBase
{
    [Theory]
    [InlineData(TableItemType.Table)]
    public void Validation_Works(TableItemType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TableItemType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TableItemType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<LlamaCloudInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(TableItemType.Table)]
    public void SerializationRoundtrip_Works(TableItemType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, TableItemType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TableItemType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, TableItemType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, TableItemType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
