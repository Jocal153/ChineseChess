using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HorseMovementRule : IMovementRule
{
    private Dictionary<Vector2Int, Vector2Int> horseMoveBlockPos = new Dictionary<Vector2Int, Vector2Int>()
    {
        {new Vector2Int(1,2), new Vector2Int(0,1) },
        {new Vector2Int(1,-2), new Vector2Int(0,-1) },
        {new Vector2Int(-1,2), new Vector2Int(0,1) },
        {new Vector2Int(-1, -2) , new Vector2Int(0, -1) },
        {new Vector2Int(2,1), new Vector2Int(1,0) },
        {new Vector2Int(-2,1), new Vector2Int(-1,0) },
        {new Vector2Int(2,-1), new Vector2Int(1,0) },
        {new Vector2Int(-2, -1) , new Vector2Int(-1, 0) },
    };
    public List<Vector2Int> GetPossibleMoves(ChessPiece pieceData, Vector2Int from, BoardGrid board, PieceManager pieceManager)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        foreach (Vector2Int move in horseMoveBlockPos.Keys)
        {
            Vector2Int targetPos = from + move;
            if (IsValidMove(pieceData, from, targetPos, board, pieceManager))
            {
                moves.Add(targetPos);
            }
        }

        return moves;
    }

    public bool IsValidMove(ChessPiece pieceData, Vector2Int from, Vector2Int to, BoardGrid board, PieceManager pieceManager)
    {
        if (!board.IsValidGridPosition(to.x, to.y))
        {
            return false;
        }

        Vector2Int direction = to - from;

         if (!horseMoveBlockPos.ContainsKey(direction))
         {
            return false;
         }
         Vector2Int legPosition = from + horseMoveBlockPos[direction];
        if(pieceManager.GetPieceAtPosition(legPosition) != null)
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
