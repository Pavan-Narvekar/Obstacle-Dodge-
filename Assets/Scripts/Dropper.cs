using UnityEngine;

public class Dropper : MonoBehaviour
{

    [SerializeField] float CountDown = 2f;
    void Start()
    {
        
    }

    void Update()
    {
        if (Time.time >= CountDown)
        {
            Debug.Log("Falling");
        }
    }
}
