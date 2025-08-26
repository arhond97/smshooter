using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pistol : MonoBehaviour
{

    [SerializeField]
    private Text pickUpText;
    private bool pickUpAllowed;
    Weapon weapon;


    // Use this for initialization
    private void Start()
    {
        weapon = gameObject.GetComponent<Weapon>();
        pickUpText.gameObject.SetActive(false);
        
    }

    // Update is called once per frame
    private void Update()
    {
        if (pickUpAllowed && Input.GetKeyDown(KeyCode.E))
            PickUp();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Equals("Player"))
        {
            pickUpText.gameObject.SetActive(true);
            pickUpAllowed = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.name.Equals("Player"))
        {
            pickUpText.gameObject.SetActive(false);
            pickUpAllowed = false;
        }
    }
    private void AddWeaponToPlayer()
    {
        Shooting.weapon = weapon;
        //Debug.Log(weapon);
        //Debug.Log(Shooting.weapon);
    }
    private void PickUp()
    {
        AddWeaponToPlayer();
        Destroy(gameObject);
        Debug.Log(weapon);
        Debug.Log(Shooting.weapon);
    }

}
