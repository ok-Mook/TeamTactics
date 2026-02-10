using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    InputAction selectAction;
    public Camera globalCam;
    public LayerMask layerMask;
    public float threshold = 0.5f;
    private bool isSelected = false;
    private GameObject selectedObj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectAction = InputSystem.actions.FindAction("Interact");
    }

    // Update is called once per frame
    void Update()
    {
        if(selectAction.WasPressedThisFrame()) {
            Debug.Log("Mouse clicked");
            if(!isSelected)
            {
                HandleSelection();    
            } else if (isSelected)
            {
                HandleMovement();
            }
        }
    }

    private void HandleMovement()
    {
        if(selectedObj == null)
        {
            return;
        }
        Vector3 endPosition = globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if(Vector2.Distance(endPosition, selectedObj.transform.position) > threshold)
        {
            Vector2 direction = (endPosition - selectedObj.transform.position);
            if(Mathf.Abs(direction.x) > MathF.Abs(direction.y))
            {
                float sign = Mathf.Sign(direction.x);
                direction = Vector2.right * sign;
            } else
            {
                float sign = Mathf.Sign(direction.y);
                direction = Vector2.up * sign;
            }
            selectedObj.transform.position += (Vector3)direction;
            isSelected = false;
        }
    }

    private void HandleSelection()
    {
        Vector3 mouseInput = globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseInput.z = 0f;
        Collider2D collider = Physics2D.OverlapPoint(mouseInput, layerMask);
        selectedObj = collider == null ? null : collider.gameObject;
        if(selectedObj != null)
        {
            isSelected = true;
            Debug.Log("Guy selected");            
        }
    }
}
