using System.Collections.Generic;
using EXILION.World;

namespace EXILION.Client;

public sealed class ObjectHitFeedback
{
    private const float Duration = 0.25f;

    private readonly Dictionary<WorldObjectId, float> _remaining = new();
    private readonly Dictionary<WorldObjectId, float> _deniedRemaining = new();

    public void Play(WorldObjectId id)
    {
        _remaining[id] = Duration;
    }

    public void PlayDenied(WorldObjectId id)
    {
        _remaining[id] = Duration;
        _deniedRemaining[id] = Duration;
    }

    public void Update(float elapsedSeconds)
    {
        UpdateDictionary(_remaining, elapsedSeconds);
        UpdateDictionary(_deniedRemaining, elapsedSeconds);
    }

    private void UpdateDictionary(
        Dictionary<WorldObjectId, float> dictionary,
        float elapsedSeconds)
    {
        foreach (WorldObjectId id in new List<WorldObjectId>(dictionary.Keys))
        {
            float remaining = dictionary[id] - elapsedSeconds;

            if (remaining <= 0f)
                dictionary.Remove(id);
            else
                dictionary[id] = remaining;
        }
    }

    public float GetScale(WorldObjectId id)
    {
        if (!_remaining.TryGetValue(id, out float remaining))
            return 1f;

        float progress = 1f - remaining / Duration;
        float eased = progress * progress * (3f - 2f * progress);

        return 0.85f + 0.15f * eased;
    }

    public float GetDeniedOpacity(WorldObjectId id)
    {
        if (!_deniedRemaining.TryGetValue(id, out float remaining))
            return 0f;

        float progress = 1f - remaining / Duration;
        float eased = progress * progress * (3f - 2f * progress);

        return 1f - eased;
    }

    public bool IsDeniedPlaying(WorldObjectId id)
    {
        return _deniedRemaining.ContainsKey(id);
    }
}