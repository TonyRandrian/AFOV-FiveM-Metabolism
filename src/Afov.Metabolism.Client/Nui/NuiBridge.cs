using System;
using System.Collections.Generic;
using System.Globalization;

using CitizenFX.Core;

using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Nui;

internal sealed class NuiBridge
{
    private readonly EventHandlerDictionary _eventHandlers;


    public NuiBridge(EventHandlerDictionary eventHandlers)
    {
        _eventHandlers = eventHandlers ?? throw new ArgumentNullException(nameof(eventHandlers));
    }

    public void Send(string type, bool payload)
    {
        SendJson(type, payload ? "true" : "false");
    }

    public void Send(string type, float payload)
    {
        SendJson(type, payload.ToString(CultureInfo.InvariantCulture));
    }

    public void SendJson(string type, string payloadJson)
    {
        SendNuiMessage($"{{\"type\":\"{type}\",\"payload\":{payloadJson}}}");
    }

    public void On(string callback, Action<IDictionary<string, object>> handler)
    {
        RegisterNuiCallbackType(callback);
        _eventHandlers[$"__cfx_nui:{callback}"] += new Action<IDictionary<string, object>, CallbackDelegate>((data, respond) =>
        {
            respond("ok");
            handler(data);
        });
    }
}