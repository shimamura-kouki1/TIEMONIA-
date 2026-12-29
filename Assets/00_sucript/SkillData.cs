using System;
using System.Collections.Generic;

public enum SkillPriority { Last = -1, Normal = 0, First = 1 }  // 後出し・通常・最優先
public enum SkillCostType { Mp, Hp }
public enum SkillCategory { Physical, Magical, Heal }
public enum SkillKind { Skill, Magic }

public class SkillData
{
    private const int MinAccuracy = 0;
    private const int MaxAccuracy = 100;

    // 技を識別する固定ID
    public int SkillId { get; }

    // 技の名前
    public string Name { get; }

    // 技の威力
    public int Power { get; }

    // 命中率（0～100）
    public int Accuracy { get; }

    // 行動優先度
    public SkillPriority Priority { get; }

    // 技の属性
    public ElementType Element { get; }

    // 技の対象
    public SkillTargetType TargetType { get; }

    // どの能力値で計算するか
    public SkillCategory Category { get; }

    // MPとHPのどちらを消費するか
    public SkillCostType CostType { get; }

    //技か魔法か（アクションゲージの切り替えに使用）
    public SkillKind SkillKind { get; }

    // 消費量
    public int Cost { get; }

    public IReadOnlyList<SkillEffect> Effects { get; }

    /// <summary>
    /// 技の基本情報を初期化する。
    /// </summary>
    public SkillData(
        int skillId,
        string name,
        int power,
        int accuracy,
        SkillPriority priority,
        ElementType element,
        SkillTargetType targetType,
        SkillCategory category,
        SkillCostType costType,
        int cost,
        SkillKind skillKind,
        IReadOnlyList<SkillEffect> effects)
    {
        if (skillId <= 0)
            throw new ArgumentOutOfRangeException(nameof(skillId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("技名を設定してください。", nameof(name));

        if (power < 0)
            throw new ArgumentOutOfRangeException(nameof(power));

        if (accuracy < MinAccuracy || accuracy > MaxAccuracy)
            throw new ArgumentOutOfRangeException(nameof(accuracy));

        if (cost < 0)
            throw new ArgumentOutOfRangeException(nameof(cost));

        SkillId = skillId;
        Name = name;
        Power = power;
        Accuracy = accuracy;
        Priority = priority;
        Element = element;
        TargetType = targetType;
        Category = category;
        CostType = costType;
        Cost = cost;
        SkillKind = skillKind;
        Effects = effects ?? Array.Empty<SkillEffect>();
    }
}