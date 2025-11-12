using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public interface ICardComponent
    {
        void Add(ICardComponent cardComponent);
        bool Remove(ICardComponent cardComponent);
        ICardComponent Get(int index);
        string Display();
    }
}
