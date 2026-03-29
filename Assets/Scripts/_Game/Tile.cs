using UnityEngine;
using DG.Tweening;

public class Tile : MonoBehaviour
{
    private int x, y;
    public int type;
    private Vector2Int position;
    
    [Header("Visual Effects")]
    public ParticleSystem matchEffect;
    public Animator animator;


    public GridManager _gridManager;

    void Start()
    {
        _gridManager = GetComponentInParent<GridManager>();
    }

    public void SetPosition(int newX, int newY)
    {
        x = newX;
        y = newY;
        position = new Vector2Int(x, y);
    }
    
    public Vector2Int GetPosition()
    {
        return position;
    }
    
    public void SetType(int newType)
    {
        type = newType;
        // Update sprite based on type
        UpdateSprite();
    }
    
    // public int GetType()
    // {
    //     return type;
    // }
    
    void UpdateSprite()
    {
        // Implement sprite change based on type
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        // sr.sprite = spriteList[type];
    }
    
    public void ClearTile()
    {
        if (matchEffect != null)
        {
            Instantiate(matchEffect, transform.position, Quaternion.identity);
        }
        
        if (animator != null)
        {
            animator.SetTrigger("Match");
        }
        
        // Set array to null
        if (_gridManager != null)
        {
            _gridManager.SetTile(position.x, position.y, null);
        }
        
        // Tween scale to 0 then destroy
        transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InBack).OnComplete(() => Destroy(gameObject));
    }
    
    System.Collections.IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
    }
}