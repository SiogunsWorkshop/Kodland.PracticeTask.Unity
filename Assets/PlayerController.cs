using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private Transform rifleStart;
    [SerializeField] private Text HpText;
    [SerializeField] private CharacterController characterController;
    
    [SerializeField] private GameObject GameOver;
    [SerializeField] private GameObject Victory;
    
    [SerializeField] private int maxHealth = 100;
    private float health;
    
    void Start()
    {
        ChangeHealth(maxHealth);
    }

    public void ChangeHealth(int hp)
    {
        health += hp;
        if (health > 100)
        {
            health = 100;
        }
        else if (health <= 0)
        {
            Lost();
        }
        HpText.text = health.ToString();
    }

    public void Win()
    {
        Victory.SetActive(true);
        Destroy(GetComponent<PlayerLook>());
        Cursor.lockState = CursorLockMode.None;
    }

    public void Lost()
    {
        GameOver.SetActive(true);
        Destroy(GetComponent<PlayerLook>());
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GameObject buf = Instantiate(bullet);
            buf.transform.position = rifleStart.position;
            buf.GetComponent<Bullet>().setDirection(rifleStart.forward);
            buf.transform.rotation = rifleStart.rotation;
        }
        
        if (Input.GetMouseButtonDown(1))
        {
            Collider[] tar = Physics.OverlapSphere(transform.position, 2);
            foreach (var item in tar)
            {
                if (item.tag == "Enemy")
                {
                    Destroy(item.gameObject);
                }
            }
        }
        
        HandleMovement(Input.GetKey(KeyCode.A), Input.GetKey(KeyCode.D), Input.GetKey(KeyCode.W), Input.GetKey(KeyCode.S));

        Collider[] targets = Physics.OverlapSphere(transform.position, 3);
        foreach (var item in targets)
        {
            if (item.tag == "Heal")
            {
                ChangeHealth(50);
                Destroy(item.gameObject);
            }
            if (item.tag == "Enemy")
            {
                Lost();
            }
        }
        
        // find objects with Enemy tag
        var enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0)
        {
            Win();
        }
    }
    
    private void HandleMovement(bool leftPressed, bool rightPressed, bool forwardPressed, bool backPressed)
    {
        Vector3 moveDirection = Vector3.zero;

        if (leftPressed)
        {
            moveDirection += -transform.right;
        }
        if (rightPressed)
        {
            moveDirection += transform.right;
        }
        if (forwardPressed)
        {
            moveDirection += transform.forward;
        }
        if (backPressed)
        {
            moveDirection += -transform.forward;
        }

        characterController.Move(moveDirection * Time.deltaTime * 5f);
    }
    
}
