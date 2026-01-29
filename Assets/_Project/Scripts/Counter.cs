using System;
using System.Collections;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float _interval = 0.5f;

    public event Action<int> ValueChanged;

    public int Value => _counter;
    public bool IsRunning => _isRunning;

    private int _counter;
    private bool _isRunning;
    private Coroutine _routine;

    private WaitForSeconds _wait;
    private float _cachedInterval;

    private void Awake()
    {
        CacheWait();
    }

    public void Toggle()
    {
        if (_isRunning)
            Stop();
        else
            StartCounting();
    }

    public void StartCounting()
    {
        if (_isRunning)
            return;

        _isRunning = true;
        _routine = StartCoroutine(CountingRoutine());
    }

    public void Stop()
    {
        _isRunning = false;
        _routine = null;
    }

    private IEnumerator CountingRoutine()
    {
        while (_isRunning)
        {
            if (!Mathf.Approximately(_interval, _cachedInterval))
                CacheWait();

            yield return _wait;

            _counter++;
            ValueChanged?.Invoke(_counter);
            Debug.Log($"Counter: {_counter}");
        }
    }

    private void CacheWait()
    {
        _cachedInterval = _interval;
        _wait = new WaitForSeconds(_cachedInterval);
    }
}
