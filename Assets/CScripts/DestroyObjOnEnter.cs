using UnityEngine;

public class DestroyObjOnEnter : MonoBehaviour
{
    UIManager uiManager;
    public bool noUI = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (noUI == true)
        {
            uiManager = GameObject.Find("UiManager").GetComponent<UIManager>();

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            other.gameObject.SetActive(false);
            uiManager.GameOver();

        }
            Destroy(other.gameObject);
    }
}
