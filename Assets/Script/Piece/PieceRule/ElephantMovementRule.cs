using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElephantMovementRule : IMovementRule
{
    

    public List<Vector2Int> GetPossibleMoves(ChessPiece pieceData, Vector2Int from, BoardGrid board, PieceManager pieceManager)
    {
        List<Vector2Int> moves = new List<Vector2Int>();


        Vector2Int[] elephantMoves =
        {
            new Vector2Int(2, 2),//右上
            new Vector2Int(2, -2),//右下
            new Vector2Int(-2, 2),//左上
            new Vector2Int(-2, -2)//左下
        };

        foreach(Vector2Int move in elephantMoves )
        {
            Vector2Int targetPos = from + move;

            if(IsValidMove(pieceData,from,targetPos,board,pieceManager))
            {
                moves.Add(targetPos);
            }
        }
        return moves;
    }

    public bool IsValidMove(ChessPiece pieceData, Vector2Int from, Vector2Int to, BoardGrid board, PieceManager pieceManager)
    {
        if(!board.IsValidGridPosition(to.x,to.y))
        {
            return false;
        }

        int deltaX = Mathf.Abs(to.x - from.x);
        int deltaY = Mathf.Abs(to.y - from.y);

        if(deltaX != 2 || deltaY != 2)
        {
            return false;
        }

        Vector2Int blockPos = new Vector2Int(
            from.x + (to.x - from.x)/2,
            from.y + (to.y - from.y)/2
            
        );

        if(pieceManager.GetPieceAtPosition(blockPos) != null )
        {
            return false;
        }

        ChessPiece targetPiece = pieceManager.GetPieceAtPosition(to);
        if(targetPiece != null && targetPiece.MyCamp == pieceData.MyCamp)
        {
            return false;
        }

        return true;
    }
    
}
