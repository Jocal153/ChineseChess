using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonMovementRule : IMovementRule
{
    int hasFoundMount;
    bool canMove;
    List<Vector2Int> IMovementRule.GetPossibleMoves(ChessPiece pieceData, Vector2Int from, BoardGrid board, PieceManager pieceManager)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        ExploreDirection(pieceData, moves, from, Vector2Int.up, board, pieceManager);
        ExploreDirection(pieceData, moves, from, Vector2Int.down, board, pieceManager);
        ExploreDirection(pieceData, moves, from, Vector2Int.left, board, pieceManager);
        ExploreDirection(pieceData, moves, from, Vector2Int.right, board, pieceManager);
        return moves;
    }

    private void ExploreDirection(ChessPiece piece, List<Vector2Int> moves, Vector2Int from, Vector2Int direction, BoardGrid board, PieceManager pieceManager)
    {
        hasFoundMount = 0;
        canMove = false;
        Vector2Int currentPos = from + direction;
        while (board.IsValidGridPosition(currentPos.x, currentPos.y))
        {
            ChessPiece targetPiece = pieceManager.GetPieceAtPosition(currentPos);
            if (IsValidMove(piece, from, currentPos, board, pieceManager))
            {

                moves.Add(currentPos);
                if(canMove)
                {
                    break;
                }
            }
            
            else
            {
                if (!canMove)
                {
                    //已经找到炮架，不能继续前进
                    break;
                }
            }

            currentPos += direction;
        }

    }

     public bool IsValidMove(ChessPiece piece, Vector2Int from, Vector2Int to, BoardGrid board, PieceManager pieceManager)
     {
        ChessPiece targetPiece = pieceManager.GetPieceAtPosition(to);
        if (!board.IsValidGridPosition(to.x, to.y))
        {
            return false;
        }

        
        if (from.x != to.x && from.y != to.y)
        {
            return false;
        }

        if (targetPiece != null)
        {
            hasFoundMount++;
            if(hasFoundMount==1)
            {
                canMove = true;//第一个棋子，标记为炮架，继续向前探索
                return false;//第一个棋子，不能吃子
            }
            else if (hasFoundMount==2)
            {
                //canMove = false;
                //第二个棋子，检查是否可以吃子
                if (targetPiece.MyCamp != piece.MyCamp)
                {
                    return true;
                }
                else
                {
                    canMove = false;
                    return false;//己方棋子，不能吃子
                }
            }
            else
            {
                return false;//超过两个棋子，不能吃子
            }
        }
        if(canMove)
        {
            return false;
        }
        return true;
     }

    
}
