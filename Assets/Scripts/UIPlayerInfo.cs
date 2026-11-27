using System;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class UIPlayerInfo : MonoBehaviour
{
    [Header("재화 정보")]
    [SerializeField] private TMP_Text _goldText;

    [Header("스탯 정보")]
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private Image _hpRate;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _atkText;
    [SerializeField] private TMP_Text _defText;

    [Header("강화 버튼")]
    [SerializeField] private Button _upgradeButton;
    [SerializeField] private TMP_Text _upgradeCostText;

    private Player _player;
    private BigNumber _currentUpgradeCost;
    private bool _canAffordUpgrade;

    public void Bind(Player player, IReadOnlyReactiveProperty<BigNumber> upgradeCost, Action onClickUpgrade)
    {
        _player = player;
        _player.Gold.Subscribe(value => _goldText.text = $"Gold: {value}").AddTo(this);
        _player.Level.Subscribe(value => _levelText.text = $"Lv: {value}").AddTo(this);
        Observable.CombineLatest(_player.Hp, _player.MaxHp, (hp, maxHp) => $"HP: {hp}/{maxHp}")
                  .Subscribe(value => _hpText.text = value)
                  .AddTo(this);
        _player.Atk.Subscribe(value => _atkText.text = $"ATK: {value}").AddTo(this);
        _player.Def.Subscribe(value => _defText.text = $"DEF: {value}").AddTo(this);

        Observable.CombineLatest(_player.Hp, _player.MaxHp, (hp, maxHp) => maxHp > 0 ? Mathf.Clamp01((float)(hp / maxHp).Value) : 0f)
                  .Subscribe(rate =>
                  {
                      if (_hpRate != null)
                          _hpRate.fillAmount = rate;
                  })
                  .AddTo(this);

        upgradeCost.Subscribe(cost =>
        {
            _currentUpgradeCost = cost;
            RefreshUpgradeButton();
        }).AddTo(this);

        Observable.CombineLatest(_player.Gold, upgradeCost, (currentGold, cost) => currentGold >= cost)
                  .DistinctUntilChanged()
                  .Subscribe(canBuy =>
                  {
                      _canAffordUpgrade = canBuy;
                      RefreshUpgradeButton();
                  })
                  .AddTo(this);

        if (_upgradeButton != null)
            _upgradeButton.OnClickAsObservable()
                          .Subscribe(_ => onClickUpgrade?.Invoke())
                          .AddTo(this);
    }

    private void RefreshUpgradeButton()
    {
        if (_upgradeCostText != null)
            _upgradeCostText.text = $"Upgrade ({_currentUpgradeCost}G)";

        if (_upgradeButton != null)
            _upgradeButton.interactable = _canAffordUpgrade;
    }
}
