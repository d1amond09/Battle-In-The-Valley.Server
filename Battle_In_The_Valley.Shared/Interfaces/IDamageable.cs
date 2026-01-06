
using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Interfaces
{
	public interface IDamageable
	{
		Team Team { get; }
		NetVector3 Position { get; }
		bool IsDead { get; }
		float CollisionRadius { get; }
		void TakeDamage(float amount);
	}
}
