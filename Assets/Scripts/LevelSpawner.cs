using System.Collections.Generic;
using UnityEngine;

public class LevelSpawner : MonoBehaviour
{
    public Transform player;
    public Transform road;
    public GameObject coinTemplate;
    public GameObject obstacleTemplate;
    public float rowSpacing = 14f;

    readonly float[] lanes = { -2.5f, 0f, 2.5f };
    readonly List<GameObject> spawned = new List<GameObject>();
    float nextZ = 20f;

    void Update()
    {
        while (nextZ < player.position.z + 90f)
        {
            SpawnRow(nextZ);
            nextZ += rowSpacing;
        }

        for (int i = spawned.Count - 1; i >= 0; i--)
        {
            GameObject item = spawned[i];
            if (item == null) { spawned.RemoveAt(i); continue; }
            if (item.transform.position.z < player.position.z - 10f)
            {
                Destroy(item);
                spawned.RemoveAt(i);
            }
        }

        // Lintasan "endless": geser tepat per 10 unit (satu pola garis)
        road.position = new Vector3(0f, 0f, Mathf.Floor(player.position.z / 10f) * 10f);
    }

    void SpawnRow(float z)
    {
        int blocked = Random.Range(0, 3);
        int coinLane = (blocked + Random.Range(1, 3)) % 3;   // selalu berbeda dari rintangan
        Spawn(obstacleTemplate, new Vector3(lanes[blocked], 0.6f, z));
        for (int i = -1; i <= 1; i++)
            Spawn(coinTemplate, new Vector3(lanes[coinLane], 1f, z + i * 2f));
    }

    void Spawn(GameObject template, Vector3 position)
    {
        GameObject item = Instantiate(template, position, template.transform.rotation);
        item.SetActive(true);
        spawned.Add(item);
    }
}
