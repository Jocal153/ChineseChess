using UnityEngine;
using UnityEngine.UI;
using Mirror;
using System.Collections.Generic;
using TMPro;

public class RoomUI : MonoBehaviour
{
    public static RoomUI Instance { get; private set; }

    [Header("房间信息")]
    [SerializeField] private TextMeshProUGUI player1Text;
    [SerializeField] private TextMeshProUGUI player2Text;
    [SerializeField] private TextMeshProUGUI player1ReadyText;
    [SerializeField] private TextMeshProUGUI player2ReadyText;

    [Header("按钮")]
    [SerializeField] private Button readyButton;
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;

    [Header("队伍选择")]
    [SerializeField] private TMP_Dropdown squadDropdown;

    // 修改：RoomPlayer -> NetworkPlayerManager
    private NetworkPlayerManager localPlayer;
    private bool isReady = false;

    private void Awake()
    {
        //NetworkClient.Ready();
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        readyButton.onClick.AddListener(OnReadyClicked);
        startButton.onClick.AddListener(OnStartClicked);
        backButton.onClick.AddListener(OnBackClicked);
        squadDropdown.onValueChanged.AddListener(OnSquadSelected);

        LoadSquads();
    }

    private void Update()
    {
        if (localPlayer == null)
            FindLocalPlayer();

        UpdateButtonStates();
    }

    // 修改：查找 NetworkPlayerManager
    private void FindLocalPlayer()
    {
        foreach (var player in FindObjectsOfType<NetworkPlayerManager>())
        {
            if (player.isLocalPlayer)
            {
                localPlayer = player;
                break;
            }
        }
    }

    private void LoadSquads()
    {
        squadDropdown.ClearOptions();
        var options = new List<string>();

        if (SquadManager.Instance != null)
        {
            var squads = SquadManager.Instance.GetAllSquadOrdered();
            foreach (var squad in squads)
            {
                options.Add($"{squad.squadName} (费用: {squad.totalCost})");
            }
        }

        squadDropdown.AddOptions(options);
    }

    public void UpdateRoomUI(int player1Id, int player2Id, bool p1Ready, bool p2Ready)
    {
        player1Text.text = player1Id != -1 ? $"玩家 {player1Id}" : "等待中...";
        player2Text.text = player2Id != -1 ? $"玩家 {player2Id}" : "等待中...";

        player1ReadyText.text = p1Ready ? "已准备" : "未准备";
        player2ReadyText.text = p2Ready ? "已准备" : "未准备";

        player1ReadyText.color = p1Ready ? Color.green : Color.red;
        player2ReadyText.color = p2Ready ? Color.green : Color.red;
    }

    private void OnReadyClicked()
    {
        if (localPlayer == null) return;

        isReady = !isReady;

        if (isReady)
        {
            string selectedSquadId = GetSelectedSquadId();
            // 修改：调用 NetworkPlayerManager 的 CmdSetReady
            localPlayer.CmdSetReady(selectedSquadId);
            readyButton.GetComponentInChildren<TextMeshProUGUI>().text = "取消准备";
        }
        else
        {
            // 修改：调用 NetworkPlayerManager 的 CmdSetNotReady
            localPlayer.CmdSetNotReady();
            readyButton.GetComponentInChildren<TextMeshProUGUI>().text = "准备";
        }
    }

    private void OnStartClicked()
    {
        // 房主可以手动开始（但实际是自动开始）
        Debug.Log("房主手动开始游戏");
    }

    private void OnBackClicked()
    {
        if (localPlayer != null)
            localPlayer.CmdLeaveRoom();

        // 根据玩家类型选择断开方式
        var networkManager = FindObjectOfType<ChessNetworkManager>();
        if (networkManager != null)
        {
            if (NetworkServer.active && NetworkClient.active)
            {
                // 既是服务器又是客户端 → 主机
                Debug.Log("以主机身份退出，停止主机");
                networkManager.StopHost();
            }
            else if (NetworkClient.active)
            {
                // 只是客户端
                Debug.Log("以客户端身份退出，停止客户端");
                networkManager.StopClient();
            }
            else if (NetworkServer.active)
            {
                // 只是服务器（理论上不会发生，但保留）
                Debug.Log("以服务器身份退出，停止服务器");
                networkManager.StopServer();
            }
        }

        UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");
    }

    private void OnSquadSelected(int index)
    {
        if (isReady)
        {
            isReady = false;
            localPlayer?.CmdSetNotReady();
            readyButton.GetComponentInChildren<Text>().text = "准备";
        }
    }

    private void UpdateButtonStates()
    {
        if (localPlayer == null) return;

        bool hasSquad = squadDropdown != null && squadDropdown.value >= 0;
        readyButton.interactable = !isReady && hasSquad;

        // 只有房主能看到开始按钮
        startButton.gameObject.SetActive(localPlayer.isHost);
    }

    private string GetSelectedSquadId()
    {
        if (SquadManager.Instance == null) return "";

        var squads = SquadManager.Instance.GetAllSquadOrdered();
        if (squadDropdown != null && squadDropdown.value >= 0 && squadDropdown.value < squads.Count)
        {
            return squads[squadDropdown.value].squadId;
        }

        return SquadManager.Instance.currentSquadId;
    }
}