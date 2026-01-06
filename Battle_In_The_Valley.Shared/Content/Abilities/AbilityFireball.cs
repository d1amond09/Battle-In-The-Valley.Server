using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Abilities
{
	public class AbilityFireball : IAbility
	{
		public int Id => 101;
		public string Name => "Fireball";
		public int Cost => 100;
		public float Cooldown => 25.0f;
		public float CastRange => 15.0f;
		public AbilityTargetType TargetType => AbilityTargetType.Direction;

		public float GetPower(PlayerStats casterStats)
		{
			return 100f + (casterStats.Damage * 2f);
		}
	}

}

