using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lesson_05Input;

public class InputGame : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    private String _message = "";

    private KeyboardState _kbPreviousState, _kbCurrentState;  



    public InputGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _kbPreviousState = Keyboard.GetState();

        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _font = Content.Load<SpriteFont>("SystemArialFont");

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {

        #region wasd
        _kbCurrentState = Keyboard.GetState();
        _message = "";
        if(_kbCurrentState.IsKeyDown(Keys.W))
        {
            _message += "Up";
        }
    
        if(_kbCurrentState.IsKeyDown(Keys.S))
        {
            _message += " Down";
        }

        if(_kbCurrentState.IsKeyDown(Keys.A))
        {
            _message += " Left";
        }

        if(_kbCurrentState.IsKeyDown(Keys.D))
        {
            _message += " Right";
        }
        #endregion wasd

        if (_kbPreviousState.IsKeyUp(Keys.Space) && _kbCurrentState.IsKeyDown(Keys.Space))
        {
            _message += "\n";             
            _message += "Space pressed\n";             
            _message += "----------------------------------------\n";            
            _message += "----------------------------------------\n";             
            _message += "----------------------------------------\n";
        }
        else if(_kbCurrentState.IsKeyDown(Keys.Space))
        {
            _message += "\n";
            _message += "Space held";
        }
        else if (_kbPreviousState.IsKeyDown(Keys.Space))
        {
            _message += "\n";
            _message += "Space released;
        }

        _kbPreviousState = _kbCurrentState;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();
        _spriteBatch.DrawString(_font, _message, Vector2.Zero, Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }

    private bool IsKeyHeld(Keys key)
    {
        return _kbCurrentState.IsKeyDown(key);
    }

    private bool IsKeyPressed(Keys key)
    {
        return _kbPreviousState.IsKeyUp(key) && _kbCurrentState.IsKeyDown(key);
    }

}


