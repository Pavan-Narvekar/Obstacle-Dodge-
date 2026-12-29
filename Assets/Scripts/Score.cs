using UnityEngine;

public class Score : MonoBehaviour
{
    int hits = 0;
    public void OnCollisionEnter(Collision other)
    {
        hits++;
        Debug.Log("Number of collisoions: "+ hits);
    }
}
