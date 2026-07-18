using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Segment : MonoBehaviour
{
    public static bool stopSegment = false; // ⭐ เพิ่ม

    public GameObject[] segmentMap;  // Array of segment prefabs
    [SerializeField] private bool creatingSegment = false;
    [SerializeField] private float zPos = 35;
    [SerializeField] private List<GameObject> firstSegments = new List<GameObject>();

    private List<GameObject> activeSegments = new List<GameObject>();
    public Transform player; // Assign the player in the inspector
    private int maxSegments = 5;  // Keep only 4 segments at a time
    void Start()
    {
        stopSegment = false;

        // ใส่ segment ที่อยู่ใน hierarchy เข้า list
        foreach (GameObject seg in firstSegments)
        {
            if (seg != null)
            {
                activeSegments.Add(seg);
            }
        }
    }
    void Update()
    {
        if (stopSegment) return; // หยุดทุกอย่าง

        if (!creatingSegment && activeSegments.Count < maxSegments)
        {
            StartCoroutine(SegmentGen());
        }

        RemovePassedSegments();
    }

    IEnumerator SegmentGen()
    {
        creatingSegment = true;
        GameObject newSegment = Instantiate(segmentMap[Random.Range(0, segmentMap.Length)], new Vector3(0, 0, zPos), Quaternion.identity);
        activeSegments.Add(newSegment);
        zPos += 35;
        yield return new WaitForSeconds(3);
        creatingSegment = false;
    }

    void RemovePassedSegments()
    {
        if (activeSegments.Count > 0 && activeSegments[0].transform.position.z < player.position.z - 50)
        {
            Destroy(activeSegments[0]);
            activeSegments.RemoveAt(0);
        }
    }
}
