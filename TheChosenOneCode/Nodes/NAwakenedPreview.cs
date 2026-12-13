using BaseLib.Config.UI;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Screens;
using TheChosenOne.TheChosenOneCode.Cards;

namespace TheChosenOne.TheChosenOneCode.Nodes;

[ScriptPath("res://TheChosenOneCode/Nodes/NAwakenedPreview.cs")]
public partial class NAwakenedPreview : HBoxContainer
{
	public static AddedNode<NInspectCardScreen, NAwakenedPreview> Node = new((screen) =>
	{
		var awakenedPreview = new NAwakenedPreview();
		
		var upgrade = screen.GetNode<Control>("%Upgrade");
		upgrade.GlobalPosition += new Vector2(-150, 0);
		
		awakenedPreview.GlobalPosition = upgrade.GlobalPosition + new Vector2(300, 0);
		awakenedPreview.CustomMinimumSize = new Vector2(245, 64);
		awakenedPreview.Alignment = AlignmentMode.Center;
		awakenedPreview.AddThemeConstantOverride("separation", 0);
		
		var tickboxNode = new NConfigTickbox
		{
			CustomMinimumSize = new Vector2(64, 64),
			FocusMode = FocusModeEnum.None,
			IsTicked = false
		};

		tickboxNode.Toggled += tickbox =>
		{
			var cardNode = screen.GetNode<NCard>("Card");
			if (cardNode.Model is not AwakenedCard card) 
				return;
			
			card.IsPreviewMode = tickbox.IsTicked;
			UpdateView(cardNode);
		};

		var source = screen.GetNode<Label>("%ShowUpgradeLabel");
		var label = new MegaLabel()
		{
			VerticalAlignment = VerticalAlignment.Center,
			AutoSizeEnabled = false,
			MinFontSize = 32,
			MaxFontSize = 32
		};
		label.Text = new LocString("card_selection", "VIEW_AWAKENED").GetFormattedText();

		label.AddThemeFontOverride("font", source.GetThemeFont("font"));
		label.AddThemeFontSizeOverride("font_size", source.GetThemeFontSize("font_size"));
		label.AddThemeColorOverride("font_color", source.GetThemeColor("font_color"));
		label.AddThemeColorOverride("font_outline_color", source.GetThemeColor("font_outline_color"));
		label.AddThemeConstantOverride("outline_size", source.GetThemeConstant("outline_size"));
		
		awakenedPreview.AddChild(tickboxNode);
		awakenedPreview.AddChild(label);
		
		return awakenedPreview;
	});

	private static void UpdateView(NCard card)
	{
		card.UpdateVisuals(PileType.None, CardPreviewMode.Normal);
	}
}