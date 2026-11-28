using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.HardClass
{
    /// <summary>
    /// ユニーク・レクタングル タイプ2のオペレーションのクラスです。
    /// </summary>
    internal sealed class UniqueRectangleTypeTwoOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private UniqueRectangleTypeTwoOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "ユニーク・レクタングル タイプ2 (Unique Rectangle Type 2)",
                  SudokuBoardDifficultyLevel.Hard,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なユニーク・レクタングル タイプ2の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ2の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// ユニーク・レクタングル タイプ2が適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2, D3 が存在し、かつ
            // 3) R1, R2 と C1, C2 の合計四つの交点のセルの数字の候補には D1, D2 が含まれており、かつ
            // 4) R1 と C1, C2 の合計二つの交点のセルの数字の候補は D1, D2, D3 のみであり、かつ
            // 5) R2 と C1, C2 の合計二つの交点のセルの数字の候補は D1, D2 のみであり、かつ
            // 6) 以下の条件のうちどちらかだけが成立する場合。
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // このような状況において、R1 と C1, C2 の二つの交点のセルの何れにも D3 が入らないと仮定すると禁じ手パターンが成立してしまい複数解が存在してしまうので、R1 と C1, C2 の二つの交点のセルの何れにかには D3 が入る。
            // したがって、R1 の C1, C2 との二つの交点とハウスを共有する他のセルの数字の候補から D3 を排除できる。
            // ※ この論法は行と列を言い換えても成立する。
            // ※ 禁じ手パターンの詳細については以下の URL を参照。
            //    https://github.com/rougemeilland/Game.GameSolver/blob/main/Docs/About-Deadly-Pattern.txt

            // 禁じ手パターンの候補を列挙する。
            foreach (var (row1, row2, column3, column4, cell13, cell14, cell23, cell24) in ws.EnumerateUniqueRectanglePatterns(maxAdditionalCellNoteCount: 1))
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(cell13.cellNoteDigitBitSet.GetPopCount() == 2);
                System.Diagnostics.Debug.Assert(cell14.cellNoteDigitBitSet.GetPopCount() >= 2);
                System.Diagnostics.Debug.Assert(cell23.cellNoteDigitBitSet.GetPopCount() >= 2);
                System.Diagnostics.Debug.Assert(cell24.cellNoteDigitBitSet.GetPopCount() >= 2);
#endif
                if (cell14.cellNoteDigitBitSet.GetPopCount() == 2)
                {
                    // Row1 の Column3, Column4 との交点のセルの数字の候補には追加の数字はない。

                    if (cell23.cellNoteDigitBitSet == cell24.cellNoteDigitBitSet && cell23.cellNoteDigitBitSet.GetPopCount() == 3)
                    {
                        // Row2 の Column3, Column4 との交点のセルの数字の候補は同じであり、その個数は 3 である。
                        // => ユニーク・レクタングル タイプ2 が成立している。

                        var excludableDigitBitSet = cell23.cellNoteDigitBitSet & ~cell13.cellNoteDigitBitSet;
#if DEBUG
                        System.Diagnostics.Debug.Assert(excludableDigitBitSet.IsSingleBit());
#endif
                        var excludableDigit = excludableDigitBitSet.AsSingleCellDigit();
                        var rowHouseBitMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                        var rowHouseBitMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                        var columnHouseBitMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                        var columnHouseBitMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                        var excludableRegionBitMask =
                            SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell23.cellIndex)
                            & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell24.cellIndex)
                            & ~cell23.cellIndex.ToCellIndexBitSet()
                            & ~cell24.cellIndex.ToCellIndexBitSet();
                        var excludableCellBitSet = ws.GetUndeterminedCellIndexBitSet(excludableDigit) & excludableRegionBitMask;
                        if (excludableCellBitSet != 0)
                        {
                            // 排除対象の数字の候補が存在する。

                            var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell13.cellIndex));
                            var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell14.cellIndex));
                            var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell23.cellIndex));
                            var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell24.cellIndex));
                            var rowHouseBitMask = rowHouseBitMask1 | rowHouseBitMask2;
                            var columnHouseBitMask = columnHouseBitMask3 | columnHouseBitMask4;
                            yield return
                                MatchPatternByLayout(
                                    cell13.cellNoteDigitBitSet,
                                    excludableDigit,
                                    rowHouseBitMask & columnHouseBitMask,
                                    rowHouseBitMask2,
                                    rowHouseBitMask | columnHouseBitMask,
                                    (blockHouseMask13 & blockHouseMask14)
                                        | (blockHouseMask23 & blockHouseMask24)
                                        | (blockHouseMask13 & blockHouseMask23)
                                        | (blockHouseMask14 & blockHouseMask24),
                                    excludableRegionBitMask,
                                    excludableCellBitSet,
                                    (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                    (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                    (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                    (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
                        }
                    }
                }
                else if (cell23.cellNoteDigitBitSet.GetPopCount() == 2)
                {
                    // Column3 の Row1, Row2 との交点のセルの数字の候補には追加の数字はない。

                    if (cell14.cellNoteDigitBitSet == cell24.cellNoteDigitBitSet && cell14.cellNoteDigitBitSet.GetPopCount() == 3)
                    {
                        // Column4 の Row1, Row2 との交点のセルの数字の候補は同じであり、その個数は 3 である。
                        // => ユニーク・レクタングル タイプ2 が成立している。

                        var excludableDigitBitSet = cell14.cellNoteDigitBitSet & ~cell13.cellNoteDigitBitSet;
#if DEBUG
                        System.Diagnostics.Debug.Assert(excludableDigitBitSet.IsSingleBit());
#endif
                        var excludableDigit = excludableDigitBitSet.AsSingleCellDigit();
                        var rowHouseBitMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                        var rowHouseBitMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                        var columnHouseBitMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                        var columnHouseBitMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                        var excludableRegionBitMask =
                            SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell14.cellIndex)
                            & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell24.cellIndex)
                            & ~cell14.cellIndex.ToCellIndexBitSet()
                            & ~cell24.cellIndex.ToCellIndexBitSet();
                        var excludableCellBitSet = ws.GetUndeterminedCellIndexBitSet(excludableDigit) & excludableRegionBitMask;
                        if (excludableCellBitSet != 0)
                        {
                            // 排除対象の数字の候補が存在する。

                            var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell13.cellIndex));
                            var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell14.cellIndex));
                            var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell23.cellIndex));
                            var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell24.cellIndex));
                            var rowHouseBitMask = rowHouseBitMask1 | rowHouseBitMask2;
                            var columnHouseBitMask = columnHouseBitMask3 | columnHouseBitMask4;
                            yield return
                                MatchPatternByLayout(
                                    cell13.cellNoteDigitBitSet,
                                    excludableDigit,
                                    rowHouseBitMask & columnHouseBitMask,
                                    columnHouseBitMask4,
                                    rowHouseBitMask | columnHouseBitMask,
                                    (blockHouseMask13 & blockHouseMask14)
                                        | (blockHouseMask23 & blockHouseMask24)
                                        | (blockHouseMask13 & blockHouseMask23)
                                        | (blockHouseMask14 & blockHouseMask24),
                                    excludableRegionBitMask,
                                    excludableCellBitSet,
                                    (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                    (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                    (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                    (row2.ToHouseName(), row2 - SudokuBoardCellRow.One));
                        }
                    }
                }
                else
                {
                    // ユニーク・レクタングル タイプ2は成立していない。
                }
            }

            static SudokuBoardOperation MatchPatternByLayout(
                SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                SudokuBoardCellDigit excludableDigit,
                UInt128 rectangleCellIndexBitSet,
                UInt128 baseLineHouseBitMask,
                UInt128 linkHouseMask,
                UInt128 blockHouseMask,
                UInt128 excludableRegionBitMask,
                UInt128 excludableCellBitSet,
                (string houseName, int order) baseLine,
                (string houseName, int order) parallelLineToBaseline,
                (string houseName, int order) coverLine1,
                (string houseName, int order) coverLine2)
            {
                return
                    new UniqueRectangleTypeTwoOperation(
                        excludableCellBitSet.EnumerateAsCellNotes(excludableDigit),
                        rectangleCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((linkHouseMask & ~rectangleCellIndexBitSet & ~excludableRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseMask & ~linkHouseMask & ~rectangleCellIndexBitSet & ~excludableRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4))
                            .Concat(excludableRegionBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        rectangleCellIndexBitSet
                            .EnumerateAsCellIndexes()
                            .SelectMany(cellIndex => rectangleDigitBitSet.EnumerateAsCellDigits(), (cellIndex, cellNoteDigit) => (new SudokuBoardCellPositionDigit(cellIndex, cellNoteDigit), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Concat((rectangleCellIndexBitSet & baseLineHouseBitMask).EnumerateAsCellNoteEffects(excludableDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType2)),
                        GetDescriptionBuilder(
                            rectangleDigitBitSet,
                            excludableDigit,
                            rectangleCellIndexBitSet,
                            baseLineHouseBitMask,
                            baseLine,
                            parallelLineToBaseline,
                            coverLine1,
                            coverLine2));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                    SudokuBoardCellDigit excludableDigit,
                    UInt128 rectangleCellIndexBitSet,
                    UInt128 baseLineHouseBitMask,
                    (string houseName, int order) baseLine,
                    (string houseName, int order) parallelLineToBaseline,
                    (string houseName, int order) coverLine1,
                    (string houseName, int order) coverLine2)
                {
                    return
                        () =>
                        {
                            var rectangleDigitsText = string.Join(", ", rectangleDigitBitSet.EnumerateAsCellDigitTexts());
                            var rectangleCellPositionsText = string.Join(", ", rectangleCellIndexBitSet.EnumerateAsCellPositionTexts());
                            var excludableDigitText = excludableDigit.ToCellDigitText();
                            var baseLineCornerCellPositionsText = string.Join(", ", (rectangleCellIndexBitSet & baseLineHouseBitMask).EnumerateAsCellPositionTexts());
                            var baseLineHouseNamesText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<(string houseName, int order)>()
                                    .Append(baseLine)
                                    .Append(parallelLineToBaseline)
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
                                $"以下の条件が成立しているので、ユニーク・レクタングル タイプ2が成立しています。\n" +
                                $"1) {parallelLineToBaseline.houseName} で {coverLineHouseNamesText} との交差点の二つのマスの数字の候補は {rectangleDigitsText} のみで、かつ\n" +
                                $"2) {baseLine.houseName} で {coverLineHouseNamesText} との交差点 ({baseLineCornerCellPositionsText}) の二つのマスの数字の候補は {rectangleDigitsText} に加えて {excludableDigitText} のみで、かつ\n" +
                                $"3) {baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっている。\n" +
                                $"\n" +
                                $"ここで、「{baseLineCornerCellPositionsText}の何れのマスの数字も {excludableDigitText} ではない」という仮定をしてみます。\n" +
                                $"すると、{baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点にある四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                                $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                                $"解が一つしかない数独の盤面ではこの状況はあり得ないので、" +
                                $"「{baseLineCornerCellPositionsText}の何れのマスの数字も {excludableDigitText} ではない」という仮定が誤っていることになります。\n" +
                                $"\n" +
                                $"したがって、{baseLineCornerCellPositionsText}の何れかのマスには {excludableDigitText} が入るので、" +
                                $"{baseLineCornerCellPositionsText} とハウスを共有する他のマスの数字の候補から {excludableDigitText} を排除します。";
                        };
                }
            }
        }
    }
}
