using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nano3.UI
{
    /// <summary>
    /// The single source of truth for which popups exist and what they map to.
    /// The service builds a lookup from this on startup, so popups are resolved
    /// directly from explicit prefab references — never searched in Resources.
    /// </summary>
    [CreateAssetMenu(menuName = "Nano3/UI/Popup Catalog", fileName = "PopupCatalog")]
    public class PopupCatalog : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public PopupId Id;
            public PopupView Prefab;
            public PopupPriority DefaultPriority;
            public PopupDuplicatePolicy DuplicatePolicy;
        }

        [SerializeField] private List<Entry> _entries = new();

        public IReadOnlyList<Entry> Entries => _entries;

#if UNITY_EDITOR
        private void OnValidate()
        {
            HashSet<PopupId> seen = new();
            foreach (Entry entry in _entries)
            {
                if (entry.Id != PopupId.None && !seen.Add(entry.Id))
                {
                    Debug.LogError($"{nameof(PopupCatalog)} '{name}': duplicate entry for PopupId '{entry.Id}'.", this);
                }
                if (entry.Prefab == null)
                {
                    Debug.LogError($"{nameof(PopupCatalog)} '{name}': entry '{entry.Id}' has no prefab assigned.", this);
                }
            }
        }
#endif
    }
}
