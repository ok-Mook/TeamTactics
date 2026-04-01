using System;

[Serializable]
public class ActiveEffect
{
	public Unit source;
	public UnitAbility ability;
	public int turnsRemaining;
	public bool modifiersApplied;

	public ActiveEffect(Unit source, UnitAbility ability)
	{
		this.source = source;
		this.ability = ability;
		turnsRemaining = ability.numberOfTurns;
		modifiersApplied = false;
	}
}