using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GameConfig", menuName = "ScriptableObjects/GameConfig")]
public class GameConfigSO : ScriptableObject
{
    public List<Sprite> tileTypes = new List<Sprite>();
}
