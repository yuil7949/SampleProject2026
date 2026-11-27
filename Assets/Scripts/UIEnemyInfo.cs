using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class UIEnemyInfo : MonoBehaviour
{
    [Header("재화 정보")]
    [SerializeField] private TMP_Text _dropGoldText;

    [Header("스탯 정보")]
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private Image _hpRate;
    [SerializeField] private TMP_Text _hpText;
    [SerializeField] private TMP_Text _atkText;
    [SerializeField] private TMP_Text _defText;

    private readonly SerialDisposable _monsterStatsSubscriptions = new();

    public void Bind(IReadOnlyReactiveProperty<Monster> monster)
    {
        _monsterStatsSubscriptions.AddTo(this);
        monster.Subscribe(UpdateInfo).AddTo(this);
    }

    private void UpdateInfo(Monster monster)
    {
        if (monster == null)
        {
            _monsterStatsSubscriptions.Disposable = null;
            return;
        }

        if (_dropGoldText != null)
            _dropGoldText.text = $"DropGold: {monster.DropGold}";

        if (_levelText != null)
            _levelText.text = $"Lv: {monster.Level}";

        var subscriptions = new CompositeDisposable();
        _monsterStatsSubscriptions.Disposable = subscriptions;
        monster.Hp.Subscribe(_ => UpdateStats(monster)).AddTo(subscriptions);
        monster.MaxHp.Subscribe(_ => UpdateStats(monster)).AddTo(subscriptions);
        monster.Atk.Subscribe(_ => UpdateStats(monster)).AddTo(subscriptions);
        monster.Def.Subscribe(_ => UpdateStats(monster)).AddTo(subscriptions);
    }

    private void UpdateStats(Monster monster)
    {
        if (_hpText != null)
            _hpText.text = $"HP: {monster.Hp.Value}/{monster.MaxHp.Value}";

        if (_atkText != null)
            _atkText.text = $"ATK: {monster.Atk.Value}";

        if (_defText != null)
            _defText.text = $"DEF: {monster.Def.Value}";

        if (_hpRate != null)
        {
            float hpRate = monster.MaxHp.Value > 0 ? (float)(monster.Hp.Value / monster.MaxHp.Value).Value : 0f;
            _hpRate.fillAmount = Mathf.Clamp01(hpRate);
        }
    }
}
