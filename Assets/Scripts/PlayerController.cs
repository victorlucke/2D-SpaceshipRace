using System;
using System.Collections;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D rb;
    public UIDocument uiDocument;
    public GameObject explosionEffect;
    public float thrustForce;
    public int shieldValue;
    public float maxSpeed;
    public float scoreMultiplier;
    public float arriveTimeInSeconds;
    public float maxScalePlanet;
    public InputAction moveFoward;
    public InputAction lookPosition;

    [SerializeField] private AudioClip shieldDamageAudio;
    [SerializeField] private AudioClip explosionAudio;
    [SerializeField] private AudioClip burningFuelAudio;
    private ObstacleSpawner obstacleSpawner;
    private AudioSource localAudioSource;
    private AudioSource burninFuelAudioSource;
    private Label scoreLabel;
    private Label highestScoreLabel;
    private Label countDownLabel;
    private Label penaltyLabel;
    private Button restartButton;
    private VisualElement highestScoreAnimation;
    private VisualElement highlightTimeAnimation;
    private UnityEngine.UI.Slider shieldBar;
    private GameObject flameLeft;
    private GameObject flameRight;
    private GameObject smallFlameLeft;
    private GameObject smallFlameRight;
    private GameObject planet;
    private GameObject borderLeft;
    private GameObject borderRight;
    private string saveDataScore;
    private float elapsedTime;
    private float elapsedTimeMovingBackward;
    private float timeToArrive;
    private float futureTime;
    private float score;
    private float penaltyMoveBackward;
    private float secondCountDown;
    private float minuteCountDown;
    private bool activateFlameEffect;
    private bool isGameOver;
    public bool isMovingFoward;
    //public bool isMovingBackward;
    private bool isStopped;

    //Mecania: reduzir score *************
    //private bool isDead;
    private int timesDamaged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        obstacleSpawner = GameObject.Find("ObstaclesSpawner").GetComponent<ObstacleSpawner>();

        localAudioSource = GetComponent<AudioSource>();
        burninFuelAudioSource = transform.Find("Spaceship/Nozzle").gameObject.GetComponent<AudioSource>();

        scoreLabel = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        countDownLabel = uiDocument.rootVisualElement.Q<Label>("CountDownLabel");
        highestScoreLabel = uiDocument.rootVisualElement.Q<Label>("HighestScoreLabel");
        penaltyLabel = uiDocument.rootVisualElement.Q<Label>("PenaltyLabel");

        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");

        highestScoreAnimation = uiDocument.rootVisualElement.Q<VisualElement>("HighestScoreLabel");
        highlightTimeAnimation = uiDocument.rootVisualElement.Q<VisualElement>("CountDownLabel");

        shieldBar = GameObject.Find("ShieldBarSlider").GetComponent<UnityEngine.UI.Slider>();

        flameLeft = transform.Find("Spaceship/Nozzle/BottonLeft/FlameLeft").gameObject;
        flameRight = transform.Find("Spaceship/Nozzle/BottonRight/FlameRight").gameObject;
        smallFlameLeft = transform.Find("Spaceship/Nozzle/BottonLeft/SmallFlameLeft").gameObject;
        smallFlameRight = transform.Find("Spaceship/Nozzle/BottonRight/SmallFlameRight").gameObject;
        borderLeft = GameObject.Find("Border_Left");
        borderRight = GameObject.Find("Border_Right");

        planet = GameObject.Find("Planet");

        saveDataScore = "HighestScore";

        activateFlameEffect = true;

        score = 0;

        secondCountDown = 0;
        minuteCountDown = 3;

        isMovingFoward = true;
    }

    void Start()
    {
        moveFoward.Enable();
        lookPosition.Enable();

        highestScoreLabel.style.display = DisplayStyle.None;
        penaltyLabel.style.display = DisplayStyle.None;

        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;

        RechargeChield();

        BurnFuel(false);
        SetBorderPosition();
    }

    // Update is called once per frame
    void Update()
    {
        SetBorderPosition();
        if (!isGameOver)
        {
            MovePlayer();
            if (isMovingFoward && !isStopped)
            {
                UpdateScore();
                CountDown();
                CloserToPlanet();
            }
            else if (!isMovingFoward && !isStopped)
                DiscountScoreOnBackwards();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        DamageShield();
        timesDamaged++;
    }

    void SetBorderPosition()
    {
        float screenWidth = Screen.width;
        float screenHeight = Screen.height / 2;
        float screenDepth = Camera.main.transform.position.z;

        Vector3 cameraPositionLeft = new Vector3(0, screenHeight, -screenDepth);
        Vector3 cameraPositionRight = new Vector3(screenWidth, screenHeight, -screenDepth);

        Vector3 newPositionLeft = Camera.main.ScreenToWorldPoint(cameraPositionLeft);
        Vector3 newPositionRight = Camera.main.ScreenToWorldPoint(cameraPositionRight);


        borderLeft.transform.position = newPositionLeft;
        borderRight.transform.position = newPositionRight;


        //Debug.Log(Camera.main.ScreenToWorldPoint(new Vector3(0,0,0)));
        //Debug.Log(Camera.main.ScreenToWorldPoint(new Vector3(screenWidth,screenHeight/2,0)));
        //Debug.Log(screenWidth + "x" + Screen.height);
    }

    /// <summary>
    /// Move the player towards the left mouse click on screen
    /// </summary>
    void MovePlayer()
    {
        LimitPlayerMovement();
        if (moveFoward.IsPressed())
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(lookPosition.ReadValue<Vector2>());

            Vector2 direction = (mousePosition - transform.position).normalized;
            transform.up = direction;

            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
                rb.linearVelocity = rb.linearVelocity.normalized * 5;
            BurnFuel(true);
            isStopped = false;
        }
        else
        {
            BurnFuel(false);
            isStopped = true;
        }
    }

    void BurnFuel(bool isBurning)
    {
        smallFlameLeft.SetActive(isBurning);
        smallFlameRight.SetActive(isBurning);

        if (isBurning)
        {
            if (!burninFuelAudioSource.isPlaying)
            {
                burninFuelAudioSource.generator = burningFuelAudio;
                burninFuelAudioSource.Play();
            }

            if (activateFlameEffect)
                StartCoroutine(GrowFlames());
        }
        else if (!isBurning)
        {
            flameLeft.SetActive(isBurning);
            flameRight.SetActive(isBurning);
            burninFuelAudioSource.Stop();
        }
    }

    IEnumerator GrowFlames()
    {
        activateFlameEffect = false;

        flameLeft.SetActive(true);
        flameRight.SetActive(true);

        yield return new WaitForSeconds(0.2f);

        flameLeft.SetActive(false);
        flameRight.SetActive(false);

        yield return new WaitForSeconds(0.2f);

        activateFlameEffect = true;
    }

    /// <summary>
    /// Every damage cause 1 less point in player shield. 0 destroy the palyer
    /// </summary>
    void DamageShield()
    {
        if (shieldValue > 0)
        {
            shieldValue--;
            shieldBar.value = shieldValue;
            localAudioSource.PlayOneShot(shieldDamageAudio);
            //Mecania: reduzir score
            //timesDamaged++;
        }
        else
        {
            KillPlayer();
        }
    }

    void RechargeChield()
    {
        shieldValue = 3;
        shieldBar.maxValue = shieldValue;
        shieldBar.value = shieldValue;
    }

    /// <summary>
    /// Instantly destroy the player object
    /// </summary>
    void KillPlayer()
    {
        GameObject spaceshipBody = transform.Find("Spaceship").gameObject;

        if (spaceshipBody.activeSelf)
        {
            localAudioSource.PlayOneShot(explosionAudio);
            shieldBar.gameObject.SetActive(false);
            Instantiate(explosionEffect, transform.position, transform.rotation);
            //isDead = true;
            isGameOver = true;
            spaceshipBody.SetActive(false);
            DestroyBorders();
            ShowEndGameUI();
            CalculateFinalScore();
        }

    }

    void DestroyBorders()
    {
        GameObject border = GameObject.Find("Border").gameObject;
        border.SetActive(false);
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        scoreLabel.text = "Score: " + score;
    }

    void CalculateFinalScore()
    {
        float finalScore = Mathf.FloorToInt(score - (timesDamaged * 50) - penaltyMoveBackward);

        penaltyLabel.text = "Penalties: \nScore: " + score +
        "\nDamaged: " + -timesDamaged * 50 +
        "\nMovingBackward: " + -penaltyMoveBackward +
        "\nFinal Score: " + finalScore;
        scoreLabel.text = "Score: " + finalScore;

        ChangeHighestScore(finalScore);
    }

    void ChangeHighestScore(float yourBestScore)
    {
        if (yourBestScore > PlayerPrefs.GetInt(saveDataScore))
        {
            PlayerPrefs.SetInt(saveDataScore, Mathf.FloorToInt(yourBestScore));
            highestScoreAnimation.AddToClassList("BestScore");

            highestScoreAnimation.RegisterCallbackOnce<TransitionEndEvent>(evt => OnTransitionEnd(evt, highestScoreAnimation, "BestScore"));
        }

        highestScoreLabel.text = "Best Score: " + PlayerPrefs.GetInt(saveDataScore, 0);
        //highestScoreAnimation.RemoveFromClassList("BestScore");
    }

    void HighlightTimer()
    {
        highlightTimeAnimation.AddToClassList("TimerHighlight");

        highlightTimeAnimation.RegisterCallbackOnce<TransitionEndEvent>(evt => OnTransitionEnd(evt, highlightTimeAnimation, "TimerHighlight"));
    }

    void OnTransitionEnd(TransitionEndEvent evt, VisualElement element, string styleName)
    {
        // Access which property finished its transition
        // foreach (var propertyName in evt.stylePropertyNames)
        // {
        //     Debug.Log($"A propriedade {propertyName} terminou em {evt.elapsedTime} segundos.");
        // }

        element.RemoveFromClassList(styleName);
    }

    void ReloadScene()
    {
        Debug.Log("ReloadScene");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ShowEndGameUI()
    {
        restartButton.style.display = DisplayStyle.Flex;
        highestScoreLabel.style.display = DisplayStyle.Flex;
        penaltyLabel.style.display = DisplayStyle.Flex;
    }

    void CountDown()
    {
        if (minuteCountDown >= 0)
        {
            if (secondCountDown < 10)
            {
                countDownLabel.text = minuteCountDown + ":0" + Mathf.FloorToInt(secondCountDown) + " : Time";
                secondCountDown -= 1 * Time.deltaTime;
                if (secondCountDown < 0)
                {
                    minuteCountDown -= 1;
                    secondCountDown = 60;
                    RechargeChield();
                    HighlightTimer();
                    obstacleSpawner.spawnSpeed -= 0.2f;
                }
            }
            else
            {
                countDownLabel.text = minuteCountDown + ":" + Mathf.FloorToInt(secondCountDown) + " : Time";
                secondCountDown -= 1 * Time.deltaTime;
            }
        }
        else if (minuteCountDown < 0 && secondCountDown == 60)
        {
            KillPlayer();
        }
    }

    void CloserToPlanet()
    {
        timeToArrive += Time.deltaTime;

        if (timeToArrive > futureTime)
        {
            if (planet.transform.localScale.x < maxScalePlanet)
            {
                float increaseScale = maxScalePlanet / arriveTimeInSeconds;
                planet.transform.localScale += new Vector3(increaseScale, increaseScale, 1);
            }
            futureTime = elapsedTime + 1;
        }
    }

    void DiscountScoreOnBackwards()
    {
        if (!isMovingFoward)
        {
            elapsedTimeMovingBackward += Time.deltaTime;
            penaltyMoveBackward = Mathf.FloorToInt(elapsedTimeMovingBackward * (scoreMultiplier / 2));
        }
    }

    void LimitPlayerMovement()
    {
        int fowardMaxPosition = 3;
        int backwardMaxPosition = -5;

        if (transform.position.y > fowardMaxPosition)
        {
            transform.position = new Vector3(transform.position.x, fowardMaxPosition, 0);
            isMovingFoward = true;
            //isMovingBackward = false;
        }
        else if (transform.position.y < backwardMaxPosition)
        {
            transform.position = new Vector3(transform.position.x, backwardMaxPosition, 0);
            isMovingFoward = false;
            //isMovingBackward = true;
        }
    }
}
