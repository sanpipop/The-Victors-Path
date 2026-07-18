using UnityEngine;

public class GoldTotal : MonoBehaviour
{
    public static GoldTotal instance;

    public int totalGold = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddGold(int amount)
    {
        totalGold += amount;
        Debug.Log("GoldTotal = " + totalGold);
    }
}
