using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode
{
    public class FireStaff : IWeapon
    {
        private int _damage;
        private int _armorDamage;
        public int Damage => _damage;
        public int ArmorDamage => _armorDamage;

        public FireStaff(int damage, int armorDamage)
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
}
