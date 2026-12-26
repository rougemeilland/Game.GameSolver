namespace Game.SudokuSolver
{
    /// <summary>
    /// セルの背景効果を示す列挙体です。
    /// </summary>
    /// <remarks>
    /// 同じセルに異なる <see cref="SudokuBoardCellBackgroundEffect"/> 値が指定されている場合、値が大きい方が優先して適用されます。
    /// </remarks>
    public enum SudokuBoardCellBackgroundEffect
    {
        /// <summary>
        /// 強調されていない背景効果です。
        /// </summary>
        Normal = 0,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ2とタイプ3の点滅)
        /// </summary>
        PositivelyHighlightedBlinkingType2AndType3,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ1とタイプ2の点滅)
        /// </summary>
        PositivelyHighlightedBlinkingType1AndType2,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ8)
        /// </summary>
        PositivelyHighlightedType8,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ7)
        /// </summary>
        PositivelyHighlightedType7,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ6)
        /// </summary>
        PositivelyHighlightedType6,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ5)
        /// </summary>
        PositivelyHighlightedType5,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ4)
        /// </summary>
        PositivelyHighlightedType4,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ3)
        /// </summary>
        PositivelyHighlightedType3,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ2)
        /// </summary>
        PositivelyHighlightedType2,

        /// <summary>
        /// 肯定的に強調されている背景効果です。(タイプ1)
        /// </summary>
        PositivelyHighlightedType1,

        /// <summary>
        /// 否定的に強調されている背景効果です。
        /// </summary>
        NegativelyHighlighted,

        /// <summary>
        /// 肯定的に強調されている背景効果です。
        /// </summary>
        PrimaryPositivelyHighlighted = PositivelyHighlightedType1,

        /// <summary>
        /// 主に強リンクであることを強調する背景効果です。
        /// </summary>
        StrongLinked = PositivelyHighlightedType2,

        /// <summary>
        /// 主に弱リンクであることを強調する背景効果です。
        /// </summary>
        WeakLinked1 = PositivelyHighlightedType3,

        /// <summary>
        /// 主に弱リンクであることを強調する背景効果です。
        /// </summary>
        WeakLinked2 = PositivelyHighlightedType4,

        /// <summary>
        /// 主にカラーリングにおいて <see cref="PaintedTypeB"/> の対となる背景効果です。
        /// </summary>
        PaintedTypeA = PositivelyHighlightedType5,

        /// <summary>
        /// 主にカラーリングにおいて <see cref="PaintedTypeA"/> の対となる背景効果です。
        /// </summary>
        PaintedTypeB = PositivelyHighlightedType6,

        /// <summary>
        /// 主にカラーリングにおいて <see cref="PaintedTypeD"/> の対となる背景効果です。
        /// </summary>
        PaintedTypeC = PositivelyHighlightedType7,

        /// <summary>
        /// 主にカラーリングにおいて <see cref="PaintedTypeC"/> の対となる背景効果です。
        /// </summary>
        PaintedTypeD = PositivelyHighlightedType8,
    }
}
