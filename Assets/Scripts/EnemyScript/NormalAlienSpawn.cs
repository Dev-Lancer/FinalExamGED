using UnityEngine;

public class NormalAlienSpawn : AlienSpawn
{
    public GameObject normalAlienPrefab;
    public override EnemyBase SpawnAlien(Transform spawn)
    {
        GameObject alien = Instantiate(normalAlienPrefab, spawn.position, spawn.rotation);
        return alien.GetComponent<EnemyBase>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
