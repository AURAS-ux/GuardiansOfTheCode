using GuardiansOfTheCode.Events;
using GuardiansOfTheCode.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode.Observer
{
    public class HealthChangedObserver
    {
        private IDamageIndicator _strategy;

        public HealthChangedObserver(IDamageIndicator strategy)
        {
            _strategy = strategy;
        }
        public void WatchPlayerHealth(PrimaryPlayer player)
        {
            player.RegisterObserver(Handler);
        }

        private void Handler(object sender, HealthChangedEventArgs e)
        {
            int damage = e.Damage;
            int health = e.Health;
            _strategy.NotifyAboutDamage(damage, health);
        }
    }
}
