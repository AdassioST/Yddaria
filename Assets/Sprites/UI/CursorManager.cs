using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class CursorManager : MonoBehaviour
{
    [SerializeField] private Sprite cursorTexture, crosshairTexture;

    private SpriteRenderer sprite;

    public bool isCursorCrosshair = true;

    // Start is called before the first frame update
    void Start()
    {
        Cursor.visible = false;
        sprite = GetComponent<SpriteRenderer>();

        ToggleCursor();
    }

    private void Update()
    {
        Vector2 cursorPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = cursorPos;
    }

    public void ToggleCursor()
    {
        if (isCursorCrosshair)
        {
            sprite.sprite = cursorTexture;
        }
        else
        {
            sprite.sprite = crosshairTexture;
        }
    }
}
