using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Codex : MonoBehaviour
{
    [SerializeField] private List<GameObject> codexPage = new List<GameObject>();
    [SerializeField] private GameObject mainMenu;
    private GameObject currentPage;
    private GameObject nextPage;
    private int index = 0;
    void Start()
    {
        currentPage = codexPage[index];
    }
    public void Update()
    {
        if (InputSystem.actions["Pause"].WasPressedThisFrame())
        {
            CloseCodex();
        }
    }
    public void NextPage()
    {
        if(index < 2)
        {
            codexPage[index].SetActive(false);
            index++;
            codexPage[index].SetActive(true);
        }
    }
    public void PreviousPage()
    {
       if(index > 0)
        {
            codexPage[index].SetActive(false);
            index--;
            codexPage[index].SetActive(true);
        }
    }
    public void CloseCodex()
    {
        gameObject.SetActive(false);
        mainMenu.SetActive(true);
    }
}
