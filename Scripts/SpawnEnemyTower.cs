using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemyTower : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] GameObject[] towers;
    [SerializeField] [Range(1,20)] int counts;

    void Start()
    {
        for (int i = 0; i <= counts; i++)
        {
            GameObject tower = towers[UnityEngine.Random.Range(0, towers.Length)];
            Vector3 pos = new Vector3(
                UnityEngine.Random.Range(-240, 240),
                0f,
                UnityEngine.Random.Range(-240, 240));
            Quaternion rot = Quaternion.Euler(0f, UnityEngine.Random.Range(0, 360), 0f);

            Instantiate(tower, pos, rot, transform);
        }
    }
}
