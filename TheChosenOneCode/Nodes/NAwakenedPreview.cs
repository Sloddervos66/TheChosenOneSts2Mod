using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens;
using TheChosenOne.TheChosenOneCode.Cards;

namespace TheChosenOne.TheChosenOneCode.Nodes;

[ScriptPath("res://TheChosenOneCode/Nodes/NAwakenedPreview.cs")]
public partial class NAwakenedPreview : HBoxContainer
{
	public static AddedNode<NInspectCardScreen, NAwakenedPreview> Node = new((screen) =>
	{
		var awakenedPreview = new NAwakenedPreview();
		awakenedPreview.CustomMinimumSize = new Vector2(64, 64);
		
		var upgrade = screen.GetNode<NTickbox>("%Upgrade");
		var upgradeOriginalPos = upgrade.Position;
		
		var atlas = GD.Load<Texture2D>("res://TheChosenOne/images/ui/atlases/ui_atlas.png");
	
		var uncheckedIcon = MakeIcon(atlas, new Rect2(1929.673f, 3560.324f, 64f, 64f));
		var checkedIcon = MakeIcon(atlas, new Rect2(1977.1757f, 3485.3926f, 64f, 64f));
		
		var checkBox = new CheckBox
		{
			CustomMinimumSize = new Vector2(64, 64),
			FocusMode = FocusModeEnum.None
		};
		checkBox.AddThemeIconOverride("checked", checkedIcon);
		checkBox.AddThemeIconOverride("unchecked", uncheckedIcon);
	
		var source = screen.GetNode<Label>("%ShowUpgradeLabel");
		var label = new MegaLabel()
		{
			VerticalAlignment = VerticalAlignment.Center,
			AutoSizeEnabled = false,
			MinFontSize = 32,
			MaxFontSize = 32
		};
		label.Text = new LocString("card_selection", "VIEW_AWAKENED").GetFormattedText();
		label.MouseFilter = MouseFilterEnum.Stop;
		label.GuiInput += @event =>
		{
			if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true }) 
				return;
			
			checkBox.ButtonPressed = !checkBox.ButtonPressed;
			label.AcceptEvent();
		};
	
		label.AddThemeFontOverride("font", source.GetThemeFont("font"));
		label.AddThemeFontSizeOverride("font_size", source.GetThemeFontSize("font_size"));
		label.AddThemeColorOverride("font_color", source.GetThemeColor("font_color"));
		label.AddThemeColorOverride("font_outline_color", source.GetThemeColor("font_outline_color"));
		label.AddThemeConstantOverride("outline_size", source.GetThemeConstant("outline_size"));

		checkBox.Toggled += _ => ApplyPreview();
		screen.VisibilityChanged += () =>
		{
			if (screen.Visible)
				Callable.From(Refresh).CallDeferred();
		};
		upgrade.Connect(NTickbox.SignalName.Toggled, Callable.From<NTickbox>(_ => Callable.From(ApplyPreview).CallDeferred()));

		Callable.From(Refresh).CallDeferred();
		
		awakenedPreview.Visible = false;
		
		var hoverColor = new Color(1.3f, 1.3f, 1.3f);

		awakenedPreview.MouseEntered += () => SetHover(true);
		awakenedPreview.MouseExited += () => SetHover(false);
		
		awakenedPreview.AddChild(checkBox);
		awakenedPreview.AddChild(label);
		
		return awakenedPreview;
		
		void Refresh()
		{
			var cardNode = screen.GetNode<NCard>("Card");
			var isAwakened = cardNode.Model is AwakenedCard;

			awakenedPreview.Visible = isAwakened;
			upgrade.Position = isAwakened 
				? upgradeOriginalPos + new Vector2(-150, 0) 
				: upgradeOriginalPos;

			if (cardNode.Model is not AwakenedCard card) 
				return;
			
			card.IsPreviewMode = false;
			checkBox.SetPressedNoSignal(false);
			awakenedPreview.GlobalPosition = upgrade.GlobalPosition + new Vector2(300, 0);
		}
		
		void SetHover(bool hovered) =>
			checkBox.Modulate = hovered 
				? hoverColor
				: Colors.White;
		
		void ApplyPreview()
		{
			var cardNode = screen.GetNode<NCard>("Card");
			if (cardNode.Model is not AwakenedCard card)
				return;

			card.IsPreviewMode = checkBox.ButtonPressed;
			
			if (upgrade.IsTicked)
				cardNode.ShowUpgradePreview();
			else
				cardNode.UpdateVisuals(PileType.None, CardPreviewMode.Normal);
		}
	});
	
	private static AtlasTexture MakeIcon(Texture2D atlas, Rect2 region) => new()
	{
		Atlas = atlas,
		Region = region
	};
}