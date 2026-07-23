namespace DungeonCrawler
{
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(float amount);
        void Die();
    }
}
