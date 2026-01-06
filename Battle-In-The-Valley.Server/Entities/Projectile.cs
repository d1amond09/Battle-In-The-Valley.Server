using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Server.Entities;

public class Projectile
{
	public int Id { get; private set; }
	public int OwnerId { get; private set; }
	public NetVector3 Position { get; private set; }
	public Team Team { get; private set; }
	public float Damage { get; private set; }
	public bool IsDestroyed { get; private set; }

	private NetVector3 _direction;
	private float _speed;
	private float _lifetime;
	private bool _isAreaEffect; 
	private float _collisionRadius;

	public Projectile(int id, int ownerId, NetVector3 startPosition, NetVector3 direction, Team team, float damage, float speed, float lifetime, bool isAreaEffect = false, float collisionRadius = 0.5f)
	{
		Id = id;
		OwnerId = ownerId;
		Position = startPosition;
		_direction = direction;
		Team = team;
		Damage = damage;
		_speed = speed;
		_lifetime = lifetime;
		_isAreaEffect = isAreaEffect;
		_collisionRadius = collisionRadius;
		IsDestroyed = false;
	}

	public void Update()
	{
		if (IsDestroyed) return;
		Console.WriteLine($"Projectile {Id} updating. Pos: ({Position.X:F1}, {Position.Y:F1}, {Position.Z:F1})");
		Move();
		CheckLifetime();
		if (!IsDestroyed) CheckCollision();
	}

	private void Move()
	{
		var newPos = Position;
		newPos.X += _direction.X * _speed * (1f / 30f);
		newPos.Y += _direction.Y * _speed * (1f / 30f);
		newPos.Z += _direction.Z * _speed * (1f / 30f);
		Position = newPos;
	}

	private void CheckLifetime()
	{
		_lifetime -= (1f / 30f);
		if (_lifetime <= 0)
		{
			Destroy();
		}
	}

	private void CheckCollision()
	{
		foreach (var target in GameServer.Damageables)
		{
			if (target.Team == this.Team || target.IsDead) continue;
			if (target is Player p && p.Id == this.OwnerId) continue;

			float requiredDistance = this._collisionRadius + target.CollisionRadius;

			float currentDistance = NetVector3.Distance(this.Position, target.Position);

			if (currentDistance <= requiredDistance)
			{
				Console.ForegroundColor = ConsoleColor.Cyan;
				string targetType = target is Player ? "Player" : "Boss";
				Console.WriteLine($"!!! COLLISION DETECTED !!! Projectile {Id} hit {targetType} (Team {target.Team}).");
				Console.ResetColor();

				if (_isAreaEffect)
				{
					ApplyAreaDamage(this.Position);
				}
				else
				{
					target.TakeDamage(this.Damage);
				}

				int vfxId = _isAreaEffect ? 101 : 0; 
				ServerSend.SendAbilityUsedVFX(0, vfxId, this.Position);
				Destroy();
				return;
			}
		}
	}

	private void ApplyAreaDamage(NetVector3 explosionCenter)
	{
		float areaRadius = 2.0f; 
		foreach (var target in GameServer.Damageables)
		{
			if (target.Team == this.Team || target.IsDead) continue;

			if (NetVector3.Distance(explosionCenter, target.Position) <= areaRadius)
			{
				target.TakeDamage(this.Damage);
				Console.WriteLine($"Area damage applied to {target.GetType().Name} on team {target.Team}");
			}
		}
	}

	private void Destroy()
	{
		IsDestroyed = true;
	}
}

