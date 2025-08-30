using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class CardSelectBattle
{
    //[SerializeField] GameObject SelectPanel;

    AddType add;
    DeleteType delete;

    public void AddSetUp(AddType add, DeleteType delete)
    {
        this.add = add;
        this.delete = delete;
    }

    public void PointSelectBattle(Property property)
    {
        switch (add)
        {
            case AddType.None:
                break;
            case AddType.AddToHand:
                CardManager.Instance.CreateCard(property);
                break;
            case AddType.AddToDeck:
                CardManager.Instance.CreateCardToDeck(property);
                break;
            case AddType.AddToGrave:
                CardManager.Instance.CreateCardToGrave(property);
                break;
        }

        switch (delete)
        {
            case DeleteType.None:
                break;
            case DeleteType.DeleteHand:
                CardManager.Instance.DeleteHand(property);
                break;
            case DeleteType.DeleteDeck:
                CardManager.Instance.DeleteDeck(property);
                break;
            case DeleteType.DeleteGrave:
                CardManager.Instance.DeleteGrave(property);
                break;

        }

        //SelectPanel.SetActive(false);

    }
}
