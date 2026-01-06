using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Items
{
	public class ItemSword : IItem
	{
		public int Id => 1;
		public string Name => "Iron Sword";
		public int Cost => 100;
		public void ApplyStats(PlayerStats stats)
		{
			stats.Damage += 15f;
			stats.AttackRange += 0.5f;
		}
	}

}

