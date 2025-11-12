using System;

namespace GuardiansOfTheCode;

public interface IWeapon
{
    public int Damage { get; }
    void Use(IEnemy enemy);
}
