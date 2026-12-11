using UnityEngine;
using UnityEngine.UI;

namespace ActionCode.UISystem
{
    /// <summary>
    /// Controller for a Horizontal Carousel Dropdown Dots.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ContentSizeFitter))]
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public sealed class DropdownDots : MonoBehaviour
    {
        [SerializeField] private GameObject dotsPrefab;

        [Header("COLORS")]
        [SerializeField, Tooltip("The color transition data for the dots.")]
        private ColorTransitionData colors;
        [SerializeField, Tooltip("The color of the selected dot. Only used when ColorTransitionData is not assigned.")]
        private Color selectedColor = Color.white;
        [SerializeField, Tooltip("The color of the normal dot. Only used when ColorTransitionData is not assigned.")]
        private Color normalColor = Color.gray;

        private Image[] dots;

        public void Destroy()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Destroy(transform.GetChild(i).gameObject);
            }
        }

        public void Spawn(int count)
        {
            dots = new Image[count];
            for (int i = 0; i < count; i++)
            {
                var instance = Instantiate(dotsPrefab, transform);
                instance.name = $"{dotsPrefab.name}_{i:D2}";

                dots[i] = instance.GetComponent<Image>();
                dots[i].color = normalColor;
            }
        }

        public void Select(int index)
        {
            UnselectDots();
            dots[index].color = GetSelectedColor();
        }

        private void UnselectDots() => UpdateDotsColor(GetNormalColor());

        private void UpdateDotsColor(Color color)
        {
            foreach (var dot in dots)
            {
                dot.color = color;
            }
        }

        private Color GetSelectedColor() => colors ? colors.Selected : selectedColor;
        private Color GetNormalColor() => colors ? colors.Normal : normalColor;
    }
}
