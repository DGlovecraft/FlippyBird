using UnityEngine;

public class BirdSC : MonoBehaviour
{
  public Rigidbody2D myRigibody;
    public LogicScript logicScript;
    public bool birdIsAlive = true;
    // Start is called before the first frame update
    void Start()
    {
        logicScript = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive)
        {
            myRigibody.linearVelocity = Vector2.up * 5;
        }
        if (Input.GetKeyDown(KeyCode.Mouse0) && birdIsAlive)
        {
            myRigibody.linearVelocity = Vector2.up * 5;
        }
        if (Input.GetKeyDown(KeyCode.W) && birdIsAlive)
        {
            myRigibody.linearVelocity = Vector2.up * 10;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision2D){
        logicScript.gameOver();
        birdIsAlive = false;
    }
}
