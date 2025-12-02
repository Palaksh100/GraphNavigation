using UnityEngine;

public class PlayerCollisionCheck : MonoBehaviour
{
    void Start()
    {
        transform.position = Vector3.zero;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle")) SceneController.Instance.Lose();
    }
}
