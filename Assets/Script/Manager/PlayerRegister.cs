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

    public void RegisterPlayer(int playerID, NetworkPlayerManager playerManager)
    {
        if (!players.ContainsKey(playerID))
        {
            players[playerID] = playerManager;
            playerOrder.Add(playerID);
            Debug.Log($"玩家 {playerID} 已注册");
        }
    }

    public void UnregisterPlayer(int playerID)
    {
        if (players.ContainsKey(playerID))
        {
            players.Remove(playerID);
            playerOrder.Remove(playerID);
            Debug.Log($"玩家 {playerID} 已移除");
        }
    }

    public int GetNextPlayer(int currentPlayerID)
    {
        if (playerOrder.Count == 0) return -1;

        int currentIndex = playerOrder.IndexOf(currentPlayerID);
        if (currentIndex == -1) return playerOrder[0];

        return playerOrder[(currentIndex + 1) % playerOrder.Count];
    }

    public List<int> GetAllPlayers() => new List<int>(playerOrder);
    public int GetPlayerCount() => playerOrder.Count;
    public bool PlayerExists(int playerID) => players.ContainsKey(playerID);
}