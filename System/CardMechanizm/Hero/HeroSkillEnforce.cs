using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "HeroSkillEnforce", menuName = "AbActive/HeroSkillEnforce")]
public class HeroSkillEnforce : AbActive
{
    public override void Activate(int num, Structure caster)
    {
        //EffectActive(caster, caster);

        PlayerManager.Instance.heroSkill.Enforce();
    }

}