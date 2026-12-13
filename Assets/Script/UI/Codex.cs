using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Codex : MonoBehaviour
{
    [SerializeField] private List<GameObject> codexPage = new List<GameObject>();
    private GameObject currentPage;
    private GameObject nextPage;
    private int index = 0;
    void Start()
    {
        currentPage = codexPage[index];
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
}
