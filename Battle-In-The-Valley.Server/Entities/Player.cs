using Battle_In_The_Valley.Shared;
using Battle_In_The_Valley.Shared.Enums;
using Battle_In_The_Valley.Shared.Interfaces;
using Battle_In_The_Valley.Shared.Models;

namespace Battle_In_The_Valley.Server.Entities;

public class Player : IDamageable
{
	public int Id { get; private set; }
	public Team Team { get; private set; }
	public NetVector3 Position { get; private set; }
	public float CollisionRadius => 0.2f;
	public bool IsDead { get; private set; }
	public PlayerStats Stats { get; private set; }

	public float MaxHp;
	public float CurrentHp;

	public Dictionary<int, float> AbilityCooldowns = new Dictionary<int, float>();
	public List<int> PurchasedAbilities = new List<int>();

	private NetVector3 _inputDirection;
	private NetVector3 _forwardDirection;

	private bool _isAttacking;
	private float _respawnTimer = 0f;
	private const float RESPAWN_TIME = 5.0f;
	private NetVector3 _spawnPosition;
	private float _verticalVelocity = 0f;
	private bool _isGrounded = false;
	private const float GRAVITY = -19.62f;
	private float _attackCooldown = 0f;

	public Player(int id, Team team, NetVector3 spawnPos)
	{
		Id = id;
		Team = team;
		Position = spawnPos;
		_spawnPosition = spawnPos;
		Stats = new PlayerStats();
	}

	public void FinalizeSetup()
	{
		MaxHp = Stats.MaxHP;
		CurrentHp = MaxHp;
	}

	public void Update()
	{
		if (IsDead)
		{
			_respawnTimer -= 1f / 30f;
			if (_respawnTimer <= 0) Respawn();
			return;
		}

		if (AbilityCooldowns.Count > 0)
		{
			foreach (var abilityId in AbilityCooldowns.Keys.ToList())
			{
				AbilityCooldowns[abilityId] -= (1f / 30f);
				if (AbilityCooldowns[abilityId] <= 0)
				{
					AbilityCooldowns.Remove(abilityId);
				}
			}
		}

		if (_attackCooldown > 0)
		{
			_attackCooldown -= (1f / 30f);
		}

		CheckGrounded();
		ApplyGravity();
		Move();

		if (_isAttacking) Attack();
	}

	public void AddPurchasedItem(int purchaseId)
	{
		var item = GameLibrary.GetItem(purchaseId);
		if (item != null)
		{
			item.ApplyStats(Stats);
			return;
		}

		var ability = GameLibrary.GetAbility(purchaseId);
		if (ability != null)
		{
			PurchasedAbilities.Add(purchaseId);
		}
	}

	public void TakeDamage(float amount)
	{
		if (IsDead) return;

		float damageTaken = amount - Stats.Defense;
		if (damageTaken < 1) damageTaken = 1;

		CurrentHp -= damageTaken;
		if (CurrentHp <= 0)
		{
			CurrentHp = 0;
			Die();
		}
	}

	private void Die()
	{
		IsDead = true;
		_respawnTimer = RESPAWN_TIME;
	}

	private void Respawn()
	{
		IsDead = false;
		CurrentHp = MaxHp;
		Position = _spawnPosition;
		_verticalVelocity = 0;
	}

	public void SetInput(NetVector3 moveDir, NetVector3 forwardDir)
	{
		_inputDirection = moveDir;
		_forwardDirection = forwardDir;
	}

	public void PerformBasicAttack()
	{
		if (_attackCooldown > 0) return;
		NetVector3 forward = GetForwardDirection();

		GameServer.SpawnProjectile(ProjectileType.BasicAttack, this.Id, this.Position, forward, this.Team, this.Stats.Damage, 25f, 2f, false, 0.5f);

		ServerSend.SendAbilityUsedVFX(this.Id, 0, this.Position);
		_attackCooldown = 0.85f;
	}

	private NetVector3 GetForwardDirection()
	{
		return _forwardDirection;
	}

	private void CheckGrounded()
	{
		if (Position.Y <= 1.1f)
		{
			_isGrounded = true;
			var newPos = Position;
			newPos.Y = 1;
			Position = newPos;
		}
		else
		{
			_isGrounded = false;
		}
	}

