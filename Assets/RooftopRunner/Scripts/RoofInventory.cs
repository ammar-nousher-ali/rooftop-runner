using System;
using UnityEngine;

namespace RooftopRunner
{
    public sealed class RoofItem
    {
        public readonly string name;
        public readonly int category, price;
        public RoofItem(string name, int category, int price)
        { this.name = name; this.category = category; this.price = price; }
    }

    [Serializable]
    public sealed class RoofInventory
    {
        public const string Key = "RooftopRunner.RoofInventory.v1";
        // Persisted bit positions are stable item IDs. Append new items to this list.
        public static readonly RoofItem[] Catalog = {
            new RoofItem("Brass lantern", 0, 3), new RoofItem("Jade lantern", 0, 12),
            new RoofItem("Woven charpai", 1, 8), new RoofItem("Indigo sofa", 1, 18),
            new RoofItem("Blue water tank", 2, 10), new RoofItem("Copper cistern", 2, 22),
            new RoofItem("Sunset kite", 3, 5), new RoofItem("Terrace tabby", 4, 15),
            new RoofItem("Chai cups", 5, 4),
            new RoofItem("Marigold planter", 6, 6),
            new RoofItem("Woven rug", 7, 9),
            new RoofItem("Chai kettle", 8, 12),
            new RoofItem("Truck-art chest", 9, 16),
            new RoofItem("Pigeon pair", 10, 18),
            new RoofItem("String lights", 11, 22),
            new RoofItem("Telescope", 12, 26)
        };
        [SerializeField] int spent, owned, placed;
        // Original finishes keep the v0.6 bit masks. New finishes have independent ownership.
        [SerializeField] int[] finishOwned = new int[3], finishPlaced = new int[3];
        public const int FinishCount = 4;
        public static int Price(int id, int finish) => Catalog[id].price + finish * 5;
        public static int PaletteGroup(int id)
        {
            switch (Catalog[id].category)
            {
                case 1: case 3: case 6: case 7: case 9: case 11: return 1;
                case 4: case 10: return 2;
                default: return 0;
            }
        }
        static readonly string[,] Finishes = {
            { "Original", "Bronze", "Silver", "Gold" },
            { "Original", "Jade", "Sapphire", "Crimson" },
            { "Original", "Ginger", "Slate", "Cream" }
        };
        public static string FinishName(int id,int finish) => Finishes[PaletteGroup(id),finish];
        public static RoofInventory Load()
        {
            var data = PlayerPrefs.GetString(Key, "");
            var inventory = new RoofInventory();
            if (!string.IsNullOrEmpty(data)) JsonUtility.FromJsonOverwrite(data,inventory);
            return inventory;
        }
        public int Balance(int earned) => Mathf.Max(0, earned - spent);
        public bool Owns(int id,int finish=0) => ((finish==0 ? owned : finishOwned[finish-1]) & (1 << id)) != 0;
        public bool Placed(int id,int finish=0) => ((finish==0 ? placed : finishPlaced[finish-1]) & (1 << id)) != 0;

        public bool Apply(int id, int earned, int finish=0)
        {
            if (id < 0 || id >= Catalog.Length || finish < 0 || finish >= FinishCount) return false;
            var item = Catalog[id];
            if (!Owns(id,finish))
            {
                int price=Price(id,finish);
                if (Balance(earned) < price) return false;
                spent += price;
                if (finish==0) owned |= 1 << id;
                else finishOwned[finish-1] |= 1 << id;
            }
            bool remove = Placed(id,finish);
            for (int i = 0; i < Catalog.Length; i++)
                if (Catalog[i].category == item.category)
                {
                    placed &= ~(1 << i);
                    for(int f=0;f<finishPlaced.Length;f++) finishPlaced[f] &= ~(1 << i);
                }
            if (!remove)
            {
                if (finish==0) placed |= 1 << id;
                else finishPlaced[finish-1] |= 1 << id;
            }
            // Keep debit, ownership and placement together in one saved record.
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
            return true;
        }
    }
}
