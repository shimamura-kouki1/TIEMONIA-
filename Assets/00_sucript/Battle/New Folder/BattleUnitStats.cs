/// <summary>
/// 戦闘開始時にBattleUnitへ渡す基本ステータス。
/// 戦闘中に変化する値はBattleUnit側で管理する。
/// </summary>
public struct BattleUnitStats
{
    public int MaxHp;
    public int MaxMp;

    public int Attack;
    public int MagicAttack;

    public int Defense;
    public int MagicDefense;

    public int Speed;
}
