using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 棋子堆叠（类型+数量，你的字典概念）
[System.Serializable]
public class PieceStack
{
    public ChessPieceData pieceData;
    public int count;

    public PieceStack(ChessPieceData pieceData, int count)
    {
        this.pieceData = pieceData;
        this.count = count;
    }
}
