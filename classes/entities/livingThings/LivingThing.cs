using Microsoft.Xna.Framework;
using EXILION.Logic;

namespace EXILION.Entities.LivingThings;
public abstract class LivingThing : Entity
{
    
    public int maxHealth { get; private set; }
    public int health { get; protected set; }
    public bool isDead { get; private set; } = false;
    public int speed { get; private set; }
    public event Action? deathEvent;
    public bool IsSwimming { get; private set; }
    private float movementSpeedScale = 1f;
    protected GameAudioCue DamageSoundCue { get; }
    public event Action<GameAudioCue, float>? SoundRequested;
    private float damagedTimer = 0f;
    public float DamageFeedbackRemaining => damagedTimer;

    public LivingThing(Vector2 position, int maxHealth, int speed, GameAudioCue damageSoundCue, Point? hitboxSize = null) : base(position, hitboxSize ?? new Point(40, 40))
    {
        this.maxHealth = maxHealth;
        this.health = maxHealth;
        this.speed = speed;
        DamageSoundCue = damageSoundCue;
    }

    protected void Move(Vector2 direction, float deltaTime, World.World? world, float speedMultiplier = 1f)
        {
            float radius = hitbox.Width / 2f;

            World.TileDefinition? terrain = world?.GetMovementTerrain(position, radius);

            float targetScale = terrain?.MovementSpeedMultiplier ?? 1f;

            movementSpeedScale += MathHelper.Clamp(
                targetScale - movementSpeedScale,
                -PlayerMovementSettings.SpeedTransitionRate * deltaTime,
                PlayerMovementSettings.SpeedTransitionRate * deltaTime);

            if (direction != Vector2.Zero) direction.Normalize();

            Vector2 delta = direction * speed * speedMultiplier * movementSpeedScale * deltaTime;

            Vector2 next = new Vector2(position.X + delta.X, position.Y);

            if (world == null || world.IsWalkable(next, radius)) position.X = next.X;

            next = new Vector2(position.X, position.Y + delta.Y);

            if (world == null || world.IsWalkable(next, radius)) position.Y = next.Y;
        }

    public virtual void Update(float deltaTime)
    {
        if (damagedTimer > 0f) damagedTimer = Math.Max(0f, damagedTimer - deltaTime);
    }

    protected void RequestSound(GameAudioCue cue, float pitch = 0f) => SoundRequested?.Invoke(cue, pitch);

    public virtual void takeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        this.health -= damage;
        damagedTimer = 0.3f;

        if (this.health <= 0)
        {
            this.health = 0;
            die();
        }

        RequestSound(DamageSoundCue);

    }

    private void die()
    {
        isDead = true;
        deathEvent?.Invoke();
    }

}
