using System;
using System.Collections.Generic;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Nui;

internal sealed class NuiBridge
{
    private const string UiReadyCallback = "uiReady";

    public event Action? UiReady;


    public NuiBridge(EventHandlerDictionary eventHandlers)
    {
        if (eventHandlers is null)
            throw new ArgumentNullException(nameof(eventHandlers));

        API.RegisterNuiCallbackType(UiReadyCallback);
        eventHandlers[$"__cfx_nui:{UiReadyCallback}"] += new Action<IDictionary<string, object>, CallbackDelegate>(OnUiReady);
    }

    public void Send(string type, string payloadJson)
    {
        API.SendNuiMessage($"{{\"type\":\"{type}\",\"payload\":{payloadJson}}}");
    }

    private void OnUiReady(IDictionary<string, object> data, CallbackDelegate respond)
    {
        respond("ok");
        UiReady?.Invoke();
    }
}