using System.Collections.Generic;
using UnityEngine;

namespace RooftopRunner
{
    [RequireComponent(typeof(Runner))]
    public sealed class RunnerAnimator : MonoBehaviour
    {
        public SunsetArt art;
        public SpriteRenderer illustration;
        [Min(.5f)] public float strideLength = 3.2f;
        [Min(.5f)] public float standingHeight = 1.7f;
        [Range(0, .15f)] public float chargeCrouch = .06f;
        public int CurrentRunFrame { get; private set; }
        public float RunPhase { get; private set; }
        public int ActiveCharacterId { get; private set; }
        public float ScarfWindTime { get; private set; }
        public LandingDust Dust { get; private set; }
        [Range(0, 55)] public float armSwingDegrees = 37;
        [Range(0, .08f)] public float scarfWaveAmplitude = .044f;
        RunningArmRig armRig;
        Runner runner;
        Rigidbody2D body;
        float landing, compression, smoothedLift, airborne;
        bool wasGrounded, touchedRoof;
        Vector3 originalScale;
        Sprite[] activeRunFrames;
        Sprite activeJumpSprite, activeFallSprite;
        readonly List<Sprite> ownedCharacterSprites = new List<Sprite>();
        MaterialPropertyBlock airWindBlock;
        static readonly int ScarfUvRectId = Shader.PropertyToID("_ScarfUvRect");
        static readonly int ScarfRegionId = Shader.PropertyToID("_ScarfRegion");
        static readonly int WindParamsId = Shader.PropertyToID("_WindParams");
        static readonly int SoftAlphaId = Shader.PropertyToID("_SoftAlpha");

        void Start()
        {
            runner = GetComponent<Runner>(); body = GetComponent<Rigidbody2D>();
            if (!art || art.Frames.Length < 8) { enabled = false; return; }
            // New run cells share one origin and scale; retain the original jump artwork.
            float scale = standingHeight / art.Frames[0].bounds.size.y;
            originalScale = Vector3.one * scale;
            Dust = GetComponent<LandingDust>() ?? gameObject.AddComponent<LandingDust>();
            ApplyCharacter(CharacterCatalog.Selected);
        }

        void OnEnable() { CharacterCatalog.Changed += OnCharacterChanged; }
        void OnDisable() { CharacterCatalog.Changed -= OnCharacterChanged; }

        void OnCharacterChanged(int id)
        {
            if (art && illustration) ApplyCharacter(id);
        }

        public void ApplyCharacter(int id)
        {
            armRig?.Dispose();
            armRig = null;
            ReleaseCharacterSprites();

            int clamped = Mathf.Clamp(id, 0, CharacterCatalog.Profiles.Length - 1);
            ActiveCharacterId = clamped;
            var profile = CharacterCatalog.Profiles[clamped];

            Sprite torso = art.rigTorso;
            Texture2D rigAtlas = art.rigSheet;
            Texture2D runSheet = art.runSheet;
            activeRunFrames = art.RunFrames;
            activeJumpSprite = art.Frames[5];
            activeFallSprite = art.Frames[6];

            if (!string.IsNullOrEmpty(profile.key))
            {
                string prefix = "Characters/" + profile.key + "_";
                var customTorsoTex = Resources.Load<Texture2D>(prefix + "UpperBody");
                if (customTorsoTex)
                {
                    torso = Sprite.Create(customTorsoTex, new Rect(0, 0, customTorsoTex.width, customTorsoTex.height),
                        new Vector2(720f / 1536f, 60f / 1024f), 435f, 0, SpriteMeshType.FullRect);
                    ownedCharacterSprites.Add(torso);
                }
                var customRig = Resources.Load<Texture2D>(prefix + "Rig");
                if (customRig) rigAtlas = customRig;

                var customRun = Resources.Load<Texture2D>(prefix + "Run");
                if (customRun && art.runRects != null && art.runPivots != null && art.runRects.Length == 8)
                {
                    runSheet = customRun;
                    activeRunFrames = new Sprite[art.runRects.Length];
                    for (int i = 0; i < activeRunFrames.Length; i++)
                    {
                        var frame = Sprite.Create(customRun, art.runRects[i], art.runPivots[i], 100, 0, SpriteMeshType.FullRect);
                        activeRunFrames[i] = frame;
                        ownedCharacterSprites.Add(frame);
                    }
                }

                var customJump = Resources.Load<Texture2D>(prefix + "Jump");
                if (customJump)
                {
                    activeJumpSprite = Sprite.Create(customJump, new Rect(0, 0, customJump.width, customJump.height),
                        new Vector2(0.6f, 0f), 100, 0, SpriteMeshType.FullRect);
                    ownedCharacterSprites.Add(activeJumpSprite);
                }

                var customFall = Resources.Load<Texture2D>(prefix + "Fall");
                if (customFall)
                {
                    activeFallSprite = Sprite.Create(customFall, new Rect(0, 0, customFall.width, customFall.height),
                        new Vector2(0.6f, 0f), 100, 0, SpriteMeshType.FullRect);
                    ownedCharacterSprites.Add(activeFallSprite);
                }
            }

            if (rigAtlas && torso && art.rigMaterial && activeRunFrames != null && activeRunFrames.Length == 8)
                armRig = new RunningArmRig(illustration, art, torso, rigAtlas, runSheet);
        }

