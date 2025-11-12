using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode.Multiplayer
{
    public class OnTrialState : IState
    {
        private SubscriptionManager _manager;
        public OnTrialState(SubscriptionManager manager)
        {
            _manager = manager;
        }
        public void Expire()
        {
            Console.WriteLine("Trial expired");
            _manager.CurrentState = new TrialExpiredState(_manager);
        }

        public void Pay()
        {
            Console.WriteLine("paid membership acquired");
            _manager.CurrentState = new PaidState(_manager);
        }
    }
}
