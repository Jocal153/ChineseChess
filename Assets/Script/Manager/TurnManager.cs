using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public static TurnManager Instance { get; private set; }

    // 修改点1：移除本地回合控制，只保留显示
    public int currentPlayerID = 0;

    // 事件系统，用于UI更新
    public System.Action<int> OnTurnChanged;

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

    // 修改点2：移除 IsCurrentPlayer 方法，由 NetworkPlayerManager 处理
    // 客户端只用来查询，不用于逻辑判断

    // 修改点3：移除 UpdatePlayerTurnStatus 方法
    // 由 NetworkGameManager 通过 RpcSetTurn 通知客户端

    // 修改点4：移除 NextTurn 方法（由服务器控制）

    // 修改点5：移除 SetFirstPlayer 方法（由服务器分配）

    // 修改点6：保留一个只读的查询方法
    public bool IsCurrentPlayer(int playerID)
    {
        return playerID == currentPlayerID;
    }

    // 修改点7：添加一个由网络调用的更新方法
    public void SetTurnFromNetwork(int newPlayerID)
    {
        if (currentPlayerID != newPlayerID)
        {
            currentPlayerID = newPlayerID;
            OnTurnChanged?.Invoke(currentPlayerID);
            Debug.Log($"回合更新：现在是玩家 {currentPlayerID} 的回合");
        }
    }

    // 修改点8：移除 Update 中的测试代码
    // void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.Space))
    //     {
    //         NextTurn();
    //     }
    // }
}