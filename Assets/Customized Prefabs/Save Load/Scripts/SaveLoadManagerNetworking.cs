using FishNet;
using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class SaveLoadManagerNetworking : NetworkBehaviour {
    [SerializeField] SaveLoadManager saveLoadManager;

    public override void OnStartClient() {
        base.OnStartClient();
        RequestGettingRoomList();
    }


    public override void OnStartServer() {
        base.OnStartServer();
        saveLoadManager.LoadAllRoomsData();
        saveLoadManager.UpdateRoomsList();
    }

    #region Network Request Existing Rooms
    void RequestGettingRoomList() {
        AssignListServer();
    }

    [ServerRpc(RequireOwnership = false)]
    void AssignListServer() {
        AssignListObserver(saveLoadManager.allRoomsData);
    }

    [ObserversRpc]
    void AssignListObserver(AllRooms roomData) {
        saveLoadManager.allRoomsData = roomData;
        saveLoadManager.UpdateRoomsList();
    }
    #endregion

    #region Network Saving
    [ServerRpc(RequireOwnership = false)]
    public void SaveDataServerRpc(RoomData roomData) {
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        saveLoadManager.SaveData(roomData);
        saveLoadManager.UpdateRoomsList();
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        ClientReceiveNewData(saveLoadManager.allRoomsData);
    }

    [ObserversRpc(BufferLast = true)]
    void ClientReceiveNewData(AllRooms allRoomsData) {
        saveLoadManager.allRoomsData = allRoomsData;
        saveLoadManager.UpdateRoomsList();
    }
    #endregion

    #region Network Delete Room
    [ServerRpc(RequireOwnership = false)]
    public void DeleteRoomServer(AllRooms allRoomsData) {
        saveLoadManager.allRoomsData = allRoomsData;
        DeleteRoomObserver(allRoomsData);
        saveLoadManager.RemoveRoomFromJSon();
        saveLoadManager.UpdateRoomsList();
    }

    [ObserversRpc]
    public void DeleteRoomObserver(AllRooms allRoomsData) {
        saveLoadManager.allRoomsData = allRoomsData;
        saveLoadManager.UpdateRoomsList();
    }
    #endregion

    [ServerRpc(RequireOwnership = false)]
    public void SpawnObject(GameObject obj, ObjectData objData) {
        GameObject spawnedObj = Instantiate(obj);
        InstanceFinder.ServerManager.Spawn(spawnedObj);
        spawnedObj.transform.localPosition = objData.position;
        spawnedObj.transform.localRotation = objData.rotation;
    }
}
