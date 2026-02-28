using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LocatedPoint : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Sprite sprite;
    //private Transform piece;

    public Vector2Int gridPosition;
    //private BoardGrid boardGrid;
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        sprite = spriteRenderer.sprite;
        originalColor = spriteRenderer.color;
        //boardGrid = FindObjectOfType<BoardGrid>();
    }
    
    private void OnMouseEnter()
    {
        spriteRenderer.sprite = Location.Instance.currentPiece.GetComponent<Image>().sprite;
        Color newColor = new Color(originalColor.r, originalColor.g, originalColor.b, 0.3f);
        spriteRenderer.color = newColor;
    }

    private void OnMouseExit()
    {
        spriteRenderer.sprite = sprite;
        spriteRenderer.color = originalColor;
    }

    private void OnMouseDown()
    {
        SpawnPieceAtGridPosition();
        TurnManager.Instance.NextTurn();
        Destroy(Location.Instance.currentPiece);
        foreach (var point in Location.Instance.locatedPoints)
        {

            Destroy(point);

        }

    }

    private void SpawnPieceAtGridPosition()
    {
        // 生成棋子预制体
        PieceManager.Instance.CreateAndPlacePiece(PieceManager.Instance.currentPiece, gridPosition);
        
    }
}
