using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class WeaponFPS : MonoBehaviour
{
    private enum WeaponFiringMode { RaycastWeapon, ProyectileWeapon }

    [Header("InputAction")]
    [SerializeField] private InputActionReference shoot;
    [SerializeField] private InputActionReference reload;
    [SerializeField] private InputActionReference switchFireMode;

    [Header("Camera")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask impactLayer;
    [SerializeField] private WeaponFiringMode weaponFiringMode = WeaponFiringMode.RaycastWeapon;
    [SerializeField] private ProjectileFPS prefabProyectile;

    [Header("Ammo")]
    [SerializeField] private float weaponRange = 100f;
    [SerializeField] private int magazineSize = 10;
    [SerializeField] private int ammoInMyInventory = 20;
    [SerializeField] private float reloadTime = 1.5f;

    private int currentAmmo;
    private bool reloading;
    private Collider playerCollider;

    public bool IsReloading => reloading;
    public int CurrentAmmo => currentAmmo;
    public int MagazineSize => magazineSize;
    public int AmmoInMyInventory => ammoInMyInventory;
    public int TotalAmmo => currentAmmo + ammoInMyInventory;

    private void Awake()
    {
        currentAmmo = magazineSize;
        playerCollider = GetComponentInParent<Collider>();
        if (playerCamera == null) playerCamera = Camera.main;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (switchFireMode != null && switchFireMode.action.WasPressedThisFrame())
        {
            weaponFiringMode = weaponFiringMode == WeaponFiringMode.RaycastWeapon
                ? WeaponFiringMode.ProyectileWeapon
                : WeaponFiringMode.RaycastWeapon;
        }

        if (reload != null && reload.action.WasPressedThisFrame() && !reloading && currentAmmo < magazineSize && ammoInMyInventory > 0)
        {
            StartCoroutine(ReloadCoroutine());
        }

        if (shoot != null && shoot.action.WasPressedThisFrame() && !reloading)
        {
            Shoot();
        }
    }

    private void OnEnable()
    {
        if (shoot != null) shoot.action.Enable();
        if (reload != null) reload.action.Enable();
        if (switchFireMode != null) switchFireMode.action.Enable();
    }

    private void OnDisable()
    {
        if (shoot != null) shoot.action.Disable();
        if (reload != null) reload.action.Disable();
        if (switchFireMode != null) switchFireMode.action.Disable();
    }

    private void Shoot()
    {
        if (currentAmmo <= 0)
        {
            return;
        }

        currentAmmo--;

        if (weaponFiringMode == WeaponFiringMode.RaycastWeapon)
        {
            ShootRaycast();
        }
        else
        {
            ShootProjectile();
        }
    }

    private void ShootRaycast()
    {
        Ray centerRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        bool hasImpact = Physics.Raycast(centerRay, out RaycastHit impact, weaponRange, impactLayer, QueryTriggerInteraction.Ignore);

        if (!hasImpact) return;

        TargetFPS target = impact.collider.GetComponentInParent<TargetFPS>();
        if (target != null)
        {
            target.RegisterHit();
        }
    }

    private void ShootProjectile()
    {
        if (prefabProyectile == null || firePoint == null) return;

        Ray centerRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint = Physics.Raycast(centerRay, out RaycastHit hit, weaponRange, impactLayer, QueryTriggerInteraction.Ignore)
            ? hit.point
            : centerRay.GetPoint(weaponRange);

        Vector3 shootDirection = (targetPoint - firePoint.position).normalized;
        ProjectileFPS projectile = Instantiate(prefabProyectile, firePoint.position, Quaternion.LookRotation(shootDirection));

        if (playerCollider != null && projectile.TryGetComponent(out Collider projectileCollider))
        {
            Physics.IgnoreCollision(playerCollider, projectileCollider);
        }
    }

    private IEnumerator ReloadCoroutine()
    {
        reloading = true;
        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = magazineSize - currentAmmo;
        int ammoToReload = Mathf.Min(ammoNeeded, ammoInMyInventory);

        currentAmmo += ammoToReload;
        ammoInMyInventory -= ammoToReload;

        reloading = false;
    }
}