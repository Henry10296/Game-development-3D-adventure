using UnityEngine;

public class PlayerModeSwitcher : MonoBehaviour
{
    [System.Serializable]
    private struct RigidbodySettings
    {
        public float mass;
        public float drag;
        public float angularDrag;
        public bool useGravity;
        public bool isKinematic;
        public bool detectCollisions;
        public RigidbodyInterpolation interpolation;
        public CollisionDetectionMode collisionDetectionMode;
        public RigidbodyConstraints constraints;
        public bool automaticCenterOfMass;
        public Vector3 centerOfMass;
        public bool automaticInertiaTensor;
        public Vector3 inertiaTensor;
        public Quaternion inertiaTensorRotation;
    }

    public enum PlayerMode
    {
        Combat,
        Parkour
    }

    [SerializeField] private PlayerMode startMode = PlayerMode.Combat;

    [Header("Behaviour Groups")]
    [SerializeField] private Behaviour[] combatBehaviours;
    [SerializeField] private Behaviour[] parkourBehaviours;
    [SerializeField] private Climbing.MovementCharacterController parkourMovementController;

    [Header("Object Groups")]
    [SerializeField] private GameObject[] combatObjects;
    [SerializeField] private GameObject[] parkourObjects;

    [Header("Physics")]
    [SerializeField] private CharacterController combatCharacterController;
    [SerializeField] private Rigidbody parkourRigidbody;
    [SerializeField] private Collider[] parkourColliders;

    [Header("Animator")]
    [SerializeField] private Animator animator;
    [SerializeField] private RuntimeAnimatorController combatController;
    [SerializeField] private RuntimeAnimatorController parkourController;
    [SerializeField] private bool combatApplyRootMotion = false;
    [SerializeField] private bool parkourApplyRootMotion = true;
    [SerializeField] private AnimatorCullingMode combatCullingMode = AnimatorCullingMode.CullUpdateTransforms;
    [SerializeField] private AnimatorCullingMode parkourCullingMode = AnimatorCullingMode.AlwaysAnimate;
    [SerializeField] private AnimatorRootMotionProxy rootMotionProxy;

    [Header("Input")]
    [SerializeField] private UnityEngine.InputSystem.PlayerInput playerInput;
    [SerializeField] private string combatActionMap = "Combat";
    [SerializeField] private string parkourActionMap = "Parkour";

    public PlayerMode CurrentMode { get; private set; }

    private RigidbodySettings parkourRigidbodySettings;
    private bool hasParkourRigidbodySettings;
    private GameObject parkourRigidbodyOwner;

