using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChariotMovementRule : IMovementRule
{
    public List<Vector2Int> GetPossibleMoves(ChessPiece pieceData, Vector2Int from, BoardGrid board, PieceManager pieceManager)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        ExploreDirection(pieceData, moves, from, Vector2Int.up, board, pieceManager);
        ExploreDirection(pieceData, moves, from, Vector2Int.down, board, pieceManager);
        ExploreDirection(pieceData,moves, from, Vector2Int.left, board, pieceManager);
        ExploreDirection(pieceData, moves, from, Vector2Int.right, board, pieceManager);
        return moves;
    }

    private void ExploreDirection(ChessPiece pieceData, List<Vector2Int> moves, Vector2Int from, Vector2Int direction, BoardGrid board, PieceManager pieceManager)
    {
        Vector2Int currentPos = from + direction;
        while(board.IsValidGridPosition(currentPos.x,currentPos.y))
        {
            ChessPiece targetPiece = pieceManager.GetPieceAtPosition(currentPos);
            if (targetPiece != null)
            {
                if (targetPiece.MyCamp != pieceManager.GetPieceAtPosition(from).MyCamp)
                {
                    moves.Add(currentPos); //可以吃掉对方棋子
                }
                break; //遇到棋子，停止继续探索该方向
            }
            if (IsValidMove(pieceData,from,currentPos,board,pieceManager))
            {
                moves.Add(currentPos);
                
            }
            else
            {
                break;
            }

            
            currentPos += direction;
        }

    }
    public bool IsValidMove(ChessPiece pieceData, Vector2Int from, Vector2Int to, BoardGrid board, PieceManager pieceManager)
    {
        //基础检查
        if (!board.IsValidGridPosition(to.x, to.y))
        {
            return false;
        }

        //车只能直线移动
        if (from.x != to.x && from.y != to.y )
        {
            return false;
        }

        return true;
    }

    
}
