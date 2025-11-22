using System;
using System.Drawing;
using System.Windows.Forms;
using System.Media;
using System.IO;
using System.Data;

namespace pingPong_game
{
    public partial class PlayForm : Form
    {
        int ballXSpeed = 3;
        int ballYSpeed = 3;
        int score = 0;
        const int SpeedIncreaseInterval = 5;
        const int SpeedIncrement = 2;
        int paddleMovement = 23;
        bool justBounced = false;
        int level = 0;
        private DateTime lastCollisionTime = DateTime.MinValue;
        private SoundPlayer paddleSound;
        public PlayForm()
        {
            InitializeComponent();
           
            this.KeyPreview = true;
            paddleSound = new SoundPlayer("pongEffect.wav");
            paddleSound.Load();
            gameTimer.Start();
            UpdateHighScoreDisplay();
            levelLabel.Text = $"Level: {level}";
        }
        private int GetHighScore()
        {
            string query = "SELECT MAX(Score) FROM GameScores";
            DataTable result = DataAccess.GetData(query);

            if (result == null || result.Rows.Count == 0 || result.Rows[0][0] == DBNull.Value)
            {
                return 10;
            }

            return Convert.ToInt32(result.Rows[0][0]);
        }
        private void UpdateHighScoreDisplay()
        {
            int highScore = GetHighScore();
            maxScoreLable.Text = $"High Score: {highScore}";
        }

        private void ResetGame()
        {
            ball.Left = ClientSize.Width / 2 - ball.Width / 2;
            ball.Top = ClientSize.Height / 2 - ball.Height / 2;
            paddle.Left = ClientSize.Width / 2 - paddle.Width / 2;
            score = 0;
            level = 0;
            levelLabel.Text = $"Level: {level}";
            lblScore.Text = "Score: 0";
            ballXSpeed = 3;
            ballYSpeed = 3;
            paddleMovement = 23;
            justBounced = false;
            gameTimer.Start();
        }

        private void gameTimer_Tick_1(object sender, EventArgs e)
        {
            if ((DateTime.Now - lastCollisionTime).TotalMilliseconds > 200) 
            {
                paddle.FillColor = Color.Black;
            }
            ball.Left += ballXSpeed;
            ball.Top += ballYSpeed;

            if (ball.Left <= 0 || ball.Right >= ClientSize.Width)
            {
                ballXSpeed = -ballXSpeed;
            }

            if (ball.Top <= 0)
            {
                ballYSpeed = -ballYSpeed;
            }

            if (ball.Bottom >= paddle.Top &&
                ball.Bottom <= paddle.Top + Math.Abs(ballYSpeed) &&
                ball.Right > paddle.Left &&
                ball.Left < paddle.Right &&
                !justBounced)
            {
                try
                {
                    //paddleSound.Play();
                }
                catch { }
                paddleSound.Play();
                paddle.FillColor = Color.Blue;
                lastCollisionTime = DateTime.Now;

                int ballCenter = ball.Left + ball.Width / 2;
                int paddleCenter = paddle.Left + paddle.Width / 2;
                double normalizedHit = (double)(ballCenter - paddleCenter) / (paddle.Width / 2);

                if (Math.Abs(normalizedHit) < 0.1) 
                {
                    normalizedHit = normalizedHit < 0 ? -0.2 : 0.2; 
                }
                ballXSpeed = (int)(normalizedHit * 8);
                ballYSpeed = -Math.Abs(ballYSpeed);
                score++;
                lblScore.Text = $"Score: {score}";

                if (score % SpeedIncreaseInterval == 0)
                {
                    IncreaseBallSpeed();
                }

                justBounced = true;
            }
            else if (ball.Bottom < paddle.Top)
            {
                justBounced = false;
            }

            if (ball.Top > ClientSize.Height)
            {
                gameTimer.Stop();
                MessageBox.Show($"Game Over! Final Score: {score}", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string query = $"INSERT INTO GameScores (PlayerName, Score, LevelReached,BallSpeed,DateAchieved) VALUES ('Prottoy', {score},{level},{ballYSpeed},GETDATE())";
                if (DataAccess.Execute(query))
                {
                    MessageBox.Show("Score saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateHighScoreDisplay();
                }
                else
                {
                    MessageBox.Show("Failed to save score.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                ResetGame();
            }
        }

        private void IncreaseBallSpeed()
        {
            int signX = Math.Sign(ballXSpeed);
            int signY = Math.Sign(ballYSpeed);
            ballXSpeed = signX * (Math.Abs(ballXSpeed) + SpeedIncrement);
            ballYSpeed = signY * (Math.Abs(ballYSpeed) + SpeedIncrement);
            paddleMovement += 3;
            level++;
            levelLabel.Text = $"Level: {level}";
        }

        private void Form1_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A && paddle.Left > 0)
            {
                paddle.Left -= paddleMovement;
            }
            else if (e.KeyCode == Keys.D && paddle.Right < ClientSize.Width)
            {
                paddle.Left += paddleMovement;
            }
        }
    }
}