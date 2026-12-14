using UnityEngine;

[CreateAssetMenu(fileName = "PlayerGrowthSettings", menuName = "TIEMONIA/Player/GrowthSettings")]
public class PlayerGrowthSettings : ScriptableObject
{
    [Header("レベルセッティング")]
    [SerializeField,Min(1)]
    private int _maxLevel = 100;

    [SerializeField,Min(1)]
    private int _experienceMultiplier = 100;

    [Header("HP Settings")]

    [SerializeField, Min(1)]
    private int _baseHp = 100;

    [SerializeField, Min(0)]
    private int _hpPerVitality = 10;


    [Header("MP Settings")]

    [SerializeField, Min(1)]
    private int _baseMp = 20;

    [SerializeField, Min(0)]
    private int _mpPerSpirit = 5;


    // 外部から読み取り専用で取得する
    public int MaxLevel => _maxLevel;
    public int ExperienceMultiplier => _experienceMultiplier;

    public int BaseHp => _baseHp;
    public int HpPerVitality => _hpPerVitality;

    public int BaseMp => _baseMp;
    public int MpPerSpirit => _mpPerSpirit;
}
