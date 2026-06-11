using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoldButton1 : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum ActionType
    {
        Left,
        Right,
        Down
    }

    public ActionType actions;
    private bool holding = false;
    public float moveDelay = 0.1f;
    private float timer;
    // Update is called once per frame
    void Update()
    {

        if (!holding) return;
        timer += Time.deltaTime;
        
        if (timer < moveDelay)
            return;

        timer = 0f;
        piece p = FindCurrentPiece();

        if (p == null) return;

        switch (actions)
        {
            case ActionType.Left:
                p.Move(Vector3.left);
                break;

            case ActionType.Right:
                p.Move(Vector3.right);
                break;

            case ActionType.Down:
                p.Fall();
                break;
        }
    }

        public void OnPointerDown(PointerEventData eventData)
        {
               holding = true;
               timer = 0f;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            holding = false;
        }

        piece FindCurrentPiece()
        {
            piece[] pieces = FindObjectsOfType<piece>();
            foreach (piece p in pieces)
            {
                if (p.enabled)
                return p;
        }
                return null;
            }

}






        

   