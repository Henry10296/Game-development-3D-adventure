using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponStateManager : MonoBehaviour
{
    [Header("References")]
    public SwapWeapon swapWeapon;
    public WeaponUIController weaponUI;

    [Header("Input")]
    public KeyCode lightWeaponKey = KeyCode.Alpha1;
    public KeyCode heavyWeaponKey = KeyCode.Alpha2;
    public bool allowStow = true;
    public bool blockAttackDuringSwitch = true;
    public string attackActionName = "Attack";

    [Header("State")]
    public bool hasLightWeapon;
    public bool hasHeavyWeapon;
    public bool invertVisuals = false;
    public bool flipHandBack = false;
    [Tooltip("Avoid fighting SwapWeapon animation toggles after stow.")]
    public float stowSyncDelay = 0.2f;

    private E_WeaponType _equippedWeapon = E_WeaponType.Empty;
    private E_WeaponType _lastEquippedWeapon = E_WeaponType.Empty;
    private float _suppressVisualsUntil;
    private Coroutine _pendingSwitch;
    private InputAction _attackAction;
    private bool _attackWasEnabled;

    private void Awake()
    {
        if (swapWeapon == null)
            swapWeapon = GetComponent<SwapWeapon>();
        if (weaponUI == null)
            weaponUI = FindObjectOfType<WeaponUIController>();
        CacheAttackAction();
    }

    private void Start()
    {
        ApplyState();
    }

    private void OnEnable()
    {
        if (_attackAction == null)
            CacheAttackAction();
    }

    private void Update()
    {
        if (Input.GetKeyDown(lightWeaponKey))
            TryEquip(E_WeaponType.Katana);
        if (Input.GetKeyDown(heavyWeaponKey))
            TryEquip(E_WeaponType.GreatSword);
    }

    public void AcquireLightWeapon()
    {
        if (hasLightWeapon)
            return;
        hasLightWeapon = true;
        ApplyState();
    }

    public void AcquireHeavyWeapon()
    {
        if (hasHeavyWeapon)
            return;
        hasHeavyWeapon = true;
        ApplyState();
    }

    private void TryEquip(E_WeaponType weaponType)
    {
        if (!IsOwned(weaponType))
            return;

        if (_equippedWeapon == weaponType && allowStow)
        {
            SetEquipped(E_WeaponType.Empty);
            return;
        }

        if (_equippedWeapon != E_WeaponType.Empty && _equippedWeapon != weaponType)
        {
            StartDeferredSwitch(weaponType);
            return;
        }

        SetEquipped(weaponType);
    }

    private bool IsOwned(E_WeaponType weaponType)
    {
        if (weaponType == E_WeaponType.Katana)
            return hasLightWeapon;
        if (weaponType == E_WeaponType.GreatSword)
            return hasHeavyWeapon;
        return false;
    }

    private void SetEquipped(E_WeaponType weaponType)
    {
        E_WeaponType previous = _equippedWeapon;
        _equippedWeapon = weaponType;

        if (swapWeapon != null)
            swapWeapon.ForceWeaponType(weaponType);

        if (weaponType == E_WeaponType.Empty)
        {
            _lastEquippedWeapon = previous;
            _suppressVisualsUntil = Time.time + stowSyncDelay;
        }
        else
        {
            _lastEquippedWeapon = E_WeaponType.Empty;
            _suppressVisualsUntil = 0f;
        }

        ApplyState();
        if (_pendingSwitch == null && blockAttackDuringSwitch)
            SetAttackActionEnabled(true);
    }

    private void StartDeferredSwitch(E_WeaponType targetWeapon)
    {
        if (_pendingSwitch != null)
        {
            StopCoroutine(_pendingSwitch);
            _pendingSwitch = null;
        }

        if (blockAttackDuringSwitch)
            SetAttackActionEnabled(false);
        SetEquipped(E_WeaponType.Empty);
        _pendingSwitch = StartCoroutine(DeferredEquip(targetWeapon));
    }

    private IEnumerator DeferredEquip(E_WeaponType targetWeapon)
    {
        float waitSeconds = Mathf.Max(0.05f, stowSyncDelay);
        yield return new WaitForSeconds(waitSeconds);

        _pendingSwitch = null;

        if (!IsOwned(targetWeapon))
        {
            if (blockAttackDuringSwitch)
                SetAttackActionEnabled(true);
            yield break;
        }

        SetEquipped(targetWeapon);
        if (blockAttackDuringSwitch)
            SetAttackActionEnabled(true);
    }

    private void CacheAttackAction()
    {
        var playerInput = GetComponent<PlayerInput>();
        if (playerInput == null)
            playerInput = GetComponentInParent<PlayerInput>();
        if (playerInput == null)
            return;

        var mapProp = typeof(PlayerInput).GetProperty("currentActionMap");
        if (mapProp != null)
        {
            var map = mapProp.GetValue(playerInput) as InputActionMap;
            if (map != null)
            {
                _attackAction = map.FindAction(attackActionName, false);
                return;
            }
        }

        var actionsProp = typeof(PlayerInput).GetProperty("actions");
        if (actionsProp == null)
            return;

        var asset = actionsProp.GetValue(playerInput) as InputActionAsset;
        if (asset == null)
            return;

        _attackAction = asset.FindAction(attackActionName, false);
    }

    private void SetAttackActionEnabled(bool enabled)
    {
        if (_attackAction == null)
            return;

        if (!enabled)
        {
            _attackWasEnabled = _attackAction.enabled;
            if (_attackAction.enabled)
                _attackAction.Disable();
            return;
        }

        if (_attackWasEnabled && !_attackAction.enabled)
            _attackAction.Enable();
        _attackWasEnabled = false;
    }

    private void OnDisable()
    {
        if (blockAttackDuringSwitch)
            SetAttackActionEnabled(true);
    }

    private void ApplyState()
    {
        UpdateOwnedVisuals(E_WeaponType.Katana, hasLightWeapon);
        UpdateOwnedVisuals(E_WeaponType.GreatSword, hasHeavyWeapon);

        if (weaponUI != null)
        {
            weaponUI.SetWeaponOwned(E_WeaponType.Katana, hasLightWeapon);
            weaponUI.SetWeaponOwned(E_WeaponType.GreatSword, hasHeavyWeapon);
            weaponUI.SetEquippedWeapon(_equippedWeapon);
        }
    }

    private void UpdateOwnedVisuals(E_WeaponType weaponType, bool owned)
    {
        if (swapWeapon == null)
            return;

        int index = (int)weaponType;
        if (index < 0)
            return;

        bool equipped = _equippedWeapon == weaponType;

        if (weaponType == _lastEquippedWeapon && Time.time < _suppressVisualsUntil)
            return;

        GameObject backObj = null;
        if (swapWeapon.weaponOnBack != null && index < swapWeapon.weaponOnBack.Length)
            backObj = swapWeapon.weaponOnBack[index];

        GameObject handObj = null;
        if (swapWeapon.weaponInHand != null && index < swapWeapon.weaponInHand.Length)
            handObj = swapWeapon.weaponInHand[index];

        if (!owned)
        {
            if (backObj != null) backObj.SetActive(false);
            if (handObj != null) handObj.SetActive(false);
            return;
        }

        if (equipped)
        {
            // Let SwapWeapon/animation control the equipped weapon visuals.
            return;
        }

        if (backObj != null) backObj.SetActive(true);
        if (handObj != null) handObj.SetActive(false);
    }
}
