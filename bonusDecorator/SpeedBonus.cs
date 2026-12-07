using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bonusDecorator
{
    public class SpeedBonus : DecoratedBonus
    {
        public SpeedBonus(IPlayerStats playerStats) : base(playerStats)
        {
        }

        public override float GetSpeed() => playerStats.GetSpeed() + 2.5f;

    }

    public class AttackBonus : DecoratedBonus
    {
        public AttackBonus(IPlayerStats playerStats) : base(playerStats)
        {
        }

        public override int GetAttack() => playerStats.GetAttack() * 2;
    }

    public class HealthBonus : DecoratedBonus
    {
        public HealthBonus(IPlayerStats player) : base(player) { }

        public override int GetHealth() => playerStats.GetHealth() + 50;
    }
}
