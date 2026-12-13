using System;
using Gerald.Config;

namespace Gerald.Rules
{
    public enum ItemKind
    {
        Throwable,
        Consumable,
        Weapon,
    }

    public enum AddResult
    {
        /// <summary>Went into an empty slot.</summary>
        Added,
        /// <summary>Stacked +1 onto the slot already holding it.</summary>
        Stacked,
        /// <summary>No room (slots full of other items, or the stack is at maxStack): run-end score instead.</summary>
        Overflow,
    }

    /// <summary>One inventory slot. Empty when Count is 0.</summary>
    public struct InventorySlot
    {
        public string ItemId;
        public ItemKind Kind;
        public int Count;
        /// <summary>Uses left on the top unit (a lid has lid.throwsPerLid throws). 1 for single-use items.</summary>
        public int UsesLeft;
        public bool IsEmpty => Count <= 0;
    }

    /// <summary>A start-of-run item (store / previous runs). Empty loadout for now.</summary>
    [Serializable]
    public struct LoadoutEntry
    {
        public string itemId;
        public int count;
    }

    /// <summary>One throw taken from the inventory.</summary>
    public struct ThrowUse
    {
        public string ItemId;
        /// <summary>This throw used the unit's last use: the projectile is destroyed when it comes back.</summary>
        public bool IsLastUse;
    }

    /// <summary>
    /// Gerald's slots (decisions A6). Pure C#, allocation-free after construction.
    /// - Pickup with the item already in a slot: stacks +1 (up to its maxStack).
    /// - Otherwise into the first empty slot.
    /// - No room (all slots hold other items, or the stack is full): collected for
    ///   overflowScore points at run end, not stored.
    /// - Throwables: the "current" throwable is the selected throwable slot. A trash lid unit has
    ///   lid.throwsPerLid throws (decisions A7); after the last one the unit is gone.
    /// - Discard drops one unit of the current throwable (auto pick-up means players need it).
    /// </summary>
    public sealed class Inventory
    {
        public const string TrashLidId = "trashLid";

        private readonly InventoryItemDef[] _defs;
        private readonly LidConfig _lid;
        private readonly InventorySlot[] _slots;

        public int SlotCount => _slots.Length;
        /// <summary>Points from overflow pickups, added to the run-end score.</summary>
        public int OverflowScore { get; private set; }
        public int OverflowCount { get; private set; }
        /// <summary>Index of the current throwable slot, or -1.</summary>
        public int SelectedThrowable { get; private set; } = -1;
        public bool HasThrowable => SelectedThrowable >= 0;
        public string CurrentThrowableId => HasThrowable ? _slots[SelectedThrowable].ItemId : null;
        /// <summary>Bumps on every change, so the HUD can redraw only when needed.</summary>
        public int Version { get; private set; }

        public Inventory(InventoryConfig cfg, LidConfig lid)
        {
            cfg = cfg ?? new InventoryConfig();
            _defs = cfg.items ?? new InventoryItemDef[0];
            _lid = lid ?? new LidConfig();
            _slots = new InventorySlot[Math.Max(1, cfg.slotCount)];
        }

        public InventorySlot Slot(int i) => _slots[i];

        /// <summary>Empty the slots and add the start-of-run loadout (may be null).</summary>
        public void Reset(LoadoutEntry[] loadout)
        {
            for (int i = 0; i < _slots.Length; i++) _slots[i] = default;
            OverflowScore = 0;
            OverflowCount = 0;
            SelectedThrowable = -1;
            if (loadout != null)
            {
                for (int i = 0; i < loadout.Length; i++)
                    for (int n = 0; n < loadout[i].count; n++)
                        Add(loadout[i].itemId);
                // Loadout items aren't pickups: they never score as overflow.
                OverflowScore = 0;
                OverflowCount = 0;
            }
            Version++;
        }

        public AddResult Add(string itemId)
        {
            InventoryItemDef def = Find(itemId);
            int maxStack = def != null ? Math.Max(1, def.maxStack) : 1;
            AddResult result;

            int existing = IndexOf(itemId);
            if (existing >= 0)
            {
                if (_slots[existing].Count < maxStack)
                {
                    _slots[existing].Count++;
                    result = AddResult.Stacked;
                }
                else result = Overflow(def);
            }
            else
            {
                int empty = FirstEmpty();
                if (empty >= 0)
                {
                    _slots[empty] = new InventorySlot
                    {
                        ItemId = itemId,
                        Kind = KindOf(def, itemId),
                        Count = 1,
                        UsesLeft = UsesPerUnit(itemId),
                    };
                    result = AddResult.Added;
                }
                else result = Overflow(def);
            }

            if (result != AddResult.Overflow) Reselect();
            Version++;
            return result;
        }

        /// <summary>Take one throw from the current throwable. False if there is none.</summary>
        public bool TryUseThrowable(out ThrowUse use)
        {
            use = default;
            if (!HasThrowable) return false;
            int i = SelectedThrowable;
            use.ItemId = _slots[i].ItemId;
            _slots[i].UsesLeft--;
            if (_slots[i].UsesLeft <= 0)
            {
                use.IsLastUse = true;
                RemoveUnit(i);
            }
            Version++;
            return true;
        }

        /// <summary>Drop one unit of the current throwable. False if there is none.</summary>
        public bool DiscardCurrentThrowable(out string itemId)
        {
            itemId = CurrentThrowableId;
            if (!HasThrowable) return false;
            RemoveUnit(SelectedThrowable);
            Version++;
            return true;
        }

        public int CountOf(string itemId)
        {
            int i = IndexOf(itemId);
            return i >= 0 ? _slots[i].Count : 0;
        }

        private void RemoveUnit(int i)
        {
            _slots[i].Count--;
            if (_slots[i].Count <= 0) _slots[i] = default;
            else _slots[i].UsesLeft = UsesPerUnit(_slots[i].ItemId);
            Reselect();
        }

        private AddResult Overflow(InventoryItemDef def)
        {
            OverflowCount++;
            OverflowScore += def != null ? Math.Max(0, def.overflowScore) : 0;
            return AddResult.Overflow;
        }

        /// <summary>Keep the current throwable if it's still there, else the first throwable slot.</summary>
        private void Reselect()
        {
            if (SelectedThrowable >= 0 && !_slots[SelectedThrowable].IsEmpty
                && _slots[SelectedThrowable].Kind == ItemKind.Throwable) return;
            SelectedThrowable = -1;
            for (int i = 0; i < _slots.Length; i++)
            {
                if (_slots[i].IsEmpty || _slots[i].Kind != ItemKind.Throwable) continue;
                SelectedThrowable = i;
                return;
            }
        }

        private int UsesPerUnit(string itemId) => itemId == TrashLidId ? Math.Max(1, _lid.throwsPerLid) : 1;

        private int IndexOf(string itemId)
        {
            for (int i = 0; i < _slots.Length; i++)
                if (!_slots[i].IsEmpty && _slots[i].ItemId == itemId) return i;
            return -1;
        }

        private int FirstEmpty()
        {
            for (int i = 0; i < _slots.Length; i++)
                if (_slots[i].IsEmpty) return i;
            return -1;
        }

        private InventoryItemDef Find(string itemId)
        {
            for (int i = 0; i < _defs.Length; i++)
                if (_defs[i] != null && _defs[i].id == itemId) return _defs[i];
            return null;
        }

        private static ItemKind KindOf(InventoryItemDef def, string itemId)
        {
            string k = def != null && !string.IsNullOrEmpty(def.kind) ? def.kind : BalanceDefaults.DefaultItemKind(itemId);
            switch (k)
            {
                case "consumable": return ItemKind.Consumable;
                case "weapon": return ItemKind.Weapon;
                default: return ItemKind.Throwable;
            }
        }
    }
}
