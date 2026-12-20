using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using EXILION.UI;

namespace EXILION.Scenes;

public class MainMenu : Scene, IHasSettings, IHasWorldSaves
{
    private SpriteFont font;
    private Button startGame;
    private Button settings;
    private Button multiplayer;
    private Button quitGame;

    private Rectangle titleRect;
    private Rectangle sunRect;
    private const int SunFrameSize = 128;
    private const int SunFramesPerRow = 8;
    private const int SunFrameCount = 8;
    private const float SunFrameDuration = 0.12f;
    private int sunFrame;
    private float sunFrameTimer;

    // Original positions
    private Vector2 originalSunPosition;
    private Vector2 originalTitlePosition;

    private Texture2D title;
    private Texture2D sun;
    private Texture2D buttonSprite;

    // Settings

    private SettingsPanel settingsPanel;
    private WorldSavesPanel worldSavesPanel;
    private Vector2 enabledSettingsPosition;
    private Vector2 enabledWorldSavesPosition;
    private Vector2 baseTitlePosition;
    private Vector2 baseSunPosition;
    private Vector2 baseStartButtonPosition;
    private Vector2 baseSettingsButtonPosition;
    private Vector2 baseMultiplayerButtonPosition;
    private Vector2 baseQuitButtonPosition;

    // ---- Animation
    private bool animationFinished = false;
    private bool settingsDisableAnimation = false;
    private bool worldSavesDisableAnimation = false;
    private float timer = 0;


    private float titleOpacity = 0;
    private float buttonsOpacity = 0;


    private enum TitleAnimationState
    {
        WaitingStart,
        MovingSun,
        MiddleWait,
        MovingTitle,
        Finished
    }

    private TitleAnimationState currentState = TitleAnimationState.WaitingStart;

    private Starfield starfield;

    private GraphicsDevice GraphicsDevice;
    private InputManager input;
    private IDisplaySettings displaySettings;
    

    public MainMenu(IGameData gameData) : base(gameData)
    {
        Music.Play(Assets.Songs.MenuMusic);
        this.GraphicsDevice = gameData.GetGraphicsDevice();
        this.displaySettings = gameData.GetDisplaySettings();
        this.input = gameData.GetInput();
    }

