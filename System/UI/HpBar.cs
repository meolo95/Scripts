using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBar : MonoBehaviour
{
    public Slider HpSlider;
    public Slider ShieldSlider;

    public Slider PreSlider;
    public Slider PreShieldSlider;

    public void OnPreChanged(int prehp, int maxHp)
    {
        if (maxHp != 0)
        {
            float value = (float)prehp / (float)maxHp;
            PreSlider.value = value;
            PreSlider.gameObject.SetActive(true);
            ShieldSlider.gameObject.SetActive(false);
        }
    }

    public void PreChange(int Hp, int preDemage, int Shield, int maxHp)
    {
        int preShield = Shield - preDemage;
        int prehp = Hp + Shield - preDemage;

        if (maxHp != 0)
        {
            float value = (float)prehp / (float)maxHp;
            PreSlider.value = value;
            PreSlider.gameObject.SetActive(true);
            ShieldSlider.gameObject.SetActive(false);

            float shieldValue = (float)preShield / (float)maxHp;
            PreShieldSlider.value = shieldValue;
        }
    }

    public void PreOff()
    {
        PreSlider.gameObject.SetActive(false);
        ShieldSlider.gameObject.SetActive(true);
    }


    public void OnHpChanged(int hp, int maxHp)
    {
        if (maxHp != 0)
        {
            float value = (float)hp / (float)maxHp;
            HpSlider.value = value;
        }
    }
    public void OnShieldChanged(int shield, int maxHp)
    {
        if (maxHp != 0)
        {
            float value = (float)shield / (float)maxHp;
            ShieldSlider.value = value;
        }
    }
}
