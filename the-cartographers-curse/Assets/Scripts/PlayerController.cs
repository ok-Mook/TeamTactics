using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour
{
    InputAction selectAction;
    public Camera globalCam;
    public LayerMask layerMask;
    public float threshold = 0.5f;
    private bool isSelected = false;
    private GameObject selectedObj;
    public Tilemap tilemap;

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
            Debug.Log(globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
            Debug.Log(tilemap.WorldToCell(globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue())));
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
        Vector3Int selectedCell = tilemap.WorldToCell(globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue()));
        Vector3 endPosition = globalCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        if(Vector2.Distance(endPosition, selectedObj.transform.position) > threshold)
        {
            selectedObj.transform.position = tilemap.CellToWorld(selectedCell);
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
