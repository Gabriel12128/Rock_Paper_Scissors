using UnityEngine;
using UnityEngine.UI;

public class Cpu : MonoBehaviour
{
    
    private SpriteRenderer spr;
    public GameObject Rock;
    public GameObject Paper;
    public GameObject Scissors;
    public int player;
    public int decision;
    public bool Game;
    private int pointP , pointC;
    public static Cpu instance; 
    void Start()
    {
        decision = Random.Range(1, 4);
        spr = GetComponent<SpriteRenderer>();
        
        instance = this;
        
    }

    
    void Update()
    {
        if(Game)
        {
            Decision(decision);
            teste(decision, player);
        }
       
    }

    void Decision(int decision)
    {
        

       switch(decision)
        {
            case 1: 
                spr.enabled = false;
                Rock.SetActive(true);
                break;

            case 2: 
                spr.enabled = false;
                Paper.SetActive(true);  
                break;

            case 3: 
                spr.enabled = false;
                Scissors.SetActive(true);
                break;

        }

        
    }

     void teste(int C, int P)
    {
        // cpu
       if(C == 1 && P ==  3)
        {
            Debug.Log("Cpu");
            GameController.scorec += 1;
            Game = false;
        }
         if(P == 1 && C ==  3)
        {
            Debug.Log("Player");
            GameController.score += 1;
            Game = false;
        }
        ////////////////////////
        if(C == 2 && P ==  1)
        {
            Debug.Log("Cpu");
            GameController.scorec += 1;
            Game = false;
        }
         if(P == 2 && C ==  1)
        {
             Debug.Log("Player");
             GameController.score += 1;
             Game = false;
        }
        /////////////////////////
        if(C == 3 && P ==  2)
        {
            Debug.Log("Cpu");
            GameController.scorec += 1;
            Game = false;
        }
         if(P == 3 && C ==  2)
        {
             Debug.Log("Player");
             GameController.score += 1;
             Game = false;
        }

        if(C == 1 && P ==  1 || C == 2 && P ==  2 || C == 3 && P ==  3)
        {
            Debug.Log("Embate");
        }
    }
    
    
}
