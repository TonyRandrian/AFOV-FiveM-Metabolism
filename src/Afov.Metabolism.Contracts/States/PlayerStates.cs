namespace Afov.Metabolism.Contracts.States;

/// Values attached to a player (state bags)
public static class PlayerStates
{

    /// Written by the metabolism: 0 = clean, 1 = as many flies as possible
    public const string Flies = "metabolism:flies";

    /// Written by the metabolism, read by the other resources
    public const string IsDead = "metabolism:isDead";

    /// Written by the inventory, read by the metabolism
    public const string CarriedKg = "metabolism:carriedKg";

    /// Written by the skin, read by the metabolism
    public const string ClothingCelsius = "metabolism:clothingCelsius";
}
