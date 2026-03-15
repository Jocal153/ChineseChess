using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRegister : MonoBehaviour
{
    public static PlayerRegister Instance { get; private set; }

    private readonly Dictionary<int, NetworkPlayerManager> players = new Dictionary<int, NetworkPlayerManager>();
    private readonly List<int> playerOrder = new List<int>();

    public Dictionary<int, NetworkPlayerManager> Players => players;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 修改点1：添加网络检查，只在非网络模式或编辑器中使用
    private bool ShouldUseLocalRegister()
    {
        // 如果是在网络模式下，应该使用NetworkPlayerManager而不是本地注册
        return NetworkClient.active == false && NetworkServer.active == false;
    }

    public void RegisterPlayer(int playerID, NetworkPlayerManager playerManager)
    {
        // 修改点2：如果是网络模式，给出警告但不阻止（可能用于编辑器测试）
        if (NetworkClient.active || NetworkServer.active)
        {
            Debug.LogWarning("PlayerRegister 在网络模式中被调用，请使用 NetworkPlayerManager 替代");
        }

        if (!players.ContainsKey(playerID))
        {
            players[playerID] = playerManager;
            playerOrder.Add(playerID);
            Debug.Log($"玩家 {playerID} 注册成功");
        }
    }

    public void UnregisterPlayer(int playerID)
    {
        if (NetworkClient.active || NetworkServer.active)
        {
            Debug.LogWarning("PlayerRegister 在网络模式中被调用，请使用 NetworkPlayerManager 替代");
        }

        if (players.ContainsKey(playerID))
        {
            players.Remove(playerID);
            playerOrder.Remove(playerID);
            Debug.Log($"玩家 {playerID} 已移除");
        }
    }

    public int GetNextPlayer(int currentPlayerID)
    {
        if (NetworkClient.active || NetworkServer.active)
        {
            Debug.LogWarning("PlayerRegister.GetNextPlayer 在网络模式中被调用，应该由 NetworkGameManager 处理");
        }

        if (playerOrder.Count == 0) return -1;

        int currentIndex = playerOrder.IndexOf(currentPlayerID);
        if (currentIndex == -1) return playerOrder[0];

        return playerOrder[(currentIndex + 1) % playerOrder.Count];
    }

    public List<int> GetAllPlayers()
    {
        if (NetworkClient.active || NetworkServer.active)
        {
            Debug.LogWarning("PlayerRegister.GetAllPlayers 在网络模式中被调用，应该由 NetworkGameManager 处理");
        }
        return new List<int>(playerOrder);
    }

    public int GetPlayerCount()
    {
        if (NetworkClient.active || NetworkServer.active)
        {
            Debug.LogWarning("PlayerRegister.GetPlayerCount 在网络模式中被调用，应该由 NetworkGameManager 处理");
        }
        return playerOrder.Count;
    }

    public bool PlayerExists(int playerID)
    {
        if (NetworkClient.active || NetworkServer.active)
        {
            Debug.LogWarning("PlayerRegister.PlayerExists 在网络模式中被调用，应该由 NetworkGameManager 处理");
        }
        return players.ContainsKey(playerID);
    }

    // 修改点3：添加一个清除所有玩家的方法（用于场景切换）
    public void ClearAllPlayers()
    {
        players.Clear();
        playerOrder.Clear();
        Debug.Log("已清除所有玩家注册信息");
    }
}