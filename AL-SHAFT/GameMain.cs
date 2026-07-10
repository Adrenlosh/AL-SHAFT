using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended.BitmapFonts;
using System;

namespace ALSHAFT
{
    public class GameMain : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _player;
        private Texture2D _background;
        private BitmapFont _font;
        private Vector2 _backgroundOffset;
        private float _scrollSpeed = 50.0f;
        private Rectangle _backgroundDestination;
        private Player player;

        public GameMain()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferWidth = 500;
            _graphics.PreferredBackBufferHeight = 700;
            Content.RootDirectory = "Content";
            IsFixedTimeStep = false;
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            base.Initialize();
            MapSystem.Initialize(GraphicsDevice.PresentationParameters.Bounds);
            player = new Player();
            _backgroundOffset = Vector2.Zero;
            _backgroundDestination = GraphicsDevice.PresentationParameters.Bounds;
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _background = Content.Load<Texture2D>("Images/background");
            _player = Content.Load<Texture2D>("Atlas/player");
            _font = Content.Load<BitmapFont>("Fonts/Zfull-GB");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            MapSystem.Update(gameTime);
            float offset = -_scrollSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
            _backgroundOffset.Y -= offset;
            _backgroundOffset.X %= _background.Width;
            _backgroundOffset.Y %= _background.Height;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            
            _spriteBatch.Begin(samplerState: SamplerState.PointWrap);
            _spriteBatch.Draw(_background, _backgroundDestination, new Rectangle(_backgroundOffset.ToPoint(), _backgroundDestination.Size), Color.White);
            _spriteBatch.End();
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            MapSystem.Draw(_spriteBatch);
            _spriteBatch.Draw(_player, new Vector2(200, 200), Color.White);
            _spriteBatch.End();
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            _spriteBatch.DrawString(_font, $"AL-SHAFT\n.NET {Environment.Version}", Vector2.Zero, Color.White);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
