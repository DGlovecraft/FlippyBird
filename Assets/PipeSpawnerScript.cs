using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnTime = 2;
    private float timer = 0;
    public float heightOfSet = 10;

    public float currentSpeed = 5f;         // ความเร็วเริ่มต้น
    public float speedIncreaseRate = 0.2f;  // เพิ่มทีละเท่าไหร่
    public float speedIncreaseInterval = 10f; // เพิ่มทุกกี่วินาที
    private float speedTimer = 0f;

    void Update()
    {
        // อัปเดตความเร็วเมื่อถึงเวลา
        speedTimer += Time.deltaTime;
        if (speedTimer >= speedIncreaseInterval)
        {
            currentSpeed += speedIncreaseRate;
            speedTimer = 0f;
        }

        // spawn pipe
        timer += Time.deltaTime;
        if (timer >= spawnTime)
        {
            float minY = transform.position.y - heightOfSet;
            float maxY = transform.position.y + heightOfSet;

            GameObject newPipe = Instantiate(pipe, new Vector3(transform.position.x, Random.Range(minY, maxY), 0), transform.rotation);

            // ส่งค่าความเร็วเข้าไปใน pipe ที่สร้าง
            PipeScript pipeScript = newPipe.GetComponent<PipeScript>();
            if (pipeScript != null)
            {
                pipeScript.SetSpeed(currentSpeed);
            }

            timer = 0;
        }
    }
}
