using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using EXILION.Items;
using EXILION.Client;

namespace EXILION.World;

public class MapRenderer
{
    private const int ObjectSourceSize = 64;
    private const int TileSourceSize = 32;
    private const int WaterFrameCount = 4;
    private const float WaterFrameDuration = 0.25f;
    private const int WaterSourceX = 32;
    private const int DeepWaterSourceX = 0;

    private readonly Texture2D _tileset;
    private readonly Texture2D _objectsTexture;
    private readonly HashSet<TileType> _fixedOrientationTiles = new()
    {
        TileType.DeepWater,
        TileType.Water
    };
    private readonly int _tileSize;
    private readonly int _worldSeed;
    private readonly Dictionary<TileType, Rectangle> _sourceRects;
    private readonly Rectangle defaultRectangle = new(0, 0, ObjectSourceSize, ObjectSourceSize);
    private readonly List<WorldObject> _visibleObjects = new();
    private readonly ObjectHitFeedback _hitFeedback = new();
    private float _waterFrameTimer;
    private int _waterFrame;

    public MapRenderer(Texture2D tileset, Texture2D objectsTexture, int tileSize, int worldSeed)
    {
        _tileset = tileset;
        _objectsTexture = objectsTexture;
        _tileSize = tileSize;
        _worldSeed = worldSeed;

        _sourceRects = new Dictionary<TileType, Rectangle>
        {
            { TileType.DeepWater, new Rectangle(0, 0, 32, 32) },
            { TileType.Water, new Rectangle(32, 0, 32, 32) },
            { TileType.Sand, new Rectangle(64, 0, 32, 32) },
            { TileType.Grass, new Rectangle(96, 0, 32, 32) },
            { TileType.Forest, new Rectangle(128, 0, 32, 32) },
            { TileType.Rock, new Rectangle(160, 0, 32, 32) },
            { TileType.Snow, new Rectangle(192, 0, 32, 32) },
        };
    }

    public void Update(GameTime gameTime)
    {
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        _hitFeedback.Update(elapsed);

        _waterFrameTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        while (_waterFrameTimer >= WaterFrameDuration)
        {
            _waterFrameTimer -= WaterFrameDuration;
            _waterFrame = (_waterFrame + 1) % WaterFrameCount;
        }
    }

    public void PlayObjectHitAnimation(WorldObjectId id) => _hitFeedback.Play(id);

    public void PlayObjectDeniedHitAnimation(WorldObjectId id) => _hitFeedback.PlayDenied(id);

    public void Draw(SpriteBatch spriteBatch, World world)
    {
        foreach (var chunk in world.LoadedChunks)
        {
            int baseX = chunk.ChunkX * Chunk.Size;
            int baseY = chunk.ChunkY * Chunk.Size;

            for (int lx = 0; lx < Chunk.Size; lx++)
            for (int ly = 0; ly < Chunk.Size; ly++)
            {
                int tileX = baseX + lx;
                int tileY = baseY + ly;

                var destination = new Rectangle(
                    tileX * _tileSize,
                    tileY * _tileSize,
                    _tileSize,
                    _tileSize
                );

                TileType type = chunk.Tiles[lx, ly].Type;

                Rectangle source = type switch
                {
                    TileType.Water => new Rectangle(
                        WaterSourceX,
                        _waterFrame * TileSourceSize,
                        TileSourceSize,
                        TileSourceSize),

                    TileType.DeepWater => new Rectangle(
                        DeepWaterSourceX,
                        _waterFrame * TileSourceSize,
                        TileSourceSize,
                        TileSourceSize),

                    _ => _sourceRects[type]
                };

                if (type == TileType.Water || type == TileType.DeepWater)
                {
                    // El agua conserva su animación original.
                    spriteBatch.Draw(_tileset, destination, source, Color.White);
                }
                else
                {
                    SpriteEffects effects = GetTileVariation(tileX, tileY, type);

                    spriteBatch.Draw(
                        _tileset,
                        destination,
                        source,
                        Color.White,
                        0f,
                        Vector2.Zero,
                        effects,
                        0f
                    );
                }
            }
        }
    }

    private SpriteEffects GetTileVariation(int tileX, int tileY, TileType type)
    {
        if (_fixedOrientationTiles.Contains(type)) return SpriteEffects.None;

        unchecked
        {
            uint hash = (uint)_worldSeed;

            hash ^= (uint)tileX * 374761393u;
            hash ^= (uint)tileY * 668265263u;
            hash ^= (uint)type * 2246822519u;

            hash = (hash ^ (hash >> 13)) * 1274126177u;
            hash ^= hash >> 16;

            return (SpriteEffects)(hash & 3);
        }
    }

