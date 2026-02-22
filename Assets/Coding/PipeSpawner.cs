using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipeprefab;
    public float spawnrate;
    public float yPosMin, yPosMax;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SpawnPipeCoroutine());

    }
    IEnumerator SpawnPipeCoroutine() {
        yield return new WaitForSeconds(spawnrate);
        Instantiate(pipeprefab, transform.position + Vector3.up * Random.Range(yPosMin, yPosMax), Quaternion.identity);
        StartCoroutine (SpawnPipeCoroutine());
    }
}
