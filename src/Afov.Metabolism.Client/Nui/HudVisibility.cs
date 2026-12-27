using System;
using System.Threading.Tasks;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Nui;

internal sealed class HudVisibility
{
    private const int IntervalMilliseconds = 250;
    private const string PanelCommand = "healthpanel";
    private const string PanelKey = "K";
    private const string SoundSet = "HUD_FRONTEND_DEFAULT_SOUNDSET";

    private readonly NuiBridge _nui;
    private bool _isHudVisible = true;
    private bool _isPanelOpen;


    public HudVisibility(NuiBridge nui)
    {
        _nui = nui ?? throw new ArgumentNullException(nameof(nui));
    }

    public void Start()
    {
        RegisterCommand(PanelCommand, new Action(TogglePanel), false);
        RegisterKeyMapping(PanelCommand, "Afficher le panneau de santé", "keyboard", PanelKey);
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        bool isHudVisible = !IsPauseMenuActive()
            && !IsWarningMessageActive()
            && !IsCutsceneActive()
            && !GetIsLoadingScreenActive();

        if (isHudVisible == _isHudVisible)
            return;

        _isHudVisible = isHudVisible;
        _nui.Send(NuiMessageTypes.HudVisibilityChanged, isHudVisible ? "true" : "false");
    }

    private void TogglePanel()
    {
        _isPanelOpen = !_isPanelOpen;
        _nui.Send(NuiMessageTypes.HealthPanelToggled, _isPanelOpen ? "true" : "false");
        PlaySoundFrontend(-1, "NAV_UP_DOWN", SoundSet, true);
    }
}
