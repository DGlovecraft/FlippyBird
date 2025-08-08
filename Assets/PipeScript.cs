using UnityEngine;

public class PipeScript : MonoBehaviour
{
    private float moveSpeed = 5f; // ตั้งค่าเป็น private
    public float deadZone = -45f;

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}
