using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>
/// CSVの読み込み・変換・検索を行う
/// </summary>
public class SkillDatabase : MonoBehaviour
{
    // CSVの列番号(0始まり)
    private const int SkillIdColumn = 0;
    private const int NameColumn = 1;
    private const int PowerColumn = 2;
    private const int AccuracyColumn = 3;
    private const int PriorityColumn = 4;
    private const int ElementColumn = 5;
    private const int TargetTypeColumn = 6;
    private const int CategoryColumn = 7;
    private const int CostTypeColumn = 8;
    private const int CostColumn = 9;
    private const int KindColumn = 10;
    private const int EffectsColumn = 11;
    private const int ColumnCount = 12;

    // 1行目はヘッダーなので、技データは2行目から
    private const int FirstDataLine = 1;

    private const string ExpectedHeader =
        "SkillId,Name,Power,Accuracy,Priority,Element,TargetType,Category,CostType,Cost,Kind,Effects";

    [Header("技データ")]
    [SerializeField] private TextAsset _skillCsv;

    //SkillIDをキーにして技データの管理をする。
    private readonly Dictionary<int, SkillData> _skills = new();

    private void Awake()
    {
        LoadSkill();
    }

    /// <summary>
    /// スキルＣＳＶを読み込む
    /// </summary>
    private void LoadSkill()
    {
        _skills.Clear();

        if (_skillCsv == null)
        {
            Debug.LogError("Skillデータがありません。", this);
            return;
        }

        string[] lines = _skillCsv.text.TrimStart('\uFEFF').Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        if (lines.Length <= FirstDataLine)
        {
            Debug.LogError("Skill.csvに技データがありません", this);
            return;
        }

        //CSVのヘッダーを確認する
        if (lines[0].Trim() != ExpectedHeader)
        {
            Debug.LogError("Skills.csvのヘッダーが正しくありません。", this);
            return;
        }

        for (int i = FirstDataLine; i < lines.Length; i++)
        {
            string[] values = lines[i].Split(',');

            // 列数が正しいか確認する。
            if (values.Length != ColumnCount)
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目の列数が正しくありません。", this);
                continue;
            }

            // CSVの文字列を各データ型に変換する。
            if (!int.TryParse(values[SkillIdColumn], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int skillId) ||
                !int.TryParse(values[PowerColumn], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int power) ||
                !int.TryParse(values[AccuracyColumn], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int accuracy) ||
                !int.TryParse(values[CostColumn], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int cost))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目に数値の不正があります。", this);
                continue;
            }

            // Enumの文字列を対応する値に変換する。
            if (!Enum.TryParse(values[PriorityColumn], true, out SkillPriority priority) ||
                !Enum.IsDefined(typeof(SkillPriority), priority))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目の優先度が正しくありません。", this);
                continue;
            }

            if (!Enum.TryParse(values[CategoryColumn], true, out SkillCategory category) ||
                !Enum.IsDefined(typeof(SkillCategory), category))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目の種類が正しくありません。", this);
                continue;
            }

            if (!Enum.TryParse(values[CostTypeColumn], true, out SkillCostType costType) ||
                !Enum.IsDefined(typeof(SkillCostType), costType))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目のコストの種類が正しくありません。", this);
                continue;
            }

            if (!Enum.TryParse(values[ElementColumn], true, out ElementType element) ||
                !Enum.IsDefined(typeof(ElementType), element))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目の属性が正しくありません。", this);
                continue;
            }

            if (!Enum.TryParse(values[TargetTypeColumn], true, out SkillTargetType targetType) ||
                !Enum.IsDefined(typeof(SkillTargetType), targetType))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目の対象が正しくありません。", this);
                continue;
            }

            if (!Enum.TryParse(values[KindColumn], true, out SkillKind skillKind) || !Enum.IsDefined(typeof(SkillKind), skillKind))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目の分類が正しくありません。", this);
                continue;
            }

            if (!TryParseEffects(values[EffectsColumn], out List<SkillEffect> effects))
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目の追加効果が正しくありません。", this);
                continue;
            }

            // 技データを生成する。
            try
            {
                SkillData skill = new SkillData(
                    skillId,
                    values[NameColumn].Trim(),
                    power,
                    accuracy,
                    priority,
                    element,
                    targetType,
                    category,
                    costType,
                    cost,
                    skillKind,
                    effects
                );

                // IDの重複を確認して登録する。
                if (_skills.ContainsKey(skillId))
                {
                    Debug.LogError(
                        $"SkillId {skillId} が重複しています。", this);
                    continue;
                }

                _skills.Add(skillId, skill);
            }
            catch (ArgumentException exception)
            {
                Debug.LogError(
                    $"Skills.csvの{i + 1}行目が不正です。\n{exception.Message}", this);
            }
        }
        Debug.Log($"技データを {_skills.Count} 件読み込みました。", this);
    }

    /// <summary>
    /// SkillIdから技のデータを取得する
    /// </summary>
    /// <param name="skillId"></param>
    /// <returns></returns>
    public SkillData GetSkill(int skillId)
    {
        if (_skills.TryGetValue(skillId, out SkillData skill))
        {
            return skill;
        }
        Debug.LogWarning($"SkillId{skillId}の技が見つかりません", this);
        return null;
    }

    /// <summary>
    /// skillIdから技のデータを取得できたかを判定する。
    /// <returns></returns>
    public bool TryGetSkill(int skillId, out SkillData skill)
    {
        return _skills.TryGetValue(skillId, out skill);
    }

    /// <summary>
    /// 追加効果の文字列を変換する。
    /// 書き方は「状態:確率」か「状態:確率:ターン数」。複数は ; で区切る。
    /// </summary>
    private static bool TryParseEffects(string text, out List<SkillEffect> effects)
    {
        effects = new List<SkillEffect>();

        foreach (string entry in text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (string.IsNullOrWhiteSpace(entry)) continue;

            string[] parts = entry.Split(':');
            int turns = 0;

            if (parts.Length < 2 || parts.Length > 3 ||
                !int.TryParse(parts[1], out int chance) || chance < 1 || chance > 100 ||
                (parts.Length == 3 && (!int.TryParse(parts[2], out turns) || turns < 0)))
            {
                return false;
            }

            string statusName = parts[0].Trim();

            if (Enum.TryParse(statusName, true, out MajorStatus major) &&
                Enum.IsDefined(typeof(MajorStatus), major) && major != MajorStatus.None)
            {
                effects.Add(new SkillEffect(major, chance, turns));
            }
            else if (Enum.TryParse(statusName, true, out BattleStatus battle) &&
                Enum.IsDefined(typeof(BattleStatus), battle) && battle != BattleStatus.None)
            {
                effects.Add(new SkillEffect(battle, chance));
            }
            else
            {
                return false;
            }
        }

        return true;
    }
}