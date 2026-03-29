// Đây là một "Service Controller" chạy ngoài Scene
using UnityEngine;
using VContainer.Unity;

public class GameManager : IStartable, ITickable
{
    public void Start()
    {
        // _levelService.LevelUp();
    }
    
    // Hàm này sẽ chạy mỗi frame (thay thế Update)
    public void Tick()
    {
        // Chạy mỗi frame
    }
}