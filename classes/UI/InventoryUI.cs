using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using EXILION.Entities.LivingThings;
using System;
using System.Collections.Generic;
using EXILION.Items;
using EXILION.Client;

namespace EXILION.UI;

public class InventoryUI
{
    #nullable enable

    private readonly CraftingUI craftingUI;
    private const int Columns = 8;
    private const int Rows = 3;
    private const int SlotSize = 64;
    private const int SlotPadding = 4;

    private static readonly Keys[] HotbarSelectKeys =
    {
        Keys.D1, Keys.D2, Keys.D3, Keys.D4,
        Keys.D5, Keys.D6, Keys.D7, Keys.D8
    };

    private readonly Inventory inventory;
    private readonly Texture2D slotTexture;
    private readonly Texture2D hoverInfoSlotTexture;


    private readonly Texture2D craftingMenuTexture;
    private readonly SpriteFont font;
    private readonly GameContext gameContext;

    public bool expanded { get; private set; } = false;
    private int draggedSlotIndex = -1;
    private Vector2 mousePosition;

    public int SelectedSlotIndex { get; private set; } = 0;
    public event Action<Item?>? slotChanged;
    public event Action<Item?>? itemTransitionRequested;

    public event Action<ItemStack>? ItemDropped;
    private int lastUpdatedSlotIndex;
    private Item? lastUpdatedItem;
    private bool inventoryMoveInProgress;

    public InventoryUI(Inventory inventory, Texture2D slotTexture, Texture2D craftingMenuTexture, SpriteFont font, GameContext gameContext,CraftingUI craftingUI)
    {
        this.inventory = inventory;
        this.slotTexture = slotTexture;
        this.craftingMenuTexture = craftingMenuTexture;
        this.font = font;
        this.gameContext = gameContext;
        this.craftingUI = craftingUI;
        lastUpdatedSlotIndex = SelectedSlotIndex;
        lastUpdatedItem = inventory.GetSlot(SelectedSlotIndex)?.Item;
        hoverInfoSlotTexture = Assets.Sprites.HoverInfoSlot;
    }

    public void Update(InputManager input)
    {

        mousePosition = input.MousePosition;
        input.IsMouseCaptured = GetSlotIndexAt(mousePosition) != -1 || draggedSlotIndex != -1;

        if (input.IsKeyPressed(Keys.I) && craftingUI.AtCraftingTable == false)
        {
            expanded = !expanded;
        }

        for (int i = 0; i < HotbarSelectKeys.Length; i++)
        {
            if (input.IsKeyPressed(HotbarSelectKeys[i]))
            {
                if (SelectedSlotIndex != i)
                {
                    SelectedSlotIndex = i;
                    UpdateHandItem();
                }
            }

        }

        if (input.isScrolling)
        {
            if (input.ScrollUp)
            {
                SelectedSlotIndex += 1;
                if(SelectedSlotIndex >= HotbarSelectKeys.Length)
                {
                    SelectedSlotIndex = 0;
                }
            }

            if (input.ScrollDown)
            {
                SelectedSlotIndex -= 1;
                if(SelectedSlotIndex < 0)
                {
                    SelectedSlotIndex = HotbarSelectKeys.Length - 1;
                }
            }

            UpdateHandItem();
        }

        mousePosition = input.MousePosition;

        if (input.IsLeftMousePressed())
        {
            int slotIndex = GetSlotIndexAt(mousePosition);
            if (slotIndex == -2 && inventory.EquippedArmor != null)
            {
                draggedSlotIndex = -2;
            }
            else if (slotIndex >= 0)
            {
                if(slotIndex != SelectedSlotIndex && slotIndex < Columns)
                {
                    SelectedSlotIndex = slotIndex;
                    UpdateHandItem();
                }

                if (inventory.GetSlot(slotIndex) != null) draggedSlotIndex = slotIndex;
            }
        }

        if (input.IsKeyPressed(Keys.Q))
        {
            ItemStack? droppedStack = inventory.TakeStack(SelectedSlotIndex );

            if (droppedStack != null)
            {
                ItemDropped?.Invoke(droppedStack);
            }
        }

        if (input.IsRightMousePressed())
        {
            int slotIndex = GetSlotIndexAt(mousePosition);
            if (slotIndex >= 0)
                inventory.SplitStack(slotIndex);
        }

        if (input.IsLeftMouseReleased() && draggedSlotIndex != -1)
        {
            int targetIndex = GetSlotIndexAt(mousePosition);

            if (draggedSlotIndex == -2)
            {
                if (targetIndex >= 0)
                    inventory.MoveEquippedArmorToSlot(targetIndex);
                else if (targetIndex == -1)
                {
                    ItemStack? armor = inventory.TakeEquippedArmor();
                    if (armor != null) ItemDropped?.Invoke(armor);
                }
            }
            else if (targetIndex == -2)
            {
                inventory.EquipArmorFromSlot(draggedSlotIndex);
            }
            else if (targetIndex >= 0)
            {
                inventory.MoveItem(draggedSlotIndex, targetIndex);
            }
            else
            {
                ItemStack? droppedStack = inventory.TakeStack(draggedSlotIndex);

                if (droppedStack != null)
                {
                    // Solicitar a GameScene que genere el objeto en el mundo.
                    ItemDropped?.Invoke(droppedStack);
                }
            }

            draggedSlotIndex = -1;
        }

        if (input.IsLeftMousePressed())
        {
            Layout layout = GetLayout();
            Rectangle craftingButtonRect = GetCraftingButtonRect(layout);

            if (craftingButtonRect.Contains(mousePosition))
            {
                Open();
                craftingUI.Toggle();
            }
        }

        if(!expanded && craftingUI.visible) craftingUI.Close();
        
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        var layout = GetLayout();

        DrawRow(spriteBatch, row: 0, layout);
        DrawArmorSlot(spriteBatch, layout);
        DrawCraftingButton(spriteBatch, layout);

        if (expanded)
        {
            for (int row = 1; row < Rows; row++)
            {
                DrawRow(spriteBatch, row, layout);

            }
        }

        if (draggedSlotIndex != -1)
        {
            ItemStack? draggedStack = draggedSlotIndex == -2
                ? inventory.EquippedArmor == null ? null : new ItemStack(inventory.EquippedArmor, 1)
                : inventory.GetSlot(draggedSlotIndex);
            if (draggedStack != null)
            {
                var dragRect = new Rectangle(
                    (int)mousePosition.X - layout.SlotSize / 2,
                    (int)mousePosition.Y - layout.SlotSize / 2,
                    layout.SlotSize,
                    layout.SlotSize
                );
                Texture2D? icon = ItemVisuals.GetIcon(draggedStack.Item);
                if (icon != null) spriteBatch.Draw(icon, dragRect, ItemVisuals.GetIconSource(draggedStack.Item.Id), Color.White);
            }
        }

        DrawItemTooltip(spriteBatch, layout);
    }

