using UnityEngine;

namespace RooftopRunner
{
    public sealed class CoinPickup : MonoBehaviour
    {
        GameController game;

        public static void Spawn(GameController game, Transform roof, Vector2 position, Sprite sprite)
        {
            var coin = new GameObject("Sunset coin");
            // Keep world scale when attaching to the stretched rooftop collider.
            coin.transform.position = position;
            coin.transform.SetParent(roof, true);

            var renderer = coin.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = 7;

            var trigger = coin.AddComponent<CircleCollider2D>();
            trigger.radius = .34f;
            trigger.isTrigger = true;
            coin.AddComponent<CoinPickup>().game = game;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var body = other.attachedRigidbody;
            if (!gameObject.activeSelf || !body || body.gameObject != game.runner.gameObject)
                return;

            if (game.TryCollectCoin())
                gameObject.SetActive(false);
        }
    }
}
