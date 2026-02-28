using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoldierMovementRule : IMovementRule
{
    public List<Vector2Int> GetPossibleMoves(ChessPiece pieceData, Vector2Int from, BoardGrid board, PieceManager pieceManager)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        Vector2Int forwardDirection = (pieceData.MyCamp == PieceCamp.Red) ? Vector2Int.up : Vector2Int.down;

        Vector2Int forwardMove = from + forwardDirection;

        if(IsValidMove(pieceData,from,forwardMove,board,pieceManager))
        {
            moves.Add(forwardMove);
        }

        if(IsCrossRiver(from,pieceData.MyCamp))
        {
            Vector2Int[] horizontalMoves =
            {
                from + Vector2Int.left,
                from + Vector2Int.right,
            };

            foreach(Vector2Int move in horizontalMoves)
            {
                if(IsValidMove(pieceData,from,move,board,pieceManager))
                {
                    moves.Add(move);
                }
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

        Vector2Int forwardDirection = (pieceData.MyCamp == PieceCamp.Red) ? Vector2Int.up : Vector2Int.down;

        Vector2Int moveDirection = to - from;

        if(moveDirection == forwardDirection)
        {
            ChessPiece targetPiece = pieceManager.GetPieceAtPosition(to);

            if(targetPiece != null && targetPiece.MyCamp == pieceData.MyCamp)
            {
                return false;
            }
            return true;
        }

        if((moveDirection == Vector2Int.left || moveDirection == Vector2Int.right)&&IsCrossRiver(from,pieceData.MyCamp))
        {
            ChessPiece targetPiece = pieceManager.GetPieceAtPosition(to);
            if(targetPiece != null && targetPiece.MyCamp == pieceData.MyCamp)
            {
                return false;
            }

            return true;
        }

        return false;
    }

    private bool IsCrossRiver(Vector2Int position,PieceCamp camp)
    {
        if(camp == PieceCamp.Red)
        {
            return position.y >= 5;
        }
        else
        {
            return position.y <= 4;
        }
    }

    public bool CanPromote(ChessPieceData pieceData, Vector2Int position,PieceCamp camp)
    {
        if(camp == PieceCamp.Red)
        {
            return position.y == 0;//红方到达黑方底线
        }
        else
        {
            return position.y == 9;
        }
    }

    private List<PieceType> GetPromotionOptions(ChessPieceData pieceData,List<ChessPieceData> lostPieces)
    {
        List<PieceType> options = new List<PieceType>();

        foreach(var lostPiece in lostPieces)
        {
            if(lostPiece.pieceType != PieceType.General && !options.Contains(lostPiece.pieceType))
            {
                options.Add(lostPiece.pieceType);
            }
        }

        return options;
    }
}
