using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// ユニーク・レクタングル タイプ5のオペレーションのクラスです。
    /// </summary>
    internal sealed class UniqueRectangleTypeFiveOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private UniqueRectangleTypeFiveOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "ユニーク・レクタングル タイプ5 (Unique Rectangle Type 5)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なユニーク・レクタングル タイプ5の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ5の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// ユニーク・レクタングル タイプ5が適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2, D3 が存在し、かつ
            // 3) R1, R2 と C1, C2 の合計四つの交点の何れのセルの数字の候補にも D1, D2 が含まれており、かつ
            // 4) R1, R2 と C1, C2 の合計四つの交点の何れのセルの数字の候補には D1, D2, D3 の何れか以外は含まれておらず、かつ
            // 5) R1, R2 と C1, C2 の合計四つの交点のセルのうち、数字の候補に D3 を含むセルが 2 個または 3 個だけ存在し (注1)、かつ
            // 6) 以下の条件のうちどちらかだけが成立する場合。
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // このような状況において、R1, R2 と C1, C2 の二つの交点のセルの何れにも D3 が入らないと仮定すると禁じ手パターンが成立してしまい複数解が存在してしまうので、R1, R2 と C1, C2 の二つの交点のセルの何れにかには D3 が入る。
            // したがって、R1, R2 の C1, C2 との合計四つの交点のうち数字の候補に D3 を含む全てのセルとハウスを共有する他のセルの数字の候補から D3 を排除できる。
            // ※ この論法は行と列を言い換えても成立する。
            // ※ 禁じ手パターンの詳細については以下の URL を参照。
            //    https://github.com/rougemeilland/Game.GameSolver/blob/main/Docs/About-Deadly-Pattern.txt
            // 注1) D3 を含むセルの数が 1 個の場合はユニーク・レクタングル タイプ1に帰結し、4 個の場合はそれらの全てのセルがハウスを共有することはできないのでこの論法が成立しない。
            //      また、2 個の場合でそれらのセルが同一行または同一列にある場合はユニーク・レクタングル タイプ2に帰結してしまうことに注意すること。

            // 禁じ手パターンの候補を列挙する。
            foreach (var (row1, row2, column3, column4, cell13, cell14, cell23, cell24) in ws.EnumerateUniqueRectanglePatterns(maxAdditionalCellNoteCount: 1))
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(cell13.cellNoteDigitBitSet.GetPopCount() == 2);
                System.Diagnostics.Debug.Assert(cell14.cellNoteDigitBitSet.GetPopCount() >= 2);
                System.Diagnostics.Debug.Assert(cell23.cellNoteDigitBitSet.GetPopCount() >= 2);
                System.Diagnostics.Debug.Assert(cell24.cellNoteDigitBitSet.GetPopCount() >= 2);
