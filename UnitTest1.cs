using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace UiTests;
public class Tests:PageTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public async Task Homepage_ExpectedTitle()
    {
        await Page.GotoAsync("https://google.com");
        var title = await Page.TitleAsync();
        Assert.That(title, Is.EqualTo("Google"));
        await Expect(Page.Locator("#APjFqb")).ToBeVisibleAsync();
    }
}