    public override void LoadContent()
    {
        // Init Panels
        settingsPanel = new SettingsPanel(GameContext, GraphicsDevice, input, this, displaySettings, new Vector2(GraphicsDevice.Viewport.Width, 0));
        settingsPanel.position.Y = getHalfScreenPositionYForScaledSize(settingsPanel.Height);

        worldSavesPanel = new WorldSavesPanel(GameData, this, new Vector2(0, GraphicsDevice.Viewport.Height));
        worldSavesPanel.position.X = getHalfScreenPositionXForScaledSize(worldSavesPanel.Width);

        // Stars
        starfield = new Starfield(GraphicsDevice, 200);

        // Sprites        
        title = Assets.Sprites.GameTitle;
        buttonSprite = Assets.Sprites.Button;
        sun = Assets.Sprites.Sun;

        // Font common buttons
        font = Assets.Fonts.PixelArt;

        // Buttons
        
        startGame = new Button("Start Game", new Rectangle((int)getHalfScreenPositionX(500), GameContext.ScaleY(400), GameContext.ScaleX(500), GameContext.ScaleY(80)), buttonSprite, Assets.Fonts.PixelArtBig);
        settings = new Button("Settings", new Rectangle((int)getHalfScreenPositionX(280), GameContext.ScaleY(520), GameContext.ScaleX(280), GameContext.ScaleY(50)), buttonSprite, font);
        multiplayer = new Button("Multiplayer", new Rectangle((int)getHalfScreenPositionX(280), GameContext.ScaleY(580), GameContext.ScaleX(280), GameContext.ScaleY(50)), buttonSprite, font);
        quitGame = new Button("Quit Game", new Rectangle((int)getHalfScreenPositionX(280), GameContext.ScaleY(640), GameContext.ScaleX(280), GameContext.ScaleY(50)), buttonSprite, font);
        
        // Set original & enabled positions
        originalTitlePosition = new Vector2(getHalfScreenPositionX(900), GameContext.ScaleY(-30));
        originalSunPosition = new Vector2(getHalfScreenPositionX(900) + GameContext.ScaleX(410), GameContext.ScaleY(20));

        enabledSettingsPosition = new Vector2(getHalfScreenPositionXForScaledSize(settingsPanel.Width), getHalfScreenPositionYForScaledSize(settingsPanel.Height));
        enabledWorldSavesPosition = new Vector2(getHalfScreenPositionXForScaledSize(worldSavesPanel.Width), getHalfScreenPositionYForScaledSize(worldSavesPanel.Height));

        // Rect initializations
        titleRect = new Rectangle((int)originalTitlePosition.X, (int)getHalfScreenPositionY(384), GameContext.ScaleX(900), GameContext.ScaleY(384));
        sunRect = new Rectangle((int)originalSunPosition.X, GameContext.ScaleY(-300), GameContext.ScaleX(300), GameContext.ScaleY(300));

        // The panel animations start only after the intro has finished, so save
        // the final menu layout rather than the title's pre-animation Y values.
        baseTitlePosition = new Vector2(titleRect.X, originalTitlePosition.Y);
        baseSunPosition = new Vector2(sunRect.X, originalSunPosition.Y);
        baseStartButtonPosition = startGame.position;
        baseSettingsButtonPosition = settings.position;
        baseMultiplayerButtonPosition = multiplayer.position;
        baseQuitButtonPosition = quitGame.position;
    

    }
    public override void DrawUI(SpriteBatch spriteBatch)
    {

        starfield.Draw(spriteBatch);
        spriteBatch.Draw(title, titleRect, Color.White * titleOpacity);
        Rectangle sunSource = new Rectangle(
            (sunFrame % SunFramesPerRow) * SunFrameSize,
            (sunFrame / SunFramesPerRow) * SunFrameSize,
            SunFrameSize,
            SunFrameSize);
        spriteBatch.Draw(sun, sunRect, sunSource, Color.White);

        String versionText = "EXILION Pre-Alpha v2.6.0";
        Vector2 textSize = font.MeasureString(versionText);
        spriteBatch.DrawString(font, versionText, new Vector2(0, GameContext.ScreenHeight - textSize.Y), Color.White);

        startGame.Draw(spriteBatch, buttonsOpacity);
        settings.Draw(spriteBatch, buttonsOpacity);
        multiplayer.Draw(spriteBatch, buttonsOpacity);
        quitGame.Draw(spriteBatch, buttonsOpacity);

        settingsPanel.Draw(spriteBatch);
        worldSavesPanel.Draw(spriteBatch);

    }

    public override void Update(GameTime gameTime)
    {

        if(stopUpdating) return;

        MouseState mouseState = input.CurrentMouse;

        if (!animationFinished)
        {
            KeyboardState keyboardState = input.CurrentKeyboard;

            if (keyboardState.GetPressedKeyCount() > 0 || mouseState.LeftButton == ButtonState.Pressed || mouseState.RightButton == ButtonState.Pressed)
            {
                SkipTitleAnimation();
            }
        }

        if (input.IsKeyPressed(Keys.Escape))
        {

            if (settingsPanel.enabled || worldSavesPanel.enabled)
            {
                settingsDisableAnimation = true;
                worldSavesDisableAnimation = true;
            } else
            {
                MainGame.Exit();
            }
            
        }

        starfield.Update(gameTime);
        UpdateSunAnimation(gameTime);

        updateTitleAnimation(gameTime);
        if(!animationFinished) return; // Prevent any logic before the animation ends

        worldSavesPanel.Update();
        if (SceneManager.CurrentScene != this) return;
        updateWorldSavesAnimation();
        if (SceneManager.CurrentScene != this) return;
        if (worldSavesPanel.enabled) return; // Prevent using Menu buttons while worldSavesPanel is enabled

        settingsPanel.Update();
        updateSettingsAnimation();
        if(settingsPanel.enabled) return; // Prevent using Menu buttons while settings is enabled

        // Buttons update
        if (startGame.isClicked(mouseState))
        {
            worldSavesPanel.enabled = true;
            return;
        }

        if (settings.isClicked(mouseState))
        {
            settingsPanel.enabled = true;
        }

        if (multiplayer.isClicked(mouseState))
        {
            SceneManager.ChangeScene(new MultiplayerScene(GameData));
            return;
        }

        if (quitGame.isClicked(mouseState))
        {
            MainGame.Exit();
        }

    }

