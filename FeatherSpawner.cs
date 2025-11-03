using UnityEngine;

public class FeatherSpawner : MonoBehaviour
{
    [SerializeField] private GameObject feather;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnFeather();
    }

    void SpawnFeather()
    {
        Instantiate(feather, new Vector3(Random.Range(18f, 32f), 6, 0), Quaternion.identity);
        Invoke("SpawnFeather", Random.Range(0.1f, 2f));
    }
}
