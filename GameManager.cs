using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Project1_OOP;

namespace Project1_OOP
{
    // This is now the MonoGame Game class so we can use Initialize, Update, Draw properly
    public class GameManager : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Player Player { get; set; }
        public List<EnemyAbstract> Enemies { get; set; }
        public List<ItemAbstract> Items { get; set; }
        public List<Projectile> Projectiles { get; set; }

        public float GameTime { get; set; }
        public float SpawnTimer { get; set; }
        public float SpawnInterval { get; set; }
        public int WaveNumber { get; set; }

        private Random random;

        public GameManager()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            Enemies = new List<EnemyAbstract>();
            Items = new List<ItemAbstract>();
            Projectiles = new List<Projectile>();
            SpawnInterval = 2f;
            WaveNumber = 1;
            random = new Random();
        }

        protected override void Initialize()
        {
            // Initialize player
            Player = new Player
            {
                Health = 100f,
                MaxHealth = 100f,
                Damage = 15f,
                Speed = 100f,
                Experience = 0,
                Level = 1,
                Position = new Vector2(400, 300)
            };

            // Setup weapons
            Player.Weapon = new Pistol();
            Player.SignatureWeapon = new Flamethrower();

            Console.WriteLine("Game initialized! Survive as long as possible!");

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            GameTime += deltaTime;

            // Update player
            HandleInput(deltaTime);

            // Update enemies
            for (int i = Enemies.Count - 1; i >= 0; i--)
            {
                Enemies[i].Update(Player.Position, deltaTime);

                if (!Enemies[i].IsAlive)
                {
                    SpawnExperienceOrb(Enemies[i].Position);
                    Enemies.RemoveAt(i);
                }
            }

            // Update projectiles
            for (int i = Projectiles.Count - 1; i >= 0; i--)
            {
                Projectiles[i].Update(deltaTime);

                if (!Projectiles[i].IsAlive)
                {
                    Projectiles.RemoveAt(i);
                }
            }

            // Check projectile-enemy collisions
            CheckCollisions();

            // Check item pickups
            CheckItemPickups();

            // Spawn enemies
            SpawnEnemies(deltaTime);

            // Check for boss spawn
            if (GameTime >= 120f && WaveNumber == 1)
            {
                //SpawnBoss();
                WaveNumber++;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }

        // --- Your original methods below ---
        private void HandleInput(float deltaTime)
        {
            KeyboardState state = Keyboard.GetState();
            Vector2 movement = Vector2.Zero;

            if (state.IsKeyDown(Keys.W)) movement.Y -= 1;
            if (state.IsKeyDown(Keys.S)) movement.Y += 1;
            if (state.IsKeyDown(Keys.A)) movement.X -= 1;
            if (state.IsKeyDown(Keys.D)) movement.X += 1;

            Player.Move(movement, deltaTime);

            // Auto-fire at nearest enemy
            if (Enemies.Count > 0 && Player.Weapon != null)
            {
                EnemyAbstract nearest = FindNearestEnemy();
                if (nearest != null)
                {
                    Vector2 direction = nearest.Position - Player.Position;
                    if (direction.Length() > 0)
                    {
                        direction.Normalize();
                        if (Player.Weapon.CanFire(deltaTime))
                        {
                            Player.Weapon.Fire(Player.Position, direction, Projectiles);
                        }
                    }
                }
            }
        }

        private EnemyAbstract FindNearestEnemy()
        {
            EnemyAbstract nearest = null;
            float minDist = float.MaxValue;

            foreach (var enemy in Enemies)
            {
                float dist = Vector2.Distance(Player.Position, enemy.Position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        private void CheckCollisions()
        {
            foreach (var projectile in Projectiles)
            {
                if (!projectile.IsAlive) continue;

                foreach (var enemy in Enemies)
                {
                    if (!enemy.IsAlive) continue;

                    float dist = Vector2.Distance(projectile.Position, enemy.Position);
                    if (dist < 20f) // Simple collision radius
                    {
                        enemy.TakeDamage(projectile.Damage);
                        projectile.IsAlive = false;
                        break;
                    }
                }
            }

            // Check enemy-player collisions
            foreach (var enemy in Enemies)
            {
                if (!enemy.IsAlive) continue;

                float dist = Vector2.Distance(Player.Position, enemy.Position);
                if (dist < 30f) // Collision radius
                {
                    Player.TakeDamage(enemy.Damage * 0.016f); // Damage per frame (assuming 60fps)
                }
            }
        }

        private void CheckItemPickups()
        {
            for (int i = Items.Count - 1; i >= 0; i--)
            {
                if (!Items[i].IsActive) continue;

                float dist = Vector2.Distance(Player.Position, Items[i].Position);
                if (dist < 25f) // Pickup radius
                {
                    Items[i].ApplyEffect(Player);
                    Items.RemoveAt(i);
                }
            }
        }

        private void SpawnEnemies(float deltaTime)
        {
            SpawnTimer += deltaTime;

            if (SpawnTimer >= SpawnInterval)
            {
                SpawnTimer = 0f;

                // Increase difficulty over time
                int spawnCount = 1 + (int)(GameTime / 30f);

                for (int i = 0; i < spawnCount; i++)
                {
                    SpawnRandomEnemy();
                }

                // Decrease spawn interval over time (faster spawns)
                SpawnInterval = Math.Max(0.5f, 2f - (GameTime / 60f));
            }
        }

        private void SpawnRandomEnemy()
        {
            EnemyAbstract enemy = null;
            int type = random.Next(0, 4);

            switch (type)
            {
                case 0: enemy = new BasicEnemy(); break;
                    //case 1: enemy = new TankEnemy(); break;
                    //case 2: enemy = new SpeedyEnemy(); break;
                    //case 3: enemy = new BoomerEnemy(); break;
            }

            // Spawn at random edge position
            float angle = (float)(random.NextDouble() * Math.PI * 2);
            float distance = 500f;
            enemy.Position = Player.Position + new Vector2(
                (float)Math.Cos(angle) * distance,
                (float)Math.Sin(angle) * distance
            );

            Enemies.Add(enemy);
        }

        //private void SpawnBoss()
        //{
        //    BossEnemy boss = new BossEnemy();
        //    boss.Position = Player.Position + new Vector2(0, -600);
        //    Enemies.Add(boss);
        //    Console.WriteLine("BOSS APPROACHING!");
        //}

        private void SpawnExperienceOrb(Vector2 position)
        {
            ExperienceOrb orb = new ExperienceOrb { Position = position };
            Items.Add(orb);
        }
    }
}
