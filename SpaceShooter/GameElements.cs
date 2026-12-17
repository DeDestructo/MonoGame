using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpaceShooter.Enemies;
using SpaceShooter.Objects;
using SpaceShooter.PowerUps;

namespace SpaceShooter
{
    internal static class GameElements
    {
        static WaveManager waveManager = new WaveManager();
        static Random random = new Random();
        static int maxActiveEnemies = 5;
        static Dictionary<EnemyType, int> remainingEnemies;
        static int finalScore;
        static string playerName;
        static PowerUp activePowerUp;
        static bool isPowerUpMenuOpen = false;
        static KeyboardState previousKeyboardState;
        static bool showNotEnoughPoints = false;
        static Background background;
        static Player player;
        static List<Enemy> enemies;
        static List<GoldCoin> goldCoins;
        static List<TopPlayer> topPlayers;
        static List<PowerUp> powerUps;
        static PrintText printText;
        static Texture2D goldCoinSprite;
        static Texture2D enemyMineSprite;
        static Texture2D enemyTripodSprite;
        static Texture2D powerupCrateSprite;

        public enum State { Menu, Run, HighScore, Quit, GameOver };

        public static State currentState;
        public static void Initialize()
        {
            goldCoins = new List<GoldCoin>();
            enemies = new List<Enemy>();
            powerUps = new List<PowerUp>();
            topPlayers = new List<TopPlayer>();
            playerName = Highscore.GetPlayerName();

            if (playerName == null)
                Environment.Exit(0);

            Player.PlayerHit += HandlePlayerHit;

            StartWave();
        }

        private static void HandlePlayerHit()
        {
            player.HealthPoints--;
            player.HasIFrames = true;
        }

        public static void LoadContent(ContentManager content, GameWindow window)
        {
            menu = new Menu((int)State.Menu, window.ClientBounds.Width, window.ClientBounds.Height);

            var startMenuSprite = content.Load<Texture2D>("images/start");
            var exitMenuSprite = content.Load<Texture2D>("images/exit");
            var highscoreMenuSprite = content.Load<Texture2D>("images/highscore");
       
            menu.AddItem(startMenuSprite, (int)State.Run);
            menu.AddItem(exitMenuSprite, (int)State.Quit);
            menu.AddItem(highscoreMenuSprite, (int)State.HighScore);
            menu.CenterMenu();

            player = new Player(content.Load<Texture2D>("images/player/ship"), 380, 400, 5.5f, 4.0f, content.Load<Texture2D>("images/bullet"));
            background = new Background(content.Load<Texture2D>("images/background"), window);
            goldCoinSprite = content.Load<Texture2D>("images/powerups/coin");
            enemyMineSprite = content.Load<Texture2D>("images/enemy/mine");
            enemyTripodSprite = content.Load<Texture2D>("images/enemy/tripod");
            powerupCrateSprite = content.Load<Texture2D>("images/powerups/crate");

            printText = new PrintText(content.Load<SpriteFont>("myFont"));
        }

        private static void Reset(GameWindow window, ContentManager content)
        {
            player.Reset(380, 400, 5.5f, 4.0f);

            goldCoins.Clear();
            powerUps.Clear();

            waveManager = new WaveManager();
            StartWave();

            activePowerUp = null;
            isPowerUpMenuOpen = false;
            showNotEnoughPoints = false;

            enemies.Clear();
        }

        static void StartWave()
        {
            remainingEnemies = waveManager.GetWaveConfiguration();
        }

        static void SpawnEnemies(GameWindow window)
        {
            if (enemies.Count >= maxActiveEnemies)
                return;

            var availableTypes = remainingEnemies.Where(e => e.Value > 0).Select(e => e.Key).ToList();  // Eftersom de finns i key/value pairs, välj de som har en value över 0 (dvs. att det finns enemies kvar att spawnea (att man får spawnea dem)) och sedan välj bara deras EnemyType.

            if (availableTypes.Count == 0)
                return;

            EnemyType selectedType = availableTypes[random.Next(availableTypes.Count)];

            switch (selectedType)
            {
                case EnemyType.Mine:
                    {
                        int rndX = random.Next(0, window.ClientBounds.Width - enemyMineSprite.Width);

                        enemies.Add(new Mine(enemyMineSprite, rndX, -enemyMineSprite.Height));
                        break;
                    }

                case EnemyType.Tripod:
                    {
                        int rndX = random.Next(0, window.ClientBounds.Width - enemyTripodSprite.Width);

                        enemies.Add(new Tripod(enemyTripodSprite, rndX, -enemyTripodSprite.Height));
                        break;
                    }

                case EnemyType.SmartTripod:
                    {
                        int rndX = random.Next(0, window.ClientBounds.Width - enemyTripodSprite.Width);

                        enemies.Add(new SmartTripod(enemyTripodSprite, rndX, -enemyTripodSprite.Height, player));
                        break;
                    }

                case EnemyType.Boss:
                    return; 
            }

            remainingEnemies[selectedType]--;
        }

