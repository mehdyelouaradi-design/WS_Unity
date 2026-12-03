using UnityEngine;

public class Upgrade_Tower : MonoBehaviour
{
    [SerializeField] private GameObject upgradePanel;

    private Tower selectedTower;
    void Start()
    {
        CloseUpgradePannel();
    }
    public void Select(GameObject towerObject)
    {
        if (towerObject == null)
        {
            CloseUpgradePannel();
            return;
        }

        selectedTower = towerObject.GetComponentInChildren<Tower>();
        upgradePanel.SetActive(selectedTower != null);
    }
    public void CloseUpgradePannel()
    {
        selectedTower = null;
        upgradePanel.SetActive(false);
    }
    public void Upgrade()
    {
        if (selectedTower == null) return;

        Debug.Log("Upgrade de " + selectedTower.name);
    }
}
