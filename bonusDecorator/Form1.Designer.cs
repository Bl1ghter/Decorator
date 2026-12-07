namespace bonusDecorator
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSpeed = new System.Windows.Forms.Button();
            this.BtnHealth = new System.Windows.Forms.Button();
            this.btnAttack = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSpeed
            // 
            this.btnSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnSpeed.Location = new System.Drawing.Point(321, 123);
            this.btnSpeed.Name = "btnSpeed";
            this.btnSpeed.Size = new System.Drawing.Size(87, 46);
            this.btnSpeed.TabIndex = 0;
            this.btnSpeed.Text = "Speed";
            this.btnSpeed.UseVisualStyleBackColor = true;
            this.btnSpeed.Click += new System.EventHandler(this.btnSpeed_Click);
            // 
            // BtnHealth
            // 
            this.BtnHealth.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.BtnHealth.Location = new System.Drawing.Point(321, 193);
            this.BtnHealth.Name = "BtnHealth";
            this.BtnHealth.Size = new System.Drawing.Size(87, 46);
            this.BtnHealth.TabIndex = 1;
            this.BtnHealth.Text = "Health";
            this.BtnHealth.UseVisualStyleBackColor = true;
            this.BtnHealth.Click += new System.EventHandler(this.BtnHealth_Click);
            // 
            // btnAttack
            // 
            this.btnAttack.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnAttack.Location = new System.Drawing.Point(321, 270);
            this.btnAttack.Name = "btnAttack";
            this.btnAttack.Size = new System.Drawing.Size(87, 46);
            this.btnAttack.TabIndex = 2;
            this.btnAttack.Text = "Attack";
            this.btnAttack.UseVisualStyleBackColor = true;
            this.btnAttack.Click += new System.EventHandler(this.btnAttack_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnAttack);
            this.Controls.Add(this.BtnHealth);
            this.Controls.Add(this.btnSpeed);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSpeed;
        private System.Windows.Forms.Button BtnHealth;
        private System.Windows.Forms.Button btnAttack;
    }
}

