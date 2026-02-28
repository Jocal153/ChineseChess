using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneralMovementRule : IMovementRule
{
    public List<Vector2Int> GetPossibleMoves(ChessPiece pieceData, Vector2Int from, BoardGrid board, PieceManager pieceManager)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        Vector2Int[] generalMoves =
        {
            new Vector2Int(1, 0),//ср
            new Vector2Int(-1, 0),//вС
            new Vector2Int(0,1),//ио
            new Vector2Int(0, -1)//об
        };

        foreach (Vector2Int move in generalMoves)
        {
            Vector2Int targetPos = from + move;

            if (IsValidMove(pieceData, from, targetPos, board, pieceManager))
            {
                moves.Add(targetPos);
            }
        }
        return moves;

        //return moves;
    }

    public bool IsValidMove(ChessPiece pieceData, Vector2Int from, Vector2Int to, BoardGrid board, PieceManager pieceManager)
    {
        if (!board.IsGeneralValidGridPosition(pieceData.MyCamp,to.x, to.y))
        {
            return false;
        }

        ChessPiece targetPiece = pieceManager.GetPieceAtPosition(to);
        if (targetPiece != null && targetPiece.MyCamp == pieceData.MyCamp)
        {
            return false;
        }

        return true;
    }

    
    
}
