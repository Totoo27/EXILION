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
    private readonly Texture2D[] slides = { Assets.Sprites.Player, Assets.Sprites.oxygenAdvice, Assets.Sprites.craftingTable, Assets.Sprites.woodenFloor ,Assets.Sprites.HostileCreature, Assets.Sprites.ship };
    private readonly string[] titles = { "Welcome to EXILION", "Manage vital needs", "Resources & Crafting", "Building", "Creatures", "Your way home" };
    private readonly string[] descriptions =
    {
        "Here, in EXILION, you're an exiled astronaut stranded on an alien world\n" +
        "where you must survive and find a way to escape.\n" +
        "To escape, you must gather resources and build a spaceship.",

        "Oxygen: stay within an oxygenated area created by an O2 generator.\n" +
        "The spaceship you arrived in was equipped with one of these.\n\n" +
        "Hunger & Thirst: Keep your hunger and thirst levels up by consuming food and water.\n" +
        "Food can be found in plants & animals. Water can be collected by using a bottle in the rivers\n\n" +
        "Health: If your other survival stats reach 0, you'll start losing health.\n" +
        "To recover, make sure your hunger and thirst levels stay above 0.",

        "To survive, you need to manage your resources by crafting tools and structures.\n" +
        "Not all resources can be crafted by hand. Some require a crafting table.\n" +
        "And some resources need specific tools to be harvested.\n" +
        "The spaceship must also be built using resources you've collected throughout your exploration.",

        "To build structures and devices, you've to toggle 'Building Mode' by pressing the 'B' key.\n" +
        "Then, select the structure you want to build and place it in a valid location.\n",

        "You're not alone on this planet. There are many creatures to encounter, some peaceful and others hostile.\n" +
        "At night, hostile creatures will appear, so you must be careful.\n" +
        "The longer you remain stranded, the more creatures you'll encounter.",


        "Finally, to escape the planet, you must successfully build and launch your spaceship.\n" +
        "Use everything you've learned and all the skills you've developed to survive EXILION"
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

        Vector2 descriptionPosition = new Vector2(bounds.X + gameContext.ScaleX(40), imageArea.Bottom + gameContext.ScaleY(20));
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
