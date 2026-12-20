namespace EXILION.World;

public static class TileProperties
{
    public static bool IsWalkable(TileType type)
    {
        return type switch
        {
            TileType.DeepWater => false,
            TileType.Water => false,
            _ => true, // Por ahora, cualquier otro terreno se puede caminar.
        };
    }

    public static readonly Dictionary<TileType?, TileDefinition> TileDefinitions = new()
    {
        { TileType.Grass, new TileDefinition { Type = TileType.Grass, MovementSpeedMultiplier = 1f } },
        { TileType.Sand, new TileDefinition { Type = TileType.Sand, MovementSpeedMultiplier = 1f } },
        { TileType.Rock, new TileDefinition { Type = TileType.Rock, MovementSpeedMultiplier = 1f } },
        { TileType.Forest, new TileDefinition { Type = TileType.Forest, MovementSpeedMultiplier = 1f } },
        { TileType.Snow, new TileDefinition { Type = TileType.Snow, MovementSpeedMultiplier = 0.85f } },
        { TileType.Water, new TileDefinition { Type = TileType.Water, MovementSpeedMultiplier = 0.5f } },
        { TileType.DeepWater, new TileDefinition { Type = TileType.DeepWater, MovementSpeedMultiplier = 0.3f } },
    };
}