    private void DrawItemTooltip(SpriteBatch spriteBatch, Layout layout)
    {
        if (draggedSlotIndex != -1) return;

        int hoveredSlot = GetSlotIndexAt(mousePosition);
        Item? item = hoveredSlot switch
        {
            -2 => inventory.EquippedArmor,
            >= 0 => inventory.GetSlot(hoveredSlot)?.Item,
            _ => null
        };
        if (item == null) return;

        List<string> lines = new() { item.Name };
        if (item.Type != ItemType.RESOURCES)
        {
            switch (item)
            {
                case Consumable consumable:
                    lines.Add($"Restores {consumable.statType}: +{consumable.statRestore} ");
                    break;
                case Tool tool:
                    lines.Add($"Damage: {tool.Damage:0.#}");
                    lines.Add($"Attack speed: {tool.AttackSpeed:0.#}");
                    break;
                case Armor armor:
                    lines.Add($"Armor: {armor.ArmorPoints:0.#}%");
                    lines.Add($"Speed: x{armor.SpeedMultiplier:0.##}");
                    break;
                case Structure:
                    lines.Add("Placeable structure");
                    break;
            }
        }

        int padding = gameContext.ScaleX(8);
        int lineHeight = (int)font.MeasureString("Ag").Y + gameContext.ScaleY(3);
        int textWidth = 0;
        foreach (string line in lines)
            textWidth = Math.Max(textWidth, (int)font.MeasureString(line).X);
        int width = textWidth + padding * 2;
        int height = lineHeight * lines.Count + padding * 2;
        int x = (int)mousePosition.X + gameContext.ScaleX(12);
        int y = (int)mousePosition.Y + gameContext.ScaleY(12);
        Rectangle viewport = gameContext.Game.GraphicsDevice.Viewport.Bounds;
        if (x + width > viewport.Right) x = (int)mousePosition.X - width - gameContext.ScaleX(12);
        if (y + height > viewport.Bottom) y = (int)mousePosition.Y - height - gameContext.ScaleY(12);
        x = Math.Clamp(x, viewport.Left, Math.Max(viewport.Left, viewport.Right - width));
        y = Math.Clamp(y, viewport.Top, Math.Max(viewport.Top, viewport.Bottom - height));


        spriteBatch.Draw(hoverInfoSlotTexture, new Rectangle(x, y, width, height), Color.White * 0.8f);
        for (int i = 0; i < lines.Count; i++)
            spriteBatch.DrawString(font, lines[i], new Vector2(x + padding, y + padding + i * lineHeight), i == 0 ? Color.Orange : Color.Gray);
    }

    

