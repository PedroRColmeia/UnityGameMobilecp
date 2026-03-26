using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float speed = 5f; 
    [SerializeField] private float stepSpeed = 10f;
    [SerializeField] private float currentLane = 0;
    [SerializeField] private float laneLimit = 1;
    [SerializeField] private Text textscore;
    [SerializeField] private float currentLanez = 0;
    public int score;

    private Vector3 currentPosition;

    private void Start()
    {
        currentPosition = transform.position;
    }

    private void Update()
    {
        
        currentPosition.x = currentLane;


        currentPosition = new Vector3(currentLane, currentPosition.y, currentLanez);


        transform.position = Vector3.MoveTowards(transform.position, currentPosition, stepSpeed * Time.deltaTime);

        
        textscore.text = score.ToString();
    }

    public void ChangeLaneZ(int direction)
    {
        if (direction < 0)
        {
            if (currentLanez > -laneLimit)
            {
               
                currentLanez += direction;
            }
        }
        else if (direction > 0)
        {
            if (currentLanez < laneLimit)
            {
               
                currentLanez += direction;
            }
        }
    }


    public void ChangeLane(int direction)
    {
        if (direction < 0)
        {
            if (currentLane > -laneLimit)
                currentLane += direction;
        }
        else if (direction > 0)
        {
            if (currentLane < laneLimit)
                currentLane += direction;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            score++;
            Destroy(collision.gameObject);

            if (score >= 3)
            {
                SceneManager.LoadScene("SceneWin");
            }
        }
    }
}