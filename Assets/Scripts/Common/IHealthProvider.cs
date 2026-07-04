namespace Adbagture.Common
{
    public interface IHealthProvider
    {
        float CurrentHealth { get; }
        float MaxHealth { get; }
    }
}
