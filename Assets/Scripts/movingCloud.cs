using UnityEngine;

public class movingCloud : MonoBehaviour
{

    // set variables for the 2 point the cloud moves between and its speed as well as storing its next position
    public Transform platformPointA;
    public Transform platformPointB;
    public float platformSpeed = 2f;
    private Vector3 nextPosition;

    // variable to check if player should move with cloud or not
    public bool PlayerMoveWith;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // set starting position to point A
        nextPosition = platformPointA.position;
    }

    // Update is called once per frame
    void Update()
    {
        // move platform towards its next position
        transform.position = Vector3.MoveTowards(transform.position, nextPosition, platformSpeed * Time.deltaTime);

        // if platform is at its new potion, change it to the next position
        if(transform.position == nextPosition)
        {
            nextPosition = (nextPosition == platformPointB.position) ? platformPointA.position : platformPointB.position;
        }
    }

    // makes player child of platform when colliding with it so it moves with it
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            if (PlayerMoveWith == true)
            {
                collision.gameObject.transform.parent = transform;
            }
        }
    }

    // makes player child of nothing when leaving platform so it doesnt move with the platform anymore
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (PlayerMoveWith == true)
            {
                collision.gameObject.transform.parent = null;
            }
        }
    }
}
