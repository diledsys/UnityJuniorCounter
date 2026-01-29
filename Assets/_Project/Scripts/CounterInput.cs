using System;
using UnityEngine;

public enum PointerButton { Left = 0, Right = 1, Middle = 2 }

public class CounterInput : MonoBehaviour
{
    [SerializeField] private PointerButton _toggleButton = PointerButton.Left;

    public event Action ToggleRequested;

    private void Update()
    {
        if (Input.GetMouseButtonDown((int)_toggleButton))
            ToggleRequested?.Invoke();
    }
}
