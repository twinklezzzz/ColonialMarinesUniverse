using Content.Client.CMU14.Interface;
using Content.Client.Stylesheets;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Utility;

namespace Content.Client.CMU14.CorporateWork;

/// <summary>
///     Shared layout pieces for the corporate work terminals, so they read the same: a shaded
///     work panel, and striped rows that stay apart at a glance.
/// </summary>
public static class CMUTerminalLayout
{
    /// <summary>
    ///     Gives a panel the fill one step up from the window, with room inside.
    /// </summary>
    public static void StylePanel(PanelContainer panel)
    {
        panel.PanelOverride = new StyleBoxFlat
        {
            BackgroundColor = CrtTerminalPalette.Surface1,
            ContentMarginLeftOverride = 10,
            ContentMarginRightOverride = 10,
            ContentMarginTopOverride = 8,
            ContentMarginBottomOverride = 8,
        };
    }

    /// <summary>
    ///     Wraps a row in a stripe, alternating with its neighbours.
    /// </summary>
    public static PanelContainer Row(Control content, int index)
    {
        var row = new PanelContainer
        {
            HorizontalExpand = true,
            PanelOverride = new StyleBoxFlat
            {
                BackgroundColor = index % 2 == 0 ? CrtTerminalPalette.Surface2 : CrtTerminalPalette.Surface1,
                ContentMarginLeftOverride = 8,
                ContentMarginRightOverride = 8,
                ContentMarginTopOverride = 5,
                ContentMarginBottomOverride = 5,
            },
        };
        row.AddChild(content);
        return row;
    }

    /// <summary>
    ///     A block of prose in the terminal's body face, which keeps its case and has room between
    ///     lines. The heading face is all-caps and is only for short labels.
    /// </summary>
    public static RichTextLabel Body(string text)
    {
        var label = new RichTextLabel { HorizontalExpand = true };
        label.AddStyleClass(StyleNano.StyleClassCrtTerminalBody);
        label.SetMessage(text);
        return label;
    }

    /// <summary>
    ///     A "Field: value" line with the field dimmed, so the values are what the eye lands on.
    /// </summary>
    public static RichTextLabel Detail(string line)
    {
        var label = Body(string.Empty);
        var split = line.IndexOf(": ", StringComparison.Ordinal);
        if (split <= 0)
        {
            label.SetMessage(line);
            return label;
        }

        var message = new FormattedMessage();
        message.PushColor(CrtTerminalPalette.TextDim);
        message.AddText(line[..(split + 1)]);
        message.Pop();
        message.AddText(line[(split + 1)..]);
        label.SetMessage(message);
        return label;
    }

    /// <summary>
    ///     A two-line entry: the first line as its title, the rest dimmed underneath. One label
    ///     would draw both lines with no gap between them.
    /// </summary>
    public static BoxContainer Entry(string text)
    {
        var lines = text.Split('\n', 2, StringSplitOptions.TrimEntries);
        var box = new BoxContainer
        {
            Orientation = BoxContainer.LayoutOrientation.Vertical,
            HorizontalExpand = true,
            SeparationOverride = 3,
        };
        // Both lines wrap: the heading face is wide, and a clipped line hides the reward or the limits.
        var title = new RichTextLabel { HorizontalExpand = true };
        title.SetMessage(lines[0]);
        box.AddChild(title);
        if (lines.Length > 1)
        {
            var detail = Body(string.Empty);
            var message = new FormattedMessage();
            message.PushColor(CrtTerminalPalette.TextDim);
            message.AddText(lines[1]);
            message.Pop();
            detail.SetMessage(message);
            box.AddChild(detail);
        }

        return box;
    }

    /// <summary>
    ///     A button holding an <see cref="Entry"/>.
    /// </summary>
    public static ContainerButton EntryButton(string text)
    {
        var button = new ContainerButton { HorizontalExpand = true, MinHeight = 34 };
        var entry = Entry(text);
        entry.Margin = new Thickness(10, 6);
        button.AddChild(entry);
        return button;
    }

    /// <summary>
    ///     A framed card a shade darker than the work panel, for a document with its own buttons.
    ///     Striping these would sink the buttons into every other card.
    /// </summary>
    public static PanelContainer Card(Control content)
    {
        var card = new PanelContainer
        {
            HorizontalExpand = true,
            PanelOverride = new StyleBoxFlat
            {
                BackgroundColor = CrtTerminalPalette.Surface0,
                BorderColor = CrtTerminalPalette.Line,
                BorderThickness = new Thickness(1),
                ContentMarginLeftOverride = 10,
                ContentMarginRightOverride = 10,
                ContentMarginTopOverride = 8,
                ContentMarginBottomOverride = 8,
            },
        };
        card.AddChild(content);
        return card;
    }

    /// <summary>
    ///     Lays out a brief: a lead line, then one row per "• " bullet with the text hung clear of
    ///     the bullet so wrapped lines line up. Markup in the text is kept.
    /// </summary>
    public static void FillBrief(BoxContainer target, string brief)
    {
        target.RemoveAllChildren();
        foreach (var raw in brief.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (!raw.StartsWith("• "))
            {
                target.AddChild(Markup(raw));
                continue;
            }

            // Layered rather than side by side: a horizontal box measures wrapped text at the wrong
            // width and leaves gaps. The text is inset by the bullet's width, so wrapped lines hang.
            var row = new Control { HorizontalExpand = true };
            var text = Markup(raw[2..]);
            text.Margin = new Thickness(14, 0, 0, 0);
            row.AddChild(text);
            var bullet = new Label
            {
                Text = "•",
                HorizontalAlignment = Control.HAlignment.Left,
                VerticalAlignment = Control.VAlignment.Top,
            };
            bullet.AddStyleClass(StyleNano.StyleClassCrtTerminalBody);
            row.AddChild(bullet);
            target.AddChild(row);
        }
    }

    private static RichTextLabel Markup(string text)
    {
        var label = Body(string.Empty);
        label.Text = text;
        return label;
    }
}
