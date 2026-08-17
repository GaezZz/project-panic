using System;
using System.Collections;
using UnityEngine;

public class SpawnPointBullets : MonoBehaviour
{
    public GameObject bullet;
    private PlayerMovement playerStats;
    private Coroutine spawnRoutine;

    void Start()
    {
        playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        spawnRoutine = StartCoroutine(bulletSpawn());
    }

    public IEnumerator bulletSpawn()
    {
        while (true)
        { 
            yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 5f)); //le meto un numero random para que en cada punto salgan con tiempos distintos

            if (playerStats.playerDead)
            {
                StopCoroutine(spawnRoutine); // corta el bucle definitivamente
                yield break;
            }

            Instantiate(bullet, transform.position, transform.rotation);
        }
    }
}