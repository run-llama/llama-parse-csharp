using System;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Models.Organizations.Grants;

public class GrantDeleteParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GrantDeleteParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            GrantID = "grant_id",
        };

        string expectedOrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedGrantID = "grant_id";

        Assert.Equal(expectedOrganizationID, parameters.OrganizationID);
        Assert.Equal(expectedGrantID, parameters.GrantID);
    }

    [Fact]
    public void Url_Works()
    {
        GrantDeleteParams parameters = new()
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            GrantID = "grant_id",
        };

        var url = parameters.Url(new() { ApiKey = "My API Key" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://api.cloud.llamaindex.ai/api/v2/organizations/182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e/grants/grant_id"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GrantDeleteParams
        {
            OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            GrantID = "grant_id",
        };

        GrantDeleteParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
