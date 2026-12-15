using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class CodeLevelInteractions : MonoBehaviour
{
    public Animator animator;
    public PlayerMovement playerMovement;
    public PowerUpManager powerUpManager;

    private bool isDead = false;

    public float restartDelay = 2f;
    public float cutDuration = 1f;
    private bool isCutting = false;
    public float lineTolerance = 0.05f;

    public float maxFallDistance = 1.3f;
    public float floatFallDistance = 2.5f;

    private float lastGroundedY;
    private float fallDistance;
    private bool wasGrounded = false;
    public bool isLongFall = false;



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Capital"))
        {
            PlayerDeath("Shock");
        }

        else if (collision.gameObject.CompareTag("erase") && powerUpManager.currentPowerUpName == "Erase")
    
        {
            EraseLine(collision.gameObject);            
        }

        else if (collision.gameObject.CompareTag("symbol") && powerUpManager.currentPowerUpName == "Cut" && !isCutting)
        {
            StartCoroutine(CutPlatform(collision.gameObject));
           
        }

        else if (collision.gameObject.CompareTag("spike"))
        {
            PlayerDeath("Shock");
        }

        else if (collision.gameObject.CompareTag("fire"))
        {
            if (powerUpManager.currentPowerUpName == "Fire")
            {
                RemoveFire(collision.gameObject);
            }

            else
            {
                PlayerDeath("Shock");
            }
                
        }

           }

    public void PlayerDeath(string deathAnimation)
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        Debug.Log("Player has died!");

        playerMovement.enabled = false;
        powerUpManager.enabled = false;

        animator.Play(deathAnimation);
        StartCoroutine(RestartLevel());
    }

    private IEnumerator RestartLevel()
    {
        yield return new WaitForSeconds(restartDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    private IEnumerator CutPlatform(GameObject platform)
    {
        isCutting = true;

        playerMovement.enabled = false;
        powerUpManager.enabled = false;

        animator.Play("Cutting");

        yield return new WaitForSeconds(cutDuration);

        if (!isDead)
        {
            RemovePlatform(platform);

            playerMovement.enabled = true;
            powerUpManager.enabled = true;
        }

        isCutting = false;
    }

    private void RemovePlatform(GameObject platform)
    {
        platform.GetComponent<BoxCollider2D>().enabled = false;

        foreach (Transform child in platform.transform)
        {
            if (child.CompareTag("symbolCover"))
            {
                child.gameObject.SetActive(true);
            }
        }
    }

    private void EraseLine(GameObject touchedPlatform)
    {
        float lineY = touchedPlatform.transform.position.y;

        GameObject[] erasePlatforms = GameObject.FindGameObjectsWithTag("erase");

        foreach (GameObject platform in erasePlatforms)
        {
            if (Mathf.Abs(platform.transform.position.y - lineY) <= lineTolerance)
            {
                RemovePlatform(platform);
            }
        }
    }

    private void RemoveFire(GameObject fire)
    {
        fire.SetActive(false);

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
        }

        float allowedFallDistance = maxFallDistance;

        if (powerUpManager.currentPowerUpName == "Float")
        {
            allowedFallDistance = floatFallDistance;
        }

        if (playerMovement.isGrounded)
        {
            if (!wasGrounded)
            {
                fallDistance = lastGroundedY - transform.position.y;

                Debug.Log("Landed! Fall Distance: " + fallDistance);

                if(isLongFall || fallDistance > allowedFallDistance)
                {
                    PlayerDeath("Splat");
                    return;
                }
            }

            lastGroundedY = transform.position.y;
            fallDistance = 0f;
            isLongFall = false;

        }
        else
        {
            fallDistance = lastGroundedY - transform.position.y;

            if(fallDistance > allowedFallDistance && !isLongFall)
            {
                isLongFall = true;
                Debug.Log("Dangerous fall detected!");
            }

            if (wasGrounded)
            {
                Debug.Log("Left platform at Y: " + lastGroundedY);
            }
        }

        wasGrounded = playerMovement.isGrounded;
    }
}
