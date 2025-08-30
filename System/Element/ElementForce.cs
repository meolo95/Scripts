using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElementForce
{
    public Dictionary<ElementType, float> Amplifire;
    public Dictionary<ElementType, float> Resistance;

    public ElementForce()
    {
        Amplifire = new Dictionary<ElementType, float>();
        Resistance = new Dictionary<ElementType, float>();
        SetUp();
    }

    void SetUp()
    {
        Amplifire.Add(ElementType.Normal, 1f);
        Amplifire.Add(ElementType.Fire, 1f);
        Amplifire.Add(ElementType.Water, 1f);
        Amplifire.Add(ElementType.Wind, 1f);
        Amplifire.Add(ElementType.Lightning, 1f);
        Amplifire.Add(ElementType.Earth, 1f);

        Resistance.Add(ElementType.Earth, 1f);
        Resistance.Add(ElementType.Fire, 1f);
        Resistance.Add (ElementType.Water, 1f);
        Resistance.Add(ElementType.Wind, 1f);
        Resistance.Add(ElementType.Lightning, 1f);
        Resistance.Add(ElementType.Normal, 1f);
    }

    public int Hit(ElementType type, int input)
    {
        return (int)Resistance[type] * input;
    }
    public int Attack(ElementType type, int input)
    {
        return (int)Amplifire[type] * input;
    }
}
