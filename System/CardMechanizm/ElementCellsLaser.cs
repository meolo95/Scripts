using System.Collections;
using System.Collections.Generic;
using UnityEngine;





[System.Serializable]
[CreateAssetMenu(fileName = "ElementCellsLaser", menuName = "AbActive/Element/ElementCellsLaser")]
public class ElementCellsLaser : DemageCellsElement
{

    public enum Direction { UpL, DownL, Up, Left };

    public Direction direction;


    public override void Activate(int num, LineCell target, Structure caster)
    {
        List<LineCell> cells = Targets(target, activeTargets, caster);

        if (Etype == EffectType.AllAtOnce)
        {
            //EffectActive(target.GetStructure(), caster);
            EffectActive(caster, target.GetStructure(), CalculateVector(target));
        }
        CellsActivate(Etype, num, DamageApplyTogether, caster, target, AfterHit);


    }

    public Vector3 CalculateVector(LineCell target)
    {
        Vector3 targetPos = target.GetStructure().gameObject.transform.position;

        switch (direction)
        {
            case Direction.UpL:
                return new Vector3(-1.6f, 0.825f, 0f);

            case Direction.DownL:
                return new Vector3(-1.6f, -0.825f, 0f);

            case Direction.Up:
                return new Vector3(0f, 1.8f, 0f);

            case Direction.Left:
                return new Vector3(-1.8f, 0f, 0f);
        }
        return targetPos;
    }
}
