using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bonusDecorator
{
    public class DecoratedBonus : Bonus
    {
        protected IPlayerStats playerStats { get; set; }
        public DecoratedBonus(IPlayerStats playerStats)
        {
            this.playerStats = playerStats;
        }

        public virtual int GetHealth() => playerStats.GetHealth();
        public virtual float GetSpeed() => playerStats.GetSpeed();
        public virtual int GetAttack() => playerStats.GetAttack();
    }
}
