using UnityEngine;
using UnityEngine.UI;

public class GameLogic : MonoBehaviour
{

    public PlayerMovement playerStats;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerStats = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        muertePlayer();
        contadorTiempo();

    }

    public void muertePlayer()
    {
        if (playerStats.playerDead)
        {
            Time.timeScale = 0f;
        }

    }


    //metodo para guardarme el tiempo de la escena y que el jugador vea cuanto lleva vivo
    public float tiempo;
    public Text textoTiempo;
    private void contadorTiempo() //simplemente cuento el tiempo de vida y lo muestro en pantalla con el texto, uso el F2 en el string para quedarme con 2 decimas
    {
        tiempo = Time.time;
        textoTiempo.text = tiempo.ToString("F2");
    }

}
