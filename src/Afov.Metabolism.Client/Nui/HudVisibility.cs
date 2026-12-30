using System;
using System.Threading.Tasks;

using Afov.Metabolism.Client.Natives;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Nui;

internal sealed class HudVisibility
{
    private const int IntervalMilliseconds = 250;
    private const string PanelCommand = "healthpanel";
    private const string PanelKey = "K";

    private readonly NuiBridge _nui;
    private bool _isHudVisible = true;
    private bool _isPanelOpen;


    public HudVisibility(NuiBridge nui)
    {
        _nui = nui ?? throw new ArgumentNullException(nameof(nui));
    }

    public void Start()
    {
        KeyCommand.Register(PanelCommand, "Afficher le panneau de santé", PanelKey, TogglePanel);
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
        _nui.Send(NuiMessageTypes.HudVisibilityChanged, isHudVisible);
    }

    private void TogglePanel()
    {
        _isPanelOpen = !_isPanelOpen;
        _nui.Send(NuiMessageTypes.HealthPanelToggled, _isPanelOpen);
        MenuSound.Play("NAV_UP_DOWN");
    }
}