using UnityEngine;

public class HandleScript : MonoBehaviour
{
   
    [SerializeField]
    HingeJoint hinge;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if( transform.localEulerAngles.z > 180)
        {
           hinge.limits = new JointLimits { min = 0, max = 180 };
        }
        if( transform.localEulerAngles.z < 0)
        {
            hinge.limits = new JointLimits { min =-180, max = 0};
        }
    }
}
