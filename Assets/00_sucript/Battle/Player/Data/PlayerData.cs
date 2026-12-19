using UnityEngine;

/// <summary>
/// Playerの初期値を設定する
/// </summary>
[CreateAssetMenu(fileName = "PlayerData", menuName = "TIEMONIA/Player/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("基本情報")]
    [SerializeField]
    private string _playerName;

    [Header("初期能力値")]
    [SerializeField]
    private int _initialStrength = 10;

    [SerializeField]
    private int _initialIntelligence = 10;

    [SerializeField]
    private int _initialVitality = 10;

    [SerializeField]
    private int _initialSpirit = 10;

    [SerializeField]
    private int _initialAgility = 10;

    public string PlayerName => _playerName;

    public PlayerAttributes InitialAttributes => new PlayerAttributes
    {
        InitialStrength = _initialStrength,
        InitialIntelligence = _initialIntelligence,
        InitialVitality = _initialVitality,
        InitialSpirit = _initialSpirit,
        InitialAgility = _initialAgility
    };
}
