using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private CharacterAnimationProfile animationProfile;
    [SerializeField, Min(0f)] private float poseBlendSpeed = 12f;

    private Animator animator;
    private Rigidbody body;
    private PlayerInputProvider input;
    private PlayerMovement movement;
    private PlayerStateMachine stateMachine;
    private PlayerAttackController attacks;
    private BlockController block;
    private Health health;
    private readonly Dictionary<int, AnimatorControllerParameterType> parameters =
        new Dictionary<int, AnimatorControllerParameterType>();

    private Transform visualRoot;
    private Transform placeholderModel;
    private Transform torso;
    private Transform leftArm;
    private Transform rightArm;
    private Transform leftLeg;
    private Transform rightLeg;
    private Vector3 visualRootPosition;
    private Quaternion visualRootRotation;
    private Vector3 torsoPosition;
    private Quaternion torsoRotation;
    private Quaternion leftArmRotation;
    private Quaternion rightArmRotation;
    private Quaternion leftLegRotation;
    private Quaternion rightLegRotation;
    private AttackHitbox.AttackType currentAttack;
    private HitReactionType currentHitReaction;
    private bool attackPoseActive;
    private float recoveryTimer;
    private Material runtimePrimaryMaterial;
    private Material runtimeAccentMaterial;

    public event Action FootstepRequested;
    public event Action LandingRequested;
    public event Action SpecialEffectRequested;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        body = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInputProvider>();
        movement = GetComponent<PlayerMovement>();
        stateMachine = GetComponent<PlayerStateMachine>();
        attacks = GetComponent<PlayerAttackController>();
        block = GetComponent<BlockController>();
        health = GetComponent<Health>();

        if (animationProfile != null)
            animationProfile.ApplyTo(animator);
        else if (animator != null)
            animator.applyRootMotion = false;
        CacheAnimatorParameters();
        CachePlaceholderRig();
    }

    private void Update()
    {
        UpdateAnimatorParameters();
    }

    private void LateUpdate()
    {
        if (placeholderModel == null)
            return;

        DrivePlaceholderPose();
    }

    public void BeginAttack(AttackHitbox.AttackType attackType)
    {
        currentAttack = attackType;
        attackPoseActive = true;
    }

    public void EndAttack()
    {
        attackPoseActive = false;
    }

    public void PlayHitReaction(HitReactionType reaction)
    {
        currentHitReaction = reaction;
    }

    public void SetAnimationProfile(CharacterAnimationProfile profile)
    {
        animationProfile = profile;
        if (animationProfile != null)
            animationProfile.ApplyTo(animator);
        CacheAnimatorParameters();
    }

    public void AnimationEvent_Footstep() => FootstepRequested?.Invoke();
    public void AnimationEvent_Landed() => LandingRequested?.Invoke();
    public void AnimationEvent_SpecialEffect() => SpecialEffectRequested?.Invoke();

    private void CacheAnimatorParameters()
    {
        parameters.Clear();
        if (animator == null)
            return;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
            parameters[parameter.nameHash] = parameter.type;
    }

    private void UpdateAnimatorParameters()
    {
        if (animator == null)
            return;

        Vector2 move = input != null ? input.MoveInput : Vector2.zero;
        bool grounded = movement == null || !movement.IsAirborne();
        bool blocking = block != null && block.IsBlocking;
        SetFloatIfPresent("MoveSpeed", move.magnitude);
        SetBoolIfPresent("IsGrounded", grounded);
        SetBoolIfPresent("IsBlocking", blocking);
        SetBoolIfPresent("IsCrouching", movement != null && movement.IsCrouching());
        SetBoolIfPresent("IsAttacking", attacks != null && attacks.IsAttacking);
        SetBoolIfPresent("IsInHitstun", movement != null && movement.IsInHitstun());
        SetBoolIfPresent("IsKnockedDown", movement != null && movement.IsKnockedDown());

        if (input != null && input.JumpPressed)
            SetTriggerIfPresent("Jump");
    }

    private void DrivePlaceholderPose()
    {
        PlayerState state = stateMachine != null ? stateMachine.CurrentState : PlayerState.Idle;
        bool ko = health != null && health.IsDepleted;
        bool knockedDown = ko || state == PlayerState.KnockedDown ||
                           (movement != null && movement.IsKnockedDown());
        bool hitstun = state == PlayerState.Hitstun || state == PlayerState.LightHit ||
                       state == PlayerState.HeavyHit || state == PlayerState.LaunchHit ||
                       (movement != null && movement.IsInHitstun());
        bool blockstun = state == PlayerState.Blockstun || state == PlayerState.GuardBroken;
        bool blocking = state == PlayerState.Blocking || (block != null && block.IsBlocking);
        bool crouching = state == PlayerState.Crouching || (movement != null && movement.IsCrouching());
        bool airborne = state == PlayerState.Airborne || state == PlayerState.Jumping ||
                        (movement != null && movement.IsAirborne());
        bool dashing = state == PlayerState.Dashing;
        bool moving = state == PlayerState.Moving || (input != null && input.HasMovementInput());

        float leftArmAngle = 0f;
        float rightArmAngle = 0f;
        float leftLegAngle = 0f;
        float rightLegAngle = 0f;
        float torsoLean = 0f;
        float torsoDrop = 0f;
        float modelRoll = 0f;
        float bob = 0f;
        float phase = Time.time * (moving ? 8f : 2.2f);
        float stride = moving && body != null ? Mathf.Clamp01(body.linearVelocity.magnitude / 5f) : 0f;
        float direction = body != null && Vector3.Dot(body.linearVelocity, transform.forward) < -0.1f ? -1f : 1f;

        if (knockedDown)
        {
            modelRoll = 78f;
            torsoDrop = -0.2f;
            leftArmAngle = rightArmAngle = 25f;
        }
        else if (hitstun)
        {
            torsoLean = currentHitReaction == HitReactionType.Launch ? -28f : -18f;
            leftArmAngle = -40f;
            rightArmAngle = -48f;
            if (airborne)
                leftLegAngle = rightLegAngle = -22f;
        }
        else if (blockstun)
        {
            torsoLean = -12f;
            leftArmAngle = 45f;
            rightArmAngle = 45f;
        }
        else if (attackPoseActive || (attacks != null && attacks.IsAttacking))
        {
            torsoLean = 14f;
            ApplyAttackPose(ref leftArmAngle, ref rightArmAngle, ref leftLegAngle, ref rightLegAngle);
            if (airborne)
                leftLegAngle = rightLegAngle = -20f;
        }
        else if (blocking)
        {
            leftArmAngle = rightArmAngle = crouching ? 22f : 42f;
            if (crouching)
                torsoDrop = -0.14f;
        }
        else if (crouching)
        {
            torsoDrop = -0.2f;
            torsoLean = 8f;
            leftLegAngle = rightLegAngle = 24f;
            leftArmAngle = rightArmAngle = 12f;
        }
        else if (dashing)
        {
            torsoLean = 24f * direction;
            leftArmAngle = -25f;
            rightArmAngle = 38f;
            leftLegAngle = -38f;
            rightLegAngle = 28f;
        }
        else if (airborne)
        {
            leftArmAngle = rightArmAngle = -28f;
            leftLegAngle = rightLegAngle = 28f;
        }
        else if (moving)
        {
            float swing = Mathf.Sin(phase) * 24f * stride * direction;
            leftArmAngle = swing;
            rightArmAngle = -swing;
            leftLegAngle = -swing;
            rightLegAngle = swing;
            torsoLean = 5f * direction;
            bob = Mathf.Abs(Mathf.Sin(phase * 2f)) * 0.035f * stride;
        }
        else
        {
            float idle = Mathf.Sin(phase) * 3f;
            leftArmAngle = idle;
            rightArmAngle = -idle;
            bob = Mathf.Sin(phase) * 0.025f;
        }

        if (recoveryTimer > 0f)
        {
            recoveryTimer = Mathf.Max(0f, recoveryTimer - Time.deltaTime);
            torsoDrop = Mathf.Min(torsoDrop, -recoveryTimer * 0.35f);
            leftArmAngle = Mathf.Max(leftArmAngle, recoveryTimer * 35f);
            rightArmAngle = Mathf.Max(rightArmAngle, recoveryTimer * 35f);
        }
        if (state == PlayerState.KnockedDown)
            recoveryTimer = 0.35f;

        float blend = 1f - Mathf.Exp(-Mathf.Max(0f, poseBlendSpeed) * Time.deltaTime);
        visualRoot.localPosition = Vector3.Lerp(visualRoot.localPosition,
            visualRootPosition + Vector3.up * bob, blend);
        visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation,
            visualRootRotation * Quaternion.Euler(0f, 0f, modelRoll), blend);

        if (torso != null)
        {
            torso.localPosition = Vector3.Lerp(torso.localPosition,
                torsoPosition + Vector3.up * torsoDrop, blend);
            torso.localRotation = Quaternion.Slerp(torso.localRotation,
                torsoRotation * Quaternion.Euler(torsoLean, 0f, 0f), blend);
        }
        SetPartRotation(leftArm, leftArmRotation, leftArmAngle, blend);
        SetPartRotation(rightArm, rightArmRotation, rightArmAngle, blend);
        SetPartRotation(leftLeg, leftLegRotation, leftLegAngle, blend);
        SetPartRotation(rightLeg, rightLegRotation, rightLegAngle, blend);
    }

    private void ApplyAttackPose(ref float leftArmAngle, ref float rightArmAngle,
        ref float leftLegAngle, ref float rightLegAngle)
    {
        switch (currentAttack)
        {
            case AttackHitbox.AttackType.LeftPunch: leftArmAngle = 52f; break;
            case AttackHitbox.AttackType.RightPunch:
            case AttackHitbox.AttackType.HeavyPunch: rightArmAngle = 55f; break;
            case AttackHitbox.AttackType.HeavyAttack:
                leftArmAngle = rightArmAngle = 48f;
                break;
            case AttackHitbox.AttackType.LeftKick: leftLegAngle = 62f; break;
            case AttackHitbox.AttackType.RightKick:
            case AttackHitbox.AttackType.AirAttack: rightLegAngle = 62f; break;
            case AttackHitbox.AttackType.Sweep:
                leftLegAngle = 72f;
                rightLegAngle = 18f;
                break;
            case AttackHitbox.AttackType.Throw:
                leftArmAngle = rightArmAngle = 50f;
                break;
            case AttackHitbox.AttackType.HeatBurst:
            case AttackHitbox.AttackType.SpecialMove:
            case AttackHitbox.AttackType.Ultimate:
                leftArmAngle = rightArmAngle = 58f;
                break;
            default:
                rightArmAngle = 42f;
                break;
        }
    }

    private void CachePlaceholderRig()
    {
        visualRoot = transform.Find("VisualRoot");
        bool legacyPlaceholder = false;
        if (visualRoot == null)
        {
            visualRoot = FindLegacyPlaceholderModel();
            legacyPlaceholder = visualRoot != null;
        }

        if (visualRoot == null && (animator == null || animator.avatar == null))
            CreateFallbackPlaceholderRig();

        placeholderModel = visualRoot != null
            ? (legacyPlaceholder ? visualRoot : visualRoot.Find("PlaceholderModel"))
            : null;
        if (visualRoot == null || placeholderModel == null)
        {
            visualRoot = null;
            placeholderModel = null;
            return;
        }

        torso = placeholderModel.Find("Torso");
        leftArm = placeholderModel.Find("LeftArm");
        rightArm = placeholderModel.Find("RightArm");
        leftLeg = placeholderModel.Find("LeftLeg");
        rightLeg = placeholderModel.Find("RightLeg");
        visualRootPosition = visualRoot.localPosition;
        visualRootRotation = visualRoot.localRotation;
        if (torso != null)
        {
            torsoPosition = torso.localPosition;
            torsoRotation = torso.localRotation;
        }
        if (leftArm != null) leftArmRotation = leftArm.localRotation;
        if (rightArm != null) rightArmRotation = rightArm.localRotation;
        if (leftLeg != null) leftLegRotation = leftLeg.localRotation;
        if (rightLeg != null) rightLegRotation = rightLeg.localRotation;
    }

    private Transform FindLegacyPlaceholderModel()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.name.EndsWith("_PlaceholderModel", StringComparison.Ordinal))
                return child;
        }

        return null;
    }

    private void CreateFallbackPlaceholderRig()
    {
        MeshRenderer rootRenderer = GetComponent<MeshRenderer>();
        Material source = rootRenderer != null ? rootRenderer.sharedMaterial : null;
        Shader shader = source != null ? source.shader :
            (Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
        if (shader == null)
            return;

        Color primaryColor = source != null && source.HasProperty("_BaseColor")
            ? source.GetColor("_BaseColor")
            : source != null && source.HasProperty("_Color") ? source.color : new Color(0.1f, 0.32f, 0.68f);
        runtimePrimaryMaterial = source != null ? new Material(source) : new Material(shader);
        runtimeAccentMaterial = source != null ? new Material(source) : new Material(shader);
        runtimePrimaryMaterial.name = name + "_RuntimeBody";
        runtimeAccentMaterial.name = name + "_RuntimeAccent";
        SetMaterialColor(runtimePrimaryMaterial, primaryColor);
        SetMaterialColor(runtimeAccentMaterial, Color.Lerp(primaryColor, Color.white, 0.48f));
        if (rootRenderer != null)
            rootRenderer.enabled = false;

        visualRoot = new GameObject("VisualRoot").transform;
        visualRoot.SetParent(transform, false);
        placeholderModel = new GameObject("PlaceholderModel").transform;
        placeholderModel.SetParent(visualRoot, false);
        AddPlaceholderPart("Torso", PrimitiveType.Capsule, new Vector3(0f, 1.05f, 0f), new Vector3(0.55f, 0.8f, 0.36f), runtimePrimaryMaterial);
        AddPlaceholderPart("Head", PrimitiveType.Sphere, new Vector3(0f, 1.92f, 0f), new Vector3(0.42f, 0.42f, 0.42f), runtimeAccentMaterial);
        AddPlaceholderPart("LeftArm", PrimitiveType.Capsule, new Vector3(-0.52f, 1.12f, 0f), new Vector3(0.22f, 0.58f, 0.22f), runtimePrimaryMaterial);
        AddPlaceholderPart("RightArm", PrimitiveType.Capsule, new Vector3(0.52f, 1.12f, 0f), new Vector3(0.22f, 0.58f, 0.22f), runtimePrimaryMaterial);
        AddPlaceholderPart("LeftLeg", PrimitiveType.Capsule, new Vector3(-0.21f, 0.38f, 0f), new Vector3(0.24f, 0.55f, 0.24f), runtimeAccentMaterial);
        AddPlaceholderPart("RightLeg", PrimitiveType.Capsule, new Vector3(0.21f, 0.38f, 0f), new Vector3(0.24f, 0.55f, 0.24f), runtimeAccentMaterial);
        AddPlaceholderPart("WaistSash", PrimitiveType.Cube, new Vector3(0f, 0.78f, 0f), new Vector3(0.61f, 0.14f, 0.39f), runtimeAccentMaterial);
    }

    private void AddPlaceholderPart(string partName, PrimitiveType primitive, Vector3 position, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = partName;
        part.transform.SetParent(placeholderModel, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        Collider partCollider = part.GetComponent<Collider>();
        if (partCollider != null)
        {
            partCollider.enabled = false;
            Destroy(partCollider);
        }
        Renderer partRenderer = part.GetComponent<Renderer>();
        if (partRenderer != null)
            partRenderer.sharedMaterial = material;
    }

    private static void SetMaterialColor(Material material, Color color)
    {
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
    }

    private void OnDestroy()
    {
        if (runtimePrimaryMaterial != null) Destroy(runtimePrimaryMaterial);
        if (runtimeAccentMaterial != null) Destroy(runtimeAccentMaterial);
    }

    private void SetPartRotation(Transform part, Quaternion initial, float angle, float blend)
    {
        if (part != null)
            part.localRotation = Quaternion.Slerp(part.localRotation,
                initial * Quaternion.Euler(angle, 0f, 0f), blend);
    }

    private void SetFloatIfPresent(string name, float value)
    {
        int hash = Animator.StringToHash(name);
        if (parameters.TryGetValue(hash, out AnimatorControllerParameterType type) &&
            type == AnimatorControllerParameterType.Float)
            animator.SetFloat(hash, value);
    }

    private void SetBoolIfPresent(string name, bool value)
    {
        int hash = Animator.StringToHash(name);
        if (parameters.TryGetValue(hash, out AnimatorControllerParameterType type) &&
            type == AnimatorControllerParameterType.Bool)
            animator.SetBool(hash, value);
    }

    private void SetTriggerIfPresent(string name)
    {
        int hash = Animator.StringToHash(name);
        if (parameters.TryGetValue(hash, out AnimatorControllerParameterType type) &&
            type == AnimatorControllerParameterType.Trigger)
            animator.SetTrigger(hash);
    }
}
