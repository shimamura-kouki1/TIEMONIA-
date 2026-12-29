using UnityEngine;

public static class SkillEffectApplier
{
    private const int MaxChance = 100;

    public static void Apply(SkillData skill,BattleUnit target)
    {
        foreach(SkillEffect effect in skill.Effects)
        {
            if (target.IsFainted) return;

            //確率未満なら発動
            if (Random.Range(0, MaxChance) >= effect.Chance) continue;


            if (effect.MajorStatus != MajorStatus.None)
            {
                //すでに状態異常がある場合は上書きをしない
                if (target.CurrentMajorStatus == MajorStatus.None)
                {
                    target.SetMajorStatus(effect.MajorStatus, effect.Turn);
                }
            }
            else
            {
                target.AddBattleStatus(effect.BattleStatus);
            }
        }
    }

}
