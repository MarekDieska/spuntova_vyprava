// Anything that can take damage, e.g. the player and bosses.
public interface IDamageable
{
    void TakeDamage(int amount); // Mostly it will be just one
}
