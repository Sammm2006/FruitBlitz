using UnityEngine;

public class DestroyItSelf : MonoBehaviour
{
    public int timeToDestroy = 5;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, timeToDestroy);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
