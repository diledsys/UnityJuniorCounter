using TMPro;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private TMP_Text _counterText;
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        if (_counter != null)
            _counter.ValueChanged += OnValueChanged;

        if (_counter != null)
            OnValueChanged(_counter.Value);
    }

    private void OnDisable()
    {
        if (_counter != null)
            _counter.ValueChanged -= OnValueChanged;
    }

    private void OnValueChanged(int value)
    {
        if (_counterText != null)
            _counterText.text = value.ToString();
    }
}
