using UnityEngine;
namespace RooftopRunner
{
    public sealed class CityBackdrop : MonoBehaviour
    {
        public Camera view;
        public SunsetArt art;
        // Retained for compatibility with the original placeholder scene.
        public Sprite square, disc;
        [Range(0, 1)] public float distantParallax = 0.10f;
        [Range(0, 1)] public float nearParallax = 0.24f;
        Transform sky;
        void Start()
        {
            if (!art || !art.sky) { enabled = false; return; }
            sky = Shape("Painted sunset sky", art.sky, Color.white, -40);
            LateUpdate();
        }
        Transform Shape(string label, Sprite sprite, Color color, int order)
        {
            var go = new GameObject(label); go.transform.SetParent(transform);
            var renderer = go.AddComponent<SpriteRenderer>(); renderer.sprite = sprite;
            if (art.nightSkyMaterial) renderer.sharedMaterial = art.nightSkyMaterial;
            renderer.color = color; renderer.sortingOrder = order;
            return go.transform;
        }
        void LateUpdate()
        {
            if (!sky) return;
            float cover = Mathf.Max(view.orthographicSize * 2 / art.sky.bounds.size.y, view.orthographicSize * 2 * view.aspect / art.sky.bounds.size.x);
            sky.localScale = Vector3.one * cover;
            sky.position = new Vector3(view.transform.position.x, view.transform.position.y, 8);
        }
    }
}
