using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Indie Fighter/Stage Roster", fileName = "StageRoster")]
public sealed class StageRoster : ScriptableObject
{
    [SerializeField] private List<StageDefinition> stages = new List<StageDefinition>();

    public IReadOnlyList<StageDefinition> Stages => stages;
}
