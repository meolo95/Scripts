using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HandRemoveAllPropertyCreateAnother", menuName = "AbActive/Card/HandRemoveAllPropertyCreateAnother")]
public class HandRemoveAllPropertyCreateAnother : AbActive
{
    public Property RemoveProperty;
    public Property CreateProperty;

    bool isEnforced;

    public override void Activate(int num)
    {
        int count = CardManager.Instance.DeleteHandAll(RemoveProperty);

        Property temp = Instantiater.Instance.CardInstantiate(CreateProperty);
        if (isEnforced)
        {
            temp.enforce = num;
        }

        for (int i = 0; i < count; i++)
        {
            CardManager.Instance.CreateCard(temp);
        }
    }
}
