using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ElementType { Normal, Fire, Water, Earth, Wind, Lightning, All }
public class Element
{
    ElementType type;
    float basicMultiplier = 1f;
    float strongMultiplier = 1.5f;
    float weakMultiplier = 0.7f;

    public Element(ElementType type)
    {
        this.type = type;
    }

    public int AdditionalCal(ElementType elementType, int input, float additionalMultiplier = 1.0f)
    {
        float baseDamage = ElementCal(elementType) * input;
        return (int)(Utils.GetEpsilonValue(baseDamage * additionalMultiplier));
    }

    public int ResistanceCal(ElementType elementType, int input, float additionalMultiplier = 1.0f)
    {
        return (int)(Utils.GetEpsilonValue(input * weakMultiplier));
    }

    public float ElementCal(ElementType elementType)
    {
        switch (type)
        {
            case ElementType.Normal:
                return CalculateNormal(elementType);
            case ElementType.Fire:
                return CalculateFire(elementType);
            case ElementType.Water:
                return CalculateWater(elementType);
            case ElementType.Wind:
                return CalculateWind(elementType);
            case ElementType.Earth:
                return CalculateEarth(elementType);
            case ElementType.Lightning:
                return CalculateLightning(elementType);
            default:
                Debug.LogWarning("Unknown element type!");
                return 1;
        }
    }

    public ElementType GetStrongAgainst()
    {
        switch (type)
        {
            case ElementType.Fire: return ElementType.Water;
            case ElementType.Water: return ElementType.Earth;
            case ElementType.Wind: return ElementType.Fire;
            case ElementType.Earth: return ElementType.Lightning;
            case ElementType.Lightning: return ElementType.Wind;
            default: return ElementType.Normal;
        }
    }


    private float CalculateNormal(ElementType otherType)
    {
        return basicMultiplier; // Normal 속성은 모든 속성에 대해 배율이 1.0
    }

    private float CalculateFire(ElementType otherType)
    {
        float multiplier = 1.0f;

        switch (otherType)
        {
            case ElementType.Water:
                multiplier = strongMultiplier; // 약함
                break;
            default:
                multiplier = basicMultiplier; // 기본
                break;
        }

        return multiplier;
    }

    private float CalculateWater(ElementType otherType)
    {
        float multiplier = 1.0f;

        switch (otherType)
        {
            case ElementType.Earth:
                multiplier = strongMultiplier; // 강함
                break;
            default:
                multiplier = basicMultiplier; // 기본
                break;
        }

        return multiplier;
    }

    private float CalculateWind(ElementType otherType)
    {
        float multiplier = 1.0f;

        switch (otherType)
        {
            case ElementType.Fire:
                multiplier = strongMultiplier; // 강함
                break;
            default:
                multiplier = basicMultiplier ; // 기본
                break;
        }

        return multiplier;
    }

    private float CalculateEarth(ElementType otherType)
    {
        float multiplier = 1.0f;

        switch (otherType)
        {
            case ElementType.Lightning:
                multiplier = strongMultiplier; // 강함
                break;
            default:
                multiplier = basicMultiplier; // 기본
                break;
        }

        return multiplier;
    }

    private float CalculateLightning(ElementType otherType)
    {
        float multiplier = 1.0f;

        switch (otherType)
        {
            case ElementType.Wind:
                multiplier = strongMultiplier; // 약함
                break;
            default:
                multiplier = basicMultiplier; // 기본
                break;
        }

        return multiplier;
    }

}
