using UnityEngine;

public class AlienFactory : MonoBehaviour
{
    public enum AlienType
    {
        Normal,
        Elite
    }

    [SerializeField] private NormalAlienSpawn normalAlienSpawn;
    [SerializeField] private EliteAlienSpawn eliteAlienSpawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public EnemyBase SpawnAlien(AlienType alienType, Transform spawn)
    {
        switch (alienType)
        {
            case AlienType.Normal:
                return normalAlienSpawn.SpawnAlien(spawn);
            case AlienType.Elite:
                return eliteAlienSpawn.SpawnAlien(spawn);
            default:
                Debug.LogError("Invalid alien type");
                return null;
        }
    }
}
