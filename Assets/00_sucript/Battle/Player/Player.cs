
using System;

public class Player
{
    public string Name { get; private set; }

    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int AbilityPoints { get; private set; }

    public int CurrentHp { get; private set; }
    public int CurrentMp { get; private set; }

    // 現在の能力値を外部から取得するためのプロパティ
    public int Strength => GetAttributeValue(PlayerAttributeType.Strength);
    public int Intelligence => GetAttributeValue(PlayerAttributeType.Intelligence);
    public int Vitality => GetAttributeValue(PlayerAttributeType.Vitality);
    public int Spirit => GetAttributeValue(PlayerAttributeType.Spirit);
    public int Agility => GetAttributeValue(PlayerAttributeType.Agility);

    private PlayerAttributes _attributes;

    private readonly PlayerGrowthSettings _growthSettings;

    /// <summary>
    /// 最大HP
    /// </summary>
    public int MaxHp => _growthSettings.BaseHp + Vitality * _growthSettings.HpPerVitality;

    /// <summary>
    /// 最大MP
    /// </summary>
    public int MaxMp => _growthSettings.BaseMp + Spirit * _growthSettings.MpPerSpirit;



    public Player(string name,
    int level,
    int experience,
    PlayerAttributes attributes,
    int abilityPoints,
    int currentHp,
    int currentMp,
    PlayerGrowthSettings growthSettings)
    {
        Name = name;
        Level = level;
        Experience = experience;
        AbilityPoints = abilityPoints;

        _attributes = attributes;

        CurrentHp = currentHp;
        CurrentMp = currentMp;
        _growthSettings = growthSettings
         ?? throw new ArgumentNullException(nameof(growthSettings));
    }

    /// <summary>
    /// 能力ポイントを指定した能力値に割り振る
    /// </summary>
    public bool AllocateAbilityPoint(PlayerAttributeType type)
    {
        // 能力ポイントが残っているか確認
        if (!CanAllocateAbilityPoint())
            return false;

        // 現在の能力値を取得
        int currentValue = GetAttributeValue(type);

        // 能力値の上限を取得
        int limit = GetAttributeLimit(type);

        // 上限に達していたら振り分け不可
        if (currentValue >= limit)
            return false;

        switch (type)
        {
            case PlayerAttributeType.Strength:
                _attributes.AllocatedStrength++;
                break;

            case PlayerAttributeType.Intelligence:
                _attributes.AllocatedIntelligence++;
                break;

            case PlayerAttributeType.Vitality:
                _attributes.AllocatedVitality++;
                break;

            case PlayerAttributeType.Spirit:
                _attributes.AllocatedSpirit++;
                break;

            case PlayerAttributeType.Agility:
                _attributes.AllocatedAgility++;
                break;

            default:
                return false;
        }

        AbilityPoints--;
        return true;
    }

    /// <summary>
    /// 振り分け可能かの確認を行う
    /// </summary>
    /// <returns></returns>
    private bool CanAllocateAbilityPoint()
    {
        return AbilityPoints > 0;
    }

    private int GetAttributeLimit(PlayerAttributeType type)
    {

        // TODO: レベルと能力値の種類に応じた上限を返す

        switch (type)
        {
            case PlayerAttributeType.Strength:
                return int.MaxValue /* レベルに応じた上限 */;

            case PlayerAttributeType.Intelligence:
                return int.MaxValue/* レベルに応じた上限 */;

            case PlayerAttributeType.Vitality:
                return int.MaxValue/* レベルに応じた上限 */;

            case PlayerAttributeType.Spirit:
                return int.MaxValue/* レベルに応じた上限 */;

            case PlayerAttributeType.Agility:
                return int.MaxValue /* レベルに応じた上限 */;

            default:
                return 0;
        }
    }

    public void ResetAllocatedAttributes()
    {
        // 振り分け済みポイントを回収
        AbilityPoints +=
            _attributes.AllocatedStrength +
            _attributes.AllocatedIntelligence +
            _attributes.AllocatedVitality +
            _attributes.AllocatedSpirit +
            _attributes.AllocatedAgility;

        // 振り分け情報を初期化
        _attributes.AllocatedStrength = 0;
        _attributes.AllocatedIntelligence = 0;
        _attributes.AllocatedVitality = 0;
        _attributes.AllocatedSpirit = 0;
        _attributes.AllocatedAgility = 0;
    }

    /// <summary>
    /// 指定した能力値の現在値を取得する
    /// </summary>
    private int GetAttributeValue(PlayerAttributeType type)
    {
        switch (type)
        {
            case PlayerAttributeType.Strength:
                return _attributes.InitialStrength
                    + _attributes.AllocatedStrength;

            case PlayerAttributeType.Intelligence:
                return _attributes.InitialIntelligence
                    + _attributes.AllocatedIntelligence;

            case PlayerAttributeType.Vitality:
                return _attributes.InitialVitality
                    + _attributes.AllocatedVitality;

            case PlayerAttributeType.Spirit:
                return _attributes.InitialSpirit
                    + _attributes.AllocatedSpirit;

            case PlayerAttributeType.Agility:
                return _attributes.InitialAgility
                    + _attributes.AllocatedAgility;

            default:
                return 0;
        }
    }

    /// <summary>
    /// 経験値を獲得する
    /// </summary>
    /// <param name="amount">獲得経験値</param>
    /// <param name="abilityPointsPerLevel">レベルアップ時に獲得する能力ポイント</param>
    /// <returns>レベルアップした回数</returns>
    public int AddExperience(int amount,int abilityPointsPerLevel)
    {
        // 不正な値を受け付けない
        if (amount <= 0 || abilityPointsPerLevel < 0)return 0 ;

        // 最大レベルなら経験値を獲得しない
        if (Level >= _growthSettings.MaxLevel) return 0;

        Experience += amount;

        int levelUpCount = 0;

        // レベルアップ条件を満たしている間、繰り返す
        while (Level < _growthSettings.MaxLevel && Experience >= GetRequiredExperience())
        {
            // 必要経験値を消費
            Experience -= GetRequiredExperience();

            // レベルアップ
            Level++;

            // 能力ポイントを獲得
            AbilityPoints += abilityPointsPerLevel;

            levelUpCount++;
        }

        // 最大レベルに到達した場合は経験値をリセット
        if (Level >= _growthSettings.MaxLevel)
        {
            Experience = 0;
        }

        return levelUpCount;
    }

    private int GetRequiredExperience()
    {
        return Level * _growthSettings.ExperienceMultiplier;
    }
}

/// <summary>
/// プレイヤーの基礎能力値
/// </summary>
[System.Serializable]
public struct PlayerAttributes
{
    // 初期能力値
    public int InitialStrength;
    public int InitialIntelligence;
    public int InitialVitality;
    public int InitialSpirit;
    public int InitialAgility;

    // 各能力値に振り分けたポイント数
    public int AllocatedStrength;
    public int AllocatedIntelligence;
    public int AllocatedVitality;
    public int AllocatedSpirit;
    public int AllocatedAgility;
}

/// <summary>
/// プレイヤーの基礎能力値の種類
/// </summary>
public enum PlayerAttributeType
{
    Strength,
    Intelligence,
    Vitality,
    Spirit,
    Agility
}

