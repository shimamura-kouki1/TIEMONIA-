/// <summary>
/// プレイヤーの状態を保存するためのデータ
/// </summary>
[System.Serializable]
public class PlayerSaveData
{
    public int Level;
    public int Experience;
    public int AbilityPoints;

    public int CurrentHp;
    public int CurrentMp;

    public PlayerAttributes AllocatedAttributes;
}
