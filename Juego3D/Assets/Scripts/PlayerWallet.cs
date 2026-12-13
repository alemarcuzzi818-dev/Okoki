using UnityEngine;

public static class PlayerWallet
{
    public static int Gold { get { return PlayerPrefs.GetInt("NF_Gold", 0); } }
    public static int Diamonds { get { return PlayerPrefs.GetInt("NF_Diamonds", 0); } }
    public static void AddGold(int amount)
    {
        PlayerPrefs.SetInt("NF_Gold", Gold + Mathf.Max(0, amount));
        PlayerPrefs.Save();
    }
}
