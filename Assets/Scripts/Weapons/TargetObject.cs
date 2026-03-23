using System.Collections;
using UnityEngine;

public class TargetObject : MonoBehaviour
{
    public float respawnTime = 3f;
    public Vector3 spawnArea = new Vector3(5f, 0f, 5f); 

    [SerializeField] AudioSource hitSound;
    [SerializeField] AudioSource respawnSound;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    public void DestroyTarget()
    {
        if (hitSound != null) hitSound.Play();
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        yield return new WaitForSeconds(respawnTime);

        float randomX = Random.Range(-spawnArea.x, spawnArea.x);
        float randomY = Random.Range(-spawnArea.y, spawnArea.y);
        float randomZ = Random.Range(-spawnArea.z, spawnArea.z);
        transform.position = startPosition + new Vector3(randomX, randomY, randomZ);

        if (respawnSound != null) respawnSound.Play();
        GetComponent<MeshRenderer>().enabled = true;
        GetComponent<Collider>().enabled = true;
    }
}