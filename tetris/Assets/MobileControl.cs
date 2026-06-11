using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MobileControl : MonoBehaviour
{
    private piece GetCurrentPiece()
    {
        piece[] piece = FindObjectsOfType<piece>();
        foreach (piece p in piece)
        {
            if (p.enabled)
                return p;
        }

        return null;
    }

    public void Rotate()
    {
        piece p = GetCurrentPiece();
        if (p != null)
        {
            p.RotatePiece();
        }
    }
}