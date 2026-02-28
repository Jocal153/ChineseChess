using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PromoteManager : MonoBehaviour
{
    private PieceManager PieceManager;


    private Dictionary<PieceCamp, List<ChessPieceData>> lostPieces = new Dictionary<PieceCamp, List<ChessPieceData>>();


    private void Start()
    {
        PieceManager = GetComponent<PieceManager>();

        lostPieces[PieceCamp.Red] = new List<ChessPieceData>();
        lostPieces[PieceCamp.Black] = new List<ChessPieceData>();
    }

    public void RecordLostPiece(ChessPiece piece)
    {
        if(lostPieces.ContainsKey(piece.MyCamp))
        {
            lostPieces[piece.MyCamp].Add(piece.MyData);
        }
    }

    /*private IEnumerator PromotionRoutine(ChessPiece soldier)
    {
        //这里显示升变选择UI
        List<PieceType> options = new List<PieceType>();

        //这里应该显示UI让玩家选择升变目标
        //暂时选择第一个可用选项
        if(options.Count > 0)
        {
            PieceType selectedType = options[0];
            
        }
    }

    public void PromoteSoldier(ChessPiece soldier,PieceType targetType)
    {
        ChessPieceData promotionData = 
    }*/

    private List<PieceType> GetPromotionOptions(PieceCamp camp)
    {
        List<PieceType> options = new List<PieceType>();

        var lostPiecesList = lostPieces[camp];

        foreach(var pieceData in lostPiecesList)
        {
            if(pieceData.pieceType != PieceType.General && !options.Contains(pieceData.pieceType))
            {
                options.Add(pieceData.pieceType);
            }
        }

        return options;
    }

    private ChessPieceData FindPromotionData(PieceCamp camp,PieceType type)
    {
        foreach (var pieceData in lostPieces[camp])
        {
            if(pieceData.pieceType == type)
            {
                return pieceData;
            }
        }

        return null;
    }

    private void RemoveFromLostPieces(PieceCamp camp,PieceType type)
    {
        var pieces = lostPieces[camp];

        for(int i = pieces.Count - 1; i >= 0; i--)
        {
            if(pieces[i].pieceType == type)
            {
                pieces.RemoveAt(i);
                break;
            }
        }
    }
}
