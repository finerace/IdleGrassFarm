using UnityEngine;

public class PlayerMowService : MonoBehaviour
{
    [SerializeField] private MowZoneTrigger mowZoneTrigger;
    [SerializeField] private PlayerInventoryService inventoryService;

    [Space] 
    
    [SerializeField] private int grassCollectOnMow = 2;
    [SerializeField] private float mowSpeed = 1f;
    [SerializeField] private string mowAxisName = "Fire1";

    public bool IsMowing { get; private set; }
    public float MowSpeed => mowSpeed;

    private float mowDuration;
    private float mowProcessTimer;
    private float cooldownTimer;
    private bool wasMowAxisPressed;

    private void Awake()
    {
        if (mowZoneTrigger != null)
        {
            mowZoneTrigger.OnObjectEntered += ProcessMowTarget;
        }
        CalculateMowDuration();
    }

    private void OnDestroy()
    {
        if (mowZoneTrigger != null)
        {
            mowZoneTrigger.OnObjectEntered -= ProcessMowTarget;
        }
    }

    private void Update()
    {
        HandleTimers();
        HandleInput();
    }

    private void HandleInput()
    {
        bool isMowAxisPressed = Input.GetAxisRaw(mowAxisName) > 0f;

        if (isMowAxisPressed && !wasMowAxisPressed && !IsMowing && cooldownTimer <= 0f)
        {
            StartMowProcess();
        }

        wasMowAxisPressed = isMowAxisPressed;
    }

    private void HandleTimers()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        if (IsMowing)
        {
            mowProcessTimer -= Time.deltaTime;
            if (mowProcessTimer <= 0f)
            {
                IsMowing = false;
            }
        }
    }

    private void StartMowProcess()
    {
        IsMowing = true;
        mowProcessTimer = mowDuration;
        cooldownTimer = mowDuration;
    }

    public void ProcessMowTarget(GameObject target)
    {
        if (inventoryService != null && target.TryGetComponent(out Grass grass))
        {
            inventoryService.AddGrass(grass.type, grassCollectOnMow);
            grass.Mow();
        }
    }

    private void CalculateMowDuration()
    {
        mowDuration = mowSpeed > 0 ? 1f / mowSpeed : float.MaxValue;
    }

    private void OnValidate()
    {
        CalculateMowDuration();
    }
}