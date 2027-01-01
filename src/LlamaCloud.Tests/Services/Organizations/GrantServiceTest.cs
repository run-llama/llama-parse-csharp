using System.Threading.Tasks;
using LlamaCloud.Models.Organizations.Grants;

namespace LlamaCloud.Tests.Services.Organizations;

public class GrantServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Create_Works()
    {
        var grant = await this.client.Organizations.Grants.Create(
            "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            new() { Role = Role.ViewerV2 },
            TestContext.Current.CancellationToken
        );
        grant.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Update_Works()
    {
        var grant = await this.client.Organizations.Grants.Update(
            "grant_id",
            new()
            {
                OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
                Role = GrantUpdateParamsRole.Admin,
            },
            TestContext.Current.CancellationToken
        );
        grant.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var page = await this.client.Organizations.Grants.List(
            "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            new(),
            TestContext.Current.CancellationToken
        );
        page.Validate();
    }

    [Fact(Skip = "Mock server tests are disabled")]
    public async Task Delete_Works()
    {
        await this.client.Organizations.Grants.Delete(
            "grant_id",
            new() { OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e" },
            TestContext.Current.CancellationToken
        );
    }
}
