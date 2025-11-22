using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ManifoldOperations : MonoBehaviour
{
    
     [Header("Swipe Settings")]
    public float minSwipeDistance = 25f;
    public float lerpSpeed = 3f;

    [Header("Direction")]
    public bool swipeRight = true; 
    public bool swipeLeft = true; 

    private Vector2 swipeStart;

    public GameObject mainManifoldObject;
    public Transform manifoldTargetPosition;
     public bool moveObject = false;
     public bool rotateObject = false;

     public GameState CurrentGameState= GameState.Start;

     public List<GameObject> couplingObjects = new List<GameObject>();

     public List<Transform> couplingTargetPositions = new List<Transform>();

     public List<GameObject> arrowIndicators = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         GameManager.instance.currentGameState = CurrentGameState;
         mainManifoldObject=couplingObjects[0];
         manifoldTargetPosition =couplingTargetPositions[0];
         arrowIndicators[0].SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {

         CurrentGameState = GameManager.instance.currentGameState;
        switch(CurrentGameState)
        {
            case GameState.PushMaleManifold:
                mainManifoldObject=couplingObjects[0];
                manifoldTargetPosition =couplingTargetPositions[0];
                break;
            case GameState.PushFemaleManifold:
                mainManifoldObject=couplingObjects[1];
                manifoldTargetPosition =couplingTargetPositions[1];
                SetArrowIndicatorsActive(1);
                break;
            case GameState.RotateLockingRingClockwise:
                mainManifoldObject=couplingObjects[2];
                //manifoldTargetPosition =couplingTargetPositions[2];
                SetArrowIndicatorsActive(2);
                break;
            case GameState.OpenFuelValve:
                SetArrowIndicatorsActive(3);
                break;
            case GameState.CloseFuelValve:
                arrowIndicators[3].SetActive(false);   
                break;   
            case GameState.RotateLockingRingCounterClockwise:
                mainManifoldObject=couplingObjects[2];
                //manifoldTargetPosition =couplingTargetPositions[2];
                break;
            case GameState.DetachFemaleManifold:
                mainManifoldObject=couplingObjects[1];
                manifoldTargetPosition.position =mainManifoldObject.GetComponent<ManifoldParts>().startPosition;
                SetArrowIndicatorsActive(4);
                break;
            case GameState.DetachMaleManifold:
                mainManifoldObject=couplingObjects[0];    
                manifoldTargetPosition.position =mainManifoldObject.GetComponent<ManifoldParts>().startPosition;
                SetArrowIndicatorsActive(5);
                break;    
            default:
                break;
        }
        
            if(moveObject)
            {
                MoveObjectLerp(mainManifoldObject,manifoldTargetPosition.position);
            }
            if(rotateObject && CurrentGameState == GameState.RotateLockingRingClockwise )
            {
                RotateObjectLerp(mainManifoldObject, Quaternion.Euler(90,0,0));
            }
            else if(rotateObject && CurrentGameState == GameState.RotateLockingRingCounterClockwise )
            {
                RotateObjectLerp(mainManifoldObject, Quaternion.Euler(0,0,0));
                
            }
        
      
         if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began)
            {
                swipeStart = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                Vector2 swipeEnd = touch.position;
                Vector2 swipe = swipeEnd - swipeStart;
                
                if (swipe.magnitude > minSwipeDistance)
                {
                    
                    if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                    {
                        if (swipe.x > 0)
                        {
                            moveObject = true;
                           // MoveObjectLerp(maleManifold,manifoldTargetPosition.position);
                        }
                        else if (swipe.x < 0 )
                        {
                            
                            moveObject = true;
                           // MoveObjectLerp(maleManifold,manifoldTargetPosition.position);
                        }
                    }
                    else if(Mathf.Abs(swipe.y) > Mathf.Abs(swipe.x))
                    {
                        if(swipe.y>0 && CurrentGameState == GameState.RotateLockingRingClockwise)
                        {
                            rotateObject = true;
                            //RotateObjectLerp(mainManifoldObject, Quaternion.Euler(0,90,0));
                        }
                        else if(swipe.y < 0 && CurrentGameState == GameState.RotateLockingRingCounterClockwise)
                        {
                            rotateObject = true;
                           // RotateObjectLerp(mainManifoldObject, Quaternion.Euler(0,0,0));
                        }
                    }
                }
            }
        
        }
    }
      public void MoveObjectLerp(GameObject obj, Vector3 targetPosition)
    {
        float distance = Vector3.Distance(obj.transform.position, targetPosition);
        if(distance<0.1f)
        {
           // GameManager.instance.TextCounter++;
           // GameManager.instance.SetTextMessage();
           // GameManager.instance.currentGameState++;
            moveObject = false;
        }
        obj.transform.position =  Vector3.Lerp(obj.transform.position, targetPosition, lerpSpeed * Time.deltaTime);
    }

    public void RotateObjectLerp(GameObject obj, Quaternion targetRotation)
    {

        float angle = Quaternion.Angle(obj.transform.rotation, targetRotation);

    
        if (angle < 0.5f)
        {
            obj.transform.rotation = targetRotation;

            rotateObject = false;
            return;
        }

        
        obj.transform.rotation = Quaternion.Slerp(obj.transform.rotation, targetRotation, lerpSpeed * Time.deltaTime);
    }

    public void SetArrowIndicatorsActive(int index)
    {
        for(int i=0; i<arrowIndicators.Count; i++)
        {
            if(i==index)
            {
                arrowIndicators[i].SetActive(true);
            }
            else
            {
                arrowIndicators[i].SetActive(false);
            }
        }
    }
}
