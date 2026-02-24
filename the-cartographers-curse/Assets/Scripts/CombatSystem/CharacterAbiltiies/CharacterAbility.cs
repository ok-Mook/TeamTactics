using UnityEngine;

[CreateAssetMenu(fileName = "CharacterAbility", menuName = "Scriptable Objects/CharacterAbility")]

public abstract class UnitAbility : ScriptableObject
{
    public abstract void UseAbility(Unit owner, Unit target);
}
