namespace Zombie_shooter
{
    partial class frmZombieShooter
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
            this.components = new System.ComponentModel.Container();
            this.lblAmmo = new System.Windows.Forms.Label();
            this.lblKills = new System.Windows.Forms.Label();
            this.lblHealth = new System.Windows.Forms.Label();
            this.pgbHealth = new System.Windows.Forms.ProgressBar();
            this.picZombie1 = new System.Windows.Forms.PictureBox();
            this.pecZombie2 = new System.Windows.Forms.PictureBox();
            this.picPlayer = new System.Windows.Forms.PictureBox();
            this.picZombie3 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblRound = new System.Windows.Forms.Label();
            this.lblSprint = new System.Windows.Forms.Label();
            this.pgbSprint = new System.Windows.Forms.ProgressBar();
            ((System.ComponentModel.ISupportInitialize)(this.picZombie1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pecZombie2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picZombie3)).BeginInit();
            this.SuspendLayout();
            // 
            // lblAmmo
            // 
            this.lblAmmo.AutoSize = true;
            this.lblAmmo.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmmo.ForeColor = System.Drawing.Color.White;
            this.lblAmmo.Location = new System.Drawing.Point(41, 23);
            this.lblAmmo.Name = "lblAmmo";
            this.lblAmmo.Size = new System.Drawing.Size(108, 26);
            this.lblAmmo.TabIndex = 0;
            this.lblAmmo.Text = "Ammo: 0";
            // 
            // lblKills
            // 
            this.lblKills.AutoSize = true;
            this.lblKills.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKills.ForeColor = System.Drawing.Color.White;
            this.lblKills.Location = new System.Drawing.Point(207, 23);
            this.lblKills.Name = "lblKills";
            this.lblKills.Size = new System.Drawing.Size(85, 26);
            this.lblKills.TabIndex = 1;
            this.lblKills.Text = "Kills: 0";
            // 
            // lblHealth
            // 
            this.lblHealth.AutoSize = true;
            this.lblHealth.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHealth.ForeColor = System.Drawing.Color.White;
            this.lblHealth.Location = new System.Drawing.Point(455, 25);
            this.lblHealth.Name = "lblHealth";
            this.lblHealth.Size = new System.Drawing.Size(88, 26);
            this.lblHealth.TabIndex = 2;
            this.lblHealth.Text = "Health:";
            // 
            // pgbHealth
            // 
            this.pgbHealth.Location = new System.Drawing.Point(549, 27);
            this.pgbHealth.Name = "pgbHealth";
            this.pgbHealth.Size = new System.Drawing.Size(136, 24);
            this.pgbHealth.TabIndex = 3;
            // 
            // picZombie1
            // 
            this.picZombie1.Image = global::Zombie_shooter.Properties.Resources.zdown;
            this.picZombie1.Location = new System.Drawing.Point(37, 83);
            this.picZombie1.Name = "picZombie1";
            this.picZombie1.Size = new System.Drawing.Size(71, 71);
            this.picZombie1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picZombie1.TabIndex = 4;
            this.picZombie1.TabStop = false;
            this.picZombie1.Tag = "zombie";
            // 
            // pecZombie2
            // 
            this.pecZombie2.Image = global::Zombie_shooter.Properties.Resources.zdown;
            this.pecZombie2.Location = new System.Drawing.Point(645, 89);
            this.pecZombie2.Name = "pecZombie2";
            this.pecZombie2.Size = new System.Drawing.Size(71, 71);
            this.pecZombie2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pecZombie2.TabIndex = 5;
            this.pecZombie2.TabStop = false;
            this.pecZombie2.Tag = "zombie";
            // 
            // picPlayer
            // 
            this.picPlayer.Image = global::Zombie_shooter.Properties.Resources.up;
            this.picPlayer.Location = new System.Drawing.Point(321, 161);
            this.picPlayer.Name = "picPlayer";
            this.picPlayer.Size = new System.Drawing.Size(71, 100);
            this.picPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picPlayer.TabIndex = 6;
            this.picPlayer.TabStop = false;
            // 
            // picZombie3
            // 
            this.picZombie3.Image = global::Zombie_shooter.Properties.Resources.zdown;
            this.picZombie3.Location = new System.Drawing.Point(362, 339);
            this.picZombie3.Name = "picZombie3";
            this.picZombie3.Size = new System.Drawing.Size(71, 71);
            this.picZombie3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picZombie3.TabIndex = 7;
            this.picZombie3.TabStop = false;
            this.picZombie3.Tag = "zombie";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 20;
            this.timer1.Tick += new System.EventHandler(this.gameEngine);
            // 
            // lblRound
            // 
            this.lblRound.AutoSize = true;
            this.lblRound.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRound.ForeColor = System.Drawing.Color.White;
            this.lblRound.Location = new System.Drawing.Point(316, 23);
            this.lblRound.Name = "lblRound";
            this.lblRound.Size = new System.Drawing.Size(108, 26);
            this.lblRound.TabIndex = 9;
            this.lblRound.Text = "Round: 0";
            // 
            // lblSprint
            // 
            this.lblSprint.AutoSize = true;
            this.lblSprint.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSprint.ForeColor = System.Drawing.Color.White;
            this.lblSprint.Location = new System.Drawing.Point(691, 25);
            this.lblSprint.Name = "lblSprint";
            this.lblSprint.Size = new System.Drawing.Size(82, 26);
            this.lblSprint.TabIndex = 10;
            this.lblSprint.Text = "Sprint:";
            // 
            // pgbSprint
            // 
            this.pgbSprint.Location = new System.Drawing.Point(775, 27);
            this.pgbSprint.Name = "pgbSprint";
            this.pgbSprint.Size = new System.Drawing.Size(136, 24);
            this.pgbSprint.TabIndex = 11;
            // 
            // frmZombieShooter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(923, 666);
            this.Controls.Add(this.pgbSprint);
            this.Controls.Add(this.lblSprint);
            this.Controls.Add(this.lblRound);
            this.Controls.Add(this.picZombie3);
            this.Controls.Add(this.picPlayer);
            this.Controls.Add(this.pecZombie2);
            this.Controls.Add(this.picZombie1);
            this.Controls.Add(this.pgbHealth);
            this.Controls.Add(this.lblHealth);
            this.Controls.Add(this.lblKills);
            this.Controls.Add(this.lblAmmo);
            this.Name = "frmZombieShooter";
            this.Text = "Zombie Shooter";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.keyisdown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.keyisup);
            ((System.ComponentModel.ISupportInitialize)(this.picZombie1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pecZombie2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picZombie3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAmmo;
        private System.Windows.Forms.Label lblKills;
        private System.Windows.Forms.Label lblHealth;
        private System.Windows.Forms.ProgressBar pgbHealth;
        private System.Windows.Forms.PictureBox picZombie1;
        private System.Windows.Forms.PictureBox pecZombie2;
        private System.Windows.Forms.PictureBox picPlayer;
        private System.Windows.Forms.PictureBox picZombie3;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblRound;
        private System.Windows.Forms.Label lblSprint;
        private System.Windows.Forms.ProgressBar pgbSprint;
    }
}

