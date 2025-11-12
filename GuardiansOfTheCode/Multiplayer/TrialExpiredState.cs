using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode.Multiplayer
{
    public class TrialExpiredState : IState
    {
        private SubscriptionManager _manager;
        public TrialExpiredState(SubscriptionManager manager)
        {
            _manager = manager;
        }
        public void Expire()
        {
            throw new InvalidOperationException("Cannot expire an expired state");
        }

        public void Pay()
        {
            Console.WriteLine("Paid membership");
            _manager.CurrentState = new PaidState(_manager);
        }
    }
}
