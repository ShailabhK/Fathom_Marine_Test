using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System.Diagnostics;
public class GameManager : MonoBehaviour
{
    public static GameManager instance;



   public GameState currentGameState = GameState.Start;

     public static Dictionary<int, string> messages = new Dictionary<int, string>();

    public TMP_Text infoText;
     public int textCounter = 0;

     public int TextCounter
    {
        get { return textCounter; }
        set { textCounter = value; }
    }

     [Header("Swipe Settings")]
    public float minSwipeDistance = 100f;
    public float lerpSpeed = 3f;

    [Header("Direction")]
  

    private Vector2 swipeStart;

    public GameObject maleManifold;
    public Transform manifoldTargetPosition;



    public GameObject OpenFuelButton;
    public GameObject CloseFuelButton;
     public GameManager Instance
    {

        get
        {
            return instance;
        }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;

        }
    }    
    
    void Start()
    {
        messages.Add(0, "Welcome to Marine Coupling AR Training");
        messages.Add(1, "Scan the floor to detect a flat surface and tap to place the Coupling Structure");
        messages.Add(2, "The direction arrows shows direction in which the coupling manifold must be moved");
        messages.Add(3, "Swipe left to move the male manifold into the tank");
        messages.Add(4, "Swipe left again to attach the female manifold to the back of the female manifold");
        messages.Add(5, "Swipe Up to rotate the locking ring clockwise to lock the manifolds together");
        messages.Add(7, "Press the open fuel flow button to open the fuel flow valve");
        messages.Add(8, "Mission Accomplished! You have successfully made the manifold operational");
        messages.Add(9, "Press the Close fuel flow button to close the fuel flow valve");
        messages.Add(10, "Swipe down to rotate the locking ring counter clockwise to unlock the manifolds");
        messages.Add(11, "Swipe right to detach the female manifold from the male manifold");
        messages.Add(12, "Swipe right again to move the male manifold out of the tank");
        messages.Add(13, "Training Completed! You have successfully disassembled the coupling manifold and completed the training");
        SetTextMessage();
    }

    // Update is called once per frame
    void Update()
    {
       
       switch(TextCounter)
        {
           case 3:
                currentGameState = GameState.PushMaleManifold;
                break;
            case 4:
                currentGameState = GameState.PushFemaleManifold;
                break;
            case 5:
                currentGameState = GameState.RotateLockingRingClockwise;
                break;
            case 7:
                currentGameState = GameState.OpenFuelValve;
                OpenFuelButton.gameObject.SetActive(true);
                break;
            case 9:
                currentGameState = GameState.CloseFuelValve;
                CloseFuelButton.gameObject.SetActive(true);
                break;
            case 10:
                currentGameState = GameState.RotateLockingRingCounterClockwise; 
                break;
            case 11:
                currentGameState = GameState.DetachFemaleManifold;      
                break;
            case 12:
                currentGameState = GameState.DetachMaleManifold;      
                break;
            default:
                break;        

        }   
    }
  public void NextButtonPressed()
    {
       
        if (textCounter < messages.Count)
        {
            textCounter++;
            
            infoText.text = messages[textCounter];
        }



    }

    public void PrevButtonPressed()
    {
        
        if (textCounter > 0)
        {
            textCounter--;
            
            infoText.text = messages[textCounter];
        }

    }
       public void SetTextMessage()
    {
        infoText.text = messages[textCounter];
    }

  
public void ChangeToOpenFuel()
    {
        currentGameState = GameState.CloseFuelValve;
        OpenFuelButton.SetActive(false);
        textCounter++;
        SetTextMessage();
    }
    
public void ChangeToCloseFuel()
    {
        currentGameState = GameState.RotateLockingRingCounterClockwise;
        CloseFuelButton.SetActive(false);
        textCounter++;
        SetTextMessage();
    }
    
}



public enum GameState
{
    Start,
    PushMaleManifold,
    PushFemaleManifold,
    RotateLockingRingClockwise,
    OpenFuelValve,
    CloseFuelValve,
    RotateLockingRingCounterClockwise,
    DetachFemaleManifold,
    DetachMaleManifold,
    Completed
}