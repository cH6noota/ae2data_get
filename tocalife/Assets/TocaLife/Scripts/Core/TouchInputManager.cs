using System;
using TocaLife.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TocaLife.Core
{
    /// <summary>
    /// タップ/ドラッグ入力を拾い、最前面の IDraggable を掴んで動かす。
    /// マウス(エディタ)とタッチ(実機)の両対応。UI 上のタップは無視する。
    /// </summary>
    public class TouchInputManager : MonoBehaviour
    {
        public Camera Cam;

        /// <summary>アイテムを離した瞬間に通知（相互作用解決に使う）。</summary>
        public event Action<DraggableItem> ItemDropped;

        IDraggable _dragging;
        readonly Collider2D[] _hits = new Collider2D[16];

        void Update()
        {
            if (!TryGetPointer(out var screenPos, out var phase)) return;
            if (Cam == null) return;

            var world = Cam.ScreenToWorldPoint(screenPos);
            world.z = 0f;

            switch (phase)
            {
                case PointerPhase.Down:
                    if (IsPointerOverUI(screenPos)) return;
                    _dragging = PickTopmost(world);
                    if (_dragging != null && _dragging.CanBeDragged) _dragging.OnGrabBegin();
                    break;

                case PointerPhase.Move:
                    _dragging?.OnDrag(world);
                    break;

                case PointerPhase.Up:
                    if (_dragging != null)
                    {
                        _dragging.OnGrabEnd();
                        if (_dragging is DraggableItem item) ItemDropped?.Invoke(item);
                        _dragging = null;
                    }
                    break;
            }
        }

        enum PointerPhase { None, Down, Move, Up }

        bool TryGetPointer(out Vector2 pos, out PointerPhase phase)
        {
            pos = default; phase = PointerPhase.None;

            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                pos = t.position;
                phase = t.phase switch
                {
                    TouchPhase.Began => PointerPhase.Down,
                    TouchPhase.Moved => PointerPhase.Move,
                    TouchPhase.Stationary => PointerPhase.Move,
                    TouchPhase.Ended => PointerPhase.Up,
                    TouchPhase.Canceled => PointerPhase.Up,
                    _ => PointerPhase.None
                };
                return phase != PointerPhase.None;
            }

            // マウス（エディタ/デスクトップ確認用）
            if (Input.GetMouseButtonDown(0)) { pos = Input.mousePosition; phase = PointerPhase.Down; return true; }
            if (Input.GetMouseButton(0))     { pos = Input.mousePosition; phase = PointerPhase.Move; return true; }
            if (Input.GetMouseButtonUp(0))   { pos = Input.mousePosition; phase = PointerPhase.Up;   return true; }
            return false;
        }

        IDraggable PickTopmost(Vector3 world)
        {
            int n = Physics2D.OverlapPointNonAlloc(world, _hits);
            IDraggable best = null;
            int bestOrder = int.MinValue;
            for (int i = 0; i < n; i++)
            {
                var d = _hits[i].GetComponent<IDraggable>();
                if (d == null || !d.CanBeDragged) continue;
                var sr = _hits[i].GetComponent<SpriteRenderer>();
                int order = sr != null ? sr.sortingOrder : 0;
                if (order > bestOrder) { bestOrder = order; best = d; }
            }
            return best;
        }

        static bool IsPointerOverUI(Vector2 screenPos)
        {
            if (EventSystem.current == null) return false;
            if (Input.touchCount > 0)
                return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
