using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIClickSound : MonoBehaviour, IPointerDownHandler
{
    // ! Âm thanh chạy ngay khi vừa click chuột
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        Selectable ui = GetComponent<Selectable>();

        if (ui != null && ui.IsActive() && ui.IsInteractable())
        {
            GameAudioH.PlayButtonClick();
        }
    }
}