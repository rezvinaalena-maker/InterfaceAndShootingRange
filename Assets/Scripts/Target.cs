using System;
using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private int _points = 10;
    [SerializeField] private float _lifeTime = 3.5f;
    [SerializeField] private float _appearDuration = 0.25f;

    public int Points => _points;
    public Action onDestroyed;

    private Vector3 _targetScale;
    private bool _isHit = false;

    private void Start()
    {
        _targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
        StartCoroutine(LifecycleRoutine());
    }

    private IEnumerator LifecycleRoutine()
    {
        float t = 0f;
        while (t != _appearDuration)
        {
            t = Mathf.MoveTowards(t, _appearDuration, Time.deltaTime);
            transform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, t / _appearDuration);
            yield return null;
        }
        transform.localScale = _targetScale;

        float stayTime = Mathf.Max(0f, _lifeTime - _appearDuration);
        yield return new WaitForSeconds(stayTime);

        DestroyTarget();
    }

    public int Hit()
    {
        if (_isHit) return 0;
        _isHit = true;
        int reward = _points;
        DestroyTarget();
        return reward;
    }

    private void DestroyTarget()
    {
        onDestroyed?.Invoke();
        Destroy(gameObject);
    }
}
