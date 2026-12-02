using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class WeaponFPS : MonoBehaviour
{
    [SerializeField] Transform cameraOrientation;
    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }
    [Header("InputActions")]
    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference reload;
    [SerializeField] InputActionReference switchWeapon1;
    [SerializeField] InputActionReference switchWeapon2;

    [Header("Firing Mode")]


    [Header("Ammo")]
    [SerializeField] LayerMask impactLayer;
    [SerializeField] float weaponRange;
    [SerializeField] int maganizeSize;
    [SerializeField] int ammoInInventory;
    [SerializeField] float reLoadTime;

    
    int currentAmmo;
    bool isReloading;
    
    private void Awake()
    {
        currentAmmo = maganizeSize;
        ShowWeaponFiringMode();
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"{weaponFiringMode} / magazin {currentAmmo}/{magazineSize}" + $" in inventory {ammoInInventory}");

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnEnable()
    {
        shoot.action.Enable();
        reload.action.Enable();
        switchWeapon1.action.Enable();
        switchWeapon2.action.Enable();
    }

    private void OnDisable()
    {
        shoot.action.Disable();
        reload.action.Disable();
        switchWeapon1.action.Disable();
        switchWeapon2.action.Disable();
    }

    private void Shoot()
    { 
        if (currentAmmo == 0)
        {
            Debug.Log("El Cargador esta vacío");
            return;
        }
        currentAmmo--;

        if (weaponFiringMode == WeaponFiringMode.RaycastWeapon)
        {
            ShootRaycast();
        }
        else 
        {
            Instantiate/prefabProjectile, cameraOrientation.position, cameraOrientation.rotation);
        }
    }

    private void shootRaycast()
    {

    }



}

