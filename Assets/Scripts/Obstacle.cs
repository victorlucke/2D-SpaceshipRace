using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public static float magnitudeVelocity;
    public PlayerController player;
    public float minSize;
    public float maxSize;
    public float minSpeed;
    public float maxSpeed;
    public float maxSpinSpeed;
    public GameObject impactSmallEffectPrefab;
    public GameObject impactBigEffectPrefab;

    private Rigidbody2D rb;
    private float randomSize;
    [SerializeField] private float directionUp;
    [SerializeField] private float directionDown;
    [SerializeField] private float horizontalDirection;
    private bool isToChangeDirection;
    private bool playerPastDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        player = GameObject.Find("Player").GetComponent<PlayerController>();

        randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);

        SetMoveDirections();

        float randomTorque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddTorque(randomTorque);

        //float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize;
        //Vector2 randomDirection = Random.insideUnitCircle;
    }

    void Start()
    {
        MoveDirection();
    }

    void Update()
    {
        if (player.isMovingFoward != playerPastDirection)
        {
            isToChangeDirection = true;
            playerPastDirection = player.isMovingFoward;
        }

        if (isToChangeDirection)
            ChangeMovementDirection();

        DestroyObstacleOnEdge();
    }
    // ideias para corrigir o problema, ChangeMovementDirection ativado o tempo inteiro
    //      detectar quando o jogador muda de direçao com uma variavel isPlayerNewDirection
    // defeito, existem duas variaveis isMovingFoward e IsMovingBackward, oque torna impossivel
    // resumir o trabalho para apenas 1 variavel
    ///     Lapsos de ideias inuteis
    ///     Para execucao quando a velocidade atingir 5 magnitude
    /// o metodo so muda magnitude -5 quando o metodo executar, neste caso, nunca seria executado
    ///     Executar direto pelo player quando o obstaculo deve mudar de direçao
    ///     Criar uma variavel static de velocidade, alterar o valor para 0 em player, 
    /// quando muda de direcao e incrementar essa variavel ate magnitude 5 max, e encerrar o metodo
    /// POREM toda vez que o player acionasse essa variavel encostando do limite da tela, o obstaculo 
    /// ficaria parado
    ///     Ao colidiir com algo, tendo uma velocidade minima aceitavel, cancela a execucao do metodo
    /// POREM, como eu vou detectar o momento de reiniciar o metodo?
    /// 
    void OnCollisionEnter2D(Collision2D collision)
    {
        CreateImpactEffect(collision);
        if (rb.linearVelocity.magnitude >= 4.5f)
            isToChangeDirection = false;
        //rb.linearVelocity = rb.linearVelocity.normalized * 5;
    }

    /// <summary>
    /// Create a move direction pattern to move based on X,Y direction. Camera width for X, Positive/Negative values for Y
    /// </summary>
    void SetMoveDirections()
    {
        float minCameraWidth = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0)).x;
        float maxCameraWidth = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0)).x;

        horizontalDirection = Random.Range(minCameraWidth, maxCameraWidth);
        directionDown = -10;
        directionUp = 10;
    }

    /// <summary>
    /// chose the direction to move the obstacle
    /// </summary>
    /// <param name="isDown">true obstacles falls down, false goes up</param>
    public void MoveDirection()
    {
        Vector2 directionToGo;
        float randomSpeed;
        float playerSpeed = player.rb.linearVelocity.magnitude;
        float speedIncrement = 100;
        float centralPoint = 0;
        float approachingDirection = transform.position.y;

        if (playerSpeed < 1)
            randomSpeed = minSpeed / randomSize;
        else if (playerSpeed < 4)
            randomSpeed = playerSpeed * speedIncrement / randomSize;
        else
        {
            randomSpeed = maxSpeed / randomSize;
        }

        //If the object spawn from top screen moves down else moves up
        if (approachingDirection > centralPoint)
        {
            directionToGo = new Vector2(horizontalDirection, directionDown);
            rb.AddForce(directionToGo.normalized * randomSpeed);
            //isMovingDown = true;
        }
        else if (approachingDirection < centralPoint)
        {
            directionToGo = new Vector2(horizontalDirection, directionUp);
            rb.AddForce(directionToGo.normalized * randomSpeed);
            //isMovingDown = false;
        }
    }

    /// <summary>
    /// change the movement direction based on player direction (is going UP or Down)
    /// </summary>
    private void ChangeMovementDirection()
    {
        Vector2 newDirection;
        float playerSpeed = player.rb.linearVelocity.magnitude;

        if (player.isMovingFoward)
        {
            newDirection = new Vector2(horizontalDirection + horizontalDirection, directionDown);
            rb.AddForce(newDirection.normalized * playerSpeed * minSpeed * Time.deltaTime);

            if (rb.linearVelocity.magnitude >= 5)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * 5;
            }
        }
        else if (!player.isMovingFoward)
        {
            newDirection = new Vector2(horizontalDirection + horizontalDirection, directionUp);
            rb.AddForce(newDirection.normalized * playerSpeed * minSpeed * Time.deltaTime);

            if (rb.linearVelocity.magnitude >= 5)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * 5;
            }
        }
    }

    /// <summary>
    /// Destroy the obstacle when on limit of y position
    /// </summary>
    void DestroyObstacleOnEdge()
    {
        if (transform.position.y > directionUp)
            Destroy(gameObject);
        else if (transform.position.y < directionDown)
            Destroy(gameObject);
    }

    /// <summary>
    /// Create a effect of impact when collision happens
    /// </summary>
    /// <param name="otherObj">collision of the object it collided with</param>
    void CreateImpactEffect(Collision2D otherObj)
    {
        float otherLinearVelocity;
        float myLinearVelocity = rb.linearVelocity.magnitude;

        //Verify if the collided object has rb
        if (otherObj.gameObject.GetComponent<Rigidbody2D>() != null)
            otherLinearVelocity = otherObj.gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude;
        else
            otherLinearVelocity = 0;

        //Create the impact effect based on velocity of impact
        if (myLinearVelocity > 5)
        {
            Vector2 contactPoint = otherObj.GetContact(0).point;
            GameObject impactEffect = Instantiate(impactBigEffectPrefab, contactPoint, Quaternion.identity);

            Destroy(impactEffect, 1f);
        }// Only show impact effect on the highest speed object
        else if (myLinearVelocity >= otherLinearVelocity)
        {
            Vector2 contactPoint = otherObj.GetContact(0).point;
            GameObject impactEffect = Instantiate(impactSmallEffectPrefab, contactPoint, Quaternion.identity);

            Destroy(impactEffect, 1f);
        }
    }
}
