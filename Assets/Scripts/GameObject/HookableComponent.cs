using UnityEngine;
using UnityEngine.Events;

public class HookableComponent : MonoBehaviour
{
    public enum HookType
    {
        Static, // pulls player
        Pullable, // player pulls it
        Enemy // independent logic
    }

    [Header("Hook Settings")]
    public HookType hookType = HookType.Static;
    public bool canBeHooked = true;

    [Header("Custom Hook Position")]
    public Transform customHookPoint;

    [Header("Events")]
    public UnityEvent onHooked;
    public UnityEvent onUnhooked;

    public Rigidbody2D Rb { get; set; }
    public bool IsHooked { get; set; }

    /// <summary>
    /// Initialize components
    /// </summary>
    void Awake()
    {
        if(Rb == null)
        {
            Rb = GetComponent<Rigidbody2D>();
        }
    }

    /// <summary>
    /// Gets the position where the grapple hook should attach.
    /// </summary>
    /// <param name="hitPoint"></param>
    /// <returns></returns>
    public Vector2 GetHookPosition(Vector2 hitPoint)
    {
        if (customHookPoint != null)
        {
            return customHookPoint.position;
        }

        return hitPoint;
    }

    /// <summary>
    /// Sends UnityEvent for hooked
    /// </summary>
    public void NotifyHooked()
    {
        IsHooked = true;
        onHooked?.Invoke();
    }

    /// <summary>
    /// Sends UnityEvent for unhooked
    /// </summary>
    public void NotifyUnhooked()
    {
        IsHooked = false;
        onUnhooked?.Invoke();
    }
}
