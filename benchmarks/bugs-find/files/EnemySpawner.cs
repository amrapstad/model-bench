using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Spawns an enemy at a random spawn point every few seconds while fewer than maxAlive are alive.
/// The spawner is switched off (disabled) between waves and switched on again for the next one.</summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float interval = 3f;
    [SerializeField] private int maxAlive = 8;

    private readonly List<EnemyHealth> _alive = new List<EnemyHealth>();

    public int AliveCount => _alive.Count;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private void OnEnable()
    {
        StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            if (_alive.Count < maxAlive)
            {
                Spawn();
            }
        }
    }

    private void Spawn()
    {
        Transform point = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        EnemyHealth enemy = Instantiate(enemyPrefab, point.position, point.rotation);
        enemy.Died += OnEnemyDied;
        _alive.Add(enemy);
    }

    private void OnEnemyDied(EnemyHealth enemy)
    {
        enemy.Died -= OnEnemyDied;
        _alive.Remove(enemy);
    }
}

/// <summary>Enemy hit points. On death the enemy stops colliding, and the whole enemy is removed from the
/// scene after corpseSeconds so the death animation can play.</summary>
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private float corpseSeconds = 2f;

    private int _current;

    public event Action<EnemyHealth> Died;

    public bool IsDead => _current <= 0;

    private void Awake()
    {
        _current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0)
        {
            return;
        }
        _current -= amount;
        if (_current <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Died?.Invoke(this);
        GetComponent<Collider>().enabled = false;
        Destroy(this, corpseSeconds);
    }
}
