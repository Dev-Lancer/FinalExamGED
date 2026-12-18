using UnityEngine;

public class NormalAlien : EnemyBase
{
    public override void Fire()
    {

        Debug.Log("NormalAlien is firing!");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            gameManager.setDirtyFlagTrue();
            gameManager.AddScore(1);
            Debug.Log("Alien is ded");
            Destroy(gameObject);

        }
    }
}
