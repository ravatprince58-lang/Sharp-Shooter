using UnityEngine;

public class CameraFollowToPlayer : MonoBehaviour
{
    // This variable holds a reference to the player's transform component,
    // which will be used to track the player's position
    public Transform Player;
    public float cameraSpeed = 0.5f;

    // Update is called once per frame
    void LateUpdate()
    {
        if(Player == null) return ;
        // Calculate the target position for the camera, which is the player's position with
        // the same z-coordinate as the camera

        Vector3 targetPosition = new Vector3
            (Player.position.x, 
            Player.position.y, 
            transform.position.z);

        // Smoothly move the camera towards the target position using linear interpolation (Lerp)
        transform.position = Vector3.Lerp
            (transform.position, 
            targetPosition, 
            cameraSpeed * Time.deltaTime);
    }

   
}
