using FishNet;
using FishNet.Discovery;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkConfiguration : NetworkBehaviour {
    readonly SyncVar<bool> isModeSet = new();
    readonly SyncVar<GamePlayType> gameModeServer = new();

    [SerializeField] NetworkDiscovery networkDiscovery;

    private void Awake() {

    }

    public override void OnStartClient() {
        base.OnStartClient();
        ModeChangeServer(Login.instance.gameModeLocal);
        if (isModeSet.Value && gameModeServer.Value != Login.instance.gameModeLocal) {
            InstanceFinder.ClientManager.StopConnection();
            isModeSet.Value = false;
            Login.instance.FailedServerSearch();
            networkDiscovery.isIpButtonPressed = false;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void ModeChangeServer(GamePlayType GameMode) {
        if (IsServer && !isModeSet.Value) {
            switch (GameMode) {
                case GamePlayType.Singleplayer:
                InstanceFinder.TransportManager.Transport.SetMaximumClients(1);
                break;
                case GamePlayType.Multiplayer:
                break;
            }
            gameModeServer.Value = GameMode;
            isModeSet.Value = true;
            ModeChangeObserver(GameMode);
        }
    }

    [ObserversRpc(BufferLast = true)]
    void ModeChangeObserver(GamePlayType GameMode) {
        switch (GameMode) {
            case GamePlayType.Singleplayer:
            InstanceFinder.TransportManager.Transport.SetMaximumClients(1);
            break;
            case GamePlayType.Multiplayer:
            break;
        }
        gameModeServer.Value = GameMode;
        isModeSet.Value = true;
    }
}
