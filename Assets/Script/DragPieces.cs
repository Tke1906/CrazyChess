
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class DragPieces : MonoBehaviour
{
    private bool encontrado = false;
    private Vector2 startPos;
    private Vector2 offset;

    private void OnMouseDown()
    {
        offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        startPos = transform.position;
        Debug.Log("DOWN");
    }
    private void OnMouseDrag()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector2(mousePos.x + offset.x, mousePos.y + offset.y);
         Debug.Log("DRAG");
    }
    private void OnMouseUp() {
         Debug.Log("UP");
        encontrado = false;
        float roundedX = Mathf.FloorToInt(transform.position.x) + 0.5f;
        float roundedY = Mathf.FloorToInt(transform.position.y) + 0.5f;



        Vector2 Verification = new Vector2(roundedX, roundedY);


        for (int u = 0; u < ChessControl.Map.GetLength(0); u++)
        {
            for (int i = 0; i < ChessControl.Map.GetLength(1); i++)
            {
                if (ChessControl.Map[i, u] == Verification)
                {
                    encontrado = true;
                    transform.position = ChessControl.Map[i, u];
                    break;
                }
            }
            if (encontrado)
            {
                break;
            }
            else
            {
                transform.position = startPos;
            }
        }
    }


}
