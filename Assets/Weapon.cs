using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon: MonoBehaviour
{
    [SerializeField] List<Sprite> sprites;

    private void Start()
    {
        CanShoot = true;
        BindTypeWithSprite();
        
    }

    

    public bool CanShoot { get; set; }
    public int BulletsInMagazines;
    public Sprite Image { get; set; }
    public int BulletsInCurrentMagazine;
    public float FireRateInSecs;
    public int Magazines;
    public void BindTypeWithSprite()
    {

        switch (typeOfWeapon)
        {
            
            case TypesOfWeapon.Pistol:
                Image = sprites[0];
                break;
            case TypesOfWeapon.Shotgun:
                Image = sprites[1];
                break;
            case TypesOfWeapon.MachineGun:
                Image = sprites[2];
                break;
        }
        
    }

    public void Shoot()
    {
        if (BulletsInCurrentMagazine > 0)
        {
            BulletsInCurrentMagazine--;

        }
        else Reload();

    }
    public TypesOfWeapon typeOfWeapon;
    
    public void Reload()
    {
        if (Magazines > 0)
        {
            BulletsInCurrentMagazine = BulletsInMagazines;
            Magazines--;
            
        }
        if (Magazines <= 0 && BulletsInCurrentMagazine <= 0)
            CanShoot = false;
    }
}
