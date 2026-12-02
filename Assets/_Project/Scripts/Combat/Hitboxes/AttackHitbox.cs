using System.Collections.Generic;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public enum AttackHeight { High, Mid, Low, Overhead }

    public enum AttackType
    {
        LeftPunch,
        RightPunch,
        LeftKick,
        RightKick,
        HeavyAttack,
        Sweep,
        Throw,
        HeatBurst,
        SpecialMove,
        HeavyPunch,
        AirAttack,
        Ultimate
    }

    [Header("Current Attack")]
    public AttackType CurrentAttackType;
    public AttackHeight CurrentAttackHeight;

    [SerializeField] private LayerMask targetLayers = ~0;

    private readonly HashSet<Health> hitTargets = new HashSet<Health>();
    private Collider hitboxCollider;
    private BoxCollider boxCollider;
    private Vector3 originalBoxSize;
    private Vector3 originalBoxCenter;
    private CombatAttackData currentAttack;
    private PlayerAttackController owner;

    public CombatAttackData CurrentDefinition => currentAttack;

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider>();
        boxCollider = hitboxCollider as BoxCollider;
        if (hitboxCollider != null)
            hitboxCollider.enabled = false;
        if (boxCollider != null)
        {
            originalBoxSize = boxCollider.size;
            originalBoxCenter = boxCollider.center;
        }
    }

    public void BeginAttack(CombatAttackData attack, PlayerAttackController attackOwner)
    {
        currentAttack = attack;
        owner = attackOwner;
        hitTargets.Clear();

        if (attack != null)
        {
            CurrentAttackType = attack.attackType;
            CurrentAttackHeight = attack.attackHeight;

            if (boxCollider != null && attack.range > 0f)
            {
                Vector3 size = originalBoxSize;
                size.z = attack.range;
                boxCollider.size = size;

                Vector3 center = originalBoxCenter;
                center.z += attack.range * 0.5f;
                boxCollider.center = center;
            }
        }
    }

    public void SetActive(bool active)
    {
        if (hitboxCollider != null)
            hitboxCollider.enabled = active && currentAttack != null;
    }

    public void EndAttack()
    {
        SetActive(false);
        if (boxCollider != null)
        {
            boxCollider.size = originalBoxSize;
            boxCollider.center = originalBoxCenter;
        }
        currentAttack = null;
        owner = null;
        hitTargets.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (currentAttack == null || owner == null || other == null)
            return;

        if ((targetLayers.value & (1 << other.gameObject.layer)) == 0)
            return;

        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox == null)
            hurtbox = other.GetComponentInParent<Hurtbox>();

        if (hurtbox == null || hurtbox.Health == null)
            return;

        Health target = hurtbox.Health;
        if (target.transform.root == owner.transform.root || hitTargets.Contains(target))
            return;

        Vector3 planarOffset = target.transform.position - owner.transform.position;
        planarOffset.y = 0f;
        if (currentAttack.range > 0f && planarOffset.sqrMagnitude > currentAttack.range * currentAttack.range)
            return;

        Vector3 hitPoint = other.ClosestPoint(transform.position);
        if (hurtbox.TryReceiveHit(currentAttack, owner, hitPoint))
            hitTargets.Add(target);
    }
}
