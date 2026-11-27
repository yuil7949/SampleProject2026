using System;

public class Monster : Unit
{
    public int Level { get; }
    public BigNumber DropGold { get; }

    public Monster(int level, BigNumber maxHp, BigNumber atk, BigNumber def, BigNumber dropGold)
        : base(maxHp, atk, def)
    {
        Level = Math.Max(1, level);
        DropGold = dropGold;
    }
}
