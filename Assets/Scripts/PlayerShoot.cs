using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerShoot : MonoBehaviour
{
    [Header("Weapon Stats")]
    public float damage = 25f;
    public float range = 100f;
    
    [Header("Ammo & Reloading")]
    public int maxAmmoInClip = 30;
    public int currentAmmoInClip;
    public int totalAmmoReserve = 90;
    public float reloadTime = 2f;
    private bool isReloading = false;

    [Header("References")]
    public Transform playerCamera;
    public TextMeshProUGUI ammoText;

    void Start()
    {
        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }

        currentAmmoInClip = maxAmmoInClip;
        UpdateAmmoUI();
    }

    void Update()
    {
        if (isReloading) return;

        // Recargar si nos quedamos sin balas o si presionamos R manualmente
        if (currentAmmoInClip <= 0 || (Input.GetKeyDown(KeyCode.R) && currentAmmoInClip < maxAmmoInClip && totalAmmoReserve > 0))
        {
            StartCoroutine(Reload());
            return;
        }

        // Usa el Input Clásico ("Fire1" suele ser el clic izquierdo del ratón)
        if (Input.GetButtonDown("Fire1") && currentAmmoInClip > 0)
        {
            Shoot();
        }
    }

    IEnumerator Reload()
    {
        if (totalAmmoReserve <= 0) yield break;

        isReloading = true;
        Debug.Log("Recargando...");
        if (ammoText != null) ammoText.text = "Recargando...";

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = maxAmmoInClip - currentAmmoInClip;
        int ammoToReload = Mathf.Min(ammoNeeded, totalAmmoReserve);

        currentAmmoInClip += ammoToReload;
        totalAmmoReserve -= ammoToReload;

        isReloading = false;
        UpdateAmmoUI();
    }

    void Shoot()
    {
        currentAmmoInClip--;
        UpdateAmmoUI();

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, range))
        {
            Debug.Log("Le diste a: " + hit.transform.name);

            ZombieHealth target = hit.transform.GetComponent<ZombieHealth>();
            if (target != null)
            {
                target.TakeDamage((int)damage);
            }
        }
    }

    void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = currentAmmoInClip + " / " + totalAmmoReserve;
        }
    }
}
