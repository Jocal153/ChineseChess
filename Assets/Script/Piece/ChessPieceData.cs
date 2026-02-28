using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Chess Piece", menuName = "弈阵对决/棋子数据")]
public class ChessPieceData : ScriptableObject
{
    [Header("基础信息")]
    public PieceType pieceType;
    public PieceCamp pieceCamp;
    public string pieceName;

    [Header("位置成本")]
    public float positionCost;    

    //[Header("移动规则")]
    //public IMovementRule movementPattern;

    [Header("视觉表现")]
    public GameObject visualPrefab;
    public Sprite icon;

    [Header("最大数量")]
    public int maxCount;


}
