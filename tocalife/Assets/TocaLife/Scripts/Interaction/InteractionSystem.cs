using TocaLife.Content;
using TocaLife.Entities;
using UnityEngine;

namespace TocaLife.Interaction
{
    public enum InteractionResult { None, Held, Consumed, Played }

    /// <summary>
    /// 「アイテムを離した位置に何があるか」で反応を解決する。
    /// 現状はカテゴリ基準のルール。将来 InteractionRule テーブル(ScriptableObject)へ差し替え可能。
    /// </summary>
    public static class InteractionSystem
    {
        static readonly Collider2D[] _hits = new Collider2D[8];

        /// <summary>アイテムをドロップした時の相互作用を解決する。</summary>
        public static InteractionResult ResolveDrop(DraggableItem item)
        {
            var character = FindCharacterUnder(item);
            if (character == null) return InteractionResult.None;

            switch (item.Category)
            {
                case ItemCategory.Food:
                case ItemCategory.Drink:
                    character.PlayConsume();
                    return InteractionResult.Consumed;

                case ItemCategory.Toy:
                    character.PlayNod();
                    // おもちゃは持たせる（消費しない）
                    if (item.Holdable && character.CanHold) character.Hold(item);
                    return InteractionResult.Played;

                default:
                    if (item.Holdable && character.CanHold)
                    {
                        character.Hold(item);
                        return InteractionResult.Held;
                    }
                    return InteractionResult.None;
            }
        }

        static Character FindCharacterUnder(DraggableItem item)
        {
            var p = (Vector2)item.transform.position;
            int n = Physics2D.OverlapPointNonAlloc(p, _hits);
            Character best = null;
            int bestOrder = int.MinValue;
            for (int i = 0; i < n; i++)
            {
                var ch = _hits[i].GetComponent<Character>();
                if (ch == null) continue;
                // 一番手前のキャラを対象に
                int order = ch.Renderer.sortingOrder;
                if (order > bestOrder) { bestOrder = order; best = ch; }
            }
            return best;
        }
    }
}
