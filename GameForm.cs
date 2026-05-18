using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CarRacingGame
{
    public partial class GameForm : Form
    {
        private System.Windows.Forms.Timer gameTimer;
        private PlayerCar player;
        private List<EnemyCar> enemies;
        private Random random;
        private int score;
        private int roadOffset;
        private bool gameOver;
        private bool gameStarted;
        private int enemySpawnCounter;
        private const int ENEMY_SPAWN_RATE = 50; // Lower = more frequent
        private const int ROAD_SPEED = 5;
        private const int PLAYER_SPEED = 7;

        // Road lanes (x positions)
        private readonly int[] lanes = { 100, 200, 300, 400 };

        public GameForm()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeComponent()
        {
            this.Text = "Car Racing Game";
            this.Size = new Size(500, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.DoubleBuffered = true;
            this.BackColor = Color.DarkGray;
            this.KeyPreview = true;
            this.Paint += GameForm_Paint;
            this.KeyDown += GameForm_KeyDown;
            this.KeyUp += GameForm_KeyUp;
        }

        private void InitializeGame()
        {
            player = new PlayerCar(200, 550);
            enemies = new List<EnemyCar>();
            random = new Random();
            score = 0;
            roadOffset = 0;
            gameOver = false;
            gameStarted = false;
            enemySpawnCounter = 0;

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameStarted)
            {
                Invalidate();
                return;
            }

            if (gameOver)
            {
                Invalidate();
                return;
            }

            // Update road animation
            roadOffset += ROAD_SPEED;
            if (roadOffset >= 40)
                roadOffset = 0;

            // Spawn enemies
            enemySpawnCounter++;
            if (enemySpawnCounter >= ENEMY_SPAWN_RATE)
            {
                SpawnEnemy();
                enemySpawnCounter = 0;
            }

            // Update enemies
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                enemies[i].Y += (int)enemies[i].Speed;
                
                // Remove enemies that are off screen
                if (enemies[i].Y > this.Height)
                {
                    enemies.RemoveAt(i);
                    score += 10;
                }
            }

            // Check collisions
            CheckCollisions();

            // Increase difficulty over time
            if (score > 0 && score % 100 == 0)
            {
                foreach (var enemy in enemies)
                {
                    enemy.Speed = Math.Min(enemy.Speed + 0.5f, 12);
                }
            }

            Invalidate();
        }

        private void SpawnEnemy()
        {
            // Choose a random lane
            int lane = lanes[random.Next(lanes.Length)];
            float speed = 3 + (float)random.NextDouble() * 3; // Speed between 3-6
            enemies.Add(new EnemyCar(lane, -60, speed));
        }

        private void CheckCollisions()
        {
            Rectangle playerRect = new Rectangle(
                player.X - 20, 
                player.Y - 30, 
                40, 
                60
            );

            foreach (var enemy in enemies)
            {
                Rectangle enemyRect = new Rectangle(
                    enemy.X - 20, 
                    enemy.Y - 30, 
                    40, 
                    60
                );

                if (playerRect.IntersectsWith(enemyRect))
                {
                    gameOver = true;
                    gameTimer.Stop();
                    break;
                }
            }
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!gameStarted && e.KeyCode == Keys.Space)
            {
                gameStarted = true;
                return;
            }

            if (gameOver && e.KeyCode == Keys.R)
            {
                RestartGame();
                return;
            }

            if (gameOver || !gameStarted)
                return;

            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.A:
                    player.MoveLeft(PLAYER_SPEED);
                    // Keep player in bounds
                    if (player.X < 80)
                        player.X = 80;
                    break;
                case Keys.Right:
                case Keys.D:
                    player.MoveRight(PLAYER_SPEED);
                    // Keep player in bounds
                    if (player.X > 420)
                        player.X = 420;
                    break;
            }
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            // Can be used for smooth movement if needed
        }

        private void RestartGame()
        {
            player = new PlayerCar(200, 550);
            enemies.Clear();
            score = 0;
            roadOffset = 0;
            gameOver = false;
            gameStarted = false;
            enemySpawnCounter = 0;
            gameTimer.Start();
        }

        private void GameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw road
            DrawRoad(g);

            // Draw start screen
            if (!gameStarted)
            {
                DrawStartScreen(g);
                return;
            }

            // Draw game over screen
            if (gameOver)
            {
                DrawGameOverScreen(g);
                return;
            }

            // Draw player car
            DrawCar(g, player.X, player.Y, Color.Blue);

            // Draw enemy cars
            foreach (var enemy in enemies)
            {
                DrawCar(g, enemy.X, enemy.Y, Color.Red);
            }

            // Draw score
            DrawScore(g);
        }

        private void DrawRoad(Graphics g)
        {
            // Draw road background
            g.FillRectangle(Brushes.Black, 70, 0, 360, this.Height);

            // Draw road markings (center lines)
            int lineHeight = 40;
            int lineSpacing = 60;
            int startY = -roadOffset;

            while (startY < this.Height)
            {
                g.FillRectangle(Brushes.Yellow, 245, startY, 10, lineHeight);
                startY += lineSpacing;
            }

            // Draw lane dividers
            for (int i = 1; i < lanes.Length; i++)
            {
                int x = lanes[i] - 5;
                int y = -roadOffset;
                while (y < this.Height)
                {
                    g.FillRectangle(Brushes.White, x, y, 2, 20);
                    y += 30;
                }
            }

            // Draw road edges
            g.FillRectangle(Brushes.White, 70, 0, 5, this.Height);
            g.FillRectangle(Brushes.White, 425, 0, 5, this.Height);
        }

        private void DrawCar(Graphics g, int x, int y, Color color)
        {
            // Car body
            g.FillRectangle(new SolidBrush(color), x - 20, y - 25, 40, 50);
            
            // Car windows
            g.FillRectangle(Brushes.LightBlue, x - 15, y - 20, 30, 15);
            
            // Car wheels
            g.FillEllipse(Brushes.Black, x - 25, y - 15, 10, 10);
            g.FillEllipse(Brushes.Black, x + 15, y - 15, 10, 10);
            g.FillEllipse(Brushes.Black, x - 25, y + 5, 10, 10);
            g.FillEllipse(Brushes.Black, x + 15, y + 5, 10, 10);
        }

        private void DrawScore(Graphics g)
        {
            Font font = new Font("Arial", 16, FontStyle.Bold);
            g.DrawString($"Score: {score}", font, Brushes.White, 10, 10);
            font.Dispose();
        }

        private void DrawStartScreen(Graphics g)
        {
            Font titleFont = new Font("Arial", 32, FontStyle.Bold);
            Font instructionFont = new Font("Arial", 14, FontStyle.Regular);

            string title = "CAR RACING GAME";
            string instruction = "Press SPACE to Start";

            SizeF titleSize = g.MeasureString(title, titleFont);
            SizeF instructionSize = g.MeasureString(instruction, instructionFont);

            float titleX = (this.Width - titleSize.Width) / 2;
            float titleY = this.Height / 2 - 50;
            float instructionX = (this.Width - instructionSize.Width) / 2;
            float instructionY = titleY + titleSize.Height + 30;

            g.DrawString(title, titleFont, Brushes.White, titleX, titleY);
            g.DrawString(instruction, instructionFont, Brushes.Yellow, instructionX, instructionY);

            titleFont.Dispose();
            instructionFont.Dispose();
        }

        private void DrawGameOverScreen(Graphics g)
        {
            Font gameOverFont = new Font("Arial", 36, FontStyle.Bold);
            Font scoreFont = new Font("Arial", 18, FontStyle.Regular);
            Font restartFont = new Font("Arial", 14, FontStyle.Regular);

            string gameOverText = "GAME OVER";
            string scoreText = $"Final Score: {score}";
            string restartText = "Press R to Restart";

            SizeF gameOverSize = g.MeasureString(gameOverText, gameOverFont);
            SizeF scoreSize = g.MeasureString(scoreText, scoreFont);
            SizeF restartSize = g.MeasureString(restartText, restartFont);

            float gameOverX = (this.Width - gameOverSize.Width) / 2;
            float gameOverY = this.Height / 2 - 80;
            float scoreX = (this.Width - scoreSize.Width) / 2;
            float scoreY = gameOverY + gameOverSize.Height + 20;
            float restartX = (this.Width - restartSize.Width) / 2;
            float restartY = scoreY + scoreSize.Height + 30;

            g.DrawString(gameOverText, gameOverFont, Brushes.Red, gameOverX, gameOverY);
            g.DrawString(scoreText, scoreFont, Brushes.White, scoreX, scoreY);
            g.DrawString(restartText, restartFont, Brushes.Yellow, restartX, restartY);

            gameOverFont.Dispose();
            scoreFont.Dispose();
            restartFont.Dispose();
        }
    }

    public class PlayerCar
    {
        public int X { get; set; }
        public int Y { get; set; }

        public PlayerCar(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void MoveLeft(int speed)
        {
            X -= speed;
        }

        public void MoveRight(int speed)
        {
            X += speed;
        }
    }

    public class EnemyCar
    {
        public int X { get; set; }
        public int Y { get; set; }
        public float Speed { get; set; }

        public EnemyCar(int x, int y, float speed)
        {
            X = x;
            Y = y;
            Speed = speed;
        }
    }
}
