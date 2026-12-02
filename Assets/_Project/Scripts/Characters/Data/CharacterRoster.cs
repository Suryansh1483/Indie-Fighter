using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Indie Fighter/Character Roster", fileName = "CharacterRoster")]
public sealed class CharacterRoster : ScriptableObject
{
    [SerializeField] private List<CharacterDefinition> characters = new List<CharacterDefinition>();

    public IReadOnlyList<CharacterDefinition> Characters => characters;
}
