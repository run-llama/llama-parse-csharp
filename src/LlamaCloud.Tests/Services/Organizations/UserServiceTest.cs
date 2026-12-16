using System.Threading.Tasks;

namespace LlamaCloud.Tests.Services.Organizations;

public class UserServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task SetAccess_Works()
    {
        var memberAccess = await this.client.Organizations.Users.SetAccess(
            "user_id",
            new() { OrganizationID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e" },
            TestContext.Current.CancellationToken
        );
        memberAccess.Validate();
    }
}