    private void DrawRow(SpriteBatch spriteBatch, int row, Layout layout)
    {
        for (int col = 0; col < Columns; col++)
        {
            int slotIndex = row * Columns + col;
            Rectangle slotRect = GetSlotRect(row, col, layout);

            bool isSelected = row == 0 && col == SelectedSlotIndex;
            Color slotColor = isSelected ? Color.Yellow : Color.White;

            spriteBatch.Draw(slotTexture, slotRect, slotColor);

            if (slotIndex == draggedSlotIndex) continue;

            ItemStack stack = inventory.GetSlot(slotIndex);
            if (stack == null) continue;

            Texture2D? icon = ItemVisuals.GetIcon(stack.Item);
            if (icon != null) spriteBatch.Draw(icon, slotRect, ItemVisuals.GetIconSource(stack.Item.Id), Color.White);

            if (stack.Quantity > 1)
            {
                string quantityText = stack.Quantity.ToString();
                Vector2 textSize = font.MeasureString(quantityText);
                Vector2 textPosition = new Vector2(
                    slotRect.Right - textSize.X - 4,
                    slotRect.Bottom - textSize.Y - 2
                );

                spriteBatch.DrawString(font, quantityText, textPosition, Color.White);
            }
        }

        for (int col = 0; col < Columns; col++)
        {
            Rectangle slotRect = GetSlotRect(row, col, layout);
            
            if (row == 0)
            {
                string hotkeyText = (col + 1).ToString();
                Vector2 textPosition = new Vector2(
                    slotRect.X + 8,
                    slotRect.Y + 6
                );

                spriteBatch.DrawString(font, hotkeyText, textPosition, Color.White * 0.7f);
            }
        }
    }

    private int GetSlotIndexAt(Vector2 point)
    {
        Layout layout = GetLayout();
        if (GetArmorSlotRect(layout).Contains(point)) return -2;
        int maxRow = expanded ? Rows : 1;

        for (int row = 0; row < maxRow; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                Rectangle slotRect = GetSlotRect(row, col, layout);
                if (slotRect.Contains(point))
                {
                    return row * Columns + col;
                }
            }
        }

        return -1;
    }

    private void DrawArmorSlot(SpriteBatch spriteBatch, Layout layout)
    {
        Rectangle slotRect = GetArmorSlotRect(layout);
        spriteBatch.Draw(slotTexture, slotRect, Color.White);
        if (inventory.EquippedArmor is Armor armor && ItemVisuals.GetIcon(armor) is Texture2D icon)
            spriteBatch.Draw(icon, slotRect, ItemVisuals.GetIconSource(armor.Id), Color.White);
        else
            spriteBatch.DrawString(font, "A", new Vector2(slotRect.X + 8, slotRect.Y + 6), Color.White);
    }

    private Rectangle GetArmorSlotRect(Layout layout)
    {
        return new Rectangle(
            layout.Padding,
            layout.HotbarY,
            layout.SlotSize,
            layout.SlotSize);
    }

    private Rectangle GetSlotRect(int row, int col, Layout layout)
    {
        int slotX = layout.StartX + col * (layout.SlotSize + layout.Padding);
        int y = row == 0
            ? layout.HotbarY
            : layout.HotbarY - row * (layout.SlotSize + layout.Padding);

        return new Rectangle(slotX, y, layout.SlotSize, layout.SlotSize);
    }

    public void UpdateHandItem()
    {
        Item? selectedItem = inventory.GetSlot(SelectedSlotIndex)?.Item;
        bool slotChangedNow = SelectedSlotIndex != lastUpdatedSlotIndex;
        bool itemChangedNow = selectedItem?.Id != lastUpdatedItem?.Id;

        if (slotChangedNow || (itemChangedNow && inventoryMoveInProgress))
        {
            itemTransitionRequested?.Invoke(selectedItem);
        }
        else if (itemChangedNow)
        {
            slotChanged?.Invoke(selectedItem);
        }

        lastUpdatedSlotIndex = SelectedSlotIndex;
        lastUpdatedItem = selectedItem;
    }

    public void Open()
    {
        expanded = true;
    }

    public void Close()
    {
        expanded = false;
    }

    private readonly struct Layout
    {
        public readonly int SlotSize;
        public readonly int Padding;
        public readonly int StartX;
        public readonly int HotbarY;

        public Layout(int slotSize, int padding, int startX, int hotbarY)
        {
            SlotSize = slotSize;
            Padding = padding;
            StartX = startX;
            HotbarY = hotbarY;
        }
    }

    private Layout GetLayout()
    {
        int slotSize = gameContext.ScaleX(SlotSize);
        int padding = gameContext.ScaleX(SlotPadding);

        int totalWidth = Columns * (slotSize + padding) - padding;
        int viewportWidth = gameContext.Game.GraphicsDevice.Viewport.Width;
        int viewportHeight = gameContext.Game.GraphicsDevice.Viewport.Height;

        int startX = (viewportWidth - totalWidth) / 2;
        int hotbarY = viewportHeight - slotSize - padding;

        return new Layout(slotSize, padding, startX, hotbarY);
    }

    private Rectangle GetCraftingButtonRect(Layout layout)
    {
        Rectangle anchor = GetSlotRect(0, -1, layout);

        return new Rectangle(
            anchor.X,
            anchor.Y,
            SlotSize,
            SlotSize
            );
    }

    private void DrawCraftingButton(SpriteBatch spriteBatch, Layout layout)
    {
        spriteBatch.Draw(craftingMenuTexture, GetCraftingButtonRect(layout), Color.White);
    }

    

}