    private void Awake()
    {
        ApplyMode(startMode);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            ToggleMode();
        }
    }

    public void SetCombatMode()
    {
        ApplyMode(PlayerMode.Combat);
    }

    public void SetParkourMode()
    {
        ApplyMode(PlayerMode.Parkour);
    }

    public void ToggleMode()
    {
        ApplyMode(CurrentMode == PlayerMode.Combat ? PlayerMode.Parkour : PlayerMode.Combat);
    }

    private void ApplyMode(PlayerMode mode)
    {
        CurrentMode = mode;
        bool combat = mode == PlayerMode.Combat;

        CacheParkourRigidbody();
        SetBehaviours(combatBehaviours, combat);
        SetBehaviours(parkourBehaviours, !combat);
        SetObjects(combatObjects, combat);
        SetObjects(parkourObjects, !combat);

        if (combatCharacterController != null)
        {
            combatCharacterController.enabled = combat;
        }

        if (parkourRigidbody != null)
        {
            if (combat)
            {
                DestroyParkourRigidbody();
            }
            else
            {
                RestoreParkourRigidbody();
            }
        }
        else if (!combat)
        {
            RestoreParkourRigidbody();
        }

        SetColliders(parkourColliders, !combat);

        if (animator != null)
        {
            RuntimeAnimatorController target = combat ? combatController : parkourController;
            if (target != null)
            {
                animator.runtimeAnimatorController = target;
            }
            animator.applyRootMotion = combat ? combatApplyRootMotion : parkourApplyRootMotion;
            animator.cullingMode = combat ? combatCullingMode : parkourCullingMode;
        }

        if (rootMotionProxy != null)
        {
            rootMotionProxy.enabled = !combat;
        }

        SwitchActionMap(combat ? combatActionMap : parkourActionMap);
    }

    private void CacheParkourRigidbody()
    {
        if (hasParkourRigidbodySettings || parkourRigidbody == null)
        {
            return;
        }

        parkourRigidbodyOwner = parkourRigidbody.gameObject;
        parkourRigidbodySettings = new RigidbodySettings
        {
            mass = parkourRigidbody.mass,
            drag = parkourRigidbody.linearDamping,
            angularDrag = parkourRigidbody.angularDamping,
            useGravity = parkourRigidbody.useGravity,
            isKinematic = parkourRigidbody.isKinematic,
            detectCollisions = parkourRigidbody.detectCollisions,
            interpolation = parkourRigidbody.interpolation,
            collisionDetectionMode = parkourRigidbody.collisionDetectionMode,
            constraints = parkourRigidbody.constraints,
            automaticCenterOfMass = parkourRigidbody.automaticCenterOfMass,
            centerOfMass = parkourRigidbody.centerOfMass,
            automaticInertiaTensor = parkourRigidbody.automaticInertiaTensor,
            inertiaTensor = parkourRigidbody.inertiaTensor,
            inertiaTensorRotation = parkourRigidbody.inertiaTensorRotation
        };

        hasParkourRigidbodySettings = true;
    }

    private void DestroyParkourRigidbody()
    {
        if (parkourRigidbody == null)
        {
            return;
        }

        CacheParkourRigidbody();
        Destroy(parkourRigidbody);
        parkourRigidbody = null;
    }

    private void RestoreParkourRigidbody()
    {
        if (!hasParkourRigidbodySettings || parkourRigidbodyOwner == null)
        {
            return;
        }

        if (parkourRigidbody != null)
        {
            return;
        }

        parkourRigidbody = parkourRigidbodyOwner.AddComponent<Rigidbody>();
        parkourRigidbody.mass = parkourRigidbodySettings.mass;
        parkourRigidbody.linearDamping = parkourRigidbodySettings.drag;
        parkourRigidbody.angularDamping = parkourRigidbodySettings.angularDrag;
        parkourRigidbody.useGravity = parkourRigidbodySettings.useGravity;
        parkourRigidbody.isKinematic = parkourRigidbodySettings.isKinematic;
        parkourRigidbody.detectCollisions = parkourRigidbodySettings.detectCollisions;
        parkourRigidbody.interpolation = parkourRigidbodySettings.interpolation;
        parkourRigidbody.collisionDetectionMode = parkourRigidbodySettings.collisionDetectionMode;
        parkourRigidbody.constraints = parkourRigidbodySettings.constraints;
        parkourRigidbody.automaticCenterOfMass = parkourRigidbodySettings.automaticCenterOfMass;
        if (!parkourRigidbodySettings.automaticCenterOfMass)
        {
            parkourRigidbody.centerOfMass = parkourRigidbodySettings.centerOfMass;
        }
        parkourRigidbody.automaticInertiaTensor = parkourRigidbodySettings.automaticInertiaTensor;
        if (!parkourRigidbodySettings.automaticInertiaTensor)
        {
            parkourRigidbody.inertiaTensor = parkourRigidbodySettings.inertiaTensor;
            parkourRigidbody.inertiaTensorRotation = parkourRigidbodySettings.inertiaTensorRotation;
        }

        if (parkourMovementController != null)
        {
            parkourMovementController.rb = parkourRigidbody;
        }
    }

    private void SwitchActionMap(string mapName)
    {
        if (playerInput == null || string.IsNullOrEmpty(mapName))
        {
            return;
        }

        var actionAsset = playerInput.actions;
        if (actionAsset == null)
        {
            return;
        }

        var map = actionAsset.FindActionMap(mapName, false);
        if (map == null)
        {
            Debug.LogWarning($"[PlayerModeSwitcher] Action map not found: {mapName}");
            return;
        }

        playerInput.SwitchCurrentActionMap(mapName);
    }

    private void SetBehaviours(Behaviour[] list, bool enable)
    {
        if (list == null)
        {
            return;
        }

        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] != null)
            {
                list[i].enabled = enable;
            }
        }
    }

    private void SetObjects(GameObject[] list, bool enable)
    {
        if (list == null)
        {
            return;
        }

        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] != null)
            {
                list[i].SetActive(enable);
            }
        }
    }

    private void SetColliders(Collider[] list, bool enable)
    {
        if (list == null)
        {
            return;
        }

        for (int i = 0; i < list.Length; i++)
        {
            if (list[i] != null)
            {
                list[i].enabled = enable;
            }
        }
    }
}
