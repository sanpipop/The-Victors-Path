using TMPro;
using UnityEngine;

public class HighScoreUI : MonoBehaviour
{
    public TextMeshProUGUI highScoreText;

    void Start()
    {
        float high = PlayerPrefs.GetFloat("HIGH_SCORE", 0f);
        highScoreText.text = $"{Mathf.FloorToInt(high)} m";
    }
}
