using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace EXILION.UI;

/// <summary>Small, manually navigated introduction to the game's core loop.</summary>
public sealed class HowToPlayPanel
{
    private readonly GameContext gameContext;
    private readonly InputManager input;
    private readonly Texture2D pixel;
    private readonly Texture2D borderTexture;
    private readonly Texture2D panelTexture;
    private readonly Texture2D buttonSprite;
    private readonly SpriteFont font;
    private readonly SpriteFont BigFont;
    private readonly Texture2D[] slides = { Assets.Sprites.Player, Assets.Sprites.craftingTable, Assets.Sprites.ship, Assets.Sprites.ironAxe };
    private readonly string[] titles = { "Explore and survive", "Gather and craft", "Build your way home", "Sigma prueba" };
    private readonly string[] descriptions =
    {
        "Explore the world and keep an eye on your needs.",
        "Gather resources and craft useful tools and supplies.",
        "Build a ship and prepare to leave the planet.",
        "Hola prueba sigma"
    };
    private readonly Button backButton;
    private readonly Button previousButton;
    private readonly Button nextButton;
    private readonly Color borderColor = new Color(46, 15, 74);
    private int currentSlide;

    public Vector2 position;
    public int Width { get; }
    public int Height { get; }
    public bool enabled;

    private Rectangle Bounds => new Rectangle((int)position.X, (int)position.Y, Width, Height);

    public HowToPlayPanel(GameContext gameContext, GraphicsDevice graphicsDevice, InputManager input, Vector2 position)
    {
        this.gameContext = gameContext;
        this.input = input;
        this.position = position;
        Width = gameContext.ScaleX(1000);
        Height = gameContext.ScaleY(600);

        pixel = new Texture2D(graphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });
        borderTexture = new Texture2D(graphicsDevice, 1, 1);
        borderTexture.SetData(new[] { Color.White });
        panelTexture = new Texture2D(graphicsDevice, 1, 100);
        var colors = new Color[100];
        for (int i = 0; i < colors.Length; i++)
        {
            float progress = i / 99f;
            colors[i] = new Color(Color.Lerp(new Color(5, 5, 8), new Color(25, 15, 35), progress), 0.5f);
        }
        panelTexture.SetData(colors);

        buttonSprite = Assets.Sprites.Button;
        font = Assets.Fonts.PixelArt;
        BigFont = Assets.Fonts.PixelArtBig;

        Rectangle BackButtonBounds = new Rectangle(0, 0, gameContext.ScaleX(180), gameContext.ScaleY(50));
        Rectangle buttonBounds = new Rectangle(0, 0, gameContext.ScaleX(90), gameContext.ScaleY(25));

        backButton = new Button("Back", BackButtonBounds, buttonSprite, font);
        previousButton = new Button("Previous", buttonBounds, buttonSprite, font);
        nextButton = new Button("Next", buttonBounds, buttonSprite, font);
    }

    public void Update()
    {
        if (!enabled) return;

        var bounds = Bounds;
        backButton.position = new Vector2(bounds.X + gameContext.ScaleX(40), bounds.Bottom - gameContext.ScaleY(70));
        previousButton.position = new Vector2(bounds.Center.X - gameContext.ScaleX(130), bounds.Bottom - gameContext.ScaleY(70));
        nextButton.position = new Vector2(bounds.Center.X + gameContext.ScaleX(40), bounds.Bottom - gameContext.ScaleY(70));

        if (input.IsKeyPressed(Keys.Escape) || backButton.isClicked(input.CurrentMouse))
        {
            enabled = false;
            return;
        }

        if (previousButton.isClicked(input.CurrentMouse) && currentSlide > 0)
            currentSlide--;

        if (nextButton.isClicked(input.CurrentMouse) && currentSlide < slides.Length - 1)
            currentSlide++;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (!enabled) return;

        // Draw layout of panel
        Rectangle bounds = Bounds;
        int borderSize = gameContext.ScaleX(4);
        Rectangle inner = new Rectangle(bounds.X + borderSize, bounds.Y + borderSize, bounds.Width - borderSize * 2, bounds.Height - borderSize * 2);

        spriteBatch.Draw(pixel, inner, Color.Black);
        spriteBatch.Draw(panelTexture, inner, Color.White);
        spriteBatch.Draw(borderTexture, new Rectangle(bounds.X, bounds.Y, bounds.Width, borderSize), borderColor);
        spriteBatch.Draw(borderTexture, new Rectangle(bounds.X, bounds.Bottom - borderSize, bounds.Width, borderSize), borderColor);
        spriteBatch.Draw(borderTexture, new Rectangle(bounds.X, bounds.Y, borderSize, bounds.Height), borderColor);
        spriteBatch.Draw(borderTexture, new Rectangle(bounds.Right - borderSize, bounds.Y, borderSize, bounds.Height), borderColor);

        // Draw how to play Image
        int imageWidth = gameContext.ScaleX(488);
        Rectangle imageArea = new Rectangle(bounds.X + (bounds.Width - imageWidth) / 2, bounds.Y + gameContext.ScaleY(70),
            imageWidth, gameContext.ScaleY(293));

        spriteBatch.Draw(slides[currentSlide], imageArea, Color.White);

        // Title & description
        Vector2 titleMeasure = BigFont.MeasureString(titles[currentSlide]);
        Vector2 titlePosition = new Vector2(bounds.X + (bounds.Width - titleMeasure.X) / 2, bounds.Y + gameContext.ScaleY(30));

        spriteBatch.DrawString(BigFont, titles[currentSlide], titlePosition, Color.White);

        Vector2 descriptionPosition = new Vector2(imageArea.X + gameContext.ScaleX(25), imageArea.Bottom + gameContext.ScaleY(50));
        spriteBatch.DrawString(font, descriptions[currentSlide], descriptionPosition, Color.White);

        // Carousel indicator
        string indicator = $"{currentSlide + 1} / {slides.Length}";
        Vector2 indicatorSize = font.MeasureString(indicator);
        spriteBatch.DrawString(font, indicator,
            new Vector2(bounds.Center.X - indicatorSize.X / 2f, bounds.Bottom - gameContext.ScaleY(65)), Color.White);

        backButton.Draw(spriteBatch, 1f);
        previousButton.Draw(spriteBatch, 1f);
        nextButton.Draw(spriteBatch, 1f);
    }
}
