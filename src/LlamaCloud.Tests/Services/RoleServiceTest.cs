using System.Threading.Tasks;

namespace LlamaCloud.Tests.Services;

public class RoleServiceTest : TestBase
{
    [Fact(Skip = "Mock server tests are disabled")]
    public async Task List_Works()
    {
        var roleDefinitions = await this.client.Roles.List(
            new(),
            TestContext.Current.CancellationToken
        );
        foreach (var item in roleDefinitions)
        {
            item.Validate();
        }
    }
}
