namespace _Project.Scripts
{
    public interface IDamageable
    {
        int Hp { get; set; }
        void TakeDamage(int damage);
    }
}