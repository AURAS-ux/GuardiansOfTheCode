using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuardiansOfTheCode.Battlefields
{
    public class SnowyBattlefield : BattlefieldTemplate
    {
        public override string DescribeClimate()
        {
            return "The climate is freezing cold, with blizzards and icy winds sweeping across the land.";
        }

        public override string DescribeEffects()
        {
            return "The battlefield is blanketed in snow, with frozen lakes and towering ice formations creating treacherous terrain.";
        }

        public override string DescribeGround()
        {
            return "The ground is covered in a thick layer of snow and ice, making movement difficult and dangerous.";
        }
    }
}
