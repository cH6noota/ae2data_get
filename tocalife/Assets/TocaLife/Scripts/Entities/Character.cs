using System.Collections;
using TocaLife.Content;
using UnityEngine;

namespace TocaLife.Entities
{
    /// <summary>
    /// キャラクター。ドラッグで移動でき、手にアイテムを1つ保持できる。
    /// 食べる/遊ぶなどの反応は素材なしでも見えるよう簡易トゥイーンで表現する。
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class Character : MonoBehaviour, IDraggable
    {
        public string DefKey { get; private set; }
        public SpriteRenderer Renderer { get; private set; }
        public DraggableItem HeldItem { get; private set; }

        Transform _handAnchor;
        Coroutine _reaction;
        Vector3 _baseScale;

        void Awake()
        {
            Renderer = GetComponent<SpriteRenderer>();
            _baseScale = Vector3.one;
        }

        public void Init(CharacterDefinition def, Sprite sprite)
        {
            DefKey = def.key;
            Renderer.sprite = sprite;

            var col = GetComponent<BoxCollider2D>();
            col.size = sprite.bounds.size;

            // 手のアンカー（胴の右側あたり）
            var hand = new GameObject("HandAnchor").transform;
            hand.SetParent(transform, false);
            hand.localPosition = new Vector3(sprite.bounds.extents.x * 0.7f, -sprite.bounds.extents.y * 0.1f, 0f);
            _handAnchor = hand;

            Renderer.sortingOrder = SortingCounter.NextTop();
        }

        // --- IDraggable ---
        public Transform Transform => transform;
        public bool CanBeDragged => true;
        public void OnGrabBegin() => Renderer.sortingOrder = SortingCounter.NextTop();
        public void OnDrag(Vector3 worldPos) => transform.position = new Vector3(worldPos.x, worldPos.y, 0f);
        public void OnGrabEnd() { }

        // --- 保持 ---
        public bool CanHold => HeldItem == null;

        public void Hold(DraggableItem item)
        {
            if (HeldItem != null) ReleaseHeld(HeldItem);
            HeldItem = item;
            item.AttachToHand(this, _handAnchor);
            PlayNod();
        }

        public void ReleaseHeld(DraggableItem item)
        {
            if (HeldItem == item)
            {
                HeldItem = null;
                item.DetachFromHand();
            }
        }

        // --- 反応 ---
        public void PlayConsume()
        {
            if (_reaction != null) StopCoroutine(_reaction);
            _reaction = StartCoroutine(ConsumeRoutine());
        }

        public void PlayNod()
        {
            if (_reaction != null) StopCoroutine(_reaction);
            _reaction = StartCoroutine(NodRoutine());
        }

        IEnumerator ConsumeRoutine()
        {
            // もぐもぐ：横に小さく揺れる
            float t = 0f;
            while (t < 0.6f)
            {
                t += Time.deltaTime;
                float s = 1f + Mathf.Sin(t * 40f) * 0.06f;
                transform.localScale = new Vector3(_baseScale.x * s, _baseScale.y * (2f - s), _baseScale.z);
                yield return null;
            }
            transform.localScale = _baseScale;
            _reaction = null;
        }

        IEnumerator NodRoutine()
        {
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                float s = 1f + Mathf.Sin(t / 0.3f * Mathf.PI) * 0.12f;
                transform.localScale = _baseScale * s;
                yield return null;
            }
            transform.localScale = _baseScale;
            _reaction = null;
        }
    }
}
