using System;
using System.Collections.Generic;
using UnityEngine;

namespace WonderShop.Alchemy
{
    [DisallowMultipleComponent]
    public sealed class CauldronStation : IngredientStation
    {
        public readonly struct Entry
        {
            public IngredientData Data { get; }
            public IngredientState State { get; }

            internal Entry(IngredientData data, IngredientState state)
            {
                Data = data;
                State = state;
            }
        }

        [SerializeField, Min(1)] private int capacity = 8;
        [SerializeField] private bool logContents;
        [SerializeField] private CauldronHeating heating;

        private readonly List<Entry> contents = new List<Entry>();
        private IReadOnlyList<Entry> readOnlyContents;

        public int Capacity => capacity;
        public CauldronHeating Heating => heating ? heating : GetComponent<CauldronHeating>();
        public bool IsHeating => Heating && Heating.IsHeating;
        public IReadOnlyList<Entry> Contents => readOnlyContents ??= contents.AsReadOnly();
        public event Action ContentsChanged;
        public event Action<Entry> IngredientAdded;

        protected override bool CanAccept(IngredientInstance ingredient) => contents.Count < capacity;

        protected override void Accept(IngredientInstance ingredient)
        {
            Entry entry = new Entry(ingredient.Data, ingredient.State);
            contents.Add(entry);
            ingredient.Consume();
            NotifyContentsChanged();
            IngredientAdded?.Invoke(entry);
        }

        public void ClearContents()
        {
            if (contents.Count == 0)
                return;

            contents.Clear();
            NotifyContentsChanged();
        }

        [ContextMenu("Очистить котёл (Play Mode)")]
        private void ClearFromMenu()
        {
            if (Application.isPlaying)
                ClearContents();
        }

        private void NotifyContentsChanged()
        {
            if (logContents)
            {
                IEnumerable<string> names = contents.ConvertAll(entry => $"«{entry.Data.DisplayName}» ({entry.State})");
                Debug.Log($"Котёл ({contents.Count}/{capacity}): {string.Join(", ", names)}", this);
            }

            ContentsChanged?.Invoke();
        }

        private void OnValidate() => capacity = Mathf.Max(1, capacity);
    }
}
