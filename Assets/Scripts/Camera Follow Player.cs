using UnityEngine;

[ExecuteAlways]
public class FollowPlayer : MonoBehaviour
{
    public Transform player;

    void Update()
    {
        transform.position = player.position - 10 * Vector3.forward;
    }
}
