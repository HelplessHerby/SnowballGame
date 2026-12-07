using System;
using UnityEngine;

public class PauseController : MonoBehaviour
{
    [SerializeField] private InputReader input;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameMenu;
    
    public bool IsPaused { get; private set; }
    public event Action<bool> PauseChanged;

    private void OnEnable()
        => input.PausePressed += Toggle;
    
    private void OnDisable()
        => input.PausePressed -= Toggle;

    private void Start()
        => Apply(false);
    
    private void Toggle() 
        => SetPaused(!IsPaused);

    public void SetPaused(bool paused)
    {
        if (IsPaused == paused)
            return;

        Apply(paused);
    }

    private void Apply(bool paused)
    {
        IsPaused = paused;
        input.SetGameplayEnabled(!paused);
        pauseMenu.SetActive(paused);
        gameMenu.SetActive(!paused);
        
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;
        
        PauseChanged?.Invoke(paused);
    }
}