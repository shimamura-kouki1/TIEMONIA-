using System;

/// <summary>
/// 戦闘に参加しているモンスターの状態を管理するクラス
/// </summary>
public sealed class BattleUnit
{
    public IBattleParticipant Owner { get; }
    public BattleSide Side { get; }

    public string Name => Owner.Name;
    public int CurrentHp { get; private set; }
    public int CurrentMp { get; private set; }


    private int _maxHp;
    private int _maxMp;
    private int _attack;
    private int _magicAttack;
    private int _defense;
    private int _magicDefense;
    private int _speed;

    public int MaxHp => _maxHp;
    public int MaxMp => _maxMp;
    public int Attack => _attack;
    public int MagicAttack => _magicAttack;
    public int Defense => _defense;
    public int MagicDefense => _magicDefense;

    public int EffectiveSpeed => _speed;

    /// <summary>戦闘後も引き継ぐ状態異常</summary>
    public MajorStatus CurrentMajorStatus { get; private set; }

    /// <summary>戦闘中だけ有効な状態</summary>
    public BattleStatus CurrentBattleStatus { get; private set; }
    public int MajorStatusTurns { get; private set; }


    public bool IsFainted => CurrentHp <= 0;

    /// <summary>
    /// 戦闘参加者を初期化する
    /// </summary>
    public BattleUnit(
        IBattleParticipant owner, BattleSide side)
    {
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
        Side = side;

        LoadStats();

        CurrentHp = Math.Clamp(owner.CurrentHp, 0, MaxHp);
        CurrentMp = Math.Clamp(owner.CurrentMp, 0, MaxMp);
        CurrentMajorStatus = owner.Status;
        CurrentBattleStatus = BattleStatus.None;
    }

    /// <summary>
    /// レベルアップしたときのステータス更新
    /// レベルアップ処理に呼ぶ
    /// </summary>
    public void RefreshStats()
    {
        int oldMaxHp = _maxHp;

        //個体の最新ステータスを戦闘中のデータに反映する
        LoadStats();
        CurrentMp = Math.Min(CurrentMp, _maxMp);

        //最大HPの増加分だけ現在HPも増やす
        int hpIncrease = _maxHp - oldMaxHp;

        if (hpIncrease > 0 && !IsFainted)
        {
            CurrentHp = Math.Min(_maxHp, CurrentHp + hpIncrease);
        }
        else
        {
            //もし最大HPが減った場合、現在HPが上限を超えないようにする
            CurrentHp = Math.Min(CurrentHp, _maxHp);
        }
    }

    /// <summary>参加者の能力値を戦闘用データに読み込む</summary>
    private void LoadStats()
    {
        _maxHp = Owner.MaxHp;
        _maxMp = Owner.MaxMp;
        _attack = Owner.Strength;
        _magicAttack = Owner.Intelligence;
        _defense = Owner.Defense;
        _magicDefense = Owner.MagicDefense;
        _speed = Owner.Agility;
    }

    /// <summary>HPを指定した分減らす</summary>
    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsFainted) return;

        CurrentHp = Math.Max(0, CurrentHp - amount);
    }

    /// <summary>HPを指定した分だけ回復する</summary>
    public void Heal(int amount)
    {
        if (amount <= 0 || IsFainted) return;
        CurrentHp = Math.Min(MaxHp, CurrentHp + amount);
    }

    /// <summary>HPを指定した分回復させ蘇生させる</summary>
    public void Revive(int hp)
    {
        if (hp <= 0 || !IsFainted) return;

        CurrentHp = Math.Min(MaxHp, hp);
    }

    /// <summary>指定した状態異常か確認する</summary>
    public bool HasMajorStatus(MajorStatus status)
    {
        return CurrentMajorStatus == status;
    }

    /// <summary>指定した状態異常があるかを調べる</summary>

    public bool HasBattleStatus(BattleStatus status)
    {
        return (CurrentBattleStatus & status) != 0;
    }

    /// <summary>すべての状態異常を取り除く</summary>
    public void ClearStatuses()
    {
        ClearMajorStatus();
        ClearBattleStatus();
    }

    /// <summary>戦闘中の状態をすべて解除する</summary>
    public void ClearBattleStatus()
    {
        CurrentBattleStatus = BattleStatus.None;
    }

    public void SetMajorStatus(MajorStatus status,int turns)
    {
        CurrentMajorStatus = status;
        MajorStatusTurns = status == MajorStatus.None ? 0 : Math.Max(0,turns);
    }
    /// <summary>持続する状態異常を解除する</summary>
    public void ClearMajorStatus()
    {
        CurrentMajorStatus = MajorStatus.None;
        MajorStatusTurns = 0;
    }

    public void AddBattleStatus(BattleStatus status)
    {
        CurrentBattleStatus |= status;
    }

    public void RemoveBattleStatus(BattleStatus status)
    {
        CurrentBattleStatus &= ~status;
    }

    /// <summary>戦闘終了時に、引き継ぐデータだけ仲間個体へ反映する。</summary>
    public void ApplyBattleResult()
    {
        Owner.SetHp(CurrentHp);
        Owner.SetStatus(CurrentMajorStatus);
        // BattleStatus は Owner に反映しないため、戦闘後は消える。
    }

}
