using static CitizenFX.Core.Native.API;

namespace Afov.Metabolism.Client.Natives;

internal static class Peds
{
    private const int PlayerNotNearby = -1;
    private const int NormalFall = 0;


    /// Null when this player is too far away to exist on this client
    public static int? FindByServerId(int serverId)
    {
        int player = GetPlayerFromServerId(serverId);

        return player == PlayerNotNearby ? null : GetPlayerPed(player);
    }

    public static void MakeFall(int ped, int milliseconds)
    {
        SetPedToRagdoll(ped, milliseconds, milliseconds, NormalFall, true, true, false);
    }
}
