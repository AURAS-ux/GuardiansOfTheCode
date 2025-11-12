using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode.Battlefields
{
    public abstract class BattlefieldTemplate
    {
        public string DescribeSky()
        {
            return "The sky is vast and endless, filled with swirling clouds and distant stars.";
        }
        public abstract string DescribeGround();
        public abstract string DescribeClimate();

        public abstract string DescribeEffects();
        public string Describe()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine(DescribeSky());
            stringBuilder.AppendLine("\r\n");
            stringBuilder.AppendLine(DescribeGround());
            stringBuilder.AppendLine("\r\n");
            stringBuilder.AppendLine(DescribeClimate());
            stringBuilder.AppendLine("\r\n");
            stringBuilder.AppendLine(DescribeEffects());
            stringBuilder.AppendLine("\r\n");
            return stringBuilder.ToString();
        }
    }
}
