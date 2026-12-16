//Julien DI BIN

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    private Selectable selectable;

    private void Awake() => selectable = GetComponent<Selectable>();

    public void OnPointerEnter(PointerEventData e)
    {
        if (selectable.interactable) AudioManager.Instance.PlayHover();
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (selectable.interactable) AudioManager.Instance.PlayClick();
    }
}