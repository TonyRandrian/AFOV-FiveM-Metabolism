using System;

using Afov.Metabolism.Client.Nui;
using Afov.Metabolism.Contracts.Events;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Api;

internal sealed class GaugesListener
{
    private readonly NuiBridge _nui;


    public GaugesListener(NuiBridge nui)
    {
        _nui = nui ?? throw new ArgumentNullException(nameof(nui));
    }

    public void Start(EventHandlerDictionary eventHandlers)
    {
        eventHandlers[SyncEvents.GaugesUpdated] += new Action<string>(OnGaugesUpdated);
        _nui.UiReady += RequestGauges;
    }

    private void RequestGauges()
    {
        BaseScript.TriggerServerEvent(SyncEvents.ClientReady);
    }

    private void OnGaugesUpdated(string gaugesJson)
    {
        _nui.Send(NuiMessageTypes.GaugesUpdated, gaugesJson);
    }
}