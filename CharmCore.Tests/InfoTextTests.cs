using CharmCore.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmCore.Tests;

[TestClass]
public class InfoTextTests
{
	[TestMethod]
	public void Compose_PutsTheDescriptionUnderTheName()
	{
		Assert.AreEqual(
			"Gold Fish\n<size=80%><color=#FFFFFF>Does a thing.</color></size>",
			InfoText.Compose("Gold Fish", " Does a thing. "));
	}

	[TestMethod]
	public void Compose_ShowsNothingWithoutADescription()
	{
		Assert.AreEqual(string.Empty, InfoText.Compose("Gold Fish", null));
		Assert.AreEqual(string.Empty, InfoText.Compose("Gold Fish", "   "));
	}
}
