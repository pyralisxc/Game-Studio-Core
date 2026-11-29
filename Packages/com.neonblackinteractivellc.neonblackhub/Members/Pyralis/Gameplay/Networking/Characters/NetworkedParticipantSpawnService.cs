using NeonBlack.Gameplay.Core.Contracts;
using NeonBlack.Gameplay.Data.Definitions;
using NeonBlack.Gameplay.Data.Participants;
using NeonBlack.Gameplay.Glue.Session;
using NeonBlack.Gameplay.Glue.Spawning;
using NeonBlack.Gameplay.Modules.Character;
using Unity.Netcode;
using UnityEngine;
#if NEONBLACK_ENABLE_PYS_AUTHORING
using Pys.Authoring.Contracts;
#endif

namespace NeonBlack.Gameplay.Networking.Participants
{
    /// <summary>
    /// Drop-in replacement for <see cref="ParticipantSpawnService"/> in online sessions.
    /// Registers spawned pawns with NGO and despawns them cleanly on removal.
    /// </summary>
#if NEONBLACK_ENABLE_PYS_AUTHORING
    [AuthoringContract(
        Category = "Networking",
        CapabilityPath = "Networking/Participants/Networked Participant Spawn Service",
        Surface = AuthoringSurface.Goal,
        Summary = "Drop-in replacement for ParticipantSpawnService in online sessions. Registers pawns with NGO.",
        SuccessChecks = new[] { "Spawned pawns have a valid NetworkObject and are correctly replicated to clients." },
        RoleTags = new[] { "IntentRouteEssential", "NetworkRouteSupport" },
        Tags = new[] { "capability:Networking", "runtime:Networking" }
    )]
#endif
    public class NetworkedParticipantSpawnService : ParticipantSpawnService
    {
        public override GameObject SpawnParticipantPawn(ParticipantHandle participant)
        {
            GameObject instance = base.SpawnParticipantPawn(participant);
            if (instance == null)
                return null;

            NetworkObject networkObject = instance.GetComponent<NetworkObject>();
            if (networkObject != null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
            {
                if (participant.OwnerClientId == NetworkManager.ServerClientId)
                    networkObject.Spawn(true);
                else
                    networkObject.SpawnWithOwnership(participant.OwnerClientId, true);
            }

            return instance;
        }

        protected override void DestroyPawnInstance(GameObject go)
        {
            if (go == null)
                return;

            NetworkObject networkObject = go.GetComponent<NetworkObject>();
            if (networkObject != null && networkObject.IsSpawned && NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
            {
                networkObject.Despawn(true);
                return;
            }

            base.DestroyPawnInstance(go);
        }
    }
}
