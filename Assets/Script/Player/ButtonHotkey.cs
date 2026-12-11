//Mehdy EL OUARADI
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class ButtonHotkey : MonoBehaviour
{
    [SerializeField] private List<Button> towerButtons;
    [SerializeField] private Button SellButton;
    [SerializeField] private Button Missile_TowerButton;
    [SerializeField] private Button Laser_TowerButton;
    [SerializeField] private Button Mine_TowerButton;
    [SerializeField] private Button Rafinery_TowerButton;
    private GameSpeedController speedController;
    private void Start()
    {
        speedController = FindFirstObjectByType<GameSpeedController>();
    }
    void Update()
    {
        if (!speedController.IsPaused)
        {
            if (InputSystem.actions["MissileTowerInput"].WasPressedThisFrame())
                Missile_TowerButton.onClick.Invoke();
            if (InputSystem.actions["LaserTowerInput"].WasPressedThisFrame())
                Laser_TowerButton.onClick.Invoke();
            if (InputSystem.actions["MineTowerInput"].WasPressedThisFrame())
                Mine_TowerButton.onClick.Invoke();
            if (InputSystem.actions["RafineryTowerInput"].WasPressedThisFrame())
                Rafinery_TowerButton.onClick.Invoke();
            /*for (int i = 0; i < towerButtons.Count && i < 9; i++)
            {
                if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame)
                {
                    towerButtons[i].onClick.Invoke();
                }
            }*/
            if (InputSystem.actions["SellButton"].WasPressedThisFrame())
                SellButton.onClick.Invoke();
        }
       
        
    }
}