        static Menu menu;

        public static State RunUpdate(ContentManager contentManager, GameWindow window, GameTime gameTime)
        {
            KeyboardState keyboardState = Keyboard.GetState();

            bool pressedY = keyboardState.IsKeyDown(Keys.Y) && previousKeyboardState.IsKeyUp(Keys.Y);

            bool pressedN = keyboardState.IsKeyDown(Keys.N) && previousKeyboardState.IsKeyUp(Keys.N);

            previousKeyboardState = keyboardState;

            if (isPowerUpMenuOpen)
            {
                if (pressedY)
                {
                    if (activePowerUp.Buy(player))
                    {
                        activePowerUp = null;
                        isPowerUpMenuOpen = false;
                    }
                    else
                    {
                        showNotEnoughPoints = true;
                    }
                }
                else if (pressedN)
                {
                    activePowerUp = null;
                    isPowerUpMenuOpen = false;
                    showNotEnoughPoints = false;
                }

                return State.Run;
            }

            player.Update(window, gameTime);

            foreach (Enemy enemy in enemies.ToList())
            {
                if (enemy.IsAlive)
                {
                    if (player.CheckCollision(enemy))
                    {
                        player.TakeHit(gameTime);
                    }


                    foreach (Bullet bullet in player.Bullets.ToList())
                    {
                        if (bullet.CheckCollision(enemy))
                        {
                            player.Bullets.Remove(bullet);
                            enemy.TakeDamage(1);

                            if (!enemy.IsAlive)
                            {
                                player.Points += enemy.Reward;
                                enemies.Remove(enemy);
                                break;
                            }
                        }
                    }

                    enemy.Update(window);
                }
                else
                    enemies.Remove(enemy);
            }

            // STYR CHANS FÖR DE OLIKA SAKERNA ATT SPAWNA (DYKA UPP)
            int newCoin = random.Next(1, 201); // 1 i 200 varje 1/60 sekund att ett guldmynt spawnar (dyker upp)
            int newPowerupCrate = random.Next(1, 301);

            if (random.Next(1, waveManager.GetSpawnChance() + 1) == 1)
            {
                SpawnEnemies(window);
            }

            if (waveManager.IsWaveComplete(enemies, remainingEnemies))
            {
                waveManager.NextWave();
                StartWave();
            }

            if (newCoin == 1)
            {
                int rndX = random.Next(0, window.ClientBounds.Width - goldCoinSprite.Width);
                int rndY = random.Next(0, window.ClientBounds.Height - goldCoinSprite.Height);

                if (rndY < 50)      // för att det ska vara lättare att få de (de kan inte dyka för högt upp
                    rndY += 50;

                goldCoins.Add(new GoldCoin(goldCoinSprite, rndX, rndY, gameTime));
            }

            if (newPowerupCrate == 1)
            {
                if (powerUps.Count < 1)
                {
                    int rndX = random.Next(0, window.ClientBounds.Width - powerupCrateSprite.Width);

                    int randomPowerup = random.Next(1, 3);

                    if (randomPowerup == 1)
                    {
                        powerUps.Add(new MerHealthPointsPowerup(powerupCrateSprite, rndX, -powerupCrateSprite.Height, 0, 3));
                    }
                    else
                    {
                        powerUps.Add(new LägreCooldownPowerup(powerupCrateSprite, rndX, -powerupCrateSprite.Height, 0, 3));
                    }
                }
            }

            // KOLLA OM SPELAREN TOG UPP MYNTET ELLER OM TIMERN ÄR SLUT (MYNTET FÖRSVINNER EFTER 5 SEKUNDER)
            foreach (GoldCoin gc in goldCoins.ToList())
            {
                if (gc.IsAlive)
                {
                    gc.Update(gameTime);

                    if (player.CheckCollision(gc))
                    {
                        goldCoins.Remove(gc);
                        player.Points++;
                    }
                }

                else
                    goldCoins.Remove(gc);
            }

            foreach (PowerUp powerUp in powerUps.ToList())
            {
                if (powerUp.IsAlive)
                {
                    powerUp.Update(window);

                    if (player.CheckCollision(powerUp))
                    {
                        activePowerUp = powerUp;
                        isPowerUpMenuOpen = true;

                        powerUps.Remove(powerUp);
                        break;
                    }
                }
                else
                    powerUps.Remove(powerUp);
            }

            if (!player.IsAlive)
            {
                finalScore = player.Points;

                Highscore.CheckHighscore(playerName, player.Points);
                topPlayers = Highscore.Get();

                Reset(window, contentManager);

                return State.GameOver;
            }
            return State.Run;
        }

