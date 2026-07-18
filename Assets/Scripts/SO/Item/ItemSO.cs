using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "EndlessRun/Item"
)]
public class ItemSO : ScriptableObject
{
    [Header("Basic")]
    public string itemName;
    public GameObject prefab;

    [Header("Rotation")]
    public Vector3 rotation;

    [Header("Spawn Chance")]
    [Range(0f, 1f)]
    public float chance = 0.5f;

    [Header("Spawn Amount Per Line")]
    public int minPerLine = 1;
    public int maxPerLine = 5;
}
