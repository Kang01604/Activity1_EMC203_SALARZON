
using UnityEngine;
public class FinishZone : MonoBehaviour
{
    [Header("Settings")]
    public float winRadius = 1.0f;
    public GameObject winUIPanel; 


    private Transform playerTransform;
    private bool hasWon = false;


    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }


    void Update()
    {
        if (playerTransform == null || hasWon) return;


        float distance = Vector2.Distance(transform.position, playerTransform.position);


        if (distance < winRadius)
        {
            WinGame();
        }
    }


    void WinGame()
    {
        hasWon = true;
        Debug.Log("You Win!");
        
        if (winUIPanel != null)
        {
            winUIPanel.SetActive(true);
        }
        
        PlayerMovement pm = playerTransform.GetComponent<PlayerMovement>();
        if(pm != null) pm.enabled = false;
    }
}
