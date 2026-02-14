using System.Collections.Generic;
using UnityEngine;

namespace Tesseract.UI
{
    public class SelectableGroup<T> : MonoBehaviour
    {
        public List<T> datas;
        public Transform slotParent;
        public GameObject selectableSlotPrefab;
        public List<SelectableSlot<T>> selectableSlots;
        public int currentSlotIndex;

        private void Awake()
        {
            if (slotParent == null)
                slotParent = transform;
        }

        public virtual List<SelectableSlot<T>> Initialize(List<T> datas)
        {
            this.datas = datas;
            selectableSlots = new List<SelectableSlot<T>>();

            for (int i = 0; i < slotParent.childCount; i++)
                Destroy(slotParent.GetChild(i).gameObject);

            selectableSlots.Clear();

            foreach (var data in datas)
                AddSlot(data);

            return selectableSlots;
        }

        public SelectableSlot<T> AddSlot(T data)
        {
            GameObject slotObj = Instantiate(selectableSlotPrefab, slotParent);
            SelectableSlot<T> slot = slotObj.GetComponent<SelectableSlot<T>>();
            slot.Initialize(data, OnSelectedSlot);
            selectableSlots.Add(slot);
            return slot;
        }

        public void RemoveCurrentSlot()
        {
            RemoveSlot(currentSlotIndex);
        }

        public void RemoveSlot(int index)
        {
            if (index < 0 || index >= selectableSlots.Count) return;
            Destroy(selectableSlots[index].gameObject);
            selectableSlots.RemoveAt(index);
            datas.RemoveAt(index);
        }

        public void OnSelectedSlot(SelectableSlot<T> selectedSlot)
        {
            selectedSlot.Select();
            currentSlotIndex = selectableSlots.IndexOf(selectedSlot);

            foreach (var slot in selectableSlots)
            {
                if (slot != selectedSlot)
                    slot.Deselect();
            }
        }
    }
}
