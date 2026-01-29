using UnityEngine;

public class CounterBinder : MonoBehaviour
{
    [SerializeField] private CounterInput _input;
    [SerializeField] private Counter _counter;

    private void OnEnable()
    {
        if (_input != null)
            _input.ToggleRequested += OnToggleRequested;
    }

    private void OnDisable()
    {
        if (_input != null)
            _input.ToggleRequested -= OnToggleRequested;
    }

    private void OnToggleRequested()
    {
        if (_counter != null)
            _counter.Toggle();
    }
}
