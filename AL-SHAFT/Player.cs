using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics;

namespace ALSHAFT
{
    public class Player
    {
        private Texture2D _texture;
        public Vector2 Position { get; set; }
        public Vector2 Size { get; set; }

        public Player(Texture2D playerTexture)
        {
            _texture = playerTexture;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, Position, Color.White);
        }

        public void Update(GameTime gameTime)
        {
            HandleInput(gameTime);
        }

        private void HandleInput(GameTime gameTime)
        {
            float speed = 200f; // pixels per second
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (GameController.MoveLeft())
            {
                Debug.WriteLine("???");
                Position = new Vector2(Position.X - speed * deltaTime, Position.Y);
            }
            else if (GameController.MoveRight())
            {
                Position = new Vector2(Position.X + speed * deltaTime, Position.Y);
            }
        }
    }
}