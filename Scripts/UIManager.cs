using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject show;
    [SerializeField] TMP_Text health;
    [SerializeField] TMP_Text speed;
    [SerializeField] TMP_Text damage;

    SelectController selectController;
    UnitKnight player;

    private void Start()
    {
        selectController = Camera.main.GetComponent<SelectController>();
    }

    private void Update()
    {
        if (selectController.units.Count > 1) return;

        else if (selectController.units.Count == 1)
        {
            player = (UnitKnight)selectController.units[0].GetComponent<Unit>();
            health.text = $"Health: {player.health}";
            speed.text = $"Speed: {player.speed}";
            if (player is UnitKnight)
                damage.text = $"Damage: {player.damage}";
        }

        if (selectController.units.Count == 0) show.SetActive(false);
        else show.SetActive(true);
    }
}