        public static void RunDraw(SpriteBatch spriteBatch)
        {
            background.Draw(spriteBatch);

            player.Draw(spriteBatch);

            if (isPowerUpMenuOpen)
            {
                if (showNotEnoughPoints)
                {
                    printText.Print("Inte tillräckligt med poäng", spriteBatch, 100, 250);

                    printText.Print("Tryck pa N för att neka", spriteBatch, 100, 290);
                }
                else
                {
                    printText.Print(
                        activePowerUp.Beskrivning,
                        spriteBatch, 100, 250);

                    printText.Print(
                        "Kostnad: " + activePowerUp.Kostnad + " poäng",
                        spriteBatch, 100, 290);

                    printText.Print(
                        "Tryck på Y för att köpa eller N för att neka",
                        spriteBatch, 100, 330);
                }
            }

            foreach (Enemy enemy in enemies.ToList())
                enemy.Draw(spriteBatch);

            foreach (GoldCoin gc in goldCoins.ToList())
                gc.Draw(spriteBatch);

            foreach (PowerUp powerUp in powerUps.ToList())
                powerUp.Draw(spriteBatch);

            printText.Print("poäng: " + player.Points, spriteBatch, 5, 2);

            printText.Print("wave: " + waveManager.CurrentWave, spriteBatch, spriteBatch.GraphicsDevice.Viewport.Width - 110, 2);

            printText.Print("HP: " + player.HealthPoints, spriteBatch, 5, 12);
        }

        public static State MenuUpdate(GameTime gameTime)
        {
            return (State)menu.Update(gameTime);
        }

        public static void MenuDraw(SpriteBatch spriteBatch)
        {
            background.Draw(spriteBatch);
            menu.Draw(spriteBatch);
        }

        public static State HighScoreUpdate()
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                return State.Menu;

            return State.HighScore;
        }

        public static void HighScoreDraw(SpriteBatch spriteBatch)
        {
            background.Draw(spriteBatch);

            printText.Print("HIGH SCORES:", spriteBatch, 300, 5);

            int y = 30;

            if (topPlayers != null)
            {
                topPlayers = Highscore.Get();
                int i = 1;
                foreach (TopPlayer player in topPlayers.Take(5))
                {
                    string text = i++ + ". " + player.Name + " - " + player.Score;

                    printText.Print(text, spriteBatch, 300, y);

                    y += 40;
                }
            }
            else
            {
                printText.Print("Loading...", spriteBatch, 300, y);
            }
        }

        public static State GameOverUpdate()
        {
            KeyboardState keyboardState = Keyboard.GetState();

            bool pressedEnter =
                keyboardState.IsKeyDown(Keys.Enter) &&
                previousKeyboardState.IsKeyUp(Keys.Enter);

            bool pressedEscape =
                keyboardState.IsKeyDown(Keys.Escape) &&
                previousKeyboardState.IsKeyUp(Keys.Escape);

            previousKeyboardState = keyboardState;

            if (pressedEnter || pressedEscape)
                return State.Menu;

            return State.GameOver;
        }

        public static void GameOverDraw(SpriteBatch spriteBatch)
        {
            background.Draw(spriteBatch);

            printText.Print("GAME OVER", spriteBatch, 300, 30);

            printText.Print(
                "Dina poäng: " + finalScore,
                spriteBatch, 300, 90
            );

            printText.Print("HIGH SCORES:", spriteBatch, 300, 160);

            topPlayers = Highscore.Get();

            int y = 200;
            int i = 1;

            foreach (TopPlayer player in topPlayers.Take(5))
            {
                string text = i++ + ". " + player.Name + " - " + player.Score;

                printText.Print(text, spriteBatch, 300, y);

                y += 40;
            }

            printText.Print(
                "Tryck ENTER eller ESCAPE för att återgå",
                spriteBatch, 150, 450
            );
        }
    }
}
