using ALSHAFT.Platforms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ALSHAFT
{
    public static class MapSystem
    {
        private static Rectangle _screenBound;
        private static List<Normal> _platformsToRemove = new List<Normal>();
        private static float _timer;

        public static List<Normal> Platforms { get; private set; }

        public static void Initialize(Rectangle ScreenBound)
        {
            _screenBound = ScreenBound;
            Platforms = new List<Normal>();
        }

        public static void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _timer += deltaTime;

            if(_timer >= 1f)
            {
                _timer = 0f;
                Normal newPlatform = new Normal();
                newPlatform.Position = new Vector2(
                    x: Random.Shared.Next(0, _screenBound.Width - (int)newPlatform.Size.X),
                    y: _screenBound.Height
                );
                Platforms.Add(newPlatform);
            }

            foreach (Normal platorm in Platforms)
            {
                platorm.Position = new Vector2(platorm.Position.X, platorm.Position.Y - 1);
                if (platorm.Position.Y + platorm.Size.Y < 0)
                {
                    _platformsToRemove.Add(platorm);
                }
            }

            foreach (Normal platform in _platformsToRemove)
            {
                Debug.WriteLine($"Removed! {platform.Position}");
                Platforms.Remove(platform);
                
            }
            _platformsToRemove.Clear();
        }

        public static void Draw(SpriteBatch spriteBatch)
        {
            foreach (Normal platorm in Platforms)
            {
                platorm.Draw(spriteBatch);
            }
        }
    }
}