        void ReleaseCharacterSprites()
        {
            foreach (var sprite in ownedCharacterSprites) if (sprite) Destroy(sprite);
            ownedCharacterSprites.Clear();
        }

        void OnDestroy()
        {
            armRig?.Dispose();
            ReleaseCharacterSprites();
        }

        public void ResetCycle()
        {
            RunPhase = 0; landing = compression = smoothedLift = airborne = 0;
            wasGrounded = touchedRoof = false;
            if (Dust) Dust.Clear();
        }

        void LateUpdate()
        {
            if (Time.timeScale == 0) return;
            bool grounded = runner.Grounded;
            if (grounded)
            {
                if (!wasGrounded)
                {
                    landing = .12f;
                    if (runner.Active && touchedRoof && airborne > .10f && Dust)
                        Dust.EmitLanding(new Vector2(transform.position.x, transform.position.y - 0.64f), body.linearVelocity.x);
                }
                touchedRoof = true;
                airborne = 0f;
            }
            else if (runner.Active)
            {
                airborne += Time.deltaTime;
            }
            wasGrounded = grounded;
            landing = Mathf.Max(0, landing - Time.deltaTime);
            var frames = activeRunFrames ?? art.RunFrames;
            bool hasRunCycle = frames != null && frames.Length == 8;
            if (runner.Active && grounded)
                RunPhase = Mathf.Repeat(RunPhase + Mathf.Abs(body.linearVelocity.x) * Time.deltaTime / strideLength, 1);
            CurrentRunFrame = Mathf.FloorToInt(RunPhase * (hasRunCycle ? 8 : 4));

            float windRate = !runner.Active ? 0.45f : (grounded ? Mathf.Clamp(Mathf.Abs(body.linearVelocity.x) / 6.5f, 0.7f, 1.5f) : 1.25f);
            ScarfWindTime += Time.deltaTime * windRate;
            float targetLift = !runner.Active || grounded ? 0f : Mathf.Clamp(body.linearVelocity.y * 0.0045f, -0.032f, 0.032f);
            smoothedLift = Mathf.Lerp(smoothedLift, targetLift, 1f - Mathf.Exp(-12f * Time.deltaTime));
            float amp = scarfWaveAmplitude * (!runner.Active ? 0.55f : 1f);

            bool showGrounded = !runner.Active || grounded;
            bool rising = body.linearVelocity.y > .2f;
            if (showGrounded)
                illustration.sprite = hasRunCycle ? frames[CurrentRunFrame] : art.Frames[CurrentRunFrame];
            else illustration.sprite = rising
                ? (activeJumpSprite ? activeJumpSprite : art.Frames[5])
                : (activeFallSprite ? activeFallSprite : art.Frames[6]);

            armRig?.Show(showGrounded, RunPhase, CurrentRunFrame, armSwingDegrees, ScarfWindTime, amp, smoothedLift);
            if (!showGrounded && art.rigMaterial && illustration.sprite)
            {
                illustration.sharedMaterial = art.rigMaterial;
                if (airWindBlock == null) airWindBlock = new MaterialPropertyBlock();
                var sprite = illustration.sprite;
                var tex = sprite.texture;
                var tr = sprite.textureRect;
                illustration.GetPropertyBlock(airWindBlock);
                airWindBlock.SetVector(ScarfUvRectId, new Vector4(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height));
                airWindBlock.SetVector(ScarfRegionId, rising ? new Vector4(0.50f, 0.48f, 0.63f, 0.06f) : new Vector4(0.48f, 0.46f, 0.69f, 0.06f));
                airWindBlock.SetVector(WindParamsId, new Vector4(ScarfWindTime, smoothedLift, amp * 0.85f, 1f));
                airWindBlock.SetFloat(SoftAlphaId, 1f);
                illustration.SetPropertyBlock(airWindBlock);
            }
            // Keep the feet cycling during charge and landing; ease a small body compression.
            float target = grounded && runner.Active ? (runner.Charging ? runner.Charge * chargeCrouch : 0) + landing * .45f : 0;
            compression = Mathf.Lerp(compression, target, 1 - Mathf.Exp(-18 * Time.deltaTime));
            float scale = hasRunCycle && showGrounded
                ? standingHeight / art.runReferenceHeight : originalScale.x;
            illustration.transform.localScale = new Vector3(scale, scale * (1 - compression), scale);
            illustration.color = runner.Charging ? Color.Lerp(Color.white, new Color(1, .92f, .78f), runner.Charge * .25f) : Color.white;
        }
    }
}
