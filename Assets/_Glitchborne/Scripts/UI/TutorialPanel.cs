using System;
using System.Collections;
using System.Collections.Generic;
using Heroicsolo.DI;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Glitchborne
{
    public class TutorialPanel : Panel
    {
        [SerializeField] private Button _closeButton;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _previousButton;
        [SerializeField] private Image _tutorialImage;
        [SerializeField] private TextMeshProUGUI _tutorialText;
        [SerializeField] private string _tableName = "TutorialItems";
        [SerializeField] private List<TutorialSlide> _slides = new();
        
        [Inject] private LocalizationManager _localizationManager;
        
        private int _currentSlideIndex;

        protected override void Awake()
        {
            base.Awake();
            InjectionManager.InjectTo(this);
        }

        private void OnEnable()
        {
            _closeButton.onClick.AddListener(OnCloseClicked);
            _nextButton.onClick.AddListener(OnNextClicked);
            _previousButton.onClick.AddListener(OnPreviousClicked);

            LocalizationSettings.SelectedLocaleChanged += LocalizationSettingsOnSelectedLocaleChanged;
            _currentSlideIndex = 0;
            UpdateSlide();
        }

        private void OnDisable()
        {
            _closeButton.onClick.RemoveListener(OnCloseClicked);
            _nextButton.onClick.RemoveListener(OnNextClicked);
            _previousButton.onClick.RemoveListener(OnPreviousClicked);

            LocalizationSettings.SelectedLocaleChanged -= LocalizationSettingsOnSelectedLocaleChanged;
        }

        private void LocalizationSettingsOnSelectedLocaleChanged(Locale _)
        {
            _localizationManager.FindLocalizedString(_tableName, _slides[_currentSlideIndex].key, s => _tutorialText.text = s);
        }
        
        public override void Show(Action onCompleted = null)
        {
            gameObject.SetActive(true);

            _closeButton.interactable = true;
            _nextButton.interactable = true;
            _previousButton.interactable = true;
            
            _currentSlideIndex = 0;
            UpdateSlide();

            _closeButton.Select();
            base.Show(onCompleted);
        }

        public override void Hide(Action onCompleted = null)
        {
            _closeButton.interactable = false;
            _nextButton.interactable = false;
            _previousButton.interactable = false;
            
            onCompleted += () => gameObject.SetActive(false);
            base.Hide(onCompleted);
        }

        private void OnCloseClicked()
        {
            Hide();
        }

        private void OnNextClicked()
        {
            if (_slides.Count == 0) return;

            _currentSlideIndex = (_currentSlideIndex + 1) % _slides.Count;
            UpdateSlide();
        }

        private void OnPreviousClicked()
        {
            if (_slides.Count == 0) return;

            _currentSlideIndex = (_currentSlideIndex - 1 + _slides.Count) % _slides.Count;
            UpdateSlide();
        }

        private void UpdateSlide()
        {
            if (_slides.Count == 0) return;
            var slide = _slides[_currentSlideIndex];
            _tutorialImage.sprite = slide.image;
            _localizationManager.FindLocalizedString(_tableName, slide.key, s => _tutorialText.text = s);
        }
        
        [Serializable]
        private class TutorialSlide
        {
            public Sprite image;
            
            [FormerlySerializedAs("text")] public string key;
        }
    }
}