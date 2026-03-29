// InputManager.cs
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;
public class InputManager : MonoBehaviour
{
    private GridManager _gridManager;
    [Inject]
    void Construct(GridManager gridManager)
    {
        _gridManager = gridManager;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            
            if (hit.collider != null)
            {
                Tile tile = hit.collider.GetComponent<Tile>();
                if (tile != null)
                {
                    _gridManager.selectedTile = tile.gameObject;
                    // Optional: highlight
                    if (tile.animator != null)
                        tile.animator.SetBool("Selected", true);
                }
            }
        }
        
        if (Input.GetMouseButtonUp(0))
        {
            if (_gridManager.selectedTile != null)
            {
                print("Mouse Up");
                // Reset highlight
                Tile selectedTileScript = _gridManager.selectedTile.GetComponent<Tile>();
                if (selectedTileScript.animator != null)
                    selectedTileScript.animator.SetBool("Selected", false);

                // Find tile at mouse position
                RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
                if (hit.collider != null)
                {
                    Tile currentTile = hit.collider.GetComponent<Tile>();
                    if (currentTile != null && currentTile.gameObject != _gridManager.selectedTile)
                    {
                        // Check if adjacent
                        Vector2Int selectedPos = selectedTileScript.GetPosition();
                        Vector2Int currentPos = currentTile.GetPosition();
                        if ((Mathf.Abs(selectedPos.x - currentPos.x) + Mathf.Abs(selectedPos.y - currentPos.y)) == 1)
                        {
                            _gridManager.SwapTiles(_gridManager.selectedTile, currentTile.gameObject);
                        }
                    }
                }
                // Reset selected
                _gridManager.selectedTile = null;
            }
        }
    }
}