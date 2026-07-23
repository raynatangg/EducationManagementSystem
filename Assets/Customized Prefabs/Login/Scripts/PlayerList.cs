using FishNet;
using FishNet.Connection;
using FishNet.Managing;
using FishNet.Managing.Client;
using FishNet.Managing.Server;
using FishNet.Object;
using FishNet.Transporting;
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.Events;
using FishNet.Object.Synchronizing;

[Serializable]
public enum PlayerType {
    Host,
    Client
}

[Serializable]
public class PlayerData {
    public int playerId;
    public PlayerType playerType;
}

public class PlayerList : NetworkBehaviour {
    public List<PlayerData> playersList = new List<PlayerData>();
    private void Awake() {
    }

    private void OnEnable() {
        InstanceFinder.ServerManager.OnRemoteConnectionState += OnClientConnectionStateChanged;
    }

    private void OnDisable() {
        InstanceFinder.ServerManager.OnRemoteConnectionState -= OnClientConnectionStateChanged;
    }

    private void OnClientConnectionStateChanged(NetworkConnection fishNetConnection, RemoteConnectionStateArgs newState) {
        if (newState.ConnectionState == RemoteConnectionState.Stopped) {
            playersList.Remove(playersList.FirstOrDefault(player => player.playerId == fishNetConnection.ClientId));
        }
        if (playersList.Count > 0) {
            if (!playersList.Any(player => player.playerType == PlayerType.Host)) {
                playersList[0].playerType = PlayerType.Host;
                HostChanged(playersList[0].playerId);
            }
        }
    }

    public override void OnStartClient() {
        base.OnStartClient();
        AddingNewPlayerToListServer(new PlayerData {
            playerId = InstanceFinder.ClientManager.Connection.ClientId,
            playerType = PlayerType.Client
        });
    }

    [ServerRpc(RequireOwnership = false)]
    void AddingNewPlayerToListServer(PlayerData playerData) {
        playersList.Add(playerData);
        if (!playersList.Any(player => player.playerType == PlayerType.Host)) {
            playersList[0].playerType = PlayerType.Host;
            HostChanged(playersList[0].playerId);
        }
    }

    [ObserversRpc]
    void HostChanged(int clientId) {
        if (InstanceFinder.ClientManager.Connection.ClientId == clientId) {
        }
    }
}

