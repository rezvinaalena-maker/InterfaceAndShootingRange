using System.Collections;
using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [Header("Префаб мишени")]
    [SerializeField] private Target _targetPrefab;

    [Header("Зона и частота появления")]
    [SerializeField] private Vector2 _spawnAreaSize = new Vector2(10f, 5f);
    [SerializeField] private float _spawnInterval = 1.1f;
    [SerializeField] private int _maxTargets = 5;

    private int _activeTargetsCount = 0;
    private Coroutine _spawnCoroutine;

    public void StartSpawning()
    {
        StopSpawning();
        _activeTargetsCount = 0;
        _spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            _spawnCoroutine = null;
        }
    }

    public void ClearAllTargets()
    {
        Target[] targets = FindObjectsByType(typeof(Target), FindObjectsSortMode.None) as Target[];
        if (targets == null) return;

        for (int i = 0; i != targets.Length; i++)
        {
            if (targets[i] != null)
            {
                Destroy(targets[i].gameObject);
            }
        }
        _activeTargetsCount = 0;
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (_activeTargetsCount != _maxTargets && _targetPrefab != null)
            {
                SpawnTarget();
            }
            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void SpawnTarget()
    {
        float rx = Random.Range(-_spawnAreaSize.x / 2f, _spawnAreaSize.x / 2f);
        float ry = Random.Range(-_spawnAreaSize.y / 2f, _spawnAreaSize.y / 2f);

        Vector3 spawnPos = transform.TransformPoint(new Vector3(rx, ry, 0f));
        Target spawned = Instantiate(_targetPrefab, spawnPos, transform.rotation);
        _activeTargetsCount++;

        spawned.onDestroyed += HandleTargetDestroyed;
    }

    private void HandleTargetDestroyed()
    {
        _activeTargetsCount = Mathf.Max(0, _activeTargetsCount - 1);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(_spawnAreaSize.x, _spawnAreaSize.y, 0.2f));
    }
}