#endif
                // cell13 に追加数字はない。

                if (cell14.cellNoteDigitBitSet == cell23.cellNoteDigitBitSet && cell14.cellNoteDigitBitSet.GetPopCount() == 3)
                {
                    // cell14 と cell23 に追加数字が一つずつあり、その追加数字は同じである。

                    if (cell24.cellNoteDigitBitSet.GetPopCount() == 2)
                    {
                        // cell24 には追加数字はない。
                        // => cell14, cell23 の共通のハウスを排除対象とするユニーク・レクタングル タイプ5が成立している。

                        var rowHouseMask = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1) | SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                        var columnHouseMask = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3) | SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                        var rectangleCellIndexBitSet = rowHouseMask & columnHouseMask;
                        var excludableCellRegionBitMask =
                            SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell14.cellIndex)
                            & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell23.cellIndex)
                            & ~rectangleCellIndexBitSet;
                        var excludableDigit = (cell14.cellNoteDigitBitSet & ~cell13.cellNoteDigitBitSet).AsSingleCellDigit();
                        var excludableCellBitSet = ws.GetUndeterminedCellIndexBitSet(excludableDigit) & excludableCellRegionBitMask;
                        if (excludableCellBitSet != 0)
                        {
                            // 排除対象の数字の候補を持つセルが存在する。

                            var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell13.cellIndex));
                            var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell14.cellIndex));
                            var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell23.cellIndex));
                            var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell24.cellIndex));
                            yield return
                                GetOperationObject(
                                    cell13.cellNoteDigitBitSet,
                                    excludableDigit,
                                    rectangleCellIndexBitSet,
                                    cell14.cellIndex.ToCellIndexBitSet() | cell23.cellIndex.ToCellIndexBitSet(),
                                    rowHouseMask | columnHouseMask,
                                    (blockHouseMask13 & blockHouseMask14)
                                        | (blockHouseMask23 & blockHouseMask24)
                                        | (blockHouseMask13 & blockHouseMask23)
                                        | (blockHouseMask14 & blockHouseMask24),
                                    excludableCellRegionBitMask,
                                    excludableCellBitSet,
                                    (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                    (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                    (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                    (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
                        }
                    }
                    else if (cell24.cellNoteDigitBitSet == cell14.cellNoteDigitBitSet)
                    {
                        // cell24 に追加数字があり、その数字は cell14 および cell23 と同じである。
                        // => cell14, cell23, cell24 の共通のハウスを排除対象とするユニーク・レクタングル タイプ5が成立している。
                        //    ※ cell14, cell23, cell24 の共通のハウスが存在するかどうかはこの時点では不明。

                        var rowHouseMask = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1) | SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                        var columnHouseMask = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3) | SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                        var rectangleCellIndexBitSet = rowHouseMask & columnHouseMask;
                        var excludableCellRegionBitMask =
                            SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell14.cellIndex)
                            & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell23.cellIndex)
                            & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell24.cellIndex)
                            & ~rectangleCellIndexBitSet;
                        var excludableDigit = (cell14.cellNoteDigitBitSet & ~cell13.cellNoteDigitBitSet).AsSingleCellDigit();
                        var excludableCellBitSet = ws.GetUndeterminedCellIndexBitSet(excludableDigit) & excludableCellRegionBitMask;
                        if (excludableCellBitSet != 0)
                        {
                            // 排除対象の数字の候補を持つセルが存在する。

                            var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell13.cellIndex));
                            var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell14.cellIndex));
                            var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell23.cellIndex));
                            var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell24.cellIndex));
                            yield return
                                GetOperationObject(
                                    cell13.cellNoteDigitBitSet,
                                    excludableDigit,
                                    rectangleCellIndexBitSet,
                                    cell14.cellIndex.ToCellIndexBitSet() | cell23.cellIndex.ToCellIndexBitSet() | cell24.cellIndex.ToCellIndexBitSet(),
                                    rowHouseMask | columnHouseMask,
                                    (blockHouseMask13 & blockHouseMask14)
                                        | (blockHouseMask23 & blockHouseMask24)
                                        | (blockHouseMask13 & blockHouseMask23)
                                        | (blockHouseMask14 & blockHouseMask24),
                                    excludableCellRegionBitMask,
                                    excludableCellBitSet,
                                    (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                    (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                    (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                    (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
                        }
                    }
                    else
                    {
                        // ユニーク・レクタングル タイプ5は成立していない。
                    }
                }
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                SudokuBoardCellDigit additionalDigit,
                UInt128 rectangleCellIndexBitSet,
                UInt128 additionalDigitCellBitSet,
                UInt128 linkHouseMask,
                UInt128 blockHouseMask,
                UInt128 excludableRegionBitMask,
                UInt128 excludableCellBitSet,
                (string houseName, int order) baseLine1,
                (string houseName, int order) baseLine2,
                (string houseName, int order) coverLine1,
                (string houseName, int order) coverLine2)
            {
                return
                    new UniqueRectangleTypeFiveOperation(
                        excludableCellBitSet.EnumerateAsCellNotes(additionalDigit),
                        rectangleCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((linkHouseMask & ~rectangleCellIndexBitSet & ~excludableRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseMask & ~linkHouseMask & ~rectangleCellIndexBitSet & ~excludableRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4))
                            .Concat(excludableRegionBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        rectangleCellIndexBitSet
                            .EnumerateAsCellNoteEffects(rectangleDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)
                            .Concat(additionalDigitCellBitSet.EnumerateAsCellNoteEffects(additionalDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType2)),
                        GetDescriptionBuilder(
                            rectangleDigitBitSet,
                            additionalDigit,
                            additionalDigitCellBitSet,
                            baseLine1,
                            baseLine2,
                            coverLine1,
                            coverLine2));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                    SudokuBoardCellDigit additionalDigit,
                    UInt128 additionalDigitCellBitSet,
                    (string houseName, int order) baseLine1,
                    (string houseName, int order) baseLine2,
                    (string houseName, int order) coverLine1,
                    (string houseName, int order) coverLine2)
                {
                    return
                        () =>
                        {
                            var rectangleDigitsText = string.Join(", ", rectangleDigitBitSet.EnumerateAsCellDigitTexts());
                            var additionalDigitText = additionalDigit.ToCellDigitText();
                            var bothDigitsText = string.Join(", ", (rectangleDigitBitSet | additionalDigit.ToCellDigitBitSet()).EnumerateAsCellDigitTexts());
                            var additionalDigitCellPositionsText = string.Join(", ", additionalDigitCellBitSet.EnumerateAsCellPositionTexts());
                            var baseLineHouseNamesText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<(string houseName, int order)>()
                                    .Append(baseLine1)
                                    .Append(baseLine2)
                                    .OrderBy(item => item.order)
                                    .Select(item => item.houseName));
                            var coverLineHouseNamesText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<(string houseName, int order)>()
                                    .Append(coverLine1)
                                    .Append(coverLine2)
                                    .OrderBy(item => item.order)
                                    .Select(item => item.houseName));
                            return
                                $"これは、解が一つしかない数独の盤面でのみ利用できる手法です。\n" +
                                $"\n" +
                                $"以下の条件が成立しているので、ユニーク・レクタングル タイプ5が成立しています。\n" +
                                $"1) {baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点の四つのマスのうち {additionalDigitCellPositionsText} のマスの数字の候補は {bothDigitsText} の組でそれ以外のマスの数字の候補は {rectangleDigitsText} の組であり、かつ\n" +
                                $"2) {baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっている。\n" +
                                $"\n" +
                                $"ここで、「{additionalDigitCellPositionsText} の何れのマスの数字も {additionalDigitText} ではない」という仮定をしてみます。\n" +
                                $"すると、{baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点にある四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                                $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                                $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                $"「{additionalDigitCellPositionsText} の何れのマスの数字も {additionalDigitText} ではない」という仮定が誤っていることになります。\n" +
                                $"\n" +
                                $"このことから、" +
                                $"{additionalDigitCellPositionsText} の何れかのマスには必ず {additionalDigitText} が入るので、" +
                                $"{additionalDigitCellPositionsText} の全てのマスとハウスを共有する他のマスには {additionalDigitText} は入り得ません。\n" +
                                $"したがって、" +
                                $"{additionalDigitCellPositionsText} の全てのマスとハウスを共有する他のマスの数字の候補から {additionalDigitText} を排除します。";
                        };
                }
            }
        }
    }
}
