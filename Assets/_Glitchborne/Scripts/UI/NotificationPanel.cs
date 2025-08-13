using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glitchborne
{
    public class NotificationPanel : Panel
    {
        [SerializeField] private Button _closeButton;
        [SerializeField] private TextMeshProUGUI _notifyTitle;
        [SerializeField] private TextMeshProUGUI _notifyText;
        
        public event Action OnCloseButtonPressed;
        
        private RectTransform _rectTransform;
        
        protected override void Awake()
        {
            base.Awake();
            _rectTransform = GetComponent<RectTransform>();
        }
        
        public void Show(Notification notification,  Action onCompleted = null)
        {
            gameObject.SetActive(true);
            
            _notifyTitle.text = notification.title;
            _notifyText.text = notification.text;
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, notification.windowHeight);
            
            base.Show(onCompleted);

            _closeButton.interactable = true;
            _closeButton.onClick.AddListener(OnCloseClicked);
            _closeButton.Select();
        }

        public override void Hide(Action onCompleted = null)
        {
            _closeButton.onClick.RemoveListener(OnCloseClicked);

            _closeButton.interactable = false;

            onCompleted += () =>
            {
                gameObject.SetActive(false);

                _notifyText.text = "";
            };
            
            base.Hide(onCompleted);
        }

        private void OnCloseClicked()
        {
            OnCloseButtonPressed?.Invoke();
        }
    }

    public readonly struct Notification
    {
        public readonly string title;
        public readonly string text;
        public readonly float windowHeight;
        
        public Notification(string title, string text, float windowHeight)
        {
            this.title = title;
            this.text = text;
            this.windowHeight = windowHeight;
        }
    }
}
