using UnityEngine;

[System.Serializable]
public class PowerUpSettings
{
    public string powerUpName;
    public RuntimeAnimatorController controller;
    public Vector2 colliderSize;
    public Vector2 colliderOffset;
    public float gravityScale = 1f;
}

public class PowerUpManager : MonoBehaviour
{
   public Animator animator;
    public BoxCollider2D playerCollider;
    public PowerUpSettings[] powerUps;
    public string currentPowerUpName = "Original";
    public int currentPowerUp = 0;
    public Rigidbody2D rb;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangePowerUp(0);
            Debug.Log("original key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ChangePowerUp(1);
            Debug.Log("erase key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ChangePowerUp(2);
            Debug.Log("float key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            ChangePowerUp(3);
            Debug.Log("cut key pressed");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            ChangePowerUp(4);
            Debug.Log("small key pressed");
        }

    }
    public void ChangePowerUp(int index)
    {

        if (index >= 0 && index < powerUps.Length)
        {
            if (powerUps[index] != null && powerUps[index].controller != null)
                
            {
                currentPowerUp = index;
                currentPowerUpName = powerUps[index].powerUpName;

                animator.runtimeAnimatorController = powerUps[index].controller;
                    

                playerCollider.size = powerUps[index].colliderSize;
                   

                playerCollider.offset = powerUps[index].colliderOffset;

                rb.gravityScale = powerUps[index].gravityScale;

                animator.Play("Transform", 0, 0f);
                    
            }
        }

    }

}
