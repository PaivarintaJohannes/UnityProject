using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] Tilemap _groundTiles;
    [SerializeField] Tilemap _wallTiles; // Vedä seinien Tilemap tähän Inspectorissa
    [SerializeField] Enemy[] _enemyPrefabs;
    [SerializeField] Timer _timer;


    [SerializeField] float _spawnCooldown;
    [SerializeField] float _spawnCooldownReductionMultiplier;
    float _currentCooldown;

    List<Vector3> _spawnPositions = new();

    private void Start()
    {
        SetEnemySpawnPositions();
        InvokeRepeating(nameof(HandleGameDifficultyIncrease), 1f, 1f);
    }

    private void Update()
    {
        if (_timer._isRunning)
        {
            HandleEnemySpawning();
        }
        else return;
    }

    void SetEnemySpawnPositions()
    {
        _spawnPositions.Clear();

        foreach (Vector3Int position in _groundTiles.cellBounds.allPositionsWithin)
        {
            // 1. Varmista, että ruudussa on lattialaatta (ei tyhjää mustaa aluetta)
            if (!_groundTiles.HasTile(position))
            {
                continue;
            }

            // 2. Varmista, ettei samassa kohdassa ole seinälaattaa
            if (_wallTiles != null && _wallTiles.HasTile(position))
            {
                continue;
            }

            _spawnPositions.Add(_groundTiles.GetCellCenterWorld(position));
        }
    }

    void HandleGameDifficultyIncrease()
    {
        _spawnCooldown *= _spawnCooldownReductionMultiplier;
    }

    void HandleEnemySpawning()
    {
        // Huom: aiemmassa koodissa oli sekä vähennys että Time.time-vertailu sekaisin
        if (Time.time < _currentCooldown)
        {
            return;
        }
        _currentCooldown = Time.time + _spawnCooldown;
        SpawnEnemyToRandomLocation();
    }

    Vector3 GetRandomPosition()
    {
        return _spawnPositions[Random.Range(0, _spawnPositions.Count)];
    }

    void SpawnEnemyToRandomLocation()
    {
        if (_spawnPositions.Count > 0 && _enemyPrefabs.Length > 0)
        {
            Enemy randomEnemy = GetRandomEnemy();
            Instantiate(randomEnemy, GetRandomPosition(), Quaternion.identity);
        }
    }

    Enemy GetRandomEnemy()
    {
        int randomIndex = Random.Range(0, _enemyPrefabs.Length);
        return _enemyPrefabs[randomIndex];
    }
}
