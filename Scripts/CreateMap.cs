using System;
using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

public class CreateMap : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject[] prefabs;
    [SerializeField][Range(50, 1000)] int spawnCount;
    [SerializeField] GameObject dynamicPlane;

    [Header("Settings")]
    [SerializeField] float min;
    [SerializeField] float max;

    void Awake()
    {
        SpawnPrefabs();
        CreateNavMeshSurface();
    }

    public void CreateNavMeshSurface()
    {
        NavMeshSurface navSurface = dynamicPlane.GetComponent<NavMeshSurface>();

        if (navSurface != null)
            navSurface.BuildNavMesh();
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
            Instantiate(prefab, pos, rot, transform);
        }
    }
}
