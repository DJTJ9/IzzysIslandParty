using MenuBack;
using NUnit.Framework;

namespace MenuBack.Tests
{
    public class MenuBackRouterTests
    {
        [TestCase(OpenMenus.None, MenuBackAction.OpenPause)]
        [TestCase(OpenMenus.Pause, MenuBackAction.ClosePause)]
        [TestCase(OpenMenus.Settings, MenuBackAction.SettingsBack)]
        [TestCase(OpenMenus.Hub, MenuBackAction.HubBack)]
        [TestCase(OpenMenus.JetskiModus, MenuBackAction.JetskiModusBack)]
        [TestCase(OpenMenus.MinigolfModus, MenuBackAction.MinigolfModusBack)]
        [TestCase(OpenMenus.Results, MenuBackAction.FocusResults)]
        [TestCase(OpenMenus.EndScreen, MenuBackAction.FocusEndScreen)]
        [TestCase(OpenMenus.ControllerSelection, MenuBackAction.ControllerSelectionBack)]
        public void Resolve_SingleMenu_ReturnsItsAction(OpenMenus _open, MenuBackAction _expected)
        {
            Assert.AreEqual(_expected, MenuBackRouter.Resolve(_open));
        }

        [Test]
        public void Resolve_ControllerSelectionBeatsEverything()
        {
            OpenMenus all = OpenMenus.ControllerSelection | OpenMenus.Settings | OpenMenus.JetskiModus
                            | OpenMenus.MinigolfModus | OpenMenus.Hub | OpenMenus.Results
                            | OpenMenus.EndScreen | OpenMenus.Pause;

            Assert.AreEqual(MenuBackAction.ControllerSelectionBack, MenuBackRouter.Resolve(all));
        }

        [Test]
        public void Resolve_SettingsBeatsPause()
        {
            Assert.AreEqual(MenuBackAction.SettingsBack,
                MenuBackRouter.Resolve(OpenMenus.Settings | OpenMenus.Pause));
        }

        [Test]
        public void Resolve_ModusSelectionBeatsHub()
        {
            Assert.AreEqual(MenuBackAction.JetskiModusBack,
                MenuBackRouter.Resolve(OpenMenus.JetskiModus | OpenMenus.Hub));
            Assert.AreEqual(MenuBackAction.MinigolfModusBack,
                MenuBackRouter.Resolve(OpenMenus.MinigolfModus | OpenMenus.Hub));
        }

        [Test]
        public void Resolve_HubBeatsEndScreenAndPause()
        {
            Assert.AreEqual(MenuBackAction.HubBack,
                MenuBackRouter.Resolve(OpenMenus.Hub | OpenMenus.EndScreen | OpenMenus.Pause));
        }

        [Test]
        public void Resolve_ResultsBeatsEndScreenAndPause()
        {
            Assert.AreEqual(MenuBackAction.FocusResults,
                MenuBackRouter.Resolve(OpenMenus.Results | OpenMenus.EndScreen | OpenMenus.Pause));
        }

        [Test]
        public void Resolve_EndScreenBeatsPause()
        {
            Assert.AreEqual(MenuBackAction.FocusEndScreen,
                MenuBackRouter.Resolve(OpenMenus.EndScreen | OpenMenus.Pause));
        }
    }
}
