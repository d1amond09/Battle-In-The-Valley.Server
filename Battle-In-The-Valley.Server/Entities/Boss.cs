using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Server.Entities;

public class Boss : IDamageable
{
	public Team Team { get; private set; }
	public NetVector3 Position { get; private set; }
	public bool IsDead => CurrentHp <= 0;
	public float CollisionRadius => 2.5f;

	public float MaxHp = 5000;
	public float CurrentHp;
	public float Damage = 100;
	public float AttackRange = 9.0f;
	public float AgroRadius = 25.0f;
	public float AttackSpeed = 2.0f;

	private Player _target;
	private float _attackCooldown = 0f;

	private float _verticalVelocity = 0f;
	private bool _isGrounded = false;
	private const float GRAVITY = -19.62f;

	public Boss(Team team, NetVector3 startPos)
	{
		Team = team;
		Position = startPos;
		CurrentHp = MaxHp;
	}

	public void TakeDamage(float amount)
	{
		if (IsDead) return;
		CurrentHp -= amount;
		if (CurrentHp < 0) CurrentHp = 0;
		Console.ForegroundColor = ConsoleColor.Magenta;
		Console.WriteLine($"BOSS (Team {this.Team}) took {amount} damage. Current HP: {this.CurrentHp}/{this.MaxHp}");
		Console.ResetColor();
	}

	public void Update()
	{
		if (IsDead) return;

		ApplyGravity();

		if (_attackCooldown > 0)
		{
			_attackCooldown -= (1f / 30f);
		}

		FindTarget();

		NetVector3 horizontalMovement = NetVector3.Zero;

		if (_target != null)
		{
			float dist = NetVector3.Distance(Position, _target.Position);

			if (_target.IsDead || dist > AgroRadius)
			{
				_target = null;
				return;
			}

			if (dist <= AttackRange && _attackCooldown <= 0)
			{
				_target.TakeDamage(this.Damage);
				_attackCooldown = AttackSpeed;
			}
		}

		ApplyMovement();
	}

	private void ApplyGravity()
	{
		_isGrounded = Position.Y <= 1.0f;

		if (_isGrounded && _verticalVelocity < 0)
		{
			_verticalVelocity = -2f;
		}
		else
		{
			_verticalVelocity += GRAVITY * (1f / 30f);
		}
	}

	private void ApplyMovement()
	{
		var newPos = Position;
		newPos.Y += _verticalVelocity * (1f / 30f);

		if (newPos.Y < 1.0f)
		{
			newPos.Y = 1.0f;
		}

		Position = newPos;
	}

	private void FindTarget()
	{
		if (_target != null && !_target.IsDead && NetVector3.Distance(Position, _target.Position) <= AgroRadius)
		{
			return;
		}

		var potentialTargets = GameServer.Damageables
			   .OfType<Player>()
			   .Where(p => !p.IsDead && p.Team != this.Team)
			   .ToList();

		Player closestTarget = null;
		float minDistance = AgroRadius;

		foreach (var player in potentialTargets)
		{
			float distance = NetVector3.Distance(this.Position, player.Position);
			if (distance < minDistance)
			{
				minDistance = distance;
				closestTarget = player;
			}
		}

		_target = closestTarget;
	}
}