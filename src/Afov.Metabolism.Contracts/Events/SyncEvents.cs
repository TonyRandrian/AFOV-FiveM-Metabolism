namespace Afov.Metabolism.Contracts.Events;

public static class SyncEvents
{
    public const string ClientReady = "metabolism:sync:clientReady";
    public const string GaugesUpdated = "metabolism:sync:gaugesUpdated";
    public const string EffectsUpdated = "metabolism:sync:effectsUpdated";
    public const string AnimationsUpdated = "metabolism:sync:animationsUpdated";
    public const string ActivityChanged = "metabolism:sync:activityChanged";
    public const string RestrictionsUpdated = "metabolism:sync:restrictionsUpdated";
    public const string CharacterDied = "metabolism:sync:characterDied"; /// server to client
    public const string PlayerDied = "metabolism:sync:playerDied"; /// client to server
    public const string PlayerRespawned = "metabolism:sync:playerRespawned";
    public const string PlayerDamaged = "metabolism:sync:playerDamaged";
    public const string ConsumablesUpdated = "metabolism:sync:consumablesUpdated";
    public const string ConsumableUsed = "metabolism:sync:consumableUsed";
    public const string BladderAccident = "metabolism:sync:bladderAccident";
    public const string GroundShotFired = "metabolism:sync:groundShotFired"; /// client to server
    public const string GroundShot = "metabolism:sync:groundShot"; /// server to clients
}
