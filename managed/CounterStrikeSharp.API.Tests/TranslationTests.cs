using System.Globalization;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Plugin;
using CounterStrikeSharp.API.Core.Translations;
using Microsoft.Extensions.Localization;
using Moq;

namespace CounterStrikeSharp.API.Tests;

public class TranslationTests
{
    private readonly JsonStringLocalizerFactory _factory;
    private readonly IStringLocalizer _localizer;

    public TranslationTests()
    {
        var pluginContextMock = new Mock<IPluginContext>();
        pluginContextMock.SetupGet(x => x.FilePath).Returns(TestUtils.GetTestPath("test_plugin.dll"));
        _factory = new JsonStringLocalizerFactory(pluginContextMock.Object);
        _localizer = _factory.Create(this.GetType());
        
        // This is generally derived from the core config, but for the sake of these tests we default to `en`.
        var serverCulture = CultureInfo.GetCultureInfo("en");
        CultureInfo.DefaultThreadCurrentUICulture = serverCulture;
        CultureInfo.DefaultThreadCurrentCulture = serverCulture;
        CultureInfo.CurrentUICulture = serverCulture;
        CultureInfo.CurrentCulture = serverCulture;
    }

    [Fact]
    public void TranslatesLanguagesCorrectly()
    {
        using (new WithTemporaryCulture(CultureInfo.GetCultureInfo("en")))
        {
            Assert.Equal("This is the english translation", _localizer["test.translation"]);
        }
        
        using (new WithTemporaryCulture(CultureInfo.InvariantCulture))
        {
            Assert.Equal("This is the english translation", _localizer["test.translation"]);
        }

        using (new WithTemporaryCulture(CultureInfo.GetCultureInfo("en-US")))
        {
            Assert.Equal("This is the english translation", _localizer["test.translation"]);
        }

        using (new WithTemporaryCulture(CultureInfo.GetCultureInfo("en-GB")))
        {
            Assert.Equal("This is the english (GB) translation", _localizer["test.translation"]);
        }
        
        using (new WithTemporaryCulture(CultureInfo.GetCultureInfo("fr")))
        {
            Assert.Equal("This is the french translation", _localizer["test.translation"]);
        }

        using (new WithTemporaryCulture(CultureInfo.GetCultureInfo("fr-FR")))
        {
            Assert.Equal("This is the french translation", _localizer["test.translation"]);
        }
    }

    [Fact]
    public void ShouldFallbackToServerLanguage()
    {
        using (new WithTemporaryCulture(CultureInfo.GetCultureInfo("de")))
        {
            Assert.Equal("This is the english translation", _localizer["test.translation"]);
        }
    }

    [Fact]
    public void ShouldReturnKeyIfNotFound()
    {
        Assert.Equal("test.notfound", _localizer["test.notfound"]);
    }

    [Fact]
    public void ShouldHandleFormatStrings()
    {
        Assert.Equal("This number has 2 decimal places 0.25", _localizer["test.format", 0.251]);
    }
    
    [Fact]
    public void HandlesColorFormatting()
    {
        // Sets invisible pre-color if there is a color code in the string.
        Assert.Equal(" \x10This\x01 text has \x04green\x01 text", _localizer["test.colors"]);
        Assert.Equal($" {'\x10'}1.25\x01", _localizer["test.colors.withformat", 1.25]);
    }

    // GetString(name, culture) used to look the name up in the merged set of the culture and its
    // parents, built for every call. It walks the chain now; the answer must not differ.
    [Theory]
    [InlineData("en")]
    [InlineData("en-GB")]
    [InlineData("en-US")]
    [InlineData("fr")]
    [InlineData("fr-CA")]
    [InlineData("de")]
    [InlineData("")]
    public void GetStringMatchesTheMergedResourceSet(string cultureName)
    {
        var manager = new JsonResourceManager(TestUtils.GetTestPath("lang"));
        var culture = CultureInfo.GetCultureInfo(cultureName);

        var names = new HashSet<string> { "does.not.exist" };
        foreach (var file in new[] { "en", "en-GB", "fr" })
            names.UnionWith(manager.GetResourceSet(file)!.Keys);
        Assert.True(names.Count > 1);

        var merged = manager.GetResourceSet(culture, tryParents: true)!;
        foreach (var name in names)
        {
            merged.TryGetValue(name, out var expected);
            Assert.Equal(expected, manager.GetString(name, culture));
        }
    }

    [Theory]
    [InlineData("plain text", "plain text")]
    [InlineData("", "")]
    [InlineData("{0} joined", "{0} joined")]
    [InlineData("{NotAColor} stays", "{NotAColor} stays")]
    [InlineData("{green}ok", " \u0004ok")]
    [InlineData("{GREEN}a{Default}b{lightred}c", " \u0004a\u0001b\u000Fc")]
    [InlineData("{Gold}{0}{Default}", " \u0010{0}\u0001")]
    public void ReplaceColorTags(string message, string expected)
    {
        Assert.Equal(expected, message.ReplaceColorTags());
    }

    [Fact]
    public void ReplaceColorTagsReadsTheCurrentColorValue()
    {
        // ChatColors fields are public and mutable: a tag must give the value as it is now.
        var original = CounterStrikeSharp.API.Modules.Utils.ChatColors.Lime;
        try
        {
            CounterStrikeSharp.API.Modules.Utils.ChatColors.Lime = '\u000D';
            Assert.Equal(" \u000Dx", "{Lime}x".ReplaceColorTags());
        }
        finally
        {
            CounterStrikeSharp.API.Modules.Utils.ChatColors.Lime = original;
        }
    }
}
