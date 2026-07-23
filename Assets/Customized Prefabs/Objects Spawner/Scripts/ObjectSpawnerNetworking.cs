using FishNet;
using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawnerNetworking : NetworkBehaviour {
    [SerializeField] ObjectSpawnerFunction objectSpawner;

    [ServerRpc(RequireOwnership = false)]
    public void SpawnObjectServer(int index, Transform parent = null) {
        if (index >= 0) {
            GameObject obj = objectSpawner.SpawnObject(index, parent);
            InstanceFinder.ServerManager.Spawn(obj);
            objectSpawner.spawnedObjects.Add(obj);
        } else {
            foreach (GameObject obj in objectSpawner.spawnedObjects) {
                Despawn(obj);
            }
            objectSpawner.spawnedObjects.Clear();
        }
    }
}
