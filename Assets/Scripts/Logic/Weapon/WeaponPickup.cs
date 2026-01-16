using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    public E_WeaponType weaponType = E_WeaponType.Katana;
    public bool disableOnPickup = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        WeaponStateManager weaponState = other.GetComponentInParent<WeaponStateManager>();
        if (weaponState == null)
            return;

        if (weaponType == E_WeaponType.Katana)
            weaponState.AcquireLightWeapon();
        else if (weaponType == E_WeaponType.GreatSword)
            weaponState.AcquireHeavyWeapon();

        if (disableOnPickup)
            gameObject.SetActive(false);
    }
}
