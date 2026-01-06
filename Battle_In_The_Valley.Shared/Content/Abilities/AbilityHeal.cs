using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Abilities
{
	public class AbilityHeal : IAbility
	{
		public int Id => 102;
		public string Name => "Heal";
		public int Cost => 120;
		public float Cooldown => 20.0f;
		public float CastRange => 0f;
		public AbilityTargetType TargetType => AbilityTargetType.Self;

		public float GetPower(PlayerStats casterStats)
		{
			return 500f;
		}
	}

}

