using System;

namespace GuardiansOfTheCode;

public class Sword : IWeapon
{
    private int _damage;
    private int _armorDamage;
    public int Damage => _damage;
    public int ArmorDamage => _armorDamage;

    public Sword(int damage, int armorDamage)
    {
        _damage = damage;
        _armorDamage = armorDamage;
    }

    public void Use(IEnemy enemy)
    {
        enemy.Health -= _damage;
        enemy.Armor -= _armorDamage;
    }
}
