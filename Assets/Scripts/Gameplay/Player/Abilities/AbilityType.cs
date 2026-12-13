using System;

// Abilities the player can unlock. Each one is a separate bit, so more of them can be stored in one value.
[Flags]
public enum AbilityType
{
    None = 0,
    DoubleJump = 1 << 0,
    Dash = 1 << 1,
    GrapplingHook = 1 << 2,
    Glide = 1 << 3
}