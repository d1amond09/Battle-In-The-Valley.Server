using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Items
{
	public class ItemBoots : IItem
	{
		public int Id => 3;
		public string Name => "Speed Boots";
		public int Cost => 80;
		public void ApplyStats(PlayerStats stats)
		{
			stats.MoveSpeed += 2.5f;
		}
	}

}

