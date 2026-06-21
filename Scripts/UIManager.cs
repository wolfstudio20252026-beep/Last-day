using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static int money = 20;

    [SerializeField] GameObject show;
    [SerializeField] TMP_Text health;
    [SerializeField] TMP_Text speed;
    [SerializeField] TMP_Text damage;
    [SerializeField] TMP_Text moneyText;
    [SerializeField] GameObject[] modelUnit;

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

            if (player.type == UnitType.Knight)
            { 
                modelUnit[0].SetActive(true);
                modelUnit[1].SetActive(false);
            }
            if (player.type == UnitType.BigKnight)
            {
                modelUnit[0].SetActive(false);
                modelUnit[1].SetActive(true);
            }
            if (player.type == UnitType.Mages)
            {
                modelUnit[0].SetActive(false);
                modelUnit[1].SetActive(false);
            }

            health.text = $"Health: {player.health}";
            speed.text = $"Speed: {player.speed}";
            if (player is UnitKnight)
                damage.text = $"Damage: {player.damage}";
        }

        if (selectController.units.Count == 0) show.SetActive(false);
        else show.SetActive(true);

        moneyText.text = money.ToString();
    }
}
