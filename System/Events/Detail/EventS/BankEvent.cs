using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "BankEvent", menuName = "Events/BankEvent")]
public class BankEvent : BasicEvent
{
    public bool isWithDraw;

    public override bool Activate(int input)
    {

        if (!isWithDraw)
        {
            StageManager.Instance.Moneys.AddMaxInterest(input);
        }
        else
        {
            StageManager.Instance.Moneys.AddInterest(input);
        }
            //UIEffectManager.Instance.VFXPull("CardTrail", new Vector3(960, 540f, 0f), new Vector3(920f + 1000f, 510f + 30f, 0f), 1f);

            return true;
    }

    public override string Setup(int input)
    {
        int addInterest = input;

        if (!isWithDraw)
        {
            return "+" + input.ToString() + "G" +"+";
        }
        else
        {
            return "+" + input.ToString() + "%" + "+";
        }
    }
}
