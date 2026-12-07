using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bonusDecorator
{
    public partial class Form1 : Form
    {
        public PlayerStats playerStats = new PlayerStats();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSpeed_Click(object sender, EventArgs e)
        {
            SpeedBonus speedBonus = new SpeedBonus(playerStats);

            MessageBox.Show("Speed: " + speedBonus.GetSpeed());
        }

        private void BtnHealth_Click(object sender, EventArgs e)
        {
            HealthBonus healthBonus = new HealthBonus(playerStats);

            MessageBox.Show("Health: " + healthBonus.GetHealth());
        }

        private void btnAttack_Click(object sender, EventArgs e)
        {
            AttackBonus attackBonus = new AttackBonus(playerStats);

            MessageBox.Show("Attack: " + attackBonus.GetAttack());
        }
    }
}
