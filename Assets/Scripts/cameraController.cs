using UnityEngine;

public class cameraController : MonoBehaviour
{
    public float followSpeed = 2f;
    public Transform target;

    // Update is called once per frame
    void Update()
    {
        // set the camera to match the current y position of the player
        Vector3 newPos = new Vector3(0f, target.position.y, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, followSpeed*Time.deltaTime);
    }
}
