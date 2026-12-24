using System;
using System.Collections.Generic;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Metabolism.Client.Nui;

internal sealed class NuiBridge
{
    private readonly EventHandlerDictionary _eventHandlers;


    private const string UiReadyCallback = "uiReady";

    public event Action? UiReady;


    public NuiBridge(EventHandlerDictionary eventHandlers)
    {
        _eventHandlers = eventHandlers ?? throw new ArgumentNullException(nameof(eventHandlers));
    }

    public void Send(string type, string payloadJson)
    {
        API.SendNuiMessage($"{{\"type\":\"{type}\",\"payload\":{payloadJson}}}");
    }

    public void On(string callback, Action<IDictionary<string, object>> handler)
    {
        API.RegisterNuiCallbackType(callback);
        _eventHandlers[$"__cfx_nui:{callback}"] += new Action<IDictionary<string, object>, CallbackDelegate>((data, respond) =>
        {
            respond("ok");
            handler(data);
        });
    }
}