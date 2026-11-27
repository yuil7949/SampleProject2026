using System;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

public class UIBattleControls : MonoBehaviour
{
    [SerializeField] private Button _battleSpeedButton;
    [SerializeField] private TMP_Text _battleSpeedText;

    public void Bind(IReadOnlyReactiveProperty<int> battleSpeed, Action onClickBattleSpeed)
    {
        if (_battleSpeedText != null)
            battleSpeed.Subscribe(speed => _battleSpeedText.text = $"Speed: {speed}x").AddTo(this);

        if (_battleSpeedButton != null)
            _battleSpeedButton.OnClickAsObservable()
                              .Subscribe(_ => onClickBattleSpeed?.Invoke())
                              .AddTo(this);
    }
}
