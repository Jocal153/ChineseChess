using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HostorClientPanel : MonoBehaviour
{
    [SerializeField]
    private Button buttonHost;

    [SerializeField]
    private Button buttonClient;

    [SerializeField]
    private Button buttonClose;

    NetworkManager networkManager;
    private void Awake()
    {
        networkManager = FindObjectOfType<NetworkManager>();
    }

    private void OnEnable()
    {
        buttonHost.onClick.AddListener(() => networkManager.StartHost());

        buttonClient.onClick.AddListener(() => networkManager.StartClient());

        buttonClose.onClick.AddListener(() => gameObject.SetActive(false));
    }
}
