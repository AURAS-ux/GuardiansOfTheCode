using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode.Strategies
{
    public class CriticalHealthIndicator : IDamageIndicator
    {
        public void NotifyAboutDamage(int health, int damage)
        {
            if(health <= 20)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"CRITICAL HEALTH!! {damage} damage taken" +
                    $", {health} HP remaining");
                Console.ResetColor();
            }
        }
    }
}
