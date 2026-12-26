using System;
using UnityEngine;

namespace RooftopRunner
{
    public readonly struct CharacterProfile
    {
        public readonly int id;
        public readonly string key;
        public readonly string name;
        public readonly string subtitle;
        public readonly Color accent;

        public CharacterProfile(int id, string key, string name, string subtitle, Color accent)
        {
            this.id = id;
            this.key = key;
            this.name = name;
            this.subtitle = subtitle;
            this.accent = accent;
        }
    }

    public static class CharacterCatalog
    {
        public const string SelectionKey = "RooftopRunner.Character";

        public static readonly CharacterProfile[] Profiles =
        {
            new CharacterProfile(0, "", "SUNSET RUNNER", "Teal jacket & orange scarf", new Color(0.14f, 0.56f, 0.64f)),
            new CharacterProfile(1, "ChaiCourier", "CHAI COURIER", "Mustard vest, sling strap & headband", new Color(0.84f, 0.58f, 0.16f)),
            new CharacterProfile(2, "NightWatch", "NIGHT WATCH", "Midnight parkour suit & gold trim", new Color(0.24f, 0.30f, 0.54f)),
            new CharacterProfile(3, "ShadowShinobi", "SHADOW SHINOBI", "Masked ninja, steel brow & crimson scarf", new Color(0.76f, 0.14f, 0.18f)),
        };

        static bool loaded;
        static int selected;
        public static event Action<int> Changed;

        public static int Selected
        {
            get
            {
                if (!loaded) Reload();
                return selected;
            }
        }

        public static CharacterProfile Current => Profiles[Selected];

        public static void Reload()
        {
            selected = Mathf.Clamp(PlayerPrefs.GetInt(SelectionKey, 0), 0, Profiles.Length - 1);
            loaded = true;
        }

        public static void Select(int id)
        {
            int clamped = Mathf.Clamp(id, 0, Profiles.Length - 1);
            loaded = true;
            selected = clamped;
            PlayerPrefs.SetInt(SelectionKey, selected);
            PlayerPrefs.Save();
            Changed?.Invoke(selected);
        }
    }
}
