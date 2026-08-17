using UnityEngine;

public class BulletFollow : MonoBehaviour
{
    public float bulletSpeed = 3f;
    private Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        bulletMovement();

    }

    public void bulletMovement()
    {
        if (player == null) //si ya no encuentra el tag del jugador (pq muere) sale del metodo con el return
        {
            return;
        }
        else { 
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position += (Vector3)direction * bulletSpeed * Time.deltaTime;
        }
    }
    
}