	private void ApplyGravity()
	{
		if (_isGrounded && _verticalVelocity < 0)
		{
			_verticalVelocity = -2f;
		}
		else
		{
			_verticalVelocity += GRAVITY * (1f / 30f);
		}
	}

	private void Move()
	{
		var newPos = Position;
		if (_inputDirection.X != 0 || _inputDirection.Z != 0)
		{
			float len = (float)Math.Sqrt(_inputDirection.X * _inputDirection.X + _inputDirection.Z * _inputDirection.Z);
			if (len > 1)
			{
				_inputDirection.X /= len;
				_inputDirection.Z /= len;
			}
			newPos.X += _inputDirection.X * Stats.MoveSpeed * (1f / 30f);
			newPos.Z += _inputDirection.Z * Stats.MoveSpeed * (1f / 30f);
		}

		newPos.Y += _verticalVelocity * (1f / 30f);
		Position = newPos;
	}

	private void Attack()
	{
		Boss targetBoss = Team == Team.Red ? GameServer.BlueBoss : GameServer.RedBoss;
		if (targetBoss != null && !targetBoss.IsDead)
		{
			float distToBoss = NetVector3.Distance(Position, targetBoss.Position);
			if (distToBoss <= Stats.AttackRange + 3.0f)
			{
				targetBoss.TakeDamage(Stats.Damage * (1f / 30f));
			}
		}

		foreach (var client in GameServer.Clients.Values)
		{
			if (client.Player != null && !client.Player.IsDead && client.Player.Team != Team)
			{
				float distToPlayer = NetVector3.Distance(Position, client.Player.Position);
				if (distToPlayer <= Stats.AttackRange)
				{
					client.Player.TakeDamage(Stats.Damage * (1f / 30f));
				}
			}
		}
	}

	public void UseAbility(int abilityId, NetVector3 targetPosition)
	{
		if (!PurchasedAbilities.Contains(abilityId) || AbilityCooldowns.ContainsKey(abilityId)) return;

		var ability = GameLibrary.GetAbility(abilityId);
		if (ability == null) return;

		float distance = NetVector3.Distance(this.Position, targetPosition);
		if (ability.CastRange > 0 && distance > ability.CastRange + 0.5f) return;

		switch (ability.Id)
		{
			case 101:
				NetVector3 d = targetPosition - this.Position;
				float l = (float)Math.Sqrt(d.X * d.X + d.Y * d.Y + d.Z * d.Z);
				if (l > 0)
				{
					d.X /= l; d.Y /= l; d.Z /= l;
				}

				float fireballPower = ability.GetPower(Stats);
				GameServer.SpawnProjectile(ProjectileType.Fireball, this.Id, this.Position, d, this.Team, fireballPower, 15f, 5f, true, 1.0f);

				break;

			case 102:
				float healAmount = ability.GetPower(Stats);
				CurrentHp = Math.Min(MaxHp, CurrentHp + healAmount);
				targetPosition = this.Position;
				break;

			case 103:
				var newPos = Position;
				NetVector3 direction = targetPosition - newPos;
				float len = (float)Math.Sqrt(direction.X * direction.X + direction.Z * direction.Z);
				float dashDistance = (len < ability.CastRange) ? len : ability.CastRange;

				if (len > 0.1f)
				{
					direction.X /= len;
					direction.Z /= len;
					newPos.X += direction.X * dashDistance;
					newPos.Z += direction.Z * dashDistance;
				}
				Position = newPos;
				targetPosition = this.Position;
				break;

			case 104:
				float smashPower = ability.GetPower(Stats);
				foreach (var target in GameServer.Damageables)
				{
					if (target.Team == this.Team || target.IsDead) continue;
					if (NetVector3.Distance(this.Position, target.Position) <= ability.CastRange)
					{
						Console.WriteLine($"Heavy Smash hit a target of type {target.GetType().Name} on Team {target.Team}. Applying {smashPower} damage.");
						target.TakeDamage(smashPower);
					}
				}
				targetPosition = this.Position;
				break;
		}

		ServerSend.SendAbilityUsedVFX(this.Id, abilityId, targetPosition);
		AbilityCooldowns[abilityId] = ability.Cooldown;
	}
}