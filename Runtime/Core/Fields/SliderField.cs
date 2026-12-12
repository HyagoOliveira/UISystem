using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ActionCode.UISystem
{
    [DisallowMultipleComponent]
    public sealed class SliderField : AbstractField<float>
    {
        [Space]
        [SerializeField, Tooltip("Whether to play sound effects when the slider value changes.")]
        private bool playSFX = true;
        [SerializeField] private Slider slider;
        [SerializeField, Tooltip("The step value for the slider horizontal movement."), Min(0f)]
        private float step = 10f;

        [Header("CLICKS")]
        [SerializeField] private ClickHandler leftClick;
        [SerializeField] private ClickHandler rightClick;

        [Header("DISPLAY")]
        [SerializeField] private TMP_Text displayer;
        [SerializeField] private string displayerFormater = "{0}%";

        public string DisplayerText
        {
            get => displayer.text;
            private set => displayer.text = string.Format(displayerFormater, value);
        }

        private AudioHandler audioHandler;

        public override void SetValueWithoutNotify(float value)
        {
            slider.SetValueWithoutNotify(value);
            base.SetValueWithoutNotify(value);
        }

        protected override void ChangeValue(float value)
        {
            DisplayerText = value.ToString();
            base.ChangeValue(value);
        }

        #region MOVE
        public override void OnMove(AxisEventData eventData)
        {
            base.OnMove(eventData);
            switch (eventData.moveDir)
            {
                case MoveDirection.Right:
                    MoveRight();
                    break;

                case MoveDirection.Left:
                    MoveLeft();
                    break;
            }
        }

        public void MoveLeft() => Move(-1);
        public void MoveRight() => Move(1);

        public void Move(int direction)
        {
            var lastValue = slider.value;
            var increment = direction * step;

            slider.value += increment;

            var wasValueChanged = !Mathf.Approximately(lastValue, slider.value);
            if (wasValueChanged && playSFX) TryPlaySound();
        }
        #endregion

        #region EVENTS
        protected override void SubscribeEvents()
        {
            leftClick.OnClicked += HandleLeftButtonClicked;
            rightClick.OnClicked += HandleRightButtonClicked;
            slider.onValueChanged.AddListener(HandleSliderValueChanged);
        }

        protected override void UnsubscribeEvents()
        {
            leftClick.OnClicked -= HandleLeftButtonClicked;
            rightClick.OnClicked -= HandleRightButtonClicked;
            slider.onValueChanged.RemoveListener(HandleSliderValueChanged);
        }

        private void HandleLeftButtonClicked() => MoveLeft();
        private void HandleRightButtonClicked() => MoveRight();
        private void HandleSliderValueChanged(float value) => Value = value;
        #endregion

        #region INITIALIZATION
        protected override void ResetFields()
        {
            base.ResetFields();
            slider = GetComponentInChildren<Slider>();
        }

        protected override void FindComponents() =>
            audioHandler = GetComponentInParent<AudioHandler>();
        #endregion

        private void TryPlaySound()
        {
            if (audioHandler) audioHandler.PlayTabSelection();
        }
    }
}