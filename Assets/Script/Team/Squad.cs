using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 单个队伍（替代你的链表节点）
[System.Serializable]
public class Squad
{
    public string squadId;              // 唯一ID
    public string squadName;                 // 玩家自定义名
    public List<PieceStack> pieces;       // 编队序列（有序，即出战顺序）
    public float totalCost;

    public Squad()
    {
        pieces = new List<PieceStack>();
        squadId = System.Guid.NewGuid().ToString();
    }
}




