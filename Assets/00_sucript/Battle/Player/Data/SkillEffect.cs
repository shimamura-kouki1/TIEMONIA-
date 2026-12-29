/// <summary>
/// 技の追加効果一つ分
/// </summary>
public sealed class SkillEffect
{
    public MajorStatus MajorStatus { get; }
    public BattleStatus BattleStatus { get; }
    public int Chance { get; }
    public int Turn {  get; }

    public SkillEffect(MajorStatus majorStatus ,int chance,int turn)
    {
        MajorStatus = majorStatus;
        BattleStatus = BattleStatus.None;
        Chance = chance;
        Turn = turn;
    }

    public SkillEffect(BattleStatus battleStatus,int chance)
    {
        MajorStatus = MajorStatus.None;
        BattleStatus = battleStatus;
        Chance = chance;
    }
}
