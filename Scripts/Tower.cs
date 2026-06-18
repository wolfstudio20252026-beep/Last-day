using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Timeline;

public class Tower : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] GameObject spawnUnit;
    [SerializeField] [Min(1f)] int countSpawn;
    [SerializeField] TMP_Text countSpawnText;
    [SerializeField] [Min(1f)] float time;
    [SerializeField] bool isEnemy = false;

    [Header("Position")]
    [SerializeField] [Range(-15, 15)] float MinHor;
    [SerializeField][Range(-15, 15)] float MaxHor;
    [SerializeField] [Range(-15, 15)] float MinVer;
    [SerializeField][Range(-15, 15)] float MaxVer;

    Transform point;

    void Start()
    {
        point = transform.GetChild(1);
        StartCoroutine(SpawnUnits());
    }
    
    IEnumerator SpawnUnits()
    {
        if (!isEnemy)
        {
            for (int i = 1; i <= countSpawn; i++)
            {
                yield return new WaitForSeconds(time);

                Vector3 localOffset = new Vector3(
                    Random.Range(MinHor, MaxHor),
                    0,
                    Random.Range(MinVer, MaxVer)
                );

                Vector3 globalPos = point.TransformPoint(localOffset);

                Instantiate(spawnUnit, globalPos, Quaternion.identity);

                countSpawnText.text = $"{i}/{countSpawn}";
            }
        }
        else
        {
            while (true)
            {
                yield return new WaitForSeconds(time);

                Vector3 localOffset = new Vector3(
                    Random.Range(MinHor, MaxHor),
                    0,
                    Random.Range(MinVer, MaxVer)
                );

                Vector3 globalPos = point.TransformPoint(localOffset);

                Instantiate(spawnUnit, globalPos, Quaternion.identity);
            }
        }

    }
}
