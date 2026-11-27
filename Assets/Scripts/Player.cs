using UniRx;

public class Player : Unit
{
    public ReactiveProperty<BigNumber> Gold { get; } = new(1000);
    public ReactiveProperty<int> Level { get; } = new(1);

    public Player() : base(100, 10, 2)
    {
    }

    public override void Dispose()
    {
        Gold.Dispose();
        Level.Dispose();
        base.Dispose();
    }
}
