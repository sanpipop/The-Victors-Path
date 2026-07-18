using TMPro;
using UnityEngine;

public class GoldUI : MonoBehaviour
{
    public TMP_Text goldText;

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (GoldTotal.instance != null && goldText != null)
        {
            goldText.text = GoldTotal.instance.totalGold.ToString();
        }
    }
}
