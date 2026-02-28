using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    public int currentPlayerID = 0;

    public int randomSeed;
    // 事件系统，用于UI更新
    public System.Action<int> OnTurnChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    

    public bool IsCurrentPlayer(int playerID)
    {
        return playerID == currentPlayerID;
    }

    private void UpdatePlayerTurnStatus()
    {
        // 查找所有玩家并更新状态
        var players = FindObjectsOfType<NetworkPlayerManager>();
        foreach (var player in players)
        {
            player.isCurrentTurn = (player.playerID == currentPlayerID);
        }

        // 触发事件
        OnTurnChanged?.Invoke(currentPlayerID);
        Debug.Log($"现在是玩家 {currentPlayerID} 的回合");
    }

    public void NextTurn()
    {
        if (PlayerRegister.Instance == null)
        {
            Debug.LogError("未找到PlayerRegister");
            return;
        }

        int nextPlayerID = PlayerRegister.Instance.GetNextPlayer(currentPlayerID);
        if (nextPlayerID != -1)
        {
            currentPlayerID = nextPlayerID;
            UpdatePlayerTurnStatus();
            Debug.Log($"已切换到玩家{currentPlayerID}的回合");
        }
    }

    public void SetFirstPlayer()
    {
        // 改为找红方玩家，而不是随机
        foreach (var player in PlayerRegister.Instance.Players.Values)
        {
            if (player.playerCamp == PieceCamp.Red)
            {
                currentPlayerID = player.playerID;
                UpdatePlayerTurnStatus();
                Debug.Log($"红方玩家 {currentPlayerID} 先手");
                return;
            }
        }

        Debug.LogError("未找到红方玩家！");
    }



    // 测试用的方法
    void Update()
    {
        // 按空格键测试下一回合
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextTurn();
        }
    }
}