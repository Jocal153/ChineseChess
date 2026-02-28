using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Controller脚本只负责输入逻辑，不实现业务逻辑
public class PlayerController : MonoBehaviour
{
    private NetworkPlayerManager playerManager;

    private void Start()
    {
        playerManager = GetComponent<NetworkPlayerManager>();
        Debug.Log($"玩家控制器初始化，控制玩家ID: {playerManager?.playerID}");
    }

    private void Update()
    {
        if (playerManager == null)
        {
            return;
        }

        //以下为测试按键
        if (Input.GetKeyDown(KeyCode.Space))
        {
            playerManager.EndTurn();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            playerManager.PlacePiece("pawn", new Vector2(1, 1));
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            playerManager.MovePiece(new Vector2(1, 1), new Vector2(2, 2));
        }
    }
}