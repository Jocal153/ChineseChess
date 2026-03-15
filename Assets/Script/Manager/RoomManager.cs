using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : NetworkBehaviour
{
    public static RoomManager Instance { get; private set; }

    [Header("房间设置")]
    [SerializeField] private int maxPlayers = 2;
    [SerializeField] private string gameSceneName = "GameScene";

    [SyncVar]
    public int hostPlayerId = -1;  // 房主ID

    [SyncVar]
    public int player1Id = -1;  // 第一个玩家
    [SyncVar]
    public int player2Id = -1;  // 第二个玩家

    [SyncVar]
    public bool player1Ready = false;
    [SyncVar]
    public bool player2Ready = false;

    // 记录每个玩家选择的编队
    private Dictionary<int, string> playerSquads = new Dictionary<int, string>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        }
            

        else
            Destroy(gameObject);
    }

    private void Start()
    {
        Debug.Log($"RoomManager Start - Instance 存在: {(Instance != null)}");
        Debug.Log($"当前场景: {gameObject.scene.name}");
        Debug.Log($"游戏对象名称: {gameObject.name}");
    }

    [Server]
    public void AddPlayer(NetworkPlayerManager player)  // 修改：RoomPlayer -> NetworkPlayerManager
    {
        int id = player.playerID;

        // 第一个加入的是房主，也是玩家1
        if (player1Id == -1)
        {
            player1Id = id;
            player.isHost = true;  // 设置房主标志
            hostPlayerId = id;
        }
        else if (player2Id == -1)
        {
            player2Id = id;
        }
        else
        {
            Debug.Log("房间已满，无法加入");
            return;
        }

        Debug.Log($"玩家 {id} 加入房间 (玩家1:{player1Id}, 玩家2:{player2Id})");

        RpcUpdateRoomUI();
    }

    [Server]
    public void RemovePlayer(NetworkPlayerManager player)  // 修改：RoomPlayer -> NetworkPlayerManager
    {
        int id = player.playerID;

        if (id == player1Id)
        {
            player1Id = -1;
            player1Ready = false;
        }
        else if (id == player2Id)
        {
            player2Id = -1;
            player2Ready = false;
        }

        // 如果房主离开，转让房主
        if (player.isHost && player2Id != -1)
        {
            // 找另一个玩家当房主
            var otherPlayer = FindRoomPlayer(player2Id);
            if (otherPlayer != null)
            {
                otherPlayer.isHost = true;
                hostPlayerId = player2Id;
            }
        }

        Debug.Log($"玩家 {id} 离开房间");
        RpcUpdateRoomUI();
    }

    [Server]
    public void SetPlayerReady(int playerId, bool ready, string squadId)
    {
        if (playerId == player1Id)
        {
            player1Ready = ready;
            if (ready) playerSquads[playerId] = squadId;
        }
        else if (playerId == player2Id)
        {
            player2Ready = ready;
            if (ready) playerSquads[playerId] = squadId;
        }

        Debug.Log($"玩家 {playerId} 准备状态：{ready}");
        RpcUpdateRoomUI();

        // 检查是否都准备好了
        if (player1Ready && player2Ready)
        {
            StartGame();
        }
    }

    [Server]
    private void StartGame()
    {
        Debug.Log("双方准备就绪，开始游戏！");

        // 保存两个玩家的编队ID
        string player1Squad = playerSquads.ContainsKey(player1Id) ? playerSquads[player1Id] : "";
        string player2Squad = playerSquads.ContainsKey(player2Id) ? playerSquads[player2Id] : "";

        // 通知所有客户端切换到游戏场景，并传递编队信息
        RpcStartGame(player1Squad, player2Squad);
    }

    [ClientRpc]
    private void RpcStartGame(string squad1, string squad2)
    {
        Debug.Log("收到开始游戏指令");

        // 保存两个编队ID（GameManager会使用）
        PlayerPrefs.SetString("Player1SquadId", squad1);
        PlayerPrefs.SetString("Player2SquadId", squad2);

        // 加载游戏场景
        UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }

    [ClientRpc]
    private void RpcUpdateRoomUI()
    {
        Debug.Log($"[RPC] 收到UI更新指令");

        // 立即更新一次
        DoUpdateUI();

        // 0.2秒后再更新一次
        Invoke(nameof(DoUpdateUI), 0.2f);
    }

    private void DoUpdateUI()
    {
        if (RoomUI.Instance != null)
        {
            RoomUI.Instance.UpdateRoomUI(player1Id, player2Id, player1Ready, player2Ready);
        }
    }

    private NetworkPlayerManager FindRoomPlayer(int playerId)  // 修改：返回值类型
    {
        foreach (var player in FindObjectsOfType<NetworkPlayerManager>())
        {
            if (player.playerID == playerId)
                return player;
        }
        return null;
    }



    // 公共API
    public bool IsHost(int playerId)
    {
        return playerId == hostPlayerId;
    }

    public int GetPlayerIndex(int playerId)
    {
        if (playerId == player1Id) return 0;
        if (playerId == player2Id) return 1;
        return -1;
    }

    // 获取玩家选择的编队ID
    public string GetPlayerSquad(int playerId)
    {
        return playerSquads.ContainsKey(playerId) ? playerSquads[playerId] : "";
    }
}