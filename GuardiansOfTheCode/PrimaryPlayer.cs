using Common;
using GuardiansOfTheCode.Events;
using Newtonsoft.Json;

namespace GuardiansOfTheCode;

public sealed class PrimaryPlayer
{
    private static PrimaryPlayer _instance;
    private int _health;
    public string Name { get; set; }
    public int Level { get; set; }
    public IWeapon Weapon { get; set; }
    public int Armor { get; set; }
    public int Health
    {
        get
        {
            return _health;
        }
        private set
        {
            _health = Health;
            HealthChanged?.Invoke(this, new HealthChangedEventArgs(Health));
        }
    }

    private event EventHandler<HealthChangedEventArgs> HealthChanged;

    public void RegisterObserver(EventHandler<HealthChangedEventArgs> observer)
    {
        HealthChanged += observer;
    }

    public void UnregisterObserver(EventHandler<HealthChangedEventArgs> observer)
    {
        HealthChanged -= observer;
    }

    public Card[] Cards { get; set; }

    static PrimaryPlayer()
    {
        _instance = new PrimaryPlayer()
        {
            Name = "Hero",
            Level = 1,
            Armor = 25,
            Health = 100
        };
    }
    public static PrimaryPlayer Instance {
        get
        {
            return _instance;
        } 
    }

    private PrimaryPlayer()
    {
        
    }

    public void Hit(int damage)
    {
        Health -= damage;
    }
}
