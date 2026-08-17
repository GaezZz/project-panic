using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //parte del movimiento y cooldown al pasar el tiempo
    public Rigidbody2D rb; //RB del player
    public float speedMove = 2f;
    private Vector2 move;


    public float cooldownTime = 4f; //cuando "descansa"
    public float movementTime = 10f; //cuanto se mueve
    public Boolean isMoving = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(movementPlayerTime()); //inicio el ciclo del movimiento del jugador
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            StartCoroutine(playerDash());
        }

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isMoving) //mientras sea true y se pueda mover se mueve normal
        {
            movementAxis();
        }


    }

    private void movementAxis() //lo muevo desde la posicion, no se hacerlo ahora con el rigid mas el dash
    {
        move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        // Si no hay input, no movemos
        if (move.sqrMagnitude == 0f)
            return;

        // Convertir a Vector3 (z = 0 en 2D)
        Vector3 moveDirection = new Vector3(move.x, move.y, 0f);

        // Mover usando posición, no Rigidbody
        transform.position += moveDirection * speedMove * Time.deltaTime;
    }

    //comprobar tiempo y cambiar el estado del jugador para pararlo completamente
    private IEnumerator movementPlayerTime()
    {
        while (true)
        {
            isMoving = true;
            yield return new WaitForSeconds(movementTime); //de primeras me muevo normal y lo hago X tiempo segun la variable

            isMoving = false; //cuando pasa ese tiempo se cambia el boolean y esperamos el tiempo, se hace de forma infinita
            rb.linearVelocity = Vector2.zero; //freno al player, al no ponerlo se mueve hasta pasado el tiempo del cooldown
            yield return new WaitForSeconds(cooldownTime);
        }

    }

    public float dashPower = 3f;
    public float dashTime = 0.2f;
    public Boolean canDash = true;
    public IEnumerator playerDash() //como tengo lo de no poder moverme tengo 2 posibles opciones al usar el dash
    {
        if (canDash) //solo se hace si no esta en cooldown
        {
            if (isMoving) //si estoy en tiempo normal de moverme se hace como siempre el dash
            {
                canDash = false;
                Debug.Log("DASH");
                rb.linearVelocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized * dashPower; //hago el dash
                yield return new WaitForSeconds(dashTime); //y al poco tiempo vuelvo a ponerle la velocidad normal o no pararia nunca

                rb.linearVelocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
                yield return new WaitForSeconds(6f); //le meto cooldown para que no se pueda usar mas
                canDash = true;
            }
            else //si por el contrario estoy "parado" solo puedo hacer el dash como ultimo recurso, es decir, lo hago y luego vuelvo a quedarme quieto
            {
                canDash = false;
                Debug.Log("DASH parado");
                rb.linearVelocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized * dashPower * dashPower; //hago el dash
                yield return new WaitForSeconds(dashTime); //y al poco tiempo vuelvo a ponerle la velocidad normal o no pararia nunca

                rb.linearVelocity = Vector2.zero;
                yield return new WaitForSeconds(6f); //le meto cooldown para que no se pueda usar mas
                canDash = true;

            }
        }
    }


    //en cuanto se choque con algo que tenga collider se activa este metodo y "muere"
    public bool playerDead = false;
    public void OnCollisionEnter2D(Collision2D collision)
    {
        playerDead = true;
        // gameObject.SetActive(false);
        Destroy(gameObject);
    }

}
