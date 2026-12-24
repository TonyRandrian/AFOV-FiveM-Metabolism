using System;
using System.Collections.Generic;

using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Nui;

using static CitizenFX.Core.Native.API;

internal sealed class TreatmentMenu
{
    private const string CommandName = "heal";
    private const string DefaultKey = "G";
    private const string CloseCallback = "closeTreatmentMenu";
    private const string UseCallback = "useConsumable";
    private const string SoundCallback = "playSound";
    private const string SoundSet = "HUD_FRONTEND_DEFAULT_SOUNDSET";

    private readonly NuiBridge _nui;
    private bool _isOpen;


    public TreatmentMenu(NuiBridge nui)
    {
        _nui = nui ?? throw new ArgumentNullException(nameof(nui));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        RegisterCommand(CommandName, new Action(Toggle), false);
        RegisterKeyMapping(CommandName, "Open treatment menu", "keyboard", DefaultKey);

        eventHandlers[SyncEvents.ConsumablesUpdated] += new Action<string>(OnConsumablesUpdated);
        _nui.On(CloseCallback, _ => SetOpen(false));
        _nui.On(UseCallback, OnUseConsumable);
        _nui.On(SoundCallback, data => PlaySound(data["name"].ToString()));
    }

    private void Toggle()
    {
        if (!_isOpen && Game.PlayerPed.IsDead)
            return;

        SetOpen(!_isOpen);
    }

    private void SetOpen(bool isOpen)
    {
        _isOpen = isOpen;
        SetNuiFocus(isOpen, isOpen);
        _nui.Send(NuiMessageTypes.TreatmentMenuToggled, isOpen ? "true" : "false");
        PlaySound(isOpen ? "SELECT" : "BACK");
    }

    private void OnConsumablesUpdated(string consumablesJson)
    {
        _nui.Send(NuiMessageTypes.ConsumablesUpdated, consumablesJson);
    }

    private void OnUseConsumable(IDictionary<string, object> data)
    {
        BaseScript.TriggerServerEvent(
            SyncEvents.ConsumableUsed, 
            data["consumableId"].ToString(),
            data["zoneId"].ToString());
    }

    private static void PlaySound(string name)
    {
        PlaySoundFrontend(-1, name, SoundSet, true);
    }
}
