using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bonusDecorator
{
    public class Bonus
    {
        public string name { get; set; }

        public virtual void UseBonus(PlayerStats playerStats)
        {
            MessageBox.Show("Using bonus: " + name);
        }
    }
}
