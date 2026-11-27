using System;
using UniRx;
using UnityEngine;

public class Battle : MonoBehaviour
{
    [SerializeField] private UIPlayerInfo _playerInfo;
    [SerializeField] private UIEnemyInfo _enemyInfo;
    [SerializeField] private UIBattleControls _battleControls;
    [SerializeField, Min(0.1f)] private float _attackIntervalSeconds = 1f;

    private const double BaseMonsterHp = 50;
    private const double BaseMonsterAttack = 3;
    private const double BaseMonsterDefense = 1;
    private const double BaseMonsterDropGold = 25;
    private const double BaseUpgradeCost = 100;
    public const int MaxBattleSpeed = 128;

    private readonly Player _player = new();
    private readonly ReactiveProperty<BigNumber> _upgradeCost = new(BaseUpgradeCost);
    private readonly ReactiveProperty<Monster> _currentMonster = new();
    private readonly ReactiveProperty<int> _battleSpeed = new(1);
    private float _attackElapsed;
    private bool _battleStarted;

    private void Start()
    {
        StartBattle();
    }

    public void StartBattle()
    {
        if (_battleStarted)
            return;

        if (_playerInfo == null || _enemyInfo == null || _battleControls == null)
        {
            Debug.LogError("Battle requires UIPlayerInfo, UIEnemyInfo, and UIBattleControls references.", this);
            return;
        }

        _battleStarted = true;
        SpawnMonster(1);

        _playerInfo.Bind(_player, _upgradeCost, TryBuyAttackUpgrade);
        _enemyInfo.Bind(_currentMonster);
        _battleControls.Bind(_battleSpeed, CycleBattleSpeed);
    }

    private void SpawnMonster(int level)
    {
        level = Math.Max(1, level);
        double levelScale = Math.Pow(1.2d, level - 1);
        double attackScale = Math.Pow(1.15d, level - 1);
        double defenseScale = Math.Pow(1.1d, level - 1);
        double rewardScale = Math.Pow(1.25d, level - 1);

        var maxHp = Math.Floor(BaseMonsterHp * levelScale);
        var atk = TruncateStat(BaseMonsterAttack * attackScale);
        var def = TruncateStat(BaseMonsterDefense * defenseScale);
        var dropGold = new BigNumber(Math.Floor(BaseMonsterDropGold * rewardScale));
        var monster = new Monster(level, maxHp, atk, def, dropGold);

        var previousMonster = _currentMonster.Value;
        _currentMonster.Value = monster;
        previousMonster?.Dispose();
    }

    private void Update()
    {
        if (!_battleStarted)
            return;

        _attackElapsed += Time.deltaTime;
        float attackInterval = _attackIntervalSeconds / _battleSpeed.Value;
        if (_attackElapsed >= attackInterval)
        {
            _attackElapsed = 0f;
            AttackMonster();
        }
    }

    public void AttackMonster()
    {
        if (!_battleStarted || _currentMonster.Value == null)
            return;

        var monster = _currentMonster.Value;
        BigNumber rawDamage = _player.Atk.Value - monster.Def.Value;
        BigNumber damage = rawDamage > 1 ? rawDamage : 1;

        monster.Hp.Value = TruncateStat(monster.Hp.Value - damage);

        if (monster.Hp.Value <= 0)
        {
            _player.Gold.Value += monster.DropGold;
            SpawnMonster(monster.Level < int.MaxValue ? monster.Level + 1 : int.MaxValue);
            return;
        }

        BigNumber monsterDamage = monster.Atk.Value - _player.Def.Value;
        if (monsterDamage > 0)
        {
            _player.Hp.Value = _player.Hp.Value - monsterDamage > 0
                ? TruncateStat(_player.Hp.Value - monsterDamage)
                : 0;

            if (_player.Hp.Value <= 0)
            {
                HandlePlayerDefeat();
                return;
            }
        }
    }

    private void TryBuyAttackUpgrade()
    {
        BigNumber cost = _upgradeCost.Value;
        if (_player.Gold.Value < cost || _player.Level.Value == int.MaxValue)
            return;

        _player.Gold.Value -= cost;
        _player.Level.Value++;
        _player.MaxHp.Value = Math.Floor((_player.MaxHp.Value * 1.15d).Value);
        _player.Hp.Value = _player.MaxHp.Value;
        _player.Atk.Value = TruncateStat(_player.Atk.Value * 1.2d);
        _player.Def.Value = TruncateStat(_player.Def.Value * 1.1d);
        _upgradeCost.Value = GetUpgradeCost(_player.Level.Value);
    }

    private static BigNumber GetUpgradeCost(int playerLevel)
    {
        double cost = BaseUpgradeCost * Math.Pow(1.5d, playerLevel - 1);
        return Math.Floor(cost);
    }

    private static BigNumber TruncateStat(BigNumber value)
    {
        double scaledValue = value.Value * 100d;
        if (double.IsInfinity(scaledValue))
            return value;

        double roundingTolerance = Math.Abs(scaledValue) * 1e-12d;
        return Math.Floor(scaledValue + roundingTolerance) / 100d;
    }

    private void CycleBattleSpeed()
    {
        _battleSpeed.Value = _battleSpeed.Value >= MaxBattleSpeed ? 1 : _battleSpeed.Value * 2;
        _attackElapsed = 0f;
    }

    private void HandlePlayerDefeat()
    {
        _player.Hp.Value = _player.MaxHp.Value;

        int reducedMonsterLevel = Math.Max(1, _currentMonster.Value.Level - 1);
        SpawnMonster(reducedMonsterLevel);

        Debug.Log($"Player defeated. Restored HP and resumed against monster level {reducedMonsterLevel}.", this);
    }

    private void OnDestroy()
    {
        _upgradeCost.Dispose();
        _battleSpeed.Dispose();
        _currentMonster.Value?.Dispose();
        _currentMonster.Dispose();
        _player.Dispose();
    }
}
