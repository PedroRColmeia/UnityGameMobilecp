using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject coin;
    [SerializeField] Transform[] spawn;
    
    void Spawn()
    {
        Instantiate(coin, spawn[0]);
        Instantiate(coin, spawn[1]);
        Instantiate(coin, spawn[2]);
    }

    private void Start()
    {
        Spawn();
    }
}
