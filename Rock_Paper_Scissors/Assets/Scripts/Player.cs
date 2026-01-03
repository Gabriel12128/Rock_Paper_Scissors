using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static Player instance;

    public Button Reload;
    public Button butStr;
    public Button butRock;
    public Button butPaper;
    public Button butScissors;
    private SpriteRenderer spr;
    public GameObject rock;
    public GameObject paper;
    public GameObject scissors;
    void Start()
    {
        instance = this;
        spr = GetComponent<SpriteRenderer>();
    }

    public void Rock()
    {
        butStr.interactable = true;
        Cpu.instance.player = 1;
        spr.enabled = false;
        rock.SetActive(true);
        paper.SetActive(false);
        scissors.SetActive(false);
    }

    public void Paper()
    {
        butStr.interactable = true;
        Cpu.instance.player = 2;
        spr.enabled = false;
        paper.SetActive(true);
        rock.SetActive(false);
        scissors.SetActive(false);
    }

    public void Scissors()
    {
        butStr.interactable = true;
        Cpu.instance.player = 3;
        spr.enabled = false;
        scissors.SetActive(true);
        paper.SetActive(false);
        rock.SetActive(false);
    }
    public void activeGame()
    {
        butRock.interactable = false;
        butPaper.interactable = false;
        butScissors.interactable = false;
        butStr.interactable = false;
        Cpu.instance.Game = true;
    }
}
