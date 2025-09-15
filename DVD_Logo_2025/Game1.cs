using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Diagnostics;

namespace DVD_Logo_2025
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _logo;
        private int _logoXPos;
        private int _logoYPos;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferWidth = 1200;
            _graphics.PreferredBackBufferHeight = 1000;// Set the window size

            _logoXPos = _graphics.PreferredBackBufferWidth / 2;
            _logoYPos = _graphics.PreferredBackBufferHeight / 2;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            _logo = Content.Load<Texture2D>("DVD_Logo");
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            
            //Write some if statements to get it to bounce off the walls:
            if (Keyboard.GetState().IsKeyDown(Keys.Right))
            {
                if (_logoXPos + _logo.Width < _graphics.PreferredBackBufferWidth)
                {
                    _logoXPos += 5;
                }
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Left))
            {
                if (_logoXPos > 0)
                {
                    _logoXPos -= 5;
                }
            }
            if((Keyboard.GetState().IsKeyDown(Keys.Up)))
            {
                _logoYPos -= 5;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Down))
            {
                _logoYPos += 5;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.LightGoldenrodYellow);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(_logo, new Rectangle(_logoXPos, _logoYPos, _logo.Width, _logo.Height), Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
