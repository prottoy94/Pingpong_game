namespace pingPong_game
{
    partial class PlayForm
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
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.ball = new Guna.UI2.WinForms.Guna2Panel();
            this.paddle = new Guna.UI2.WinForms.Guna2Panel();
            this.lblScore = new ReaLTaiizor.Controls.DungeonLabel();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.maxScoreLable = new ReaLTaiizor.Controls.DungeonLabel();
            this.levelLabel = new ReaLTaiizor.Controls.DungeonLabel();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 10;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick_1);
            // 
            // ball
            // 
            this.ball.AutoRoundedCorners = true;
            this.ball.BackColor = System.Drawing.Color.Transparent;
            this.ball.BorderRadius = 24;
            this.ball.BorderThickness = 1;
            this.ball.FillColor = System.Drawing.Color.Red;
            this.ball.Location = new System.Drawing.Point(196, 12);
            this.ball.Name = "ball";
            this.ball.Size = new System.Drawing.Size(56, 51);
            this.ball.TabIndex = 0;
            // 
            // paddle
            // 
            this.paddle.AutoRoundedCorners = true;
            this.paddle.BackColor = System.Drawing.Color.Transparent;
            this.paddle.FillColor = System.Drawing.Color.Black;
            this.paddle.Location = new System.Drawing.Point(240, 517);
            this.paddle.Name = "paddle";
            this.paddle.Size = new System.Drawing.Size(200, 10);
            this.paddle.TabIndex = 1;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.Transparent;
            this.lblScore.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.ForeColor = System.Drawing.Color.Black;
            this.lblScore.Location = new System.Drawing.Point(529, 58);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(82, 22);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "lblScore";
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.Animated = true;
            this.guna2ControlBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox1.BorderRadius = 7;
            this.guna2ControlBox1.ControlBoxStyle = Guna.UI2.WinForms.Enums.ControlBoxStyle.Custom;
            this.guna2ControlBox1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.guna2ControlBox1.HoverState.FillColor = System.Drawing.Color.Red;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.White;
            this.guna2ControlBox1.Location = new System.Drawing.Point(657, 2);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.PressedColor = System.Drawing.Color.Gray;
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 37);
            this.guna2ControlBox1.TabIndex = 3;
            // 
            // maxScoreLable
            // 
            this.maxScoreLable.AutoSize = true;
            this.maxScoreLable.BackColor = System.Drawing.Color.Transparent;
            this.maxScoreLable.Font = new System.Drawing.Font("Britannic Bold", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maxScoreLable.ForeColor = System.Drawing.Color.OliveDrab;
            this.maxScoreLable.Location = new System.Drawing.Point(529, 91);
            this.maxScoreLable.Name = "maxScoreLable";
            this.maxScoreLable.Size = new System.Drawing.Size(132, 20);
            this.maxScoreLable.TabIndex = 4;
            this.maxScoreLable.Text = "dungeonLabel1";
            // 
            // levelLabel
            // 
            this.levelLabel.AutoSize = true;
            this.levelLabel.BackColor = System.Drawing.Color.Transparent;
            this.levelLabel.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.levelLabel.ForeColor = System.Drawing.Color.Red;
            this.levelLabel.Location = new System.Drawing.Point(529, 122);
            this.levelLabel.Name = "levelLabel";
            this.levelLabel.Size = new System.Drawing.Size(145, 22);
            this.levelLabel.TabIndex = 5;
            this.levelLabel.Text = "dungeonLabel1";
            // 
            // PlayForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(703, 530);
            this.Controls.Add(this.levelLabel);
            this.Controls.Add(this.maxScoreLable);
            this.Controls.Add(this.guna2ControlBox1);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.paddle);
            this.Controls.Add(this.ball);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximumSize = new System.Drawing.Size(703, 530);
            this.MinimumSize = new System.Drawing.Size(703, 530);
            this.Name = "PlayForm";
            this.Text = "Form1";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Timer gameTimer;
        private Guna.UI2.WinForms.Guna2Panel ball;
        private Guna.UI2.WinForms.Guna2Panel paddle;
        private ReaLTaiizor.Controls.DungeonLabel lblScore;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private ReaLTaiizor.Controls.DungeonLabel maxScoreLable;
        private ReaLTaiizor.Controls.DungeonLabel levelLabel;
    }
}

