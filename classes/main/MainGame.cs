using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using EXILION.Scenes;

namespace EXILION;

public class MainGame : Game, IDisplaySettings, IGameData
{
    private static MainGame _instance;
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SceneManager sceneManager;
    public InputManager input {get; private set;}
    public GameContext gameContext { get; private set; }
    public Camera camera {private set; get;}
    private Vector2 cursorPosition;

    public MainGame()
    {
        _instance = this;
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        gameContext = new GameContext(this);
        Exiting += (_, _) => SceneManager.CurrentScene?.UnloadContent();

        _graphics.PreferredBackBufferWidth = gameContext.ScreenWidth;
        _graphics.PreferredBackBufferHeight =  gameContext.ScreenHeight;

        _graphics.IsFullScreen = true;
        _graphics.ApplyChanges();

        camera = new Camera(GraphicsDevice.Viewport);
        
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
        sceneManager = new SceneManager();
        input = new InputManager();
        IsMouseVisible = false;

        SceneManager.ChangeScene(new MainLoader(this));

    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here

    }

    protected override void Update(GameTime gameTime)
    {
        // TODO: Add your update logic here
        input.Update();
        MouseState mouseState = input.CurrentMouse;
        cursorPosition = mouseState.Position.ToVector2();

        if (input.IsKeyPressed(Keys.F11))
        {
            ToggleFullScreen();
        }

        camera.Update(gameTime);

        sceneManager.Update(gameTime);
        Music.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        // Draw the scene with camera transform
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.AlphaBlend, transformMatrix: camera.GetViewMatrix());

        sceneManager.Draw(_spriteBatch);

        _spriteBatch.End();


        // Fix to camera
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, blendState: BlendState.AlphaBlend);

        sceneManager.DrawUI(_spriteBatch);


        if (Assets.Sprites.cursorTexture != null)
        {
            _spriteBatch.Draw(
                Assets.Sprites.cursorTexture,
                cursorPosition,
                null,
                Color.White,
                0f,
                new Vector2(
                    Assets.Sprites.cursorTexture.Width / 2f,
                    Assets.Sprites.cursorTexture.Height / 2f
                ),
                1f,
                SpriteEffects.None,
                0f
            );
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    public void ToggleFullScreen()
    {
        _graphics.IsFullScreen = !_graphics.IsFullScreen;
        _graphics.ApplyChanges();

        camera.updateViewPort(GraphicsDevice.Viewport);
    }

    public bool IsFullScreen()
    {
        return _graphics.IsFullScreen;
    }

    public static void Exit()
    {
        ((Game)_instance).Exit();
    }

    public GameContext GetGameContext() => gameContext;
    public GameWindow GetGameWindow() => Window;
    public InputManager GetInput() => input;
    public Camera GetCamera() => camera;
    public GraphicsDevice GetGraphicsDevice() => GraphicsDevice;
    public Microsoft.Xna.Framework.Content.ContentManager GetContentManager() => Content;
    public IDisplaySettings GetDisplaySettings() => this;

}
