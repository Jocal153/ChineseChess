using UnityEngine;
using Mirror;

public class ChessNetworkManager : NetworkManager
{
    [Header("房间设置")]
    [SerializeField] private int maxPlayers = 2;

    public override void OnStartServer()
    {
        Debug.Log("象棋服务器已启动！");
    }

    public override void OnClientConnect()
    {
        base.OnClientConnect();
        Debug.Log("成功连接到服务器！");
    }

    public override void OnClientDisconnect()
    {
        Debug.Log("与服务器断开连接！");
    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        // 检查玩家数量
        if (numPlayers >= maxPlayers)
        {
            Debug.Log("房间已满，拒绝连接");
            conn.Disconnect();
            return;
        }

        // 直接使用 playerPrefab（已经在 Inspector 中设置为 NetworkPlayerManager 预制体）
        GameObject playerObj = Instantiate(playerPrefab);

        NetworkServer.AddPlayerForConnection(conn, playerObj);

        Debug.Log($"玩家 {conn.connectionId} 已加入游戏 ({numPlayers}/{maxPlayers})");

        // 第一个玩家是房主
        if (numPlayers == 1)
        {
            var playerManager = playerObj.GetComponent<NetworkPlayerManager>();
            if (playerManager != null)
            {
                playerManager.isHost = true;
            }
        }
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        base.OnServerDisconnect(conn);
        Debug.Log($"玩家 {conn.connectionId} 断开连接");
    }
}