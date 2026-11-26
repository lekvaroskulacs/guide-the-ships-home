using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{

    [SerializeField] 
    TMP_Text moneyDisplay;

    [Serializable]
    public struct RangeLevel
    {
        public int cost;
        [Tooltip("Inner spot angle (degrees) after buying this level")]
        public float innerSpotAngle;
        [Tooltip("Outer spot angle (degrees) after buying this level")]
        public float outerSpotAngle;
    }

    [Serializable]
    public struct BeamSpeedLevel
    {
        public int cost;
        public float speed;
    }

    [Serializable]
    public struct ExtraBeamLevel
    {
        public int cost;
        public int beams;
    }

    [Serializable]
    public struct LitBoatSpeedLevel
    {
        public int cost;
        public float speedMultiplier;
    }

    public int money = 0;

    [Tooltip("Reaching this much money (or less) loses the level")]
    [SerializeField] int loseMoney = -500;

    [SerializeField] BoatSpawner boatSpawner;

    [SerializeField] LightBeam lightBeam;

    [SerializeField] Button rangeUpgrade;
    [SerializeField] Button beamSpeedUpgrade;
    [SerializeField] Button extraBeamUpgrade;
    [SerializeField] Button litBoatSpeedUpgrade;

    [Header("Range upgrade")]
    [Tooltip("One entry per purchasable level, in order")]
    [SerializeField] RangeLevel[] rangeLevels =
    {
        new RangeLevel { cost = 50,  innerSpotAngle = 20f, outerSpotAngle = 35f },
        new RangeLevel { cost = 120, innerSpotAngle = 28f, outerSpotAngle = 45f },
        new RangeLevel { cost = 250, innerSpotAngle = 36f, outerSpotAngle = 60f },  
    };
    int rangeLevel = 0; // number of range levels bought


    [Header("Beam speed upgrade")]
    [Tooltip("Beam rotation speed in degrees per second after buying this level")]
    [SerializeField] BeamSpeedLevel[] beamSpeedLevels =
    {
        new BeamSpeedLevel { cost = 75,  speed = 60f },
        new BeamSpeedLevel { cost = 150, speed = 80f },
        new BeamSpeedLevel { cost = 300, speed = 110f },
    };
    int beamSpeedLevel = 0;

    [Header("Extra beam upgrade")]
    [Tooltip("Total number of beams after buying this level")]
    [SerializeField] ExtraBeamLevel[] extraBeamLevels =
    {
        new ExtraBeamLevel { cost = 300, beams = 2 },
        new ExtraBeamLevel { cost = 600, beams = 3 },
    };
    int extraBeamLevel = 0;

    [Header("Lit boat speed upgrade")]
    [Tooltip("Speed multiplier for ships while they're lit after buying this level")]
    [SerializeField] LitBoatSpeedLevel[] litBoatSpeedLevels =
    {
        new LitBoatSpeedLevel { cost = 100, speedMultiplier = 1.25f },
        new LitBoatSpeedLevel { cost = 200, speedMultiplier = 1.5f },
        new LitBoatSpeedLevel { cost = 400, speedMultiplier = 2f },
    };
    int litBoatSpeedLevel = 0;

    void Start()
    {
        // Static, so it would otherwise carry over between scene reloads
        Ship.LitSpeedMultiplier = 1f;

        rangeUpgrade.onClick.AddListener(UpgradeRange);
        beamSpeedUpgrade.onClick.AddListener(UpgradeBeamSpeed);
        extraBeamUpgrade.onClick.AddListener(UpgradeExtraBeam);
        litBoatSpeedUpgrade.onClick.AddListener(UpgradeLitBoatSpeed);
        RefreshUpgradeButtons();
    }

    public void IncreaseMoney(int amount)
    {
        money += amount;
        RefreshUpgradeButtons();

        if (money <= loseMoney)
            boatSpawner.EndLevel(false);
    }

    bool TrySpend(int cost)
    {
        if (money < cost)
            return false;
        money -= cost;
        return true;
    }

    void RefreshUpgradeButtons()
    {
        moneyDisplay.text = money + "$";

        RefreshButton(rangeUpgrade, rangeLevel < rangeLevels.Length ? rangeLevels[rangeLevel].cost : -1);
        RefreshButton(beamSpeedUpgrade, beamSpeedLevel < beamSpeedLevels.Length ? beamSpeedLevels[beamSpeedLevel].cost : -1);
        RefreshButton(extraBeamUpgrade, extraBeamLevel < extraBeamLevels.Length ? extraBeamLevels[extraBeamLevel].cost : -1);
        RefreshButton(litBoatSpeedUpgrade, litBoatSpeedLevel < litBoatSpeedLevels.Length ? litBoatSpeedLevels[litBoatSpeedLevel].cost : -1);
    }

    // nextCost < 0 means the upgrade is maxed out
    void RefreshButton(Button button, int nextCost)
    {
        if (button == null)
            return;

        bool maxed = nextCost < 0;
        button.interactable = !maxed && money >= nextCost;

        foreach (var text in button.GetComponentsInChildren<TMP_Text>())
        {
            if (text.gameObject.name == "Cost")
                text.text = maxed ? "MAX" : nextCost + "$";
        }
    }

    void UpgradeRange()
    {
        if (rangeLevel >= rangeLevels.Length)
            return;

        RangeLevel next = rangeLevels[rangeLevel];
        if (!TrySpend(next.cost))
            return;

        lightBeam.SetSpotAngles(next.innerSpotAngle, next.outerSpotAngle);
        rangeLevel++;
        RefreshUpgradeButtons();
    }

    void UpgradeBeamSpeed()
    {
        if (beamSpeedLevel >= beamSpeedLevels.Length)
            return;

        BeamSpeedLevel next = beamSpeedLevels[beamSpeedLevel];
        if (!TrySpend(next.cost))
            return;

        lightBeam.SetRotateSpeed(next.speed);
        beamSpeedLevel++;
        RefreshUpgradeButtons();
    }

    void UpgradeExtraBeam()
    {
        if (extraBeamLevel >= extraBeamLevels.Length)
            return;

        ExtraBeamLevel next = extraBeamLevels[extraBeamLevel];
        if (!TrySpend(next.cost))
            return;

        lightBeam.SetBeamCount(next.beams);
        extraBeamLevel++;
        RefreshUpgradeButtons();
    }

    void UpgradeLitBoatSpeed()
    {
        if (litBoatSpeedLevel >= litBoatSpeedLevels.Length)
            return;

        LitBoatSpeedLevel next = litBoatSpeedLevels[litBoatSpeedLevel];
        if (!TrySpend(next.cost))
            return;

        Ship.LitSpeedMultiplier = next.speedMultiplier;
        litBoatSpeedLevel++;
        RefreshUpgradeButtons();
    }
}
