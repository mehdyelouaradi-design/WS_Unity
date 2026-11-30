using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class ButtonHotkey : MonoBehaviour
{
    [SerializeField] private List<Button> towerButtons;

    void Update()
    {
        for (int i = 0; i < towerButtons.Count && i < 9; i++)
            {
            if (Keyboard.current[Key.Digit1 + i].wasPressedThisFrame)
                {
                    towerButtons[i].onClick.Invoke();
                }
            }
    }
}

