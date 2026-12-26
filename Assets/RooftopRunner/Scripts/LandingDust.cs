using UnityEngine;

namespace RooftopRunner
{
    // Lightweight pooled world-space dust puffs triggered around the runner's shoes on rooftop landings.
    public sealed class LandingDust : MonoBehaviour
    {
        const int PoolSize = 24;
        const int PuffsPerLanding = 9;
        static readonly int NightProperty = Shader.PropertyToID("_RunnerNight");
        static readonly Color SunsetDustLight = new Color(0.97f, 0.80f, 0.63f, 1f);
        static readonly Color SunsetDustDeep = new Color(0.84f, 0.59f, 0.48f, 1f);
        static readonly Color NightDustLight = new Color(0.56f, 0.64f, 0.78f, 1f);
        static readonly Color NightDustDeep = new Color(0.35f, 0.42f, 0.56f, 1f);

        struct Puff
        {
            public SpriteRenderer renderer;
            public Vector2 position, velocity;
            public float age, lifetime, startScale, endScale, angle, spin, peakAlpha, tone;
            public bool active;
        }

        Transform container;
        Texture2D puffTexture;
        Sprite puffSprite;
        Puff[] pool;
        int cursor;
        int seed = 19;

        public int BurstCount { get; private set; }
        public int ActivePuffs { get; private set; }

        void Awake()
        {
            BuildSprite();
            container = new GameObject("Landing dust puffs").transform;
            pool = new Puff[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                var go = new GameObject("Dust puff");
                go.transform.SetParent(container, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = puffSprite;
                sr.sortingOrder = i % 3 == 0 ? 15 : 9;
                sr.enabled = false;
                pool[i].renderer = sr;
            }
        }

        void BuildSprite()
        {
            const int size = 64;
            puffTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "LandingDustPuff"
            };
            var pixels = new Color32[size * size];
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x - half) / half;
                    float ny = (y - half) / half;
                    // Soft three-lobe painterly dust cloud silhouette
                    float d0 = Mathf.Sqrt(nx * nx + ny * ny);
                    float d1 = Mathf.Sqrt((nx - 0.24f) * (nx - 0.24f) + (ny + 0.08f) * (ny + 0.08f)) / 0.78f;
                    float d2 = Mathf.Sqrt((nx + 0.22f) * (nx + 0.22f) + (ny + 0.12f) * (ny + 0.12f)) / 0.74f;
                    float d = Mathf.Min(d0, Mathf.Min(d1, d2));
                    float a = 1f - Smoothstep(0.28f, 0.96f, d);
                    a *= a;
                    byte shade = (byte)Mathf.RoundToInt(Mathf.Lerp(225f, 255f, Mathf.Clamp01(0.55f + ny * 0.45f)));
                    pixels[y * size + x] = new Color32(shade, shade, shade, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            puffTexture.SetPixels32(pixels);
            puffTexture.Apply(false, true);
            puffSprite = Sprite.Create(puffTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f, 0, SpriteMeshType.FullRect);
        }

        public void EmitLanding(Vector2 footPosition, float forwardSpeed)
        {
            if (pool == null) return;
            BurstCount++;
            float night = Mathf.Clamp01(Shader.GetGlobalFloat(NightProperty));
            for (int i = 0; i < PuffsPerLanding; i++)
            {
                int slot = cursor;
                cursor = (cursor + 1) % PoolSize;
                ref var puff = ref pool[slot];
                if (!puff.active) ActivePuffs++;
                puff.active = true;
                puff.age = 0f;

                bool rear = i < 5;
                bool lowWisp = i >= 7;
                float r1 = NextUnit();
                float r2 = NextUnit();
                float r3 = NextUnit();

                float xOffset = rear ? Mathf.Lerp(-0.32f, 0.05f, r1) : Mathf.Lerp(0.05f, 0.34f, r1);
                float yOffset = lowWisp ? Mathf.Lerp(0.01f, 0.07f, r2) : Mathf.Lerp(0.04f, 0.16f, r2);
                puff.position = footPosition + new Vector2(xOffset, yOffset);

                float vx = rear
                    ? -Mathf.Lerp(0.8f, 2.6f, r1) - Mathf.Max(0f, forwardSpeed) * 0.12f
                    : Mathf.Lerp(0.5f, 1.9f, r1);
                float vy = lowWisp ? Mathf.Lerp(0.15f, 0.45f, r2) : Mathf.Lerp(0.55f, 1.45f, r2);
                puff.velocity = new Vector2(vx, vy);

                puff.lifetime = Mathf.Lerp(0.30f, 0.50f, r3);
                puff.startScale = lowWisp ? Mathf.Lerp(0.22f, 0.32f, r1) : Mathf.Lerp(0.16f, 0.28f, r1);
                puff.endScale = lowWisp ? Mathf.Lerp(0.60f, 0.85f, r2) : Mathf.Lerp(0.45f, 0.72f, r2);
                puff.angle = r3 * 360f;
                puff.spin = (rear ? 1f : -1f) * Mathf.Lerp(45f, 140f, r2);
                puff.peakAlpha = lowWisp ? Mathf.Lerp(0.48f, 0.62f, r1) : Mathf.Lerp(0.55f, 0.76f, r2);
                puff.tone = r3;

                var sr = puff.renderer;
                sr.enabled = true;
                sr.sortingOrder = (i % 3 == 0) ? 15 : 9;
                sr.transform.position = new Vector3(puff.position.x, puff.position.y, 0f);
                sr.transform.localScale = Vector3.one * puff.startScale;
                sr.transform.localEulerAngles = new Vector3(0f, 0f, puff.angle);
                sr.color = EvaluateColor(night, puff.tone, puff.peakAlpha);
            }
        }

        public void Clear()
        {
            if (pool == null) return;
            for (int i = 0; i < pool.Length; i++)
            {
                pool[i].active = false;
                if (pool[i].renderer) pool[i].renderer.enabled = false;
            }
            ActivePuffs = 0;
        }

        void LateUpdate()
        {
            if (pool == null || ActivePuffs == 0 || Time.timeScale == 0f) return;
            float dt = Time.deltaTime;
            float drag = Mathf.Exp(-5.2f * dt);
            float night = Mathf.Clamp01(Shader.GetGlobalFloat(NightProperty));

            for (int i = 0; i < pool.Length; i++)
            {
                ref var puff = ref pool[i];
                if (!puff.active) continue;
                puff.age += dt;
                if (puff.age >= puff.lifetime)
                {
                    puff.active = false;
                    puff.renderer.enabled = false;
                    ActivePuffs = Mathf.Max(0, ActivePuffs - 1);
                    continue;
                }
                float t = puff.age / puff.lifetime;
                puff.velocity.x *= drag;
                puff.velocity.y = puff.velocity.y * drag + 0.18f * dt;
                puff.position += puff.velocity * dt;
                puff.angle += puff.spin * dt;

                float easeOut = 1f - (1f - t) * (1f - t);
                float scale = Mathf.Lerp(puff.startScale, puff.endScale, easeOut);
                float fadeIn = Mathf.Clamp01(t / 0.12f);
                float fadeOut = Mathf.Pow(1f - t, 1.7f);
                float alpha = puff.peakAlpha * fadeIn * fadeOut;

                var tr = puff.renderer.transform;
                tr.position = new Vector3(puff.position.x, puff.position.y, 0f);
                tr.localScale = new Vector3(scale * 1.15f, scale * 0.88f, 1f);
                tr.localEulerAngles = new Vector3(0f, 0f, puff.angle);
                puff.renderer.color = EvaluateColor(night, puff.tone, alpha);
            }
        }

        static Color EvaluateColor(float night, float tone, float alpha)
        {
            Color sunset = Color.Lerp(SunsetDustDeep, SunsetDustLight, tone);
            Color dusk = Color.Lerp(NightDustDeep, NightDustLight, tone);
            Color c = Color.Lerp(sunset, dusk, night);
            c.a = alpha;
            return c;
        }

        float NextUnit()
        {
            seed = unchecked(seed * 1664525 + 1013904223);
            return ((seed >> 8) & 0xFFFF) / 65535f;
        }

        static float Smoothstep(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        void OnDestroy()
        {
            if (container) Destroy(container.gameObject);
            if (puffSprite) Destroy(puffSprite);
            if (puffTexture) Destroy(puffTexture);
        }
    }
}
