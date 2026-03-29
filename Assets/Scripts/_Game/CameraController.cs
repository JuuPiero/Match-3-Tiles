using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GridManager gridManager;
    // public MonoScript script;
    
    void Start()
    {
        CenterCamera();
    }
    
    void CenterCamera()
    {
        if (gridManager != null)
        {
            float gridWidth = gridManager.width * gridManager.tileSize;
            float gridHeight = gridManager.height * gridManager.tileSize;
            
            Vector3 centerPosition = new Vector3(
                gridManager.startPosition.x + gridWidth / 2,
                gridManager.startPosition.y + gridHeight / 2,
                -10
            );
            
            transform.position = centerPosition;
        }
    }
}