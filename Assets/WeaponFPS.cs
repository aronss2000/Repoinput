using UnityEngine;
using System.Collections;
using Unity.Engine.InputSystem;
using System;

public class WeaponFPS : MonoBehaviour
{ 
    private enum WeaponFiringMode { RaycastWeapon, ProjectileWeapon }
    

    [SerializeField] InputActionReference shoot;
    [SerializeField] InputActionReference reload;
    [SerializeField] InputActionReference switchWeapon1;
    [SerializeField] InputActionReference switchWeapon2
     
    [SerializeField] WeaponFiringMode weaponFiringMode = WeaponFiringMode.RaycastWeapon;
    [SerializeField] LayerMask impactLayer;

    [Header("Ammo")]
    [SerializeField,Range(25f,100f)] float WeaponRange;
    [SerializeField,Range(1f,60f)] int magazineSize;
    [SerializeField, Range(1f,6f)] int ammoInInventory;
    [SerializeField] float reloadTime;

    int currenrAmmo;
    bool isReloading;

    private void Awake()
    {
        currentAmmo = magazineSize;
        ShowWeaponFiringMode();
    }

    private void ShowWeaponFiringMode()
    {
        Debug.Log($"¨{weaponFiringModeFiringMode | Magazine  }")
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
        
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
