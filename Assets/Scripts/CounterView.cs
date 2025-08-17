using TMPro;
using UnityEngine;

public class CounterView : MonoBehaviour
{
    [SerializeField] private TMP_Text _counterText;

    private bool _isValid;

    private void OnEnable()
    {
        _isValid = _counterText != null;
    }

    public void Initialize(int startValue)
    {
        if (_isValid) _counterText.text = startValue.ToString();
    }

    public void UpdateCount(int newValue)
    {
        if (_isValid) _counterText.text = newValue.ToString();
    }
}