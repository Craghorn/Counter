using UnityEngine;
using TMPro;
using System.Collections;

public class CounterController : MonoBehaviour
{
    private Coroutine _countingCoroutine;
    private const float Interval = 0.5f;

    [SerializeField] private TMP_Text _counterText;

    private int _counter = 0;
    private bool _isCounting = false;    

    void Start()
    {
        UpdateCounterText();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ToggleCounting();
        }
    }

    private void ToggleCounting()
    {
        _isCounting = !_isCounting;

        if (_isCounting)
        {
            _countingCoroutine = StartCoroutine(CountCoroutine());
        }

        else
        {
            if (_countingCoroutine != null)
            {
                StopCoroutine(_countingCoroutine);
            }
        }
    }

    private IEnumerator CountCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Interval);
            _counter++;

            UpdateCounterText();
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