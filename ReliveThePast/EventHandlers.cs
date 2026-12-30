using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Wrappers;
using LightContainmentZoneDecontamination;
using MEC;
using PlayerRoles;
using Respawning;
using static ReliveThePast.ReliveThePast;

namespace ReliveThePast;

public class EventHandlers : CustomEventsHandler
{
	bool SpawnWithKeycard = false;

	private void RevivePlayer( Player ply )
	{
		if ( ply == null || ply.Role != RoleTypeId.Spectator || !RespawnAllowed() )
			return;

		int num = UnityEngine.Random.Range( 0, 2 );
		switch ( num )
		{
			case 0:
				ply.SetRole( RoleTypeId.Scientist, reason: RoleChangeReason.Respawn );
				break;
			case 1:
				ply.SetRole( RoleTypeId.ClassD, reason: RoleChangeReason.Respawn );
				if ( SpawnWithKeycard )
					ply.AddItem( Instance.Config.KeycardType );
				break;
		}
	}

	private bool RespawnAllowed()
	{
		var controller = DecontaminationController.Singleton;
		bool deconSoon = controller.IsDecontaminating || controller.ClientTimer.RemainingTimeMinutes <= 1;
		return !Warhead.IsDetonated && !Warhead.IsDetonationInProgress && !deconSoon && WaveManager.Waves.Count > 0;
	}

	public override void OnPlayerDeath( PlayerDeathEventArgs ev )
	{
		Player ply = ev.Player;
		if ( RespawnAllowed() && Instance.Config.RespawnTimer > 0 )
			Timing.CallDelayed( Instance.Config.RespawnTimer, () => RevivePlayer( ply ) );
	}

	public override void OnServerRoundStarted()
	{
		if ( Instance.Config.KeycardDelay > 0 )
			Timing.CallDelayed( Instance.Config.KeycardDelay, () => SpawnWithKeycard = true );
	}
}
