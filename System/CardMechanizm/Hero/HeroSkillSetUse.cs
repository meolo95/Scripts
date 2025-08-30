using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HeroSkillSetUse", menuName = "AbActive/HeroSkillSetUse")]
public class HeroSkillSetUse : AbActive
{
    public override void Activate(int num, Structure caster)
    {
        //EffectActive(caster, caster);

        PlayerManager.Instance.heroSkill.SetUse(false);
    }

}