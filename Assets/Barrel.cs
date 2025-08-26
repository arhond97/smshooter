using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Barrel : MonoBehaviour
{
    public float Damage = 1;
    public float Range = 1;
    public bool isBroken3 = false;
    public bool isBroken2 = false;

   // private Animator anim;

    // Start is called before the first frame update
    void Start()
    {


        gameObject.GetComponent<Animator>().enabled = false;

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if(Range > 0 && col.gameObject.tag.Equals("Bullet"))
        {
           var hitColliders =  Physics2D.OverlapCircleAll(transform.position, Range);
            foreach (var hitCollider in hitColliders)
            {
                var enemy = hitCollider.GetComponent<Enemy>();
                if (enemy)
                {
                    var closestPoint = hitCollider.ClosestPoint(transform.position);
                    var distance = Vector3.Distance(closestPoint, transform.position);

                    //var damagePercent = Mathf.InverseLerp(Range, 0, distance);
                    enemy.enemyHealth --;
                    SoundManager.PlaySound(SoundManager.Sound.EnemyHit);
                }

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
            gameObject.GetComponent<CircleCollider2D>().enabled = false;
            gameObject.GetComponent<Animator>().enabled = true;
            Destroy(col.gameObject);

            SoundManager.PlaySound(SoundManager.Sound.BarrelBoom);

            Destroy(gameObject, 0.75f);

        }
        else
        {
            if (col.gameObject.tag.Equals("Bullet"))
            {
                gameObject.GetComponent<CircleCollider2D>().enabled = false;
                gameObject.GetComponent<Animator>().enabled = true;
                Destroy(col.gameObject);
                Destroy(gameObject, 1f);

                SoundManager.PlaySound(SoundManager.Sound.BarrelBoom);
            }
        }
        
    }
}
