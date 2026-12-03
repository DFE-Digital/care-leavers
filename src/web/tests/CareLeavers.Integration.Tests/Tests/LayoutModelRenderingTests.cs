namespace CareLeavers.Integration.Tests.Tests;

public class LayoutModelRenderingTests
{
    private static readonly object[] LayoutCases =
    [
        new object[] { "/en/about", "Department for Education", "Is this page useful?" },
        new object[] { "/en/cookie-policy", "Department for Education", "Is this page useful?" },
        new object[] { "/translate-this-website/page/about", "Department for Education", "Translate this website" },
        new object[] { "/en/error?statusCode=500", "Support for care leavers", "Try again later." }
    ];

    [SetUp]
    public void Setup()
    {
        WebFixture.ClearContent();
    }

    [TestCaseSource(nameof(LayoutCases))]
    public async Task LayoutRendersModelMarkup(string url, string expectedConfigMarkup, string expectedModelMarkup)
    {
        // Arrange
        var client = WebFixture.GetClient();
        var wrapper = await File.ReadAllTextAsync(Path.Combine(WebFixture.WrapperBasePath, "RequestWrapper.json"));
        wrapper = wrapper.Replace("**REPLACE**", @"{
            ""slug"" : ""about"",
            ""sys"" : { ""id"" : ""12346"" }
          }, {
            ""slug"" : ""cookie-policy"",
            ""sys"" : { ""id"" : ""12347"" }
          }");
        WebFixture.AddContent(new ContentfulContent() { Content = wrapper });

        // Act
        var response = await client.GetAsync(url);

        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(content, Does.Contain(expectedConfigMarkup), "ConfigViewModel markup missing");
            Assert.That(content, Does.Contain(expectedModelMarkup), "Model markup missing");
        }
    }
}
