using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTower : MonoBehaviour
{
    [SerializeField] GameObject towerPrefab;

    public void Spawn()
    {
        Instantiate(towerPrefab);
    }
}
