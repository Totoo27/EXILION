using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace EXILION;

public class Camera
{
    private const float MinZoom = 1f;
    private const float MaxZoom = 1.2f;
    private const float ZoomTransitionSpeed = 2f;
    public Vector2 Position { get; set; }
    public float Zoom { get; set; } = MinZoom;

    private float shakeTime;
    private float shakeIntensity;

    private Random random = new Random();

    private Viewport _viewport;

    public Camera(Viewport viewport)
    {
        _viewport = viewport;
    }

    public void Shake(float intensity, float duration)
    {
        shakeIntensity = intensity;
        shakeTime = duration;
    }

    public void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (shakeTime > 0)
        {
            shakeTime -= deltaTime;
        }
    }

    public void UpdateHealthBased(float currentHealth, float maxHealth, float deltaTime)
    {
        if (maxHealth <= 0f)
            return;

        float targetZoom;
        float healthPercentage = MathHelper.Clamp(
            currentHealth / maxHealth,
            0f,
            1f);

        float healthShakeActivationThreshold = 0.3f;
        if (healthPercentage <= healthShakeActivationThreshold)
        {
            // Control zoom
            targetZoom = MathHelper.Lerp(
            MaxZoom,
            MinZoom,
            healthPercentage);

            // Control shake
            float shakeIntensity = MathHelper.Lerp(1f, 2f, (healthShakeActivationThreshold - healthPercentage) / healthShakeActivationThreshold);
            Shake(shakeIntensity, 0.1f);
        } else
        {
            targetZoom = MinZoom;
        }

        Zoom += (targetZoom - Zoom) * MathHelper.Clamp(
                ZoomTransitionSpeed * deltaTime,
                0f,
                1f);
    }

    public void Follow(Vector2 targetWorldPosition)
    {
        Position = targetWorldPosition;
    }

    public Matrix GetViewMatrix()
    {
        Vector2 shakeOffset = Vector2.Zero;

        if (shakeTime > 0)
        {
            shakeOffset = new Vector2(
                (float)(random.NextDouble() * 2 - 1) * shakeIntensity,
                (float)(random.NextDouble() * 2 - 1) * shakeIntensity
            );
        }

        Vector2 finalPosition = Position + shakeOffset;

        return Matrix.CreateTranslation(-finalPosition.X, -finalPosition.Y, 0f) *
            Matrix.CreateScale(Zoom, Zoom, 1f) *
            Matrix.CreateTranslation(
                _viewport.Width / 2f,
                _viewport.Height / 2f,
                0f
            );
    }

    public void updateViewPort(Viewport viewport)
    {
        _viewport = viewport;
    }

    public void damageShake(int damage)
    {
        float intensity = MathHelper.Clamp(damage * 0.5f, 2f, 6f);
        Shake(intensity, 0.2f);
    }
}
