using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Shared.Content.Items
{
	public class ItemBerserkRing : IItem
	{
		public int Id => 4;
		public string Name => "Berserk Ring";
		public int Cost => 200;
		public void ApplyStats(PlayerStats stats)
		{
			stats.Damage += 30f;
			stats.Defense -= 5f;
		}
	}

}

