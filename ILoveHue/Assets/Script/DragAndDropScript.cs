using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DragAndDropScript : MonoBehaviour
{
    Image image;
    public int finalPos;
    public Action<Vector2,Vector2> MoveDelegate;
    public bool canDrag=true;
    public bool dragging = false;
    Vector2 oldPos = Vector2.zero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image = GetComponent<Image>();
        //Debug.Log(image.rectTransform.name +" "+image.rectTransform.rect);
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 imagePos = new Vector2(image.rectTransform.position.x, image.rectTransform.position.y) - (image.rectTransform.sizeDelta / 2f);
            Rect imageRect = new Rect(imagePos, image.rectTransform.sizeDelta);
            Vector2 mousePos = Mouse.current.position.value;
            if (MouseInImage(mousePos, imageRect)) Debug.Log(canDrag);
            if (MouseInImage(mousePos, imageRect) && canDrag)
            {
                oldPos= mousePos;
                dragging = true;
                transform.SetAsLastSibling();
            }
        }
        if(Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (dragging)
            {
                Vector2 mousePos = Mouse.current.position.value;
                MoveDelegate?.Invoke(oldPos, mousePos);
            }
            dragging = false;
        }
        if (dragging)
        {
            Vector2 mousePos = Mouse.current.position.value;
            image.rectTransform.position = new Vector3(mousePos.x,mousePos.y,-1);
        }
    }

    bool MouseInImage(Vector2 _mousePos,Rect _imageRect)
    {
        return (_mousePos.x>_imageRect.x&&
            _mousePos.y>_imageRect.y && 
            _mousePos.x < _imageRect.x+_imageRect.width&&
            _mousePos.y < _imageRect.y + _imageRect.height);
    }
}
