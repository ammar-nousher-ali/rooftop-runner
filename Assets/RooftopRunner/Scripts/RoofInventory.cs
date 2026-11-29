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
        public static RoofInventory Load()
        {
            var data = PlayerPrefs.GetString(Key, "");
            return string.IsNullOrEmpty(data) ? new RoofInventory() : JsonUtility.FromJson<RoofInventory>(data);
        }
        public int Balance(int earned) => Mathf.Max(0, earned - spent);
        public bool Owns(int id) => (owned & (1 << id)) != 0;
        public bool Placed(int id) => (placed & (1 << id)) != 0;

        public bool Apply(int id, int earned)
        {
            if (id < 0 || id >= Catalog.Length) return false;
            var item = Catalog[id];
            if (!Owns(id))
            {
                if (Balance(earned) < item.price) return false;
                spent += item.price;
                owned |= 1 << id;
            }
            bool remove = Placed(id);
            for (int i = 0; i < Catalog.Length; i++)
                if (Catalog[i].category == item.category) placed &= ~(1 << i);
            if (!remove) placed |= 1 << id;
            // Keep debit, ownership and placement together in one saved record.
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
            return true;
        }
    }
}
