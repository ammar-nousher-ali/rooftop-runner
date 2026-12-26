using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RooftopRunner
{
    public sealed class CharacterSelect : MonoBehaviour
    {
        static readonly Color Ink = new Color(.105f, .075f, .14f, .97f);
        static readonly Color CardIdle = new Color(.19f, .15f, .24f, .96f);
        static readonly Color CardActive = new Color(.34f, .23f, .17f, .98f);
        static readonly Color Gold = new Color(1f, .72f, .28f);
        static readonly Color Cream = new Color(1f, .95f, .84f);
        static readonly Color ButtonEntry = new Color(.12f, .34f, .40f, .96f);

        HomeScreen home;
        GameController game;
        Transform safe;
        RectTransform overlay;
        readonly List<Sprite> ownedSprites = new List<Sprite>();
        readonly Image[] cardBackgrounds = new Image[CharacterCatalog.Profiles.Length];
        readonly Outline[] cardBorders = new Outline[CharacterCatalog.Profiles.Length];
        readonly Text[] badgeLabels = new Text[CharacterCatalog.Profiles.Length];
        readonly Image[] badgeFills = new Image[CharacterCatalog.Profiles.Length];
        public bool IsOpen => overlay && overlay.gameObject.activeSelf;

        public void Initialize(HomeScreen screen)
        {
            home = screen;
            game = screen.game;
            safe = screen.safeContent;
            var entry = MakeButton(safe, "Characters", .545f, .90f, .694f, .97f, "CHARACTERS", 17, ButtonEntry);
            entry.transform.SetSiblingIndex(screen.settings.transform.GetSiblingIndex());
            entry.onClick.AddListener(Open);
        }

        public void Open()
        {
            if (game.State != GameController.RunState.Start) return;
            home.CloseOtherModals(this);
            if (!overlay) Build();
            overlay.gameObject.SetActive(true);
            Refresh();
        }

        public void Close()
        {
            if (overlay) overlay.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            foreach (var sprite in ownedSprites) if (sprite) Destroy(sprite);
            ownedSprites.Clear();
        }

        void Build()
        {
            overlay = Box(safe, "Character Select Overlay", 0, 0, 1, 1);
            overlay.gameObject.AddComponent<Image>().color = new Color(.03f, .02f, .08f, .90f);

            var panel = Box(overlay, "Character Select Card", .06f, .07f, .94f, .93f);
            panel.gameObject.AddComponent<Image>().color = Ink;
            var panelBorder = panel.gameObject.AddComponent<Outline>();
            panelBorder.effectColor = new Color(1f, .78f, .38f, .55f);
            panelBorder.effectDistance = new Vector2(2, -2);

            Label(panel, "Title", .05f, .85f, .95f, .96f, "SELECT CHARACTER", 36, Cream);
            Label(panel, "Subtitle", .05f, .78f, .95f, .85f, "Cosmetic outfits — all unlocked and ready to run", 17, new Color(1f, .88f, .68f));

            var profiles = CharacterCatalog.Profiles;
            float left = .03f, right = .97f, gap = .018f;
            float cardW = (right - left - gap * (profiles.Length - 1)) / profiles.Length;

            for (int i = 0; i < profiles.Length; i++)
            {
                int index = i;
                var profile = profiles[i];
                float x0 = left + i * (cardW + gap);
                float x1 = x0 + cardW;

                var cardRect = Box(panel, "Character " + profile.name, x0, .17f, x1, .75f);
                var bg = cardRect.gameObject.AddComponent<Image>();
                bg.color = CardIdle;
                var border = cardRect.gameObject.AddComponent<Outline>();
                border.effectColor = new Color(1f, .8f, .4f, .45f);
                border.effectDistance = new Vector2(2, -2);
                var button = cardRect.gameObject.AddComponent<Button>();
                button.targetGraphic = bg;
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                button.onClick.AddListener(() => Select(index));

                cardBackgrounds[i] = bg;
                cardBorders[i] = border;

                // Subtle colored portrait backdrop (tall frame for full-body character!)
                var stage = Box(cardRect, "Portrait stage", .05f, .33f, .95f, .95f);
                var stageBg = stage.gameObject.AddComponent<Image>();
                stageBg.color = Color.Lerp(new Color(.08f, .07f, .14f, .95f), profile.accent, .28f);
                stageBg.raycastTarget = false;

                var portraitRect = Box(stage, "Portrait", .03f, .03f, .97f, .97f);
                var portrait = portraitRect.gameObject.AddComponent<Image>();
                portrait.sprite = LoadPortrait(profile);
                portrait.preserveAspect = true;
                portrait.raycastTarget = false;

                Label(cardRect, "Name", .06f, .225f, .94f, .32f, profile.name, 22, Cream);
                Label(cardRect, "Tagline", .06f, .14f, .94f, .225f, profile.subtitle, 14, new Color(.92f, .86f, .78f));

                var badge = Box(cardRect, "Status", .18f, .035f, .82f, .13f);
                badgeFills[i] = badge.gameObject.AddComponent<Image>();
                badgeFills[i].raycastTarget = false;
                badgeLabels[i] = Label(badge, "Status label", .04f, .05f, .96f, .95f, "", 17, Cream);
            }

            var back = MakeButton(panel, "Back", .36f, .03f, .64f, .13f, "BACK", 23, new Color(.88f, .48f, .12f));
            back.onClick.AddListener(Close);
        }

        Sprite LoadPortrait(CharacterProfile profile)
        {
            string portraitKey = string.IsNullOrEmpty(profile.key) ? "SunsetRunner" : profile.key;
            var fullTex = Resources.Load<Texture2D>("Characters/" + portraitKey + "_Portrait");
            if (fullTex)
            {
                var sprite = Sprite.Create(fullTex, new Rect(0, 0, fullTex.width, fullTex.height), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
                ownedSprites.Add(sprite);
                return sprite;
            }
            if (string.IsNullOrEmpty(profile.key))
            {
                var animator = game && game.runner ? game.runner.GetComponent<RunnerAnimator>() : null;
                if (animator && animator.art && animator.art.Frames.Length > 0) return animator.art.Frames[0];
                return null;
            }
            var fallbackTex = Resources.Load<Texture2D>("Characters/" + profile.key + "_UpperBody");
            if (!fallbackTex) return null;
            var fallback = Sprite.Create(fallbackTex, new Rect(0, 0, fallbackTex.width, fallbackTex.height), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
            ownedSprites.Add(fallback);
            return fallback;
        }

        public void Select(int id)
        {
            CharacterCatalog.Select(id);
            Refresh();
        }

        void Refresh()
        {
            int current = CharacterCatalog.Selected;
            for (int i = 0; i < CharacterCatalog.Profiles.Length; i++)
            {
                bool active = i == current;
                if (cardBackgrounds[i]) cardBackgrounds[i].color = active ? CardActive : CardIdle;
                if (cardBorders[i]) cardBorders[i].effectColor = active ? Gold : new Color(1f, .8f, .4f, .35f);
                if (badgeFills[i]) badgeFills[i].color = active ? Gold : new Color(.26f, .21f, .32f);
                if (badgeLabels[i])
                {
                    badgeLabels[i].text = active ? "SELECTED" : "SELECT";
                    badgeLabels[i].color = active ? new Color(.16f, .08f, .04f) : Cream;
                }
            }
        }

        static RectTransform Box(Transform parent, string name, float x, float y, float x2, float y2)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = new Vector2(x, y);
            r.anchorMax = new Vector2(x2, y2);
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        static Text Label(Transform parent, string name, float x, float y, float x2, float y2, string value, int size, Color color)
        {
            var t = Box(parent, name, x, y, x2, y2).gameObject.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = value;
            t.fontSize = size;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.raycastTarget = false;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 10;
            t.resizeTextMaxSize = size;
            return t;
        }

        static Button MakeButton(Transform parent, string name, float x, float y, float x2, float y2, string text, int size, Color color)
        {
            var r = Box(parent, name, x, y, x2, y2);
            var image = r.gameObject.AddComponent<Image>();
            image.color = color;
            var border = r.gameObject.AddComponent<Outline>();
            border.effectColor = new Color(1f, .8f, .4f, .65f);
            border.effectDistance = new Vector2(2, -2);
            var button = r.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            Label(r, "Label", .04f, .05f, .96f, .95f, text, size, Cream);
            return button;
        }
    }
}
