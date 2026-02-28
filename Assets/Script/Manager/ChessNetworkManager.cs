using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class ChessNetworkManager : NetworkManager
{
    public override void OnStartServer()
    {
        Debug.Log("象棋服务器已启动！");
    }

    public override void OnClientConnect()
    {
        Debug.Log("成功连接到服务器！");
    }

    public override void OnClientDisconnect()
    {
        Debug.Log("与服务器断开连接！");

    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        base.OnServerAddPlayer(conn);
        Debug.Log($"玩家{conn.connectionId}已加入游戏");

        //这下面分配玩家数据
        var playerManager = conn.identity.GetComponent<NetworkPlayerManager>();
        if (playerManager != null)
        {
            // 这里可以执行玩家初始化逻辑
            Debug.Log($"玩家 {conn.connectionId} 的 PlayerManager 已初始化");
        }
    }


    
}
