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
        [Range(0, 55)] public float armSwingDegrees = 37;
        RunningArmRig armRig;
        Runner runner;
        Rigidbody2D body;
        float landing, compression;
        bool wasGrounded;
        Vector3 originalScale;
        void Start()
        {
            runner = GetComponent<Runner>(); body = GetComponent<Rigidbody2D>();
            if (!art || art.Frames.Length < 8) { enabled = false; return; }
            // New run cells share one origin and scale; retain the original jump artwork.
            float scale = standingHeight / art.Frames[0].bounds.size.y;
            originalScale = Vector3.one * scale;
            if (art.rigSheet && art.rigTorso && art.rigMaterial && art.RunFrames.Length == 8) armRig = new RunningArmRig(illustration, art);
        }
        void OnDestroy() { armRig?.Dispose(); }
        public void ResetCycle()
        { RunPhase = 0; landing = compression = 0; wasGrounded = false; }
        void LateUpdate()
        {
            if (Time.timeScale == 0) return;
            bool grounded = runner.Grounded;
            if (grounded && !wasGrounded) landing = .12f;
            wasGrounded = grounded;
            landing = Mathf.Max(0, landing - Time.deltaTime);
            var frames = art.RunFrames;
            bool hasRunCycle = frames.Length == 8;
            if (runner.Active && grounded)
                RunPhase = Mathf.Repeat(RunPhase + Mathf.Abs(body.linearVelocity.x) * Time.deltaTime / strideLength, 1);
            CurrentRunFrame = Mathf.FloorToInt(RunPhase * (hasRunCycle ? 8 : 4));
            if (!runner.Active || grounded)
                illustration.sprite = hasRunCycle ? frames[CurrentRunFrame] : art.Frames[CurrentRunFrame];
            else illustration.sprite = art.Frames[body.linearVelocity.y > .2f ? 5 : 6];
            armRig?.Show(!runner.Active || grounded, RunPhase, CurrentRunFrame, armSwingDegrees);
            // Keep the feet cycling during charge and landing; ease a small body compression.
            float target = grounded && runner.Active ? (runner.Charging ? runner.Charge * chargeCrouch : 0) + landing * .45f : 0;
            compression = Mathf.Lerp(compression, target, 1 - Mathf.Exp(-18 * Time.deltaTime));
            float scale = hasRunCycle && (!runner.Active || grounded)
                ? standingHeight / art.runReferenceHeight : originalScale.x;
            illustration.transform.localScale = new Vector3(scale, scale * (1 - compression), scale);
            illustration.color = runner.Charging ? Color.Lerp(Color.white, new Color(1,.92f,.78f),runner.Charge*.25f) : Color.white;
        }
    }
}
