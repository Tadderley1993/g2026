using Gerald.Config;
using Gerald.Rules;
using NUnit.Framework;

namespace Gerald.Tests
{
    /// <summary>Inventory stack / overflow rules (decisions A6) and the lid's throws and flight (A7).</summary>
    public class InventoryAndLidTests
    {
        private static InventoryConfig Cfg() => new InventoryConfig
        {
            slotCount = 3,
            items = new[]
            {
                new InventoryItemDef { id = "trashLid", maxStack = 3, overflowScore = 25, kind = "throwable" },
                new InventoryItemDef { id = "coffeeMug", maxStack = 5, overflowScore = 25, kind = "throwable" },
                new InventoryItemDef { id = "stapler", maxStack = 3, overflowScore = 25, kind = "throwable" },
                new InventoryItemDef { id = "secondChance", maxStack = 1, overflowScore = 0, kind = "consumable" },
            },
        };

        private static LidConfig Lid() => new LidConfig
        {
            throwsPerLid = 3, outSpeed = 20f, returnSpeed = 22f, rangeM = 11f, throwHeight = 0.9f,
            hitboxWidth = 0.8f, hitboxHeight = 0.7f, piercing = true, clearsProjectiles = true,
        };

        private static Inventory New()
        {
            var inv = new Inventory(Cfg(), Lid());
            inv.Reset(null);
            return inv;
        }

        // ---- stacking / overflow ----------------------------------------

        [Test] public void FirstPickup_GoesInAnEmptySlot()
        {
            var inv = New();
            Assert.AreEqual(AddResult.Added, inv.Add("trashLid"));
            Assert.AreEqual(1, inv.CountOf("trashLid"));
            Assert.AreEqual("trashLid", inv.Slot(0).ItemId);
        }

        [Test] public void SameItem_Stacks()
        {
            var inv = New();
            inv.Add("trashLid");
            Assert.AreEqual(AddResult.Stacked, inv.Add("trashLid"));
            Assert.AreEqual(2, inv.CountOf("trashLid"));
            Assert.IsTrue(inv.Slot(1).IsEmpty, "a stack uses one slot");
        }

        [Test] public void FullStack_Overflows_ForScore()
        {
            var inv = New();
            for (int i = 0; i < 3; i++) inv.Add("trashLid");
            Assert.AreEqual(AddResult.Overflow, inv.Add("trashLid"));
            Assert.AreEqual(3, inv.CountOf("trashLid"));
            Assert.AreEqual(25, inv.OverflowScore);
        }

        [Test] public void AllSlotsFullOfOtherItems_Overflows_ForScore()
        {
            var inv = New();
            inv.Add("trashLid");
            inv.Add("coffeeMug");
            inv.Add("stapler");
            Assert.AreEqual(AddResult.Overflow, inv.Add("secondChance"));
            Assert.AreEqual(0, inv.CountOf("secondChance"));
            Assert.AreEqual(0, inv.OverflowScore, "secondChance overflowScore is 0");
            Assert.AreEqual(1, inv.OverflowCount);
            // An item already in a slot still stacks when the others are full.
            Assert.AreEqual(AddResult.Stacked, inv.Add("coffeeMug"));
        }

        [Test] public void Loadout_FillsSlots_WithoutOverflowScore()
        {
            var inv = new Inventory(Cfg(), Lid());
            inv.Reset(new[] { new LoadoutEntry { itemId = "trashLid", count = 5 } });
            Assert.AreEqual(3, inv.CountOf("trashLid"), "capped at maxStack");
            Assert.AreEqual(0, inv.OverflowScore);
        }

        [Test] public void EmptyLoadout_IsEmpty()
        {
            var inv = new Inventory(Cfg(), Lid());
            inv.Reset(new LoadoutEntry[0]);
            Assert.IsFalse(inv.HasThrowable);
            for (int i = 0; i < inv.SlotCount; i++) Assert.IsTrue(inv.Slot(i).IsEmpty);
        }

