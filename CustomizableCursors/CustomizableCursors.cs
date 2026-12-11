using FrooxEngine;
using HarmonyLib;
using ResoniteModLoader;

namespace CustomizableCursors;
public class CustomizableCursors : ResoniteMod {
	internal const string VERSION_CONSTANT = "1.0.0";
	public override string Name => "CustomizableCursors";
	public override string Author => "Delta";
	public override string Version => VERSION_CONSTANT;
	public override string Link => "https://github.com/XDelta/CustomizableCursors";

	public override void OnEngineInit() {
		Harmony harmony = new("net.deltawolf.CustomizableCursors");
		harmony.PatchAll();
	}

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<bool> Enabled = new("Enabled", "Enable replacement of cursor icons", () => true);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> DefaultCursor = new("DefaultCursor", "Default Cursor", () => InteractionCursor.DEFAULT_ICON);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> GrabCursor = new("GrabCursor", "Cursor for Grab Interactions", () => OfficialAssets.Graphics.Icons.Laser.GrabCursor);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> GrabHoverCursor = new("GrabHoverCursor", "Cursor for hovering over a Grabbable", () => OfficialAssets.Graphics.Icons.Laser.GrabHoverCursor);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> SliderHorizontalCursor = new("SliderHorizontalCursor", "Slider Horizontal Cursor", () => OfficialAssets.Graphics.Icons.Laser.SliderHorizontalCursor);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> SliderBothCursor = new("SliderBothCursor", "Slider Both Cursor", () => OfficialAssets.Graphics.Icons.Laser.SliderBothCursor);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> SliderVerticalCursor = new("SliderVerticalCursor", "Slider Vertical Cursor", () => OfficialAssets.Graphics.Icons.Laser.SliderVerticalCursor);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> InteractCursor = new("InteractCursor", "Interact Cursor", () => OfficialAssets.Graphics.Icons.Laser.InteractCursor);

	[AutoRegisterConfigKey]
	private static readonly ModConfigurationKey<Uri> TypingCursor = new("TypingCursor", "Typing Cursor", () => OfficialAssets.Graphics.Icons.Laser.TypingCursor);


	[HarmonyPatch(typeof(DefaultInteractionCursorFactory), "GetDefaultCursorUri")]
	class DefaultInteractionCursorFactory_GetDefaultCursorUri() {
		private static bool Prefix(ref Uri __result) {
			if (!Enabled.Value) { return true; }

			__result = DefaultCursor.Value ?? InteractionCursor.DEFAULT_ICON;
			return false;
		}
	}

	[HarmonyPatch(typeof(DefaultInteractionCursorFactory), "GetGrabIconUri")]
	class DefaultInteractionCursorFactory_GetGrabIconUri() {
		private static bool Prefix(bool isGrabbing, ref Uri __result) {
			if (!Enabled.Value) { return true; }

			if (isGrabbing) {
				__result = GrabCursor.Value ?? OfficialAssets.Graphics.Icons.Laser.GrabCursor;
			}
			__result = GrabHoverCursor.Value ?? OfficialAssets.Graphics.Icons.Laser.GrabHoverCursor;
			return false;
		}
	}

	[HarmonyPatch(typeof(DefaultInteractionCursorFactory), "GetSliderCursorUri")]
	class DefaultInteractionCursorFactory_GetSliderCursorUri() {
		private static bool Prefix(ref Uri __result, InteractionDirection? interactionDirection = null) {
			if (!Enabled.Value) { return true; }

			__result = interactionDirection switch {
				InteractionDirection.Horizontal => SliderHorizontalCursor.Value ?? OfficialAssets.Graphics.Icons.Laser.SliderHorizontalCursor,
				InteractionDirection.Both => SliderBothCursor.Value ?? OfficialAssets.Graphics.Icons.Laser.SliderBothCursor,
				_ => SliderVerticalCursor.Value ?? OfficialAssets.Graphics.Icons.Laser.SliderVerticalCursor,
			};
			return false;
		}
	}

	[HarmonyPatch(typeof(DefaultInteractionCursorFactory), "GetCursorUri")]
	class DefaultInteractionCursorFactory_GetCursorUri() {
		private static bool Prefix(InteractionCursorType type, ref Uri __result) {
			if (!Enabled.Value) { return true; }

			switch (type) {
				case InteractionCursorType.Interact:
					__result = InteractCursor.Value ?? OfficialAssets.Graphics.Icons.Laser.InteractCursor;
					return false;
				case InteractionCursorType.Text:
					__result = TypingCursor.Value ?? OfficialAssets.Graphics.Icons.Laser.TypingCursor;
					return false;
				default:
					return true; // Already patched other types
			}
		}
	}
}
