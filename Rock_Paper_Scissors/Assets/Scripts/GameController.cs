using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public static GameController instance;
    public GameObject gameOver;
    public GameObject win;
    public static int score;
    public static int scorec;
    public Text pointCpu;
    public Text pointPlayer;

    public bool Startgame;
    public int LifePlayer;
    public int LifeCpu;

   

    void Start()
    {
        instance = this;
        
    }

    
    void Update()
    {
        ScoreUpdate(score, scorec);
        if(score >= 3)
        {
            Debug.Log("ganhou");
            score = 0;
            scorec = 0;
            Win();
            
        }
        else if(scorec >= 3)
        {
            Debug.Log("perdeu");
            score = 0;
            scorec = 0;
            GameOver();
           
        }
    }
   
    public void Reload()
    {
        win.SetActive(false);
        gameOver.SetActive(false);
        
        Aparecer();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    public void ScoreUpdate(int player, int cpu)
    {
        pointCpu.text = "Cpu " + cpu.ToString();
        pointPlayer.text = "Player " + player.ToString();
    }
    
    void GameOver()
    {
        gameOver.SetActive(true);
        Player.instance.butRock.interactable = false;
        Player.instance.butPaper.interactable = false;
        Player.instance.butScissors.interactable = false;
        Player.instance.butStr.interactable = false;
        Player.instance.Reload.interactable = false;
    }
    void Win()
    {
        win.SetActive(true);
        Player.instance.butRock.interactable = false;
        Player.instance.butPaper.interactable = false;
        Player.instance.butScissors.interactable = false;
        Player.instance.butStr.interactable = false;
        Player.instance.Reload.interactable = false;
    }

    void Aparecer()
    {
        Player.instance.butRock.interactable = true;
        Player.instance.butPaper.interactable = true;
        Player.instance.butScissors.interactable = true;
        Player.instance.butStr.interactable = true;
        Player.instance.Reload.interactable = true;
    }
    

   
}
