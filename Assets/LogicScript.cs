using Mono.Cecil.Cil;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class LogicScript : MonoBehaviour
{
    public GameObject gameOverScreen;
        
public void gameOver(){
    gameOverScreen.SetActive(true);
}
    public int playerScore;
    public Text scoreText;
public void restartGame(){
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
    [ContextMenu("Increase Score")]
    public void addScore()
    {
        playerScore = playerScore + 1;
        scoreText.text = playerScore.ToString();
    }
    public LogicScript logicScript; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        logicScript.addScore();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