    public override void UnloadContent()
    {
        stopUpdating = true;

        // UI
        settingsPanel = null;
        startGame = null;
        settings = null;
        multiplayer = null;
        quitGame = null;
        starfield = null;
        title = null;
        sun = null;
        buttonSprite = null;
        font = null;

        // Other references
        GameContext = null;

        // Reset state
        titleRect = Rectangle.Empty;
        sunRect = Rectangle.Empty;

        originalSunPosition = Vector2.Zero;
        originalTitlePosition = Vector2.Zero;
        enabledSettingsPosition = Vector2.Zero;
        enabledWorldSavesPosition = Vector2.Zero;
        baseTitlePosition = Vector2.Zero;
        baseSunPosition = Vector2.Zero;
        baseStartButtonPosition = Vector2.Zero;
        baseSettingsButtonPosition = Vector2.Zero;
        baseMultiplayerButtonPosition = Vector2.Zero;
        baseQuitButtonPosition = Vector2.Zero;

        animationFinished = false;
        settingsDisableAnimation = false;
        worldSavesDisableAnimation = false;
        timer = 0f;
        titleOpacity = 0f;
        buttonsOpacity = 0f;
        sunFrame = 0;
        sunFrameTimer = 0f;

        currentState = TitleAnimationState.WaitingStart;
    }

    private void UpdateSunAnimation(GameTime gameTime)
    {
        sunFrameTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        while (sunFrameTimer >= SunFrameDuration)
        {
            sunFrameTimer -= SunFrameDuration;
            sunFrame = (sunFrame + 1) % SunFrameCount;
        }
    }

    private void updateTitleAnimation(GameTime gameTime)
    {
        if(animationFinished) return;

        timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        float fadeSpeed = 0.03f;

        switch (currentState)
        {
            case TitleAnimationState.WaitingStart:
            
                titleOpacity += fadeSpeed * timer;

                if(titleOpacity >= 1f && timer >= 1.5f)
                    {
                        timer = 0;
                        titleOpacity = 1f;
                        currentState = TitleAnimationState.MovingSun;
                    }

            break;

            case TitleAnimationState.MovingSun:

                int destinationPos = titleRect.Y + GameContext.ScaleY(60);
                if(sunRect.Y < destinationPos) 
                    {
                        int velocity = GameContext.ScaleY(getEasingSpeed(35, sunRect.Y, destinationPos));

                        sunRect.Y += velocity;
                    }
                else
                    {  
                        timer = 0;
                        currentState = TitleAnimationState.MiddleWait;
                    }

            break;

            case TitleAnimationState.MiddleWait:

                if(timer >= 0.5f)
                    {
                        timer = 0;
                        currentState = TitleAnimationState.MovingTitle;
                    }

            break;

            case TitleAnimationState.MovingTitle:
                if (titleRect.Y > originalTitlePosition.Y && sunRect.Y > originalSunPosition.Y)
                    {
                        int velocity = GameContext.ScaleY(getEasingSpeed(20, sunRect.Y, (int)originalSunPosition.Y));

                        sunRect.Y -= velocity;
                        titleRect.Y -= velocity;
                    }
                else
                    {
                        timer = 0;
                        currentState = TitleAnimationState.Finished;
                    }
            break;

            case TitleAnimationState.Finished:

                if(buttonsOpacity < 1f)
                    {
                        buttonsOpacity += fadeSpeed * timer;
                    }
                else
                    {
                        buttonsOpacity = 1f;    
                        animationFinished = true;
                    }

            break;
        }

    }

    private void SkipTitleAnimation()
    {
        animationFinished = true;
        currentState = TitleAnimationState.Finished;

        // Opacidad final
        titleOpacity = 1f;
        buttonsOpacity = 1f;

        // Posiciones finales
        titleRect.X = (int)originalTitlePosition.X;
        titleRect.Y = (int)originalTitlePosition.Y;

        sunRect.X = (int)originalSunPosition.X;
        sunRect.Y = (int)originalSunPosition.Y;
    }

    public void closeSettings()
    {
       settingsDisableAnimation = true;
    }

    public void closeWorldSaves()
    {
        worldSavesDisableAnimation = true;
    }

