using CharmCore.Api;
using CharmCore.Domain;
using UnityEngine;

namespace CharmCore.Ui;

/// <summary>
/// While the local player holds the valuable of a charm that has a <see cref="Charm.Description"/>, shows the charm's name
/// and description where the game names the item you are holding. Everything is local: nothing is sent to other players.
/// </summary>
internal sealed class CharmInfoView : MonoBehaviour
{
	/// <summary>How often the text is rebuilt while holding, so a setting the host changes shows up.</summary>
	private const float RefreshSeconds = 0.5f;

	private PhysGrabObject? held;
	private Charm? charm;
	private string text = string.Empty;
	private float refreshAt;

	private void Update()
	{
		PhysGrabber grabber = PhysGrabber.instance;
		if (grabber == null || !grabber.grabbed || grabber.grabbedPhysGrabObject == null
			|| ItemInfoUI.instance == null || !ConfigurationController.ShowDescriptions)
		{
			Forget();
			return;
		}

		PhysGrabObject target = grabber.grabbedPhysGrabObject;
		if (target != held)
		{
			held = target;
			ValuableObject valuable = target.GetComponent<ValuableObject>();
			charm = valuable != null ? CharmsApi.CharmOf(valuable) : null;
			text = string.Empty;
			refreshAt = 0f;
		}

		if (charm == null)
		{
			return;
		}

		if (Time.unscaledTime >= refreshAt)
		{
			refreshAt = Time.unscaledTime + RefreshSeconds;
			// A description may name a control with the game's tags (for example [interact]); the player sees their own binding.
			text = ConfigurationController.CoreEnabled && charm.IsEnabled
				? InfoText.Compose(charm.DisplayName, SemiFunc.InputDisplayReplaceTags(charm.SafeDescription() ?? string.Empty))
				: string.Empty;
		}

		// The game's text fades out by itself shortly after the last call, so it is asked for every frame.
		if (text.Length > 0)
		{
			ItemInfoUI.instance.ItemInfoText(null, text);
		}
	}

	private void Forget()
	{
		held = null;
		charm = null;
		text = string.Empty;
	}
}
