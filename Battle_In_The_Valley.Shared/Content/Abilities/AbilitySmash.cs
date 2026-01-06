using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Abilities
{
	public class AbilitySmash : IAbility
	{
		public int Id => 104;
		public string Name => "Heavy Smash";
		public int Cost => 200;
		public float Cooldown => 6.0f;
		public float CastRange => 3.0f;
		public AbilityTargetType TargetType => AbilityTargetType.TargetEnemy;

		public float GetPower(PlayerStats casterStats)
		{
			return casterStats.Damage * 5f;
		}
	}

}
