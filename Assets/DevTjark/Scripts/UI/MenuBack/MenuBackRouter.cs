using System;

namespace MenuBack
{
    /// <summary>Which in-game menus are currently visible.</summary>
    [Flags]
    public enum OpenMenus
    {
        None = 0,
        ControllerSelection = 1 << 0,
        Settings = 1 << 1,
        JetskiModus = 1 << 2,
        MinigolfModus = 1 << 3,
        Hub = 1 << 4,
        Results = 1 << 5,
        EndScreen = 1 << 6,
        Pause = 1 << 7
    }

    /// <summary>What a single back press (Esc / B / Start) does.</summary>
    public enum MenuBackAction
    {
        ControllerSelectionBack,
        SettingsBack,
        JetskiModusBack,
        MinigolfModusBack,
        HubBack,
        FocusResults,
        FocusEndScreen,
        ClosePause,
        OpenPause
    }

    /// <summary>
    /// Picks the back action for the topmost visible menu. Exactly one action per press.
    /// </summary>
    public static class MenuBackRouter
    {
        public static MenuBackAction Resolve(OpenMenus _open)
        {
            if (Has(_open, OpenMenus.ControllerSelection)) return MenuBackAction.ControllerSelectionBack;
            if (Has(_open, OpenMenus.Settings)) return MenuBackAction.SettingsBack;
            if (Has(_open, OpenMenus.JetskiModus)) return MenuBackAction.JetskiModusBack;
            if (Has(_open, OpenMenus.MinigolfModus)) return MenuBackAction.MinigolfModusBack;
            if (Has(_open, OpenMenus.Hub)) return MenuBackAction.HubBack;
            if (Has(_open, OpenMenus.Results)) return MenuBackAction.FocusResults;
            if (Has(_open, OpenMenus.EndScreen)) return MenuBackAction.FocusEndScreen;
            if (Has(_open, OpenMenus.Pause)) return MenuBackAction.ClosePause;
            return MenuBackAction.OpenPause;
        }

        private static bool Has(OpenMenus _open, OpenMenus _flag) => (_open & _flag) != 0;
    }
}
