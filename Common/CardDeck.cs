using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class CardDeck : ICardComponent
    {
        private List<ICardComponent> _components = new List<ICardComponent>();

        public void Add(ICardComponent cardComponent)
        {
            _components.Add(cardComponent);
        }

        public string Display()
        {
            StringBuilder builder = new StringBuilder();
            foreach (var component in _components)
            {
                builder.AppendLine(component.Display() + "\r\n");
            }
            return builder.ToString();
        }

        public ICardComponent Get(int index)
        {
            return _components[index];
        }

        public bool Remove(ICardComponent cardComponent)
        {
            return _components.Remove(cardComponent);
        }
    }
}