    public void DrawObjects(SpriteBatch spriteBatch, World world, bool drawAbove)
    {
        _visibleObjects.Clear();
        foreach (var chunk in world.LoadedChunks)
        foreach (var obj in chunk.Objects)
        {
            if (obj.IsDestroyed && !_hitFeedback.IsDestroyPlaying(obj.Id)) _hitFeedback.PlayDestroy(obj.Id);
            if (obj.IsDestroyed && !_hitFeedback.IsDestroyPlaying(obj.Id)) continue;
            if (ObjectVisuals.Get(obj.Type).AbovePlayer != drawAbove) continue;
            _visibleObjects.Add(obj);
        }

        _visibleObjects.Sort((a, b) => a.TileY.CompareTo(b.TileY));

        foreach (var obj in _visibleObjects)
        {
            var visual = ObjectVisuals.Get(obj.Type);
            Texture2D texture;
            Rectangle? source;

            if(visual.UseItemSprite && ItemRegistry.GetByObjectType(obj.Type) is Item item)
            {
                texture = ItemVisuals.GetIcon(item);

                if(obj.Definition.Type == ObjectType.SpaceShip)
                {
                    source = new(0, 0, ObjectSourceSize*2, ObjectSourceSize*2);
                } else
                {
                    source = defaultRectangle;
                }

            } else
            {
                texture = obj.Type switch
                {
                    _ => _objectsTexture
                };

                source = visual.Source;
            }

            Vector2 center = ObjectCenter(obj);
            float width = visual.DrawWidthTiles * _tileSize;
            float height = width * source.Value.Height / source.Value.Width;
            float scale = _hitFeedback.IsDestroyPlaying(obj.Id)
                        ? _hitFeedback.GetDestroyScale(obj.Id)
                        : _hitFeedback.GetScale(obj.Id);

            float opacity = _hitFeedback.IsDestroyPlaying(obj.Id)
                            ? _hitFeedback.GetDestroyOpacity(obj.Id)
                            : 1f;

            var destination = new Rectangle(
                (int)(center.X - width * scale / 2f),
                (int)(center.Y - height * scale / 2f),
                (int)(width * scale),
                (int)(height * scale)
            );

            spriteBatch.Draw(texture, destination, source, Color.White * opacity);
            scale = _hitFeedback.GetScale(obj.Id);

            if (_hitFeedback.IsDeniedPlaying(obj.Id))
            {
                Texture2D sprite = Assets.Sprites.Denied;
                float deniedOpacity = _hitFeedback.GetDeniedOpacity(obj.Id);
                spriteBatch.Draw(
                    sprite,
                    new Vector2(center.X - scale*sprite.Width/2, center.Y - scale*sprite.Height/2),
                    null,
                    Color.White * deniedOpacity,
                    0f,
                    Vector2.Zero,
                    scale,
                    SpriteEffects.None,
                    0f
                );
            }
        }
    }

    public void DrawOxygenRanges(SpriteBatch spriteBatch, World world, Texture2D pixel)
    {
        const int segments = 96;
        float thickness = Math.Max(1.5f, _tileSize * 0.0525f);

        foreach (var chunk in world.LoadedChunks)
        foreach (var obj in chunk.Objects)
        {
            if (obj.IsDestroyed || obj.Definition.OxygenRadiusTiles <= 0f) continue;

            float radius = obj.Definition.OxygenRadiusTiles * _tileSize;
            Vector2 center = ObjectCenter(obj);
            ObjectVisualDefinition visual = ObjectVisuals.Get(obj.Type);
            Color color = (visual.OxygenCircleColor ?? Color.LightBlue) * (visual.OxygenCircleAlpha / 255f);
            for (int i = 0; i < segments; i++)
            {
                float a0 = MathHelper.TwoPi * i / segments;
                float a1 = MathHelper.TwoPi * (i + 1) / segments;
                Vector2 start = center + new Vector2(MathF.Cos(a0), MathF.Sin(a0)) * radius;
                Vector2 end = center + new Vector2(MathF.Cos(a1), MathF.Sin(a1)) * radius;
                Vector2 edge = end - start;
                spriteBatch.Draw(pixel, start, null, color, MathF.Atan2(edge.Y, edge.X), Vector2.Zero,
                    new Vector2(edge.Length(), thickness), SpriteEffects.None, 0f);
            }
        }
    }

    public void DrawObjectHitboxes(SpriteBatch spriteBatch, World world, Texture2D pixel)
    {
        const int segments = 32;
        float thickness = Math.Max(1f, _tileSize * 0.025f);

        foreach (var chunk in world.LoadedChunks)
        foreach (var obj in chunk.Objects)
        {
            if (obj.IsDestroyed) continue;

            float radius = obj.Definition.CollisionRadius * _tileSize;
            if (radius <= 0f) continue;

            Vector2 center = ObjectCenter(obj);
            Color color = obj.Definition.BlocksMovement ? Color.Red : Color.Yellow;
            for (int i = 0; i < segments; i++)
            {
                float startAngle = MathHelper.TwoPi * i / segments;
                float endAngle = MathHelper.TwoPi * (i + 1) / segments;
                Vector2 start = center + new Vector2(MathF.Cos(startAngle), MathF.Sin(startAngle)) * radius;
                Vector2 end = center + new Vector2(MathF.Cos(endAngle), MathF.Sin(endAngle)) * radius;
                Vector2 edge = end - start;
                spriteBatch.Draw(pixel, start, null, color, MathF.Atan2(edge.Y, edge.X), Vector2.Zero,
                    new Vector2(edge.Length(), thickness), SpriteEffects.None, 0f);
            }
        }
    }

    private Vector2 ObjectCenter(WorldObject obj) => new(obj.TileX * _tileSize, obj.TileY * _tileSize);

    private static Rectangle GetSquareSource(Texture2D texture)
    {
        int size = Math.Min(ObjectSourceSize, Math.Min(texture.Width, texture.Height));
        return new Rectangle(0, 0, size, size);
    }
}
