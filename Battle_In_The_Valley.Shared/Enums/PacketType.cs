namespace Battle_In_The_Valley.Shared.Enums
{
	public enum PacketType
	{
		Welcome = 1,
		WelcomeReceived,
		LobbyStateUpdate, 
		TeamChangeRequest,  
		PlayerReady,
		PlayerDisconnect,
		AbilityUsedVFX,
		GameStart,      
		ShopData,
		JoinRequest,      
		GameStateUpdate, 
		PlayerInput,      
		PlayerAttackRequest,
		AbilityCast,      
		GameEnd           
	}

}

