using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class Player : MonoBehaviour
{
    // Start is called before the first frame update
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    Vector2 movement;
    [SerializeField] Image img;
    public int health = 3;
    public Text HealthDisplay;
    public Text YouDied;
    public GameObject heart3;
    public GameObject heart2;
    public GameObject heart1;
    int iterator = 0;


    public float Range = 1;

    void Start()
    {
        YouDied.gameObject.SetActive(false);
        rb = gameObject.GetComponent<Rigidbody2D>();
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        HealthDisplay.text = "Health: " + health;

        if(health == 2 && iterator == 0)
        {
            heart3.GetComponent<Animator>().Play("heartBroken");
            iterator = 1;
        }
        if(health == 1 && iterator == 1)
        {
            heart2.GetComponent<Animator>().Play("heartBroken");
            iterator = 2;
        }
        if(health == 0 && iterator == 2)
        {
            heart1.GetComponent<Animator>().Play("heartBroken");
            iterator = 3;
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        if(health<=0)
        {
            YouDied.gameObject.SetActive(true);
            gameObject.SetActive(false);
            FindObjectOfType<GameManager>().EndGame();
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.tag.Equals("Granade"))
        {
            var hitColliders = Physics2D.OverlapCircleAll(transform.position, Range);
            foreach (var hitCollider in hitColliders)
            {
                var player = hitCollider.GetComponent<Player>();
                if (player)
                {
                    var closestPoint = hitCollider.ClosestPoint(transform.position);
                    var distance = Vector3.Distance(closestPoint, transform.position);

                    //var damagePercent = Mathf.InverseLerp(Range, 0, distance);
                    player.health--;
                    SoundManager.PlaySound(SoundManager.Sound.PlayerHit);
                }

            }

            gameObject.GetComponent<Animator>().enabled = true;
            //Destroy(col.gameObject);

            SoundManager.PlaySound(SoundManager.Sound.BarrelBoom);

            //Destroy(gameObject, 0.75f);




        }
        else
        {
            if (col.gameObject.tag.Equals("Granade"))
            {
                gameObject.GetComponent<Animator>().enabled = true;
                Destroy(col.gameObject);
                Destroy(gameObject, 1f);

                SoundManager.PlaySound(SoundManager.Sound.BarrelBoom);
            }
        }


    }

    private void LateUpdate()
    {
        img.transform.position = Input.mousePosition;
    }

    void CursorStuff()
    { 
    
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        Vector3 difference = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;

        difference.Normalize();

        float rotationZ = Mathf.Atan2(difference.y, difference.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f, 0f, rotationZ+90);


        if (gameObject.transform.eulerAngles.y == 0)
        {
            transform.localRotation = Quaternion.Euler(180, 0, -rotationZ+90);
        }

        else if (gameObject.transform.eulerAngles.y == 180)
        {

            transform.localRotation = Quaternion.Euler(180, 180, -rotationZ+90);
        }
    }

}

