using System;

/// <summary>
/// Playerの生成・復元を担当する
/// </summary>
public class PlayerFactory
{
    private readonly PlayerData _playerData;
    private readonly PlayerGrowthSettings _playerGrowthSettings;
    public PlayerFactory(PlayerData playerData, PlayerGrowthSettings playerGrowthSettings)
    {
        if (playerData == null)
            throw new ArgumentNullException(nameof(playerData));

        if (playerGrowthSettings == null)
            throw new ArgumentNullException(nameof(playerGrowthSettings));

        _playerData = playerData;
        _playerGrowthSettings = playerGrowthSettings;

    }

    /// <summary>
    /// 新規プレイヤーを作成
    /// </summary>
    /// <returns></returns>
    public Player CreatePlayer()
    {
        return new Player(
            playerData: _playerData,
            level: 1,
            experience: 0,
            abilityPoints: 0,
            currentHp: int.MaxValue,
            currentMp: int.MaxValue,
            growthSettings: _playerGrowthSettings,
            attributes: default
            );
    }

    public Player CreatePlayerFromSave(PlayerSaveData playerSaveData)
    {
        if (playerSaveData == null)
            throw new ArgumentNullException(nameof(playerSaveData));

        return new Player(
            playerData: _playerData,
            level: playerSaveData.Level,
            experience: playerSaveData.Experience,
            abilityPoints: playerSaveData.AbilityPoints,
            currentHp: playerSaveData.CurrentHp,
            currentMp: playerSaveData.CurrentMp,
            growthSettings: _playerGrowthSettings,
            attributes: playerSaveData.AllocatedAttributes
        );
    }
}
