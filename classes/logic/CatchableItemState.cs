using EXILION.Items;

namespace EXILION.Logic;

public sealed class CatchableItemState
{
    public const float LifetimeSeconds = 60f;
    private readonly bool Inmortal;
    private float _age;

    public ItemStack Stack { get; }
    public bool Picked { get; private set; }

    public void MarkPicked() => Picked = true;

    public CatchableItemState(ItemStack stack, bool inmortal = false)
    {
        Stack = stack;
        Inmortal = inmortal;
    }

    public void Update(float deltaTime)
    {
        if (Picked) return;
        if (Inmortal) return;
        _age += deltaTime;
        if (_age >= LifetimeSeconds) MarkPicked();
    }
}
