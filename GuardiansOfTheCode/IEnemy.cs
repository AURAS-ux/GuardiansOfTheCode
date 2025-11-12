using System;

namespace GuardiansOfTheCode;

public interface IEnemy
{
    public int Health { get; set; }
    public int Level { get; }
    public int OvertimeDamage { get; set; }
    public int Armor { get; set; }
    public bool Paralyzed { get; set; }
    public int ParalyzedFor { get; set; }
    int Attack(PrimaryPlayer player);
    void Defend(PrimaryPlayer player);
}
