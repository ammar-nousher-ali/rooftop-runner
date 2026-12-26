using System.Collections.Generic;
using UnityEngine;

namespace RooftopRunner
{
    // Part coordinates are in the source illustrator's 1024 x 512 cutout atlas.
    internal sealed class RunningArmRig
    {
        readonly Transform root, upperBody;
        readonly Transform[] shoulders = new Transform[2], elbows = new Transform[2], wrists = new Transform[2];
        readonly Sprite[] legs = new Sprite[8];
        readonly List<Sprite> owned = new List<Sprite>();
        readonly SpriteRenderer baseRenderer, torsoRenderer;
        readonly Material cutout, defaultMaterial;
        readonly MaterialPropertyBlock torsoWindBlock = new MaterialPropertyBlock();
        static readonly int ScarfUvRectId = Shader.PropertyToID("_ScarfUvRect");
        static readonly int ScarfRegionId = Shader.PropertyToID("_ScarfRegion");
        static readonly int WindParamsId = Shader.PropertyToID("_WindParams");
        static readonly int SoftAlphaId = Shader.PropertyToID("_SoftAlpha");

        public RunningArmRig(SpriteRenderer renderer, SunsetArt art, Sprite torsoSprite = null, Texture2D rigAtlas = null, Texture2D runSheetOverride = null)
        {
            baseRenderer = renderer;
            defaultMaterial = renderer.sharedMaterial;
            cutout = art.rigMaterial;
            root = Joint("Running upper body", renderer.transform, Vector2.zero);
            upperBody = Joint("Torso pivot", root, Vector2.zero);
            var atlas = rigAtlas ? rigAtlas : art.rigSheet;
            var activeTorso = torsoSprite ? torsoSprite : art.rigTorso;
            var activeRun = runSheetOverride ? runSheetOverride : art.runSheet;
            var sleeve = Cut(atlas, 532, 10, 109, 65, 619, 36);
            var lower = Cut(atlas, 673, 10, 60, 53, 710, 23);
            var fist = Cut(atlas, 647, 43, 42, 46, 680, 51);
            int layer = renderer.sortingOrder;
            torsoRenderer = Piece("Torso", upperBody, activeTorso, Vector2.zero, layer + 2);
            for (int side = 0; side < 2; side++)
            {
                int order = side == 0 ? layer - 2 : layer + 4;
                var color = side == 0 ? new Color(.8f,.8f,.84f) : Color.white;
                shoulders[side] = Joint("Shoulder", upperBody, new Vector2(.22f, 1.16f));
                Piece("Sleeve", shoulders[side], sleeve, Vector2.zero, order).color = color;
                elbows[side] = Joint("Elbow", shoulders[side], new Vector2(-.73f,-.15f));
                Piece("Forearm", elbows[side], lower, Vector2.zero, order).color = color;
                wrists[side] = Joint("Wrist", elbows[side], new Vector2(-.30f,-.28f));
                Piece("Hand", wrists[side], fist, Vector2.zero, order + 1).color = color;
            }
            for (int i = 0; i < legs.Length; i++)
            {
                float sx = activeRun.width / 1536f;
                float ratio = activeRun.height / 1024f;
                var rect = new Rect(art.runRects[i].x * sx, art.runRects[i].y * ratio, art.runRects[i].width * sx, art.runRects[i].height * ratio);
                var pivot = art.runPivots[i] * rect.size;
                rect.height = (i < 4 ? 238 : 261) * ratio;
                float waist = rect.height;
                // The raised knee in the push-off pose extends above the waistband.
                bool raisedKnee = i % 4 == 3;
                if (raisedKnee) rect.height += 40 * ratio;
                legs[i] = Sprite.Create(activeRun, rect, pivot / rect.size, 100, 0, SpriteMeshType.FullRect);
                if (raisedKnee)
                {
                    float split = 226 * sx;
                    float width = rect.width;
                    var outline = new[] { Vector2.zero, new Vector2(split, 0), new Vector2(width, 0),
                        new Vector2(0, waist), new Vector2(split, waist), new Vector2(width, rect.height),
                        new Vector2(split, rect.height) };
                    legs[i].OverrideGeometry(outline, new ushort[] { 0,3,4, 0,4,1, 1,6,5, 1,5,2 });
                }
                owned.Add(legs[i]);
            }
        }

        Sprite Cut(Texture2D tex, int x, int top, int w, int h, int px, int py)
        {
            var sprite = Sprite.Create(tex, new Rect(x, tex.height-top-h, w, h),
                new Vector2((px-x)/(float)w, 1-(py-top)/(float)h), 100, 0, SpriteMeshType.FullRect);
            owned.Add(sprite);
            return sprite;
        }
        static Transform Joint(string name, Transform parent, Vector2 pos)
        {
            var joint = new GameObject(name).transform;
            joint.SetParent(parent, false);
            joint.localPosition = pos;
            return joint;
        }
        SpriteRenderer Piece(string name, Transform parent, Sprite sprite, Vector2 pos, int order)
        {
            var piece = Joint(name, parent, pos).gameObject.AddComponent<SpriteRenderer>();
            piece.sprite = sprite;
            piece.sharedMaterial = cutout;
            piece.sortingLayerID = baseRenderer.sortingLayerID;
            piece.sortingOrder = order;
            return piece;
        }
        public void Show(bool show, float phase, int frame, float swing, float windTime, float windAmp, float windLift)
        {
            root.gameObject.SetActive(show);
            baseRenderer.sharedMaterial = show ? cutout : defaultMaterial;
            if (!show) return;
            baseRenderer.SetPropertyBlock(null);
            baseRenderer.sprite = legs[frame];
            if (torsoRenderer)
            {
                torsoRenderer.GetPropertyBlock(torsoWindBlock);
                torsoWindBlock.SetVector(ScarfUvRectId, new Vector4(0f, 0f, 1f, 1f));
                torsoWindBlock.SetVector(ScarfRegionId, new Vector4(0.54f, 0.46f, 0.50f, 0.14f));
                torsoWindBlock.SetVector(WindParamsId, new Vector4(windTime, windLift, windAmp, 1f));
                torsoWindBlock.SetFloat(SoftAlphaId, 0f);
                torsoRenderer.SetPropertyBlock(torsoWindBlock);
            }
            float angle = phase * 2 * Mathf.PI;
            upperBody.localPosition = new Vector2(0, 2.13f + .035f * Mathf.Cos(2 * angle));
            for (int side = 0; side < 2; side++)
            {
                float a = angle + side * Mathf.PI;
                // Sleeve points left in the atlas. Rotate it down, with the elbow
                // leading and the wrist following through each change of direction.
                shoulders[side].localRotation = Quaternion.Euler(0,0,64 + swing*Mathf.Cos(a));
                elbows[side].localRotation = Quaternion.Euler(0,0,52 + 12*Mathf.Cos(a-.55f));
                wrists[side].localRotation = Quaternion.Euler(0,0,4*Mathf.Sin(a-.45f));
            }
        }
        public void Dispose() { foreach (var sprite in owned) Object.Destroy(sprite); if (root) Object.Destroy(root.gameObject); }
    }
}
