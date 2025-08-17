using UnityEngine;
using System.Collections;

public class Counter : MonoBehaviour
{
    [SerializeField] private CounterView _view;
    [SerializeField] private InputHandler _inputHandler;

    private const float Interval = 0.5f;

    private Coroutine _countingCoroutine;
    private WaitForSeconds _waitInterval;

    private int _count;

    private bool _isCounting;    

    private void Awake()
    {
        _waitInterval = new WaitForSeconds(Interval);

        if (_view == null) _view = GetComponent<CounterView>();
        if (_inputHandler == null) _inputHandler = GetComponent<InputHandler>();
    }

    private void Start()
    {
        _view.Initialize(_count);
    }

    private void Update()
    {
        if (_inputHandler != null && _inputHandler.MouseButtonDownThisFrame)
        {
            ToggleCounting();
        }
    }

    private void ToggleCounting()
    {
        _isCounting = !_isCounting;

        if (_isCounting)
        {
            StartCounting();
        }
        else
        {
            StopCounting();
        }
    }

    private void StartCounting()
    {
        if (_countingCoroutine == null)
        {
            _countingCoroutine = StartCoroutine(CountingRoutine());
        }
    }

    private void StopCounting()
    {
        if (_countingCoroutine != null)
        {
            StopCoroutine(_countingCoroutine);
            _countingCoroutine = null;
        }
    }

    private IEnumerator CountingRoutine()
    {
        while (enabled)
        {
            yield return _waitInterval;
            _count++;
            _view.UpdateCount(_count);
        }
    }
}