using UnityEngine;
using UnityEngine.UI;

public class ManaBar : MonoBehaviour
{
    [Header("Mana Settings")]
    public float maxMana = 100f;
    public float currentMana = 100f;

    [Header("UI")]
    public Slider manaSlider;

    void Start()
    {
        currentMana = maxMana;
        manaSlider.minValue = 0;
        manaSlider.maxValue = maxMana;
        manaSlider.value = currentMana;
    }

    // ใช้มานา
    public bool UseMana(float amount)
    {
        if (currentMana < amount)
            return false;

        currentMana -= amount;
        manaSlider.value = currentMana;
        return true;
    }

    // ฟื้นมานา (เผื่อใช้ทีหลัง)
    public void AddMana(float amount)
    {
        currentMana += amount;
        currentMana = Mathf.Clamp(currentMana, 0, maxMana);
        manaSlider.value = currentMana;
    }

    public bool HasEnoughMana(float amount)
    {
        return currentMana >= amount;
    }
}
