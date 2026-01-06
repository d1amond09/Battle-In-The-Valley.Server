using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Interfaces
{
	public interface IItem
	{
		int Id { get; }
		string Name { get; }
		int Cost { get; }
		void ApplyStats(PlayerStats stats);
	}

}

