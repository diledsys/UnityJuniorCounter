using System.Collections;
using TMPro;
using UnityEngine;

public class CounterWithCoroutine : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private TMP_Text _counterText;
    [Header("Set the interval")]
    [SerializeField] private float _interval = 0.5f;
    private int _counter;
    private bool _isRunning;
    private Coroutine _counterRoutine;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ToggleCounter();
        }
    }

    private void ToggleCounter()
    {
        if (_isRunning)
        {
            StopCounter();
        }
        else
        {
            StartCounter();
        }
    }

    private void StartCounter()
    {
        if (_isRunning)
            return;

        _isRunning = true;
        _counterRoutine = StartCoroutine(CounterRoutine());
    }

    private void StopCounter()
    {
        _isRunning = false;
        _counterRoutine = null;
    }

    private IEnumerator CounterRoutine()
    {
        while (_isRunning)
        {
            yield return new WaitForSeconds(_interval);
            _counter++;

            UpdateCounterText();

            Debug.Log($"Counter: {_counter}");
        }
    }

    private void UpdateCounterText()
    {
        if (_counterText != null)
        {
            _counterText.text = _counter.ToString();
        }
    }
}
