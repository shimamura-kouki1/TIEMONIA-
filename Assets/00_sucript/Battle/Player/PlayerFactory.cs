using System;

public class PlayerFactory
{
    private PlayerData _playerData;
    private PlayerGrowthSettings _playerGrowthSettings;
   public PlayerFactory (PlayerData playerData,PlayerGrowthSettings playerGrowthSettings)
    {
        if (playerData == null)
            throw new ArgumentException(nameof(playerData));
        if (playerGrowthSettings == null)
            throw new ArgumentException(nameof(playerGrowthSettings));

        _playerData = playerData;
        _playerGrowthSettings = playerGrowthSettings;

    }

    public Player CreatePlayer()
    {
        return new Player(playerData: _playerData, level: 1, experience: 0,abilityPoints: 0, growthSettings: _playerGrowthSettings);
    }
}