    private void updateWorldSavesAnimation()
    {
        if(!worldSavesPanel.enabled) return;

        float positionY = worldSavesPanel.position.Y;

        if (positionY > enabledWorldSavesPosition.Y && !worldSavesDisableAnimation)
        {

            int speed = GameContext.ScaleY(getEasingSpeed(10, (int)positionY, (int)enabledWorldSavesPosition.Y));

            worldSavesPanel.position.Y -= speed;

        }
        
        if(worldSavesDisableAnimation && positionY < GraphicsDevice.Viewport.Height)
        {
            int speed = GameContext.ScaleY(getEasingSpeed(10, (int)positionY, GraphicsDevice.Viewport.Height));

            worldSavesPanel.position.Y += speed;

        } else if(worldSavesDisableAnimation)
        {
            worldSavesDisableAnimation = false;
            worldSavesPanel.enabled = false;
        }

        float menuOffsetY = worldSavesPanel.enabled
            ? worldSavesPanel.position.Y - GraphicsDevice.Viewport.Height
            : 0f;
        ApplyMenuOffset(0f, menuOffsetY);

    }

    private void updateSettingsAnimation()
    {
        if(!settingsPanel.enabled) return;

        float positionX = settingsPanel.position.X;

        if (positionX > enabledSettingsPosition.X && !settingsDisableAnimation)
        {

            int speed = GameContext.ScaleX(getEasingSpeed(10, (int)positionX, (int)enabledSettingsPosition.X));

            // Settings move to center
            settingsPanel.position.X -= speed;

        }

        if(settingsDisableAnimation && positionX < GraphicsDevice.Viewport.Width)
        {
            int speed = GameContext.ScaleX(getEasingSpeed(10, (int)positionX, GraphicsDevice.Viewport.Width));

            // Settings move to center
            settingsPanel.position.X += speed;

            // Everything else move apart
        } else if(settingsDisableAnimation)
        {
            settingsDisableAnimation = false;
            settingsPanel.enabled = false;
        }

        float menuOffsetX = settingsPanel.enabled
            ? settingsPanel.position.X - GraphicsDevice.Viewport.Width
            : 0f;
        ApplyMenuOffset(menuOffsetX, 0f);

    }

    private float getHalfScreenPositionX(int size)
    {
        if(size <= 0)
        {
            throw new Exception("size cannot be negative");
        }

        float positionX = (GraphicsDevice.Viewport.Width - GameContext.ScaleX(size)) / 2;
        return positionX;
    }

    private float getHalfScreenPositionY(int size)
    {
        if(size <= 0)
        {
            throw new Exception("size cannot be negative");
        }

        float positionY = (GraphicsDevice.Viewport.Height - GameContext.ScaleY(size)) / 2;
        return positionY;
    }

    private float getHalfScreenPositionXForScaledSize(int scaledSize)
        => (GraphicsDevice.Viewport.Width - scaledSize) / 2f;

    private float getHalfScreenPositionYForScaledSize(int scaledSize)
        => (GraphicsDevice.Viewport.Height - scaledSize) / 2f;

    private void ApplyMenuOffset(float offsetX, float offsetY)
    {
        titleRect.X = (int)MathF.Round(baseTitlePosition.X + offsetX);
        titleRect.Y = (int)MathF.Round(baseTitlePosition.Y + offsetY);
        sunRect.X = (int)MathF.Round(baseSunPosition.X + offsetX);
        sunRect.Y = (int)MathF.Round(baseSunPosition.Y + offsetY);
        startGame.position = baseStartButtonPosition + new Vector2(offsetX, offsetY);
        settings.position = baseSettingsButtonPosition + new Vector2(offsetX, offsetY);
        multiplayer.position = baseMultiplayerButtonPosition + new Vector2(offsetX, offsetY);
        quitGame.position = baseQuitButtonPosition + new Vector2(offsetX, offsetY);
    }

    private int getEasingSpeed(int speedDelimiter, int ownPosition, int destinationPos)
    {

        if(speedDelimiter <= 0)
        {
            throw new Exception("speed Delimiter must be above 0");
        }

        return (int)Math.Ceiling(1 * Math.Abs(ownPosition - destinationPos) / (float)speedDelimiter);
    }

}
