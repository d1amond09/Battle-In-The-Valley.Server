using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Items
{
	public class ItemArmor : IItem
	{
		public int Id => 2;
		public string Name => "Chainmail";
		public int Cost => 150;
		public void ApplyStats(PlayerStats stats)
		{
			stats.MaxHP += 50f;
			stats.Defense += 10f;
			stats.MoveSpeed -= 0.5f; 
		}
	}

}

