using UnityEngine;

public static class Tags
{
    public const string PLAYER = "Player";
}
public static class Layers
{
    public const string GROUND = "Ground";
}

public static class Anims
{
    public static readonly int LEAF_USED = Animator.StringToHash("LeafUsed");
    public static readonly int IS_MOVING = Animator.StringToHash("IsMoving");
    public static readonly int IS_LIGHT = Animator.StringToHash("IsLight");
    public static readonly int DEATH = Animator.StringToHash("Death");
}

public static class Scenes
{
    public const string MENU_SCENE = "MainMenu";
}

public static class AbilitiesNames
{
    public const string DOUBLE_JUMP = "Double Jump";
    public const string DASH = "Dash";
    public const string GRAPPLING_HOOK = "Grappling Hook";
    public const string GLIDE = "Glide";
}