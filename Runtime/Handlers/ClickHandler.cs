using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ActionCode.UISystem
{
    /// <summary>
    /// Handles left-pointer clicks on a UI element.
    /// Useful when you want to detect clicks without using a Button component.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ClickHandler : MonoBehaviour, IPointerDownHandler
    {
        public event Action OnClicked;

        public void OnPointerDown(PointerEventData eventData)
        {
            var isValid = enabled && eventData.button == PointerEventData.InputButton.Left;
            if (isValid) OnClicked?.Invoke();
        }
    }
}