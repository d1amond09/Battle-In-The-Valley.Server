using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Interfaces
{
	public interface IAbility
	{
		int Id { get; }
		string Name { get; }
		int Cost { get; }
		float Cooldown { get; }
		float CastRange { get; }
		AbilityTargetType TargetType { get; }

		float GetPower(PlayerStats casterStats);
	}

}

