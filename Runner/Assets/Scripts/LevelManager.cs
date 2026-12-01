using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Parkur Ayarları")]
    [SerializeField] private GameObject[] tilePrefab;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float tileLenght = 20f;
    [SerializeField] private int tileOnScreen = 5;
    private float spawnZ = 0f;
    private List<GameObject> activeTiles = new List<GameObject>();

    private void Start()
    {
        Renderer tileRenderer = tilePrefab[0].GetComponentInChildren<Renderer>();
        if(tileRenderer != null)
        {
            tileLenght = tileRenderer.bounds.size.z;
        }

        for (int i = 0; i < tileOnScreen; i++) {
            if (i == 0)
                SpawnTile(0);
            else
                SpawnTile(Random.Range(0, tilePrefab.Length));
        }
    }

    private void Update()
    {
        if (playerTransform.position.z - 25f > spawnZ - (tileOnScreen * tileLenght)) {
            SpawnTile(Random.Range(0, tilePrefab.Length));
            DeleteOldestTile();
        }
    }
    private void SpawnTile(int tileIndex)
    {
        GameObject tile = Instantiate(tilePrefab[tileIndex],Vector3.forward * spawnZ, Quaternion.identity);
        activeTiles.Add(tile);
        spawnZ += tileLenght;
    }
    private void DeleteOldestTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}
