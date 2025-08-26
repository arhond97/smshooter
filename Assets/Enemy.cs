using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Enemy : MonoBehaviour
{
    private Player player;
    public int enemyHealth = 2;
    private static int enemyCounter = 0;
    public float speed;
    private Transform target;
    private float lastShot = 2f;

    public float Range = 1;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        enemyCounter += 1;
    }

    // Update is called once per frame
    void Update()
    {


        if (Vector2.Distance(transform.position, target.position) >= 1.75)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }

        if (enemyHealth <= 0)
        {
            Destroy(gameObject);
            enemyCounter -= 1;
            if (enemyCounter==0)
            {
                FindObjectOfType<GameManager>().CompleteLevel();
            }
        }
    }

    void OnCollisionEnter2D (Collision2D col)
    {
        if(col.gameObject.tag.Equals("Bullet"))
        {
            SoundManager.PlaySound(SoundManager.Sound.EnemyHit);
            enemyHealth -= 1;
            Destroy(col.gameObject);
        }
        if (col.gameObject.tag.Equals("Player"))
        {
            SoundManager.PlaySound(SoundManager.Sound.PlayerHit);
            player.health -= 1;

            Debug.Log(player.health);
        }

        if (col.gameObject.tag.Equals("Granade"))
        {
            var hitColliders = Physics2D.OverlapCircleAll(transform.position, Range);
            foreach (var hitCollider in hitColliders)
            {
                var enemy = hitCollider.GetComponent<Enemy>();
                if (enemy)
                {
                    var closestPoint = hitCollider.ClosestPoint(transform.position);
                    var distance = Vector3.Distance(closestPoint, transform.position);

                    //var damagePercent = Mathf.InverseLerp(Range, 0, distance);
                    enemyHealth -= 1;
                    SoundManager.PlaySound(SoundManager.Sound.EnemyHit);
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



    private void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.tag.Equals("Player"))
        {
            if (Time.time > 2f + lastShot)
            {
                SoundManager.PlaySound(SoundManager.Sound.PlayerHit);
                player.health -= 1;
                Debug.Log(player.health);

                lastShot = Time.time;
            }


        }
    }

    public void AfterDelay()
    {
        //SoundManager.PlaySound(SoundManager.Sound.PlayerHit);
        //player.health--;
        //Debug.Log(player.health);
    }

}

