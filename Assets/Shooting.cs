using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Shooting : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    //SpriteRenderer spriteRenderer = new SpriteRenderer();

    //Sprite sprite;
    float bulletVelocity = 1000;
    public static Weapon weapon;
    public float fireRate = 1.0f;
    private float lastShot = 0.0f;
    [SerializeField] float angle;
    [SerializeField] Text ammoText;
    [SerializeField] Text magazinesText;
    [SerializeField] SpriteRenderer viewfinder;
    public bool isCollision = false;
    GameObject bullet;
    SpriteRenderer weaponSprite;
    Vector2 offset;
    Vector2 size;
    float oldX;
    void Start()
    {
        
        weapon = gameObject.GetComponent<Weapon>();

        ShowAmmoChanges();
        weaponSprite = gameObject.GetComponent<SpriteRenderer>();
        oldX = weaponSprite.sprite.texture.width / weaponSprite.sprite.pixelsPerUnit;
        offset = gameObject.GetComponent<BoxCollider2D>().offset;
        size = gameObject.GetComponent<BoxCollider2D>().size;

    }



    private void OnTriggerEnter2D(Collider2D collision)
    {

        isCollision = true;
        if (isCollision == true) weapon.CanShoot = false;
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {

        isCollision = false;
        if(isCollision == false) weapon.CanShoot = true;
        

    }

    void ShowAmmoChanges()
    {
        ammoText.text = weapon.BulletsInCurrentMagazine.ToString();
        magazinesText.text = weapon.Magazines.ToString();
    }

    void Update()
    {
        //Debug.Log("isCollision "+isCollision);
        gameObject.GetComponent<BoxCollider2D>().

        gameObject.GetComponent<BoxCollider2D>().size = new Vector2(weaponSprite.sprite.texture.width / weaponSprite.sprite.pixelsPerUnit, size.y);

        //gameObject.GetComponent<BoxCollider2D>().size = new Vector2(oldX, size.y);

        gameObject.GetComponent<BoxCollider2D>().offset = new Vector2(offset.x-(oldX - weaponSprite.sprite.texture.width / weaponSprite.sprite.pixelsPerUnit) /2, offset.y);
        //  weapon.GetComponent<BoxCollider2D>().size = new Vector2(weaponSprite.sprite.texture.width / weaponSprite.sprite.pixelsPerUnit, weapon.GetComponent<BoxCollider2D>().size.y);
        //Debug.Log("size: "+ gameObject.GetComponent<BoxCollider2D>().size.x + " offset: "+ gameObject.GetComponent<BoxCollider2D>().offset.x);
        if (Input.GetMouseButton(0))
        {
            //if (weapon != null)
            //{ 
                if (!(weapon.Magazines == 0 && weapon.BulletsInCurrentMagazine == 0)) Shoot(); 
            //}
            //else
            //{
               // Debug.Log("Jestem zerem!");
            //}
        } 
            gameObject.GetComponent<SpriteRenderer>().sprite = weapon.Image;
            ammoText.text = weapon.BulletsInCurrentMagazine.ToString();
            magazinesText.text = weapon.Magazines.ToString();



    }

    void Shoot()
    {

       
        if (Time.time > weapon.FireRateInSecs + lastShot)
        {

            if (weapon.CanShoot == true)
            { 
                weapon.Shoot();
                CreatePrefab();
            } 
            lastShot = Time.time;
        }
            

    }
    void ShotgunShooting()
    {
        Vector2 direction = (Vector2)((viewfinder.transform.position - transform.position));
        direction.Normalize();
        Vector2 direction2 = (Vector2)((viewfinder.transform.position - transform.position));
        direction2.y += 3;
        direction2.Normalize();
        Vector2 direction3 = (Vector2)((viewfinder.transform.position - transform.position));
        direction3.y += -3;
        direction3.Normalize();

        bullet = Instantiate(bulletPrefab, gameObject.transform);
        bullet.transform.SetParent(null);
        bullet.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        Vector3 gunEnd = new Vector3(bullet.transform.position.x + (direction.x * weaponSprite.sprite.texture.width / weaponSprite.sprite.pixelsPerUnit), bullet.transform.position.y + (direction.y * weaponSprite.sprite.texture.width / weaponSprite.sprite.pixelsPerUnit), gameObject.transform.position.z);
        bullet.transform.position = gunEnd;
        bulletVelocity = (gameObject.transform.localScale.x > 0 && bulletVelocity > 0) || (gameObject.transform.localScale.x < 0 && bulletVelocity < 0) ? bulletVelocity : -bulletVelocity;
        bullet.GetComponent<Rigidbody2D>().AddForce(new Vector2(direction.x * bulletVelocity, direction.y * bulletVelocity), ForceMode2D.Force);

        bullet = Instantiate(bulletPrefab, gameObject.transform);
        bullet.transform.SetParent(null);
        bullet.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);    
        bullet.transform.position = gunEnd;
        bulletVelocity = (gameObject.transform.localScale.x > 0 && bulletVelocity > 0) || (gameObject.transform.localScale.x < 0 && bulletVelocity < 0) ? bulletVelocity : -bulletVelocity;
        bullet.GetComponent<Rigidbody2D>().AddForce(new Vector2(direction2.x * bulletVelocity, direction2.y * bulletVelocity), ForceMode2D.Force);

        bullet = Instantiate(bulletPrefab, gameObject.transform);
        bullet.transform.SetParent(null);
        bullet.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        bullet.transform.position = gunEnd;
        bulletVelocity = (gameObject.transform.localScale.x > 0 && bulletVelocity > 0) || (gameObject.transform.localScale.x < 0 && bulletVelocity < 0) ? bulletVelocity : -bulletVelocity;
        bullet.GetComponent<Rigidbody2D>().AddForce(new Vector2(direction3.x * bulletVelocity, direction3.y * bulletVelocity), ForceMode2D.Force);

        SoundManager.PlaySound(SoundManager.Sound.GunShot);

        Destroy(bullet, 3);
    }
    void CreatePrefab()
    {
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = (Vector2)((worldMousePos - transform.position));
        direction = (Vector2)(( viewfinder.transform.position - transform.position));
        direction.Normalize();
        if(weapon.typeOfWeapon!= TypesOfWeapon.Shotgun)
        {
            bullet = Instantiate(bulletPrefab, gameObject.transform);
            bullet.transform.SetParent(null);
            bullet.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            Vector3 gunEnd = new Vector3(bullet.transform.position.x + (direction.x * (weaponSprite.sprite.texture.width - weaponSprite.sprite.pivot.x) / weaponSprite.sprite.pixelsPerUnit), bullet.transform.position.y + (direction.y * (weaponSprite.sprite.texture.width - weaponSprite.sprite.pivot.x) / weaponSprite.sprite.pixelsPerUnit), gameObject.transform.position.z);
            bullet.transform.position = gunEnd;
            bulletVelocity = (gameObject.transform.localScale.x > 0 && bulletVelocity > 0) || (gameObject.transform.localScale.x < 0 && bulletVelocity < 0) ? bulletVelocity : -bulletVelocity;
            bullet.GetComponent<Rigidbody2D>().AddForce(new Vector2(direction.x * bulletVelocity, direction.y * bulletVelocity), ForceMode2D.Force);

            SoundManager.PlaySound(SoundManager.Sound.GunShot);
            Destroy(bullet, 3);

        }
        else
        {
            ShotgunShooting();
        }
        

        //weaponSprite.sprite.texture.
        ;
        
        
        
        

        /*
        GameObject bullet = Instantiate(bulletPrefab, gameObject.transform);
        bullet.transform.SetParent(null);
        bullet.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        bulletVelocity = (gameObject.transform.localScale.x > 0 && bulletVelocity > 0) || (gameObject.transform.localScale.x < 0 && bulletVelocity < 0) ? bulletVelocity : -bulletVelocity;
        bullet.GetComponent<Rigidbody2D>().AddForce(new Vector2(bulletVelocity, 0), ForceMode2D.Force);
        Destroy(bullet, 3f);
        */
    }
}
