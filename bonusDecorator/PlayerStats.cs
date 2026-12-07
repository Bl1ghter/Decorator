using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bonusDecorator
{
    public class PlayerStats : IPlayerStats
    {
        public int GetHealth() => 100;
        public float GetSpeed() => 5.0f;
        public int GetAttack() => 10;
    }

    public interface IPlayerStats
    {
        int GetHealth();
        float GetSpeed();
        int GetAttack();
    }
}
