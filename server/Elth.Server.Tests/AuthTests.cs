using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

public class AuthTests(WebApplicationFactory<TokenService> factory) : IClassFixture<WebApplicationFactory<TokenService>>
{
    const string Key = "test-signing-key-at-least-32-bytes-long!!";

    HttpClient Client() => factory.WithWebHostBuilder(b => b.UseSetting("Auth:SigningKey", Key)).CreateClient();

    [Fact]
    public async Task RegisterLoginAndValidateToken()
    {
        var http = Client();
        var creds = new { email = "Player@Example.test", password = "correct horse battery" };
        Assert.Equal(HttpStatusCode.Created, (await http.PostAsJsonAsync("/register", creds)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await http.PostAsJsonAsync("/register", creds)).StatusCode);

        var login = await http.PostAsJsonAsync("/login", new { email = " player@example.test ", password = creds.password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(await new TokenService(Key).Validate(body!.Token));
        Assert.Null(await new TokenService(Key + "-other").Validate(body.Token));
        Assert.Null(await new TokenService(Key).Validate(body.Token + "x"));

        Assert.Equal(HttpStatusCode.Unauthorized,
            (await http.PostAsJsonAsync("/login", new { email = creds.email, password = "wrong password!" })).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await http.PostAsJsonAsync("/login", new { email = "nobody@example.test", password = "whatever12" })).StatusCode);
    }

    [Fact]
    public async Task WeakPasswordIsRejected() =>
        Assert.Equal(HttpStatusCode.BadRequest,
            (await Client().PostAsJsonAsync("/register", new { email = "a@b.test", password = "short" })).StatusCode);

    [Fact]
    public async Task LoginIsRateLimited()
    {
        var http = Client();
        var codes = new List<HttpStatusCode>();
        for (var i = 0; i < 12; i++)
            codes.Add((await http.PostAsJsonAsync("/login", new { email = "x@y.test", password = "nope-nope-nope" })).StatusCode);
        Assert.Contains(HttpStatusCode.TooManyRequests, codes);
    }

    [Fact]
    public void PasswordHashRoundTrip()
    {
        var stored = Passwords.Hash("correct horse battery");
        Assert.True(Passwords.Verify("correct horse battery", stored));
        Assert.False(Passwords.Verify("Correct horse battery", stored));
        Assert.NotEqual(stored, Passwords.Hash("correct horse battery"));
    }

    record LoginResponse(string Token, DateTime ExpiresAt);
}
