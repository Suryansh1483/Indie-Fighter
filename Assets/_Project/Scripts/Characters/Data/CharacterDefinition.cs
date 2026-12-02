using System;
using UnityEngine;

[Serializable]
public struct CharacterStats
{
    [Min(1)] public int maxHealth;
    [Min(0f)] public float movementSpeed;
    [Min(0f)] public float dashSpeed;
    [Min(0f)] public float jumpForce;
}

[CreateAssetMenu(menuName = "Indie Fighter/Character Definition", fileName = "CharacterDefinition")]
public sealed class CharacterDefinition : ScriptableObject
{
    [Header("Identity")]
    public string characterId;
    public string displayName;
    [TextArea(2, 4)] public string description;
    public string fightingStyle;
    public Sprite portrait;
    public bool unlockedByDefault = true;

    [Header("Prefab and presentation")]
    public GameObject characterPrefab;
    public Material primaryMaterial;
    public Material accentMaterial;
    public Color primaryColor = Color.white;
    public Color accentColor = Color.white;
    public RuntimeAnimatorController animatorController;
    public GameObject hitEffectPrefab;
    public AudioClip voiceClip;
    public AudioClip specialMoveClip;
    public AudioClip ultimateMoveClip;

    [Header("Gameplay configuration")]
    public CharacterStats stats = new CharacterStats
    {
        maxHealth = 100,
        movementSpeed = 6f,
        dashSpeed = 14f,
        jumpForce = 7f
    };
    public CombatMoveSet combatMoveSet;
    public AttackHitbox.AttackType specialMove = AttackHitbox.AttackType.SpecialMove;
    public AttackHitbox.AttackType ultimateMove = AttackHitbox.AttackType.Ultimate;
}
