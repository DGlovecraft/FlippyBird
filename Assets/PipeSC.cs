using UnityEngine;

public class PipeSC : MonoBehaviour
{
    public float moveSpeed = 5;
    // Start is called before the first frame update
    void Start() { }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + ( Vector3.left * moveSpeed) * Time.deltaTime;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
}
