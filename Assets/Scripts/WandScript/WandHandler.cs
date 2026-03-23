using UnityEngine;
using UnityEngine.InputSystem;

public class WandHandler : MonoBehaviour
{
    [Header("Weapons")]
    public WandBase[] weapons; 

    private int currentWeaponIndex = 0;
    private WandBase currentWeapon;

    void Start()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
            {
                weapons[i].gameObject.SetActive(i == currentWeaponIndex);
            }
        }

        if (weapons.Length > 0 && weapons[0] != null)
        {
            currentWeapon = weapons[0];
        }
    }

    void Update()
    {
        HandleWeaponSwitch();
    }

    private void HandleWeaponSwitch()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SwitchWeapon(0);
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SwitchWeapon(1);
        }

        float scroll = Mouse.current.scroll.y.ReadValue();
        if (scroll > 0)
        {
            SwitchToNextWeapon();
        }
        else if (scroll < 0)
        {
            SwitchToPreviousWeapon();
        }
    }

    public void SwitchWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length || weapons[index] == null)
        {
            Debug.LogWarning($"Arme à l'index {index} n'existe pas!");
            return;
        }

        if (index == currentWeaponIndex)
            return;

        if (currentWeapon != null)
        {
            currentWeapon.gameObject.SetActive(false);
        }

        currentWeaponIndex = index;
        currentWeapon = weapons[currentWeaponIndex];
        currentWeapon.gameObject.SetActive(true);

        Debug.Log($"Arme changée : {currentWeapon.weaponData.weaponName}");
    }

    public void SwitchToNextWeapon()
    {
        int nextIndex = (currentWeaponIndex + 1) % weapons.Length;
        SwitchWeapon(nextIndex);
    }

    public void SwitchToPreviousWeapon()
    {
        int prevIndex = currentWeaponIndex - 1;
        if (prevIndex < 0)
            prevIndex = weapons.Length - 1;
        SwitchWeapon(prevIndex);
    }

    public WandBase GetCurrentWeapon()
    {
        return currentWeapon;
    }
}
