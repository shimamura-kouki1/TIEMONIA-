using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// モンスターの種族ごとの固定データ。
/// Unity エディターでアセットとして作成する。
/// </summary>
[CreateAssetMenu(menuName = "TIEMONIA/Monster Data", fileName = "MonsterData")]
public sealed class MonsterData : ScriptableObject
{
    [Header("基本情報")]
    [SerializeField] private string _monsterName;
    [SerializeField] private Sprite _image;
    [SerializeField, TextArea] private string _flavorText;

    [Header("能力値")]
    [SerializeField, Min(1)] private int _maxHp = 30;
    [SerializeField, Min(0)] private int _maxMp = 10;
    [SerializeField, Min(0)] private int _attack = 10;
    [SerializeField, Min(0)] private int _magicAttack = 8;
    [SerializeField, Min(0)] private int _defense = 8;
    [SerializeField, Min(0)] private int _magicDefense = 8;
    [SerializeField, Min(0)] private int _speed = 7;

    [Header("属性")]
    [SerializeField] private ElementType _weaknesses;
    [SerializeField] private ElementType _resistances;

    [Header("報酬")]
    [SerializeField, Min(0)] private int _experienceReward;
    [SerializeField, Min(0)] private int _moneyReward;
    [SerializeField] private SkillData[] _stealableSkills = new SkillData[0];

    [Header("行動")]
    [SerializeField] private SkillData[] _skills = new SkillData[0];

    public string MonsterName => _monsterName;
    public Sprite Image => _image;
    public string FlavorText => _flavorText;

    public ElementType Weaknesses => _weaknesses;
    public ElementType Resistances => _resistances;

    public int ExperienceReward => _experienceReward;
    public int MoneyReward => _moneyReward;
    public IReadOnlyList<SkillData> StealableSkills => _stealableSkills;
    public IReadOnlyList<SkillData> Skills => _skills;

    public int MaxHp => _maxHp;
    public int MaxMp => _maxMp;
    public int Attack => _attack;
    public int MagicAttack => _magicAttack;
    public int Defense => _defense;
    public int MagicDefense => _magicDefense;
    public int Speed => _speed;
}