using UnityEngine;

public class Move : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         if(Input.GetKey(KeyCode.E))
        {
             this.transform.position += new Vector3(0,0,5) * Time.deltaTime*5f;
        }
    }
}
