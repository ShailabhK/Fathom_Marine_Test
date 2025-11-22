using UnityEngine;

public class ArrowAnimation : MonoBehaviour
{

[SerializeField]
    float frequency = 1f;
    [SerializeField]
    float amplitude = 0.1f;

    public bool animateArrow = true;

    public ArrowDirection arrowDirection;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(animateArrow)
        AnimateArrowIndicator(arrowDirection);
    }

     public void AnimateArrowIndicator(ArrowDirection direction)
    {
       
        Vector3 pos = this.transform.position;
        if(direction == ArrowDirection.Up)
            pos.y = Mathf.Sin(Time.time * frequency) * amplitude;
        else if(direction == ArrowDirection.Left)
            pos.x = Mathf.Sin(Time.time * frequency) * amplitude;
        else if(direction == ArrowDirection.Right)
            pos.x = -Mathf.Sin(Time.time * frequency) * amplitude;    
        this.transform.position = pos;
    }
}
public enum ArrowDirection
{
    Left,
    Right,
    Up,
    Down
}