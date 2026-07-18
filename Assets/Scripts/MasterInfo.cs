using TMPro;
using UnityEngine;

public class MasterInfo : MonoBehaviour
{
    public static MasterInfo instance;
    public int coinCount = 0;
    [SerializeField] TextMeshProUGUI coinDisplay;

    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        coinDisplay.text = "COINS: " + coinCount;
    }

    void Update()
    {
        coinDisplay.text = "COINS: " + coinCount;
    }
}
