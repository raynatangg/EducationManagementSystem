using FishNet;
using FishNet.Discovery;
using FishNet.Managing;
using MixedReality.Toolkit.UX;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public enum GamePlayType {
    Singleplayer, Multiplayer
}

public class Login : MonoBehaviour {
    List<string> _endPoints = new List<string>();
    List<List<string>> splittedEndPoints = new List<List<string>>();

    #region UI
    [Header("Client Panel")]
    [SerializeField] GameObject startPanel;
    [SerializeField] PressableButton startButton;

    [Header("Server Panel")]
    [SerializeField] GameObject AdminServerLogin;

    [Header("Loading Panel")]
    [SerializeField] GameObject loadingPanel;

    [Header("Ip Address Selection")]
    [SerializeField] GameObject roomPanel;
    [SerializeField] GameObject[] joinRoomButtons;

    [Header("Error Panel")]
    [SerializeField] GameObject errorPanel;
    [SerializeField] PressableButton searchAgainButton;
    [SerializeField] PressableButton cancelSearchingButton;
    [Space(15)]
    #endregion

    int currentPage = 0;

    [Header("Networking Setup")]
    [SerializeField] public bool isServer = false; 
    [SerializeField] bool isDirectJoinServer = false;
    #region For Network Discovery
    [SerializeField] NetworkDiscovery networkDiscovery;
    [SerializeField] ushort port;
    public ushort GetPort() {
        return port;
    }
    [SerializeField] float searchTimeout;
    public float GetSearchTimeout() {
        return searchTimeout;
    }
    [SerializeField] string secret;
    public string GetSecret() {
        return secret;
    }
    #endregion
    [Space(15)]

    public static Login instance;
    [Header("Game Mode")]
    public GamePlayType gameModeLocal;

    private void Awake() {
        instance = this;
        networkDiscovery.ServerFoundCallback += AddingEndPoint;
        //singleplayerModeButton.onClick.AddListener(delegate {
        //    PanelActivation(startPanel, false);
        //    SinglePlayer();
        //});

        startButton.GetComponent<PressableButton>().OnClicked.AddListener(() =>  {
            SearchServer();
        });

        //hostServerButton.onClick.AddListener(delegate {
        //    StartServer();
        //});

        //joinAsClientButton.onClick.AddListener(delegate {
        //    SearchServer();
        //});

        searchAgainButton.GetComponent<PressableButton>().OnClicked.AddListener(() => {
            SearchServer();
        });

        cancelSearchingButton.GetComponent<PressableButton>().OnClicked.AddListener(() => {
            PanelActivation(startPanel, true);
        });
    }

    private void Start() {
        InitialSetup();
    }

    void InitialSetup() {
        foreach (GameObject child in joinRoomButtons) {
            child.SetActive(false);
        }
        if (isServer) {
            StartServer();
            PanelActivation(AdminServerLogin, true);
        } else {
            PanelActivation(startPanel, true);
        }
    }

    public void StartServer() {
        _endPoints.Clear();
        splittedEndPoints.Clear();
        InstanceFinder.ServerManager.StartConnection(port);
        networkDiscovery.AdvertiseServer();
        PanelActivation(startPanel, false);
    }

    public void SearchServer() {
        networkDiscovery.SearchForServers();
        PanelActivation(loadingPanel);
        _endPoints.Clear();
        splittedEndPoints.Clear();
        gameModeLocal = GamePlayType.Multiplayer;
    }

    public void FailedServerSearch() {
        PanelActivation(errorPanel);
    }

    private void PanelActivation(GameObject panel = null, bool activationStatus = true) {
        AdminServerLogin.SetActive(false);
        startPanel.SetActive(false);
        errorPanel.SetActive(false);
        //loginUserPanel.SetActive(false);
        loadingPanel.SetActive(false);
        roomPanel.SetActive(false);
        if (isServer) {  }
        if (panel) panel.SetActive(activationStatus);
    }

    private void AddingEndPoint(IPEndPoint endPoint) {
        if (_endPoints.Contains(endPoint.Address.ToString())) return;
        _endPoints.Add(endPoint.Address.ToString());
        splittedEndPoints = ListSplit(_endPoints);
        if (isDirectJoinServer) {
            if (splittedEndPoints[currentPage][0] != null) JoinServer(splittedEndPoints[currentPage][0]);
            PanelActivation(null);
        } else {
            StartCoroutine(AssigningButton(0));
        }
    }

    private IEnumerator AssigningButton(float secondsToWait) {
        yield return new WaitForSeconds(secondsToWait);
        foreach (GameObject child in joinRoomButtons) {
            child.SetActive(false);
        }
        if (splittedEndPoints.Count > 0 && splittedEndPoints[currentPage].Count > 0) {
            for (int i = 0; i < splittedEndPoints[currentPage].Count; i++) {
                string ipAddress = splittedEndPoints[currentPage][i];
                joinRoomButtons[i].SetActive(true);
                joinRoomButtons[i].GetComponentInChildren<TMP_Text>().text = ipAddress;
                joinRoomButtons[i].GetComponent<Button>().onClick.AddListener(() => { 
                    JoinServer(ipAddress);
                    PanelActivation(roomPanel, false);
                });
                PanelActivation(roomPanel);
            }
        }
    }

    private void JoinServer(string ipAddress) {
        InstanceFinder.ClientManager.StartConnection(ipAddress, port);
        networkDiscovery.isIpButtonPressed = true;
        networkDiscovery.StopSearchingOrAdvertising();
    }

    private List<List<string>> ListSplit(List<string> itemList) {
        if (itemList.Count <= 0) return null;
        int numberOfGroups = itemList.Count / joinRoomButtons.Length;
        List<List<string>> itemsData = new List<List<string>>();
        for (int i = 0; i < numberOfGroups; i++) {
            int startIndex = i * joinRoomButtons.Length;
            List<string> group = itemList.GetRange(startIndex, joinRoomButtons.Length);
            itemsData.Add(group);
        }
        if (itemList.Count % joinRoomButtons.Length != 0) {
            int startIndex = numberOfGroups * joinRoomButtons.Length;
            int remainingItems = itemList.Count - startIndex;
            List<string> remainingGroup = itemList.GetRange(startIndex, remainingItems);
            itemsData.Add(remainingGroup);
        }
        return itemsData;
    }
}