        [Test] public void Consumable_IsNotTheCurrentThrowable()
        {
            var inv = New();
            inv.Add("secondChance");
            Assert.IsFalse(inv.HasThrowable);
            inv.Add("trashLid");
            Assert.AreEqual("trashLid", inv.CurrentThrowableId);
        }

        [Test] public void Discard_DropsOneUnit_ThenSelectsTheNextThrowable()
        {
            var inv = New();
            inv.Add("trashLid");
            inv.Add("coffeeMug");
            Assert.IsTrue(inv.DiscardCurrentThrowable(out string id));
            Assert.AreEqual("trashLid", id);
            Assert.AreEqual(0, inv.CountOf("trashLid"));
            Assert.AreEqual("coffeeMug", inv.CurrentThrowableId);
            inv.DiscardCurrentThrowable(out _);
            Assert.IsFalse(inv.HasThrowable);
            Assert.IsFalse(inv.DiscardCurrentThrowable(out _));
        }

        // ---- lid throw count --------------------------------------------

        [Test] public void Lid_HasThreeThrows_ThenIsDestroyed()
        {
            var inv = New();
            inv.Add("trashLid");
            Assert.IsTrue(inv.TryUseThrowable(out ThrowUse a)); Assert.IsFalse(a.IsLastUse);
            Assert.IsTrue(inv.TryUseThrowable(out ThrowUse b)); Assert.IsFalse(b.IsLastUse);
            Assert.IsTrue(inv.TryUseThrowable(out ThrowUse c)); Assert.IsTrue(c.IsLastUse);
            Assert.IsFalse(inv.HasThrowable);
            Assert.IsFalse(inv.TryUseThrowable(out _));
        }

        [Test] public void TwoLids_GiveSixThrows()
        {
            var inv = New();
            inv.Add("trashLid");
            inv.Add("trashLid");
            int throws = 0, lastUses = 0;
            while (inv.TryUseThrowable(out ThrowUse u))
            {
                throws++;
                if (u.IsLastUse) lastUses++;
            }
            Assert.AreEqual(6, throws);
            Assert.AreEqual(2, lastUses);
        }

        [Test] public void Lid_UsesLeft_ResetsForTheNextLidInTheStack()
        {
            var inv = New();
            inv.Add("trashLid");
            inv.Add("trashLid");
            inv.TryUseThrowable(out _);
            Assert.AreEqual(2, inv.Slot(0).UsesLeft);
            inv.TryUseThrowable(out _);
            inv.TryUseThrowable(out _);
            Assert.AreEqual(1, inv.Slot(0).Count);
            Assert.AreEqual(3, inv.Slot(0).UsesLeft);
        }

        [Test] public void NonLidThrowable_IsSingleUse()
        {
            var inv = New();
            inv.Add("coffeeMug");
            inv.TryUseThrowable(out ThrowUse u);
            Assert.IsTrue(u.IsLastUse);
        }

        // ---- lid flight -------------------------------------------------

        [Test] public void LidFlight_GoesOutToRange_AndComesBack()
        {
            LidConfig c = Lid();
            var f = new LidFlight();
            f.Launch(0f, 0.9f);
            float maxX = 0f, t = 0f;
            const float dt = 1f / 60f;
            while (f.InFlight && t < 5f)
            {
                f.Tick(dt, c);
                if (f.X > maxX) maxX = f.X;
                t += dt;
            }
            Assert.IsFalse(f.InFlight);
            Assert.AreEqual(11f, maxX, 0.35f, "turns at rangeM");
            float expected = 11f / 20f + 11f / 22f; // out + back
            Assert.AreEqual(expected, t, 0.05f);
            Assert.AreEqual(0.9f, f.Y, 1e-5f, "flies straight at the release height");
        }

        [Test] public void LidFlight_NonPiercingTurnsBack()
        {
            var f = new LidFlight();
            f.Launch(0f, 1f);
            f.Tick(0.1f, Lid());
            f.TurnBack();
            Assert.AreEqual(LidPhase.Back, f.Phase);
        }
    }
}
