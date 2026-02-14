using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tesseract.UI
{
    public class SelectableSlot<T> : MonoBehaviour
    {
        public T data;

        public Action<SelectableSlot<T>> OnSlotSelected;
        public Action OnSlotDeselected;

        [Header("Components")]
        public Image icon;
        public Image image_selected;
        public TextMeshProUGUI text_name;
        public Button button_interaction;

        [Header("Selected / Deselected Visuals")]
        public Sprite selectedSprite;
        public Sprite deselectedSprite;
        public Color selectedTextColor;
        public Color deselectedTextColor;
        public GameObject selectedObj;
        public GameObject deselectedObj;

        [SerializeField] private bool _isSelected = false;
        public bool IsSelected => _isSelected;

        public virtual void Initialize(T data, Action<SelectableSlot<T>> onSelected)
        {
            this.data = data;
            OnSlotSelected += onSelected;
            button_interaction.onClick.AddListener(Select);
            _isSelected = false;
            UpdateView();
        }

        public virtual void DeInitialize() { }

        public void Select()
        {
            if (!_isSelected)
            {
                _isSelected = true;
                OnSlotSelected?.Invoke(this);
                UpdateView();
            }
        }

        public void Deselect()
        {
            if (_isSelected)
            {
                _isSelected = false;
                OnSlotDeselected?.Invoke();
                UpdateView();
            }
        }

        public virtual void UpdateView()
        {
            UpdateButtonImage(_isSelected);
            UpdateTextColor(_isSelected);
            UpdateObject(_isSelected);
        }

        private void UpdateObject(bool isOn)
        {
            if (selectedObj == null && deselectedObj == null) return;
            if (selectedObj != null) selectedObj.SetActive(isOn);
            if (deselectedObj != null) deselectedObj.SetActive(!isOn);
        }

        private void UpdateButtonImage(bool isOn)
        {
            if (selectedSprite == null && deselectedSprite == null) return;
            if (image_selected != null)
                image_selected.sprite = isOn ? selectedSprite : deselectedSprite;
        }

        private void UpdateTextColor(bool isOn)
        {
            if (text_name == null) return;
            text_name.color = isOn ? selectedTextColor : deselectedTextColor;
        }
    }
}
