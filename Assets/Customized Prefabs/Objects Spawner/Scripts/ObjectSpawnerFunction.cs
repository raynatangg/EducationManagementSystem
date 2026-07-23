using FishNet.Object;
using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSpawnerFunction : MonoBehaviour {
    [Serializable]
    public class ButtonClass {
        public PressableButton button;
        public int objIndex;
    }

    [SerializeField] ObjectSpawnerNetworking objectSpawnerNetworking;

    public GameObject[] spawnableObjects;
    public Transform objectsHolder;

    public List<GameObject> spawnedObjects = new List<GameObject>();

    #region UI
    [Header("UI")]
    [SerializeField] ButtonClass[] buttons;
    #endregion

    private void Awake() {
        foreach (ButtonClass button in buttons) {
            button.button.GetComponent<PressableButton>().OnClicked.AddListener(() => {
                if (Login.instance.gameModeLocal == GamePlayType.Multiplayer) {
                    objectSpawnerNetworking.SpawnObjectServer(button.objIndex);
                } else {
                    LocalSpawning(button.objIndex);
                }
            });
        }
    }

    public GameObject SpawnObject(int index, Transform parent) {
        return Instantiate(spawnableObjects[index], parent);
    }

    void LocalSpawning(int index) {
        GameObject obj = SpawnObject(index, null);
        NetworkObject networkObject = obj.GetComponent<NetworkObject>();
        if (networkObject != null) {
            Destroy(networkObject);
        }
        obj.SetActive(true);
        spawnedObjects.Add(obj);
    }

    void LocalDeSpawning() {
        foreach (GameObject obj in spawnedObjects) {
            Destroy(obj);
        }
        spawnedObjects.Clear();
    }
}
