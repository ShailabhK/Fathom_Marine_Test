using System.Collections.Generic;
using UnityEngine;

public class ManifoldParts : MonoBehaviour
{

    public GameObject manifoldBody;
    //public GameObject arrowIndicator;

    

  public Vector3 startPosition;

[SerializeField]
    Transform AttachPointPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = this.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   

    public void LerpManifoldBody(Vector3 targetPosition, float lerpSpeed)
    {
        manifoldBody.transform.position = Vector3.Lerp(manifoldBody.transform.position, targetPosition, lerpSpeed * Time.deltaTime);
    }
}
