using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnTower : MonoBehaviour
{
    [SerializeField] GameObject towerPrefab;
    [SerializeField] [Min(10)] int price;

    public void Spawn()
    {
        if (UIManager.money >= price)
        {
            Instantiate(towerPrefab);
            UIManager.money -= price;
        }
        
    }
}
