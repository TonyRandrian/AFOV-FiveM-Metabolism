using Afov.Metabolism.Client.Api;
using Afov.Metabolism.Client.Nui;

using CitizenFX.Core;

namespace Afov.Metabolism.Client.Bootstrap;

public sealed class ClientMain : BaseScript
{
    public ClientMain()
    {
        NuiBridge nui = new(EventHandlers);
        new GaugesListener(nui).Start(EventHandlers);

        Debug.WriteLine("[Metabolism] Client started");
    }
}