/// <summary>
/// バトル参加者に使用
/// </summary>
public interface IBattleParticipant
{
    string Name { get; }

    int MaxHp { get; }
    int MaxMp { get; }

    int Strength { get; }
    int Intelligence { get; }

    int Defense { get; }
    int MagicDefense { get; }

    int Agility { get; }

    int CurrentHp { get; }
    int CurrentMp { get; }

    MajorStatus Status { get; }

    // 戦闘結果の反映に使う
    void SetHp(int hp);
    void SetMp(int mp);
    void SetStatus(MajorStatus status);
}
