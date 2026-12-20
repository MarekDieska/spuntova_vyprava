using UnityEngine;

// Names of the object tags.
public static class Tags
{
    public const string PLAYER = "Player";
}
// Names of the physics layers.
public static class Layers
{
    public const string GROUND = "Ground";
}

// Animator parameters stored as hashes, which is faster than using their names every frame.
public static class Anims
{
    public static readonly int LEAF_USED = Animator.StringToHash("LeafUsed");
    public static readonly int IS_MOVING = Animator.StringToHash("IsMoving");
    public static readonly int IS_LIGHT = Animator.StringToHash("IsLight");
    public static readonly int DEATH = Animator.StringToHash("Death");
    public static readonly int IS_GROUNDED = Animator.StringToHash("IsGrounded");
    public static readonly int VELOCITY_Y = Animator.StringToHash("VelocityY");
    public static readonly int LAND = Animator.StringToHash("Land");
}

// Names of the scenes loaded from code.
public static class Scenes
{
    public const string MENU_SCENE = "MainMenu";
}

// Names of the abilities shown to the player.
public static class AbilitiesNames
{
    public const string DOUBLE_JUMP = "Double Jump";
    public const string DASH = "Dash";
    public const string GRAPPLING_HOOK = "Grappling Hook";
    public const string GLIDE = "Glide";
}