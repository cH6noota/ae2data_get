namespace TocaLife.Entities
{
    /// <summary>
    /// 2D の重なり順(sortingOrder)を一元管理。掴んだものを最前面に持ってくる時に使う。
    /// </summary>
    public static class SortingCounter
    {
        public const int Background = -1000;
        public const int Floor = -900;

        static int _top = 0;
        /// <summary>次に最前面に置くための order を払い出す。</summary>
        public static int NextTop() => ++_top;
    }
}
