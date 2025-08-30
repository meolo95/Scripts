using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTargeting
{
    Structure caster;
    
    public void SetUp(Structure caster)
    {
        this.caster = caster;
    }

    public Structure IsThereFrontCells(Row TargetRow)
    {
        foreach (var cell in TargetRow.FrontCells(caster.cell, 4))
        {
            if (cell.isActive)
            {
                return cell.GetStructure();
            }
        }
        return null;
    }

    public Structure FrontCells(Row TargetRow)
    {
        foreach (var cell in TargetRow.FrontCells(caster.cell, 4))
        {
            if (cell.isActive)
            {
                if (cell.TauntCheck(caster.cell))
                {
                    return cell.GetStructure();
                }
            }
        }
        return null;
    }

    public LineCell[] MostCloseCells(LineCell[][] Lines)
    {
        for (int i = 0; i < 4; i++)
        {
            foreach (LineCell cell in Lines[i])
            {
                if (cell.IsActive())
                {
                    if (cell.TauntCheck(caster.cell))
                    {
                        return Lines[i];
                    }
                }
            }
        }
        return null;
    }

    public LineCell[] MostFarCells(LineCell[][] Lines)
    {
        for (int i = 3; i > -1; i--)
        {
            foreach (LineCell cell in Lines[i])
            {
                if (cell.IsActive())
                {
                    if (cell.TauntCheck(caster.cell))
                    {
                        return Lines[i];
                    }
                }
            }
        }
        return null;
    }

    public Structure MostGatheredTarget(List<Structure> structures, ActiveTargets actT)
    {
        List<Structure> tempList = new List<Structure>();
        foreach (var structuresItem in structures)
        {
            if (structuresItem.cell.TauntCheck(caster.cell))
            {
                tempList.Add(structuresItem);
            }
        }

        List<Structure> bestCandidates = new List<Structure>();
        int maxCount = 0;

        // 가장 많은 적이 포함되는 구조물 찾기
        foreach (var structure in tempList)
        {
            List<LineCell> targetCells = structure.cell.row.CellByXY(structure.cell, actT.xy);
            int enemyCount = 0;

            // 해당 범위에 포함된 적의 수 계산
            foreach (var cell in targetCells)
            {
                if (cell.IsActive())
                {
                    enemyCount++;
                }
            }

            // 더 많은 적이 포함되면 후보를 초기화하고 추가
            if (enemyCount > maxCount)
            {
                maxCount = enemyCount;
                bestCandidates.Clear();
                bestCandidates.Add(structure);
            }
            // 같은 수라면 후보 리스트에 추가
            else if (enemyCount == maxCount)
            {
                bestCandidates.Add(structure);
            }
        }

        // 후보가 하나 이상이면 랜덤 선택
        if (bestCandidates.Count > 0)
        {
            return bestCandidates[UnityEngine.Random.Range(0, bestCandidates.Count)];
        }

        return null;
    }



    public Structure GetRandomTarget(List<Structure> structures)
    {
        List<Structure> tempList = new List<Structure> ();
        foreach (var  structuresItem in structures)
        {
            if (structuresItem.cell.TauntCheck (caster.cell))
            {
                tempList.Add(structuresItem);
            }
        }
        Structure temp = null;
        if (tempList.Count > 0)
        {
            int rand = UnityEngine.Random.Range(0, tempList.Count);
            temp = tempList[rand];
        }
        return temp;
    }

    public Structure WeakestTarget(List<Structure> structures)
    {
        Structure weakest = null;
        int minHp = int.MaxValue;

        foreach (var structure in structures)
        {
            if (!structure.cell.TauntCheck(caster.cell))
                continue;

            if (structure.Hp < minHp)
            {
                weakest = structure;
                minHp = structure.Hp;
            }
        }

        return weakest;
    }
    public Structure StrongestTarget(List<Structure> structures)
    {
        Structure strongest = null;
        int maxHp = int.MinValue;

        foreach (var structure in structures)
        {
            if (!structure.cell.TauntCheck(caster.cell)) continue;

            if (structure.Hp > maxHp)
            {
                strongest = structure;
                maxHp = structure.Hp;
            }
        }

        return strongest;
    }

    public Structure LowestDefenseTarget(List<Structure> structures)
    {
        Structure weakestShield = null;
        int minShield = int.MaxValue;

        foreach (var structure in structures)
        {
            if (!structure.cell.TauntCheck(caster.cell)) continue;

            if (structure.Shield < minShield)
            {
                weakestShield = structure;
                minShield = structure.Shield;
            }
        }

        return weakestShield;
    }

    public Structure MostDamagedTarget(List<Structure> structures)
    {
        Structure mostDamaged = null;
        int maxDamage = int.MinValue;

        foreach (var structure in structures)
        {
            if (!structure.cell.TauntCheck(caster.cell)) continue;

            int damage = structure.MaxHp - structure.Hp;
            if (damage > maxDamage)
            {
                mostDamaged = structure;
                maxDamage = damage;
            }
        }

        return mostDamaged;
    }


}
