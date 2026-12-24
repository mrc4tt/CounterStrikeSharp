/*
 *  This file is part of CounterStrikeSharp.
 *  CounterStrikeSharp is free software: you can redistribute it and/or modify
 *  it under the terms of the GNU General Public License as published by
 *  the Free Software Foundation, either version 3 of the License, or
 *  (at your option) any later version.
 *
 *  CounterStrikeSharp is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 *  You should have received a copy of the GNU General Public License
 *  along with CounterStrikeSharp.  If not, see <https://www.gnu.org/licenses/>. *
 */

using System.Text;
using Microsoft.Extensions.Logging;

namespace CounterStrikeSharp.API.Modules.Menu;

public class CenterHtmlMenu : BaseMenu
{
    private readonly BasePlugin? _plugin;
    public string TitleColor { get; set; } = "yellow";
    public string EnabledColor { get; set; } = "green";
    public string DisabledColor { get; set; } = "grey";
    public string PrevPageColor { get; set; } = "yellow";
    public string NextPageColor { get; set; } = "yellow";
    public string CloseColor { get; set; } = "red";

    public CenterHtmlMenu(string title, BasePlugin plugin) : base(title)
    {
        _plugin = plugin;
    }

    [Obsolete("Use the constructor that takes a BasePlugin")]
    public CenterHtmlMenu(string title) : base(title)
    {
    }

    public override void Open(CCSPlayerController player)
    {
        if (_plugin == null)
        {
            throw new InvalidOperationException("This method is unsupported with the CenterHtmlMenu constructor used." +
                                                "Please provide a BasePlugin in the constructor.");
        };

        MenuManager.OpenCenterHtmlMenu(_plugin, player, this);
    }

    public override ChatMenuOption AddMenuOption(string display, Action<CCSPlayerController, ChatMenuOption> onSelect,
        bool disabled = false)
    {
        var option = new ChatMenuOption(display, disabled, onSelect);
        MenuOptions.Add(option);
        return option;
    }
}

public class CenterHtmlMenuInstance : BaseMenuInstance
{
    private readonly BasePlugin _plugin;
    internal BasePlugin Plugin => _plugin;
    private bool _onTickRemovalScheduled;
    public override int NumPerPage => 5; // one less than the actual number of items per page to avoid truncated options
    protected override int MenuItemsPerPage => (Menu.ExitButton ? 0 : 1) + ((HasPrevButton && HasNextButton) ? NumPerPage - 1 : NumPerPage);

    public CenterHtmlMenuInstance(BasePlugin plugin, CCSPlayerController player, IMenu menu) : base(player, menu)
    {
        _plugin = plugin;
        RemoveOnTickListener();
        plugin.RegisterListener<Core.Listeners.OnTick>(Display);
    }

    public override void Display()
    {
        // The player left: the menu stays in ActiveMenus under the old controller pointer and this
        // listener ran every tick for the plugin's lifetime (and printed to whoever took the slot).
        if (!Player.IsValid)
        {
            MenuManager.RemoveInstance(this);
        }

        if (MenuManager.GetActiveMenu(Player) != this)
        {
            Reset();

            // Replaced by another menu or closed through MenuManager.CloseActiveMenu, which only
            // calls Reset(): without this the OnTick listener (and this instance, its player and
            // the menu's option closures) stayed registered for the plugin's lifetime, one more
            // per menu opened. Deferred because we are inside the OnTick dispatch.
            if (!_onTickRemovalScheduled)
            {
                _onTickRemovalScheduled = true;
                Server.NextFrame(RemoveOnTickListener);
            }
            return;
        }

        if (Menu is not CenterHtmlMenu centerHtmlMenu)
        {
            return;
        }

        // The HUD needs the text again every tick, but the text itself only changes when the page
        // or one of its inputs does: rebuilding it cost a StringBuilder, about ten strings and
        // three localizer lookups per tick for every player with a menu open.
        var end = Math.Min(CurrentOffset + MenuItemsPerPage, centerHtmlMenu.MenuOptions.Count);
        if (_page == null || !PageInputsUnchanged(centerHtmlMenu, end))
        {
            _page = BuildPage(centerHtmlMenu);
        }

        Player.PrintToCenterHtml(_page);
    }

