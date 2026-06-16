using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateMap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject[] prefabs;
    [SerializeField][Range(50, 500)] int spawnCount;

    [Header("Settings")]
    [SerializeField] float min;
    [SerializeField] float max;

    void Start()
    {
        SpawnPrefabs();
    }

    void SpawnPrefabs()
    {
        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 pos = new Vector3(
                UnityEngine.Random.Range(min, max),
                0,
                UnityEngine.Random.Range(min, max));
            GameObject prefab = prefabs[UnityEngine.Random.Range(0, prefabs.Length)];
            Quaternion rot = Quaternion.Euler(0, UnityEngine.Random.Range(0f, 360f), 0);
            Instantiate(prefab, pos, rot);
        }
    }
}
