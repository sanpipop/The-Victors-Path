using UnityEngine;

public class UseSkill : MonoBehaviour
{
    [Header("UI Object (Image)")]
    [SerializeField] private GameObject skillUI;

    public void Show()
    {
        skillUI.SetActive(true);
    }

    public void Hide()
    {
        skillUI.SetActive(false);
    }

    public void Toggle()
    {
        skillUI.SetActive(!skillUI.activeSelf);
    }
}
