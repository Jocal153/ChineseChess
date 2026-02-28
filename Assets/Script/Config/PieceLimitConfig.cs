using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PieceLimitConfig : MonoBehaviour
{
    public PieceType type;
    public int maxCount = 2;
    public float cost = 1.0f;
    [TextArea]
    public string description;
}
