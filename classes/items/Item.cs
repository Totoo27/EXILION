namespace EXILION.Items;

public class Item
{
    private const int MaxStackSize = 64;

    public int Id { get; }
    public string Name { get; }
    public ItemType Type { get; }
    public bool TwoHanded { get; set; }
    public int StackSize { get; set; }

    public Item(int id, string name, ItemType type, bool twoHanded = false, int stackSize = MaxStackSize)
    {
        Id = id;
        Name = name;
        Type = type;
        TwoHanded = twoHanded;
        StackSize = Math.Clamp(stackSize, 1, MaxStackSize);
    }

     public int GetMaxStackSize() => MaxStackSize;

}
