using System;
using System.Collections.Generic;

using Afov.Metabolism.Client.Natives;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Nui;

internal sealed class TreatmentMenu
{
    private const string CommandName = "heal";
    private const string DefaultKey = "G";
    private const string CloseCallback = "closeTreatmentMenu";
    private const string UseCallback = "useConsumable";
    private const string SoundCallback = "playSound";

    private readonly NuiBridge _nui;
    private bool _isOpen;


    public TreatmentMenu(NuiBridge nui)
    {
        _nui = nui ?? throw new ArgumentNullException(nameof(nui));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        KeyCommand.Register(CommandName, "Ouvrir le menu de soin", DefaultKey, Toggle);

        eventHandlers[SyncEvents.ConsumablesUpdated] += new Action<string>(OnConsumablesUpdated);
        _nui.On(CloseCallback, _ => SetOpen(false));
        _nui.On(UseCallback, OnUseConsumable);
        _nui.On(SoundCallback, data => MenuSound.Play(data["name"].ToString()));
    }

    private void Toggle()
    {
        if (!_isOpen && IsEntityDead(PlayerPedId()))
            return;

        SetOpen(!_isOpen);
    }

    private void SetOpen(bool isOpen)
    {
        _isOpen = isOpen;
        SetNuiFocus(isOpen, isOpen);
        _nui.Send(NuiMessageTypes.TreatmentMenuToggled, isOpen);
        MenuSound.Play(isOpen ? "SELECT" : "BACK");
    }

    private void OnConsumablesUpdated(string consumablesJson)
    {
        _nui.SendJson(NuiMessageTypes.ConsumablesUpdated, consumablesJson);
    }

    private void OnUseConsumable(IDictionary<string, object> data)
    {
        BaseScript.TriggerServerEvent(
            SyncEvents.ConsumableUsed,
            data["consumableId"].ToString(),
            data["zoneId"].ToString());
    }
}