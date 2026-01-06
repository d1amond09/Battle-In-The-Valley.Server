using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Abilities
{
	public class AbilityDash : IAbility
	{
		public int Id => 103;
		public string Name => "Dash";
		public int Cost => 80;
		public float Cooldown => 10.0f;
		public float CastRange => 18.0f;
		public AbilityTargetType TargetType => AbilityTargetType.Direction;

		public float GetPower(PlayerStats casterStats) => 0f;
	}

}
