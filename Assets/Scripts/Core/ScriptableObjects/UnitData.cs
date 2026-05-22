using UnityEngine;

[CreateAssetMenu(fileName = "NewUnitData", menuName = "Game/Character/Unit Data")]
public class UnitData : ScriptableObject
{
    [field: SerializeField]
    public string UnitName { get; private set; }

    [field: SerializeField]
    public float MaxHealth { get; private set; }

    [field: SerializeField]
    public float Damage { get; private set; }

    [field: SerializeField]
    public float MoveSpeed { get; private set; }

    [field: SerializeField]
    public float SprintMultiplier { get; private set; }

    [field: SerializeField]
    public float JumpForce { get; private set; }
}