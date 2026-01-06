namespace Battle_In_The_Valley.Shared.Models
{
	public class PlayerStats
	{
		public float MaxHP;
		public float MoveSpeed;
		public float Damage;
		public float Defense;
		public float AttackRange;

		public PlayerStats()
		{
			MaxHP = 1000f;
			MoveSpeed = 5.0f;
			Damage = 25f;
			Defense = 0f;
			AttackRange = 2.0f;
		}

		public void Reset()
		{
			MaxHP = 1000f;
			MoveSpeed = 5.0f;
			Damage = 10f;
			Defense = 0f;
		}
	}

}

