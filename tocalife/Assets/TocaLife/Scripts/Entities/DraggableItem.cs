using TocaLife.Content;
using UnityEngine;

namespace TocaLife.Entities
{
    /// <summary>
    /// ドラッグで動かせるアイテム。掴む・運ぶ・離す・最前面化を担う。
    /// キャラの手に持たれている間は自走ドラッグを止め、キャラに追従する。
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class DraggableItem : MonoBehaviour, IDraggable
    {
        public string DefKey { get; private set; }
        public ItemCategory Category { get; private set; }
        public bool Holdable { get; private set; }

        public SpriteRenderer Renderer { get; private set; }
        public Character HeldBy { get; private set; }

        void Awake()
        {
            Renderer = GetComponent<SpriteRenderer>();
        }

        public void Init(ItemDefinition def, Sprite sprite)
        {
            DefKey = def.key;
            Category = def.category;
            Holdable = def.holdable;
            Renderer.sprite = sprite;

            var col = GetComponent<BoxCollider2D>();
            col.size = sprite.bounds.size;
            BringToFront();
        }

        public Transform Transform => transform;
        public bool CanBeDragged => true; // 持たれていても取り外して動かせる

        public void OnGrabBegin()
        {
            // 手から取り外す
            if (HeldBy != null)
            {
                HeldBy.ReleaseHeld(this);
                HeldBy = null;
            }
            BringToFront();
        }

        public void OnDrag(Vector3 worldPos)
        {
            transform.position = new Vector3(worldPos.x, worldPos.y, 0f);
        }

        public void OnGrabEnd() { }

        public void BringToFront()
        {
            Renderer.sortingOrder = SortingCounter.NextTop();
        }

        public void AttachToHand(Character c, Transform hand)
        {
            HeldBy = c;
            transform.SetParent(hand, worldPositionStays: false);
            transform.localPosition = Vector3.zero;
            Renderer.sortingOrder = SortingCounter.NextTop();
        }

        public void DetachFromHand()
        {
            HeldBy = null;
            transform.SetParent(null, worldPositionStays: true);
        }
    }
}
