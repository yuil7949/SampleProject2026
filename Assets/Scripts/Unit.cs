using System;
using UniRx;

public abstract class Unit : IDisposable
{
    public ReactiveProperty<BigNumber> MaxHp { get; }
    public ReactiveProperty<BigNumber> Hp { get; }
    public ReactiveProperty<BigNumber> Atk { get; }
    public ReactiveProperty<BigNumber> Def { get; }

    protected Unit(BigNumber maxHp, BigNumber atk, BigNumber def)
    {
        MaxHp = new ReactiveProperty<BigNumber>(maxHp);
        Hp = new ReactiveProperty<BigNumber>(maxHp);
        Atk = new ReactiveProperty<BigNumber>(atk);
        Def = new ReactiveProperty<BigNumber>(def);
    }

    public virtual void Dispose()
    {
        MaxHp.Dispose();
        Hp.Dispose();
        Atk.Dispose();
        Def.Dispose();
    }
}
