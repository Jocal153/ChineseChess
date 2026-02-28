using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ChoosePieceUI : MonoBehaviour, IPointerClickHandler
{
    public ChessPieceData pieceData;


    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            SelectManager.Instance.TryRemovePiece(pieceData);
        }
    }
}
