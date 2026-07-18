using TMPro;
using UnityEngine;

public class UIBinder : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI distanceText;
    public GameObject pausePanel;

    private void Start()
    {
        GameManager gm = GameManager.instance;

        gm.coinText = coinText;
        gm.distanceText = distanceText;
        gm.pausePanel = pausePanel;

        gm.UpdateCoinUI();
        gm.UpdateDistanceUI();
    }
}
