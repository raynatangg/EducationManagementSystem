using FishNet.Object;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NotificationsManager : NetworkBehaviour
{
    public static NotificationsManager Instance;
    [SerializeField] GameObject NotificationPanelServer;
    [SerializeField] GameObject NotificationPanelClient;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    #region Server to Client Notifications

    [Server]
    public void NotifyClients(string message)
    {
        // Sends a notification from the server to all clients
        RpcNotifyClients(message);
    }

    [ObserversRpc]
    private void RpcNotifyClients(string message)
    {
       ShowNotification(NotificationPanelClient, message);
    }
    #endregion

    #region Client to Server Notifications

    public void NotifyServer(string message)
    {
        CmdNotifyServer(message);
    }

    [ServerRpc(RequireOwnership = false)]
    private void CmdNotifyServer(string message)
    {
        ShowNotification(NotificationPanelServer, message);
    }
    #endregion

    private void ShowNotification(GameObject panel, string message)
    {
        panel.SetActive(true);
        TMP_Text textComponent = panel.GetComponentInChildren<TextMeshPro>();
        if (textComponent != null)
        {
            textComponent.text = message;
        }
    }

    private void CloseBtn(GameObject newItem, GameObject oldItem)
    {
        newItem.SetActive(false);
        oldItem.SetActive(true);
    }
}
