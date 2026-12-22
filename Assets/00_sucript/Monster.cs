using System;
/// <summary>
/// 仲間にした固体の、育成や戦闘をまたいで残るデータ
/// </summary>
public class Monster :IBattleParticipant
{
    public MonsterData Data { get; }

    public string Name => Data.MonsterName;

    public int MaxHp => Data.MaxHp;
    public int MaxMp => Data.MaxMp;
    public int Strength => Data.Attack;
    public int Intelligence => Data.MagicAttack;
    public int Defense => Data.Defense;
    public int MagicDefense => Data.MagicDefense;
    public int Agility => Data.Speed;

    public int CurrentHp { get; private set; }
    public int CurrentMp { get; private set; }
    public MajorStatus Status { get; private set; }

    public Monster(MonsterData data)
    {
        // ScriptableObject は ?? だと未設定を見逃すことがあるので == で確認する
        if (data == null) throw new ArgumentNullException(nameof(data));

        Data = data;
        CurrentHp = MaxHp;
        CurrentMp = MaxMp;
        Status = MajorStatus.None;
    }

    public void SetHp(int hp) => CurrentHp = Math.Clamp(hp, 0, MaxHp);

    public void SetMp(int mp) => CurrentMp = Math.Clamp(mp, 0, MaxMp);

    public void SetStatus(MajorStatus status) => Status = status;
}
