using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;

namespace ALSHAFT.Platforms
{
    public class Normal
    {
        public Vector2 Position { get; set; } = Vector2.Zero;

        public Vector2 Size { get; set; } = new Vector2(100, 20);

        public Normal(Vector2 position, Vector2 size)
        {
            Position = position;
            Size = size;
        }

        public Normal(Vector2 position)
        {
            Position = position;
        }

        public Normal()
        {
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.FillRectangle(new RectangleF(Position, new SizeF(Size.X, Size.Y)), Color.Green);
        }
    }
}
