namespace Afov.Metabolism.Contracts.Enums;

public static class DamageSources
{
    public const string Firearm = "Firearm";
    public const string Melee = "Melee";
    public const string Unarmed = "Unarmed";
    public const string Vehicle = "Vehicle";
    public const string Fall = "Fall";
    public const string Explosion = "Explosion";
    public const string Fire = "Fire";
    public const string Environment = "Environment";
    public const string Other = "Other";

    public static readonly string[] All =
        [
            Firearm, Melee, Unarmed, Vehicle, Fall, Explosion, Fire, Environment, Other
        ];
}
