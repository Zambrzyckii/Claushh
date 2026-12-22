using System.Net;

namespace Claushh.Api.Tests.Web;

public sealed class VersionTests(ApiFactory api) : ApiTest(api)
{
    [Fact]
    public async Task A_session_gets_the_version()
    {
        await Client.LoginAsOwnerAsync();

        var response = await Client.Http.GetAsync("/api/version");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("""{"version":"dev"}""", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Without_a_session_it_is_401()
    {
        var response = await Client.Http.GetAsync("/api/version");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
