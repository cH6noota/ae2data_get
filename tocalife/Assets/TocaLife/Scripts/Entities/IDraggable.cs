using UnityEngine;

namespace TocaLife.Entities
{
    /// <summary>ドラッグ操作の対象になれるものの共通インターフェイス。</summary>
    public interface IDraggable
    {
        Transform Transform { get; }
        bool CanBeDragged { get; }
        void OnGrabBegin();
        void OnDrag(Vector3 worldPos);
        void OnGrabEnd();
    }
}
