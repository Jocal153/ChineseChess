using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IMovementRule
{
    bool IsValidMove(ChessPiece pieceData,Vector2Int from,Vector2Int to,BoardGrid board,PieceManager pieceManager);
    List<Vector2Int> GetPossibleMoves(ChessPiece pieceData, Vector2Int from, BoardGrid board, PieceManager pieceManager);

}
