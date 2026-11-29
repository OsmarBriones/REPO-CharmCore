namespace CharmCore.Domain;

/// <summary>The text shown on screen while the player holds a charm's valuable.</summary>
internal static class InfoText
{
	/// <summary>
	/// The charm's name with its description in smaller white text under it, as one block (the game's text grows upwards, so
	/// a description that wraps never covers the inventory slots). Empty when there is nothing to describe.
	/// </summary>
	internal static string Compose(string name, string? description)
	{
		string text = description?.Trim() ?? string.Empty;
		return text.Length == 0 ? string.Empty : $"{name}\n<size=80%><color=#FFFFFF>{text}</color></size>";
	}
}
