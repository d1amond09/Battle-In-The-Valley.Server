using System.Collections.Generic;
using Battle_In_The_Valley.Shared.Content.Abilities;
using Battle_In_The_Valley.Shared.Content.Items;
using Battle_In_The_Valley.Shared.Interfaces;

namespace Battle_In_The_Valley.Shared
{
	public static class GameLibrary
	{
		public static Dictionary<int, IItem> Items = new Dictionary<int, IItem>();
		public static Dictionary<int, IAbility> Abilities = new Dictionary<int, IAbility>();

		public static void Initialize()
		{
			Items.Clear();
			Abilities.Clear();
		
			AddItem(new ItemSword());
			AddItem(new ItemArmor());
			AddItem(new ItemBoots());
			AddItem(new ItemBerserkRing());

			AddAbility(new AbilityFireball());
			AddAbility(new AbilityHeal());
			AddAbility(new AbilityDash());
			AddAbility(new AbilitySmash());
		}

		private static void AddItem(IItem item) => Items.Add(item.Id, item);
		private static void AddAbility(IAbility ability) => Abilities.Add(ability.Id, ability);

		public static IItem? GetItem(int id)
		{
			if (Items.TryGetValue(id, out IItem? value)) return value;
			return null;
		}

		public static IAbility? GetAbility(int id)
		{
			if (Abilities.TryGetValue(id, out IAbility? value)) return value;
			return null;
		}
	}
}