    // What the cached page was built from. Strings are compared by reference: the same object
    // has the same text, and a plugin that changes a title, colour or option text assigns a new one.
    private string? _page;
    internal string? CurrentPage => _page; // for NativeTestsPlugin
    private object?[] _pageRefs = new object?[16];
    private int _pageOffset, _pageEnd, _pageFlags;

    private bool PageInputsUnchanged(CenterHtmlMenu menu, int end)
    {
        var count = Math.Max(0, end - CurrentOffset);
        if (_pageRefs.Length < 8 + count) _pageRefs = new object?[8 + count];

        var same = true;
        var slot = 0;

        void Ref(object? value)
        {
            if (!ReferenceEquals(_pageRefs[slot], value))
            {
                _pageRefs[slot] = value;
                same = false;
            }

            slot++;
        }

        Ref(System.Globalization.CultureInfo.CurrentUICulture);
        Ref(menu.Title);
        Ref(menu.TitleColor);
        Ref(menu.EnabledColor);
        Ref(menu.DisabledColor);
        Ref(menu.PrevPageColor);
        Ref(menu.NextPageColor);
        Ref(menu.CloseColor);

        var flags = (HasPrevButton ? 1 : 0) | (HasNextButton ? 2 : 0) | (menu.ExitButton ? 4 : 0);
        for (var i = CurrentOffset; i < end; i++)
        {
            var option = menu.MenuOptions[i];
            Ref(option.Text);
            if (option.Disabled) flags |= 8 << (i - CurrentOffset);
        }

        if (_pageOffset != CurrentOffset || _pageEnd != end || _pageFlags != flags)
        {
            _pageOffset = CurrentOffset;
            _pageEnd = end;
            _pageFlags = flags;
            same = false;
        }

        return same;
    }

    private string BuildPage(CenterHtmlMenu centerHtmlMenu)
    {
        var builder = new StringBuilder();
        builder.Append($"<b><font color='{centerHtmlMenu.TitleColor}'>{centerHtmlMenu.Title}</font></b>");
        builder.AppendLine("<br>");

        var keyOffset = 1;

        for (var i = CurrentOffset; i < Math.Min(CurrentOffset + MenuItemsPerPage, centerHtmlMenu.MenuOptions.Count); i++)
        {
            var option = centerHtmlMenu.MenuOptions[i];
            string color = option.Disabled ? centerHtmlMenu.DisabledColor : centerHtmlMenu.EnabledColor;
            builder.Append($"<font color='{color}'>!{keyOffset++}</font> {option.Text}");
            builder.AppendLine("<br>");
        }

        if (HasPrevButton)
        {
            builder.AppendFormat($"<font color='{centerHtmlMenu.PrevPageColor}'>!7</font> &#60;- {Application.Localizer["menu.button.previous"]}");
            builder.AppendLine("<br>");
        }

        if (HasNextButton)
        {
            builder.AppendFormat($"<font color='{centerHtmlMenu.NextPageColor}'>!8</font> -> {Application.Localizer["menu.button.next"]}");
            builder.AppendLine("<br>");
        }

        if (centerHtmlMenu.ExitButton)
        {
            builder.AppendFormat($"<font color='{centerHtmlMenu.CloseColor}'>!9</font> -> {Application.Localizer["menu.button.close"]}");
            builder.AppendLine("<br>");
        }

        return builder.ToString();
    }

    public override void Close()
    {
        base.Close();
        RemoveOnTickListener();

        // Send a blank message to clear the menu
        Player.PrintToCenterHtml(" ");
    }

    private void RemoveOnTickListener()
    {
        var onTick = new Core.Listeners.OnTick(Display);
#pragma warning disable CS0618 // intentional internal use of the non-generic RemoveListener
        _plugin.RemoveListener("OnTick", onTick);
#pragma warning restore CS0618
    }
}
