using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// W-Wingのオペレーションのクラスです。
    /// </summary>
    internal sealed class WWingOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private WWingOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "W-Wing",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なW-Wingの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// W-Wingの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// W-Wingが適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある三つのセル P1, P2, Pw1, Pw2 と 三つの数字 Da, Db に対して、
            // 1) Pw1 の数字の候補は Da, Db のみであり、かつ
            // 2) Pw2 の数字の候補は Da, Db のみであり、かつ
            // 3) あるハウス Hs において、数字の候補に Da が存在するセルは P1, P2 の二つのみであり、かつ
            // 4) あるハウス H1 において、P1, Pw1 の二つのセルが存在し、かつ
            // 5) あるハウス H2 において、P2, Pw2 の二つのセルが存在する場合。
            // => Hs において、Da の数字が入るセルが P1, P2 のどちらかの場合分けをする。
            //   a) P1 に Da が入る場合
            //     H1 において、Pw1 の数字は Da ではあり得ないため、Pw1 の数字は Db である。
            //   b) P2 に Da が入る場合
            //     H2 において、Pw2 の数字は Da ではあり得ないため、Pw2 の数字は Db である。
            //   つまり、Pw1 と Pw2 のどちらかには Db が入る。
            //   したがって、Pw1 と Pw2 がハウスを共有する他のマスには Db が入り得ないので、それらのマスの数字の候補から Db を排除出来る。

            foreach (var (strongLinkHouseName, strongLinkCellIndexBitMask, cellDigitA, strongLinkCellIndex1, strongLinkCellIndex2) in EnumerateStringLinks(ws))
            {
                for (var scanningWingCellIndexBitSet1 = ws.GetUndeterminedCellIndexBitSet(cellDigitA) & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(strongLinkCellIndex1) & ~strongLinkCellIndex1.ToCellIndexBitSet() & ~strongLinkCellIndex2.ToCellIndexBitSet(); scanningWingCellIndexBitSet1 != 0;)
                {
                    var wingCellIndex1 = scanningWingCellIndexBitSet1.GetOneCellIndex();
                    var wingCellNoteDigitBitSet1 = ws.GetCellNoteDigitBitSet(wingCellIndex1);
                    if (wingCellNoteDigitBitSet1.GetPopCount() == 2)
                    {
                        var cellDigitB = (wingCellNoteDigitBitSet1 & ~cellDigitA.ToCellDigitBitSet()).AsSingleCellDigit();
                        for (var scanningWingCellIndexBitSet2 = ws.GetUndeterminedCellIndexBitSet(cellDigitA) & ws.GetUndeterminedCellIndexBitSet(cellDigitB) & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(strongLinkCellIndex2) & ~strongLinkCellIndex1.ToCellIndexBitSet() & ~strongLinkCellIndex2.ToCellIndexBitSet() & ~wingCellIndex1.ToCellIndexBitSet(); scanningWingCellIndexBitSet2 != 0;)
                        {
                            var wingCellIndex2 = scanningWingCellIndexBitSet2.GetOneCellIndex();
                            if (ws.GetCellNoteDigitBitSet(wingCellIndex2) == wingCellNoteDigitBitSet1)
                            {
                                // W-Wing が成立している。

                                var excludableCellRegionBitMask =
                                    SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(wingCellIndex1)
                                    & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(wingCellIndex2)
                                    & ~strongLinkCellIndex1.ToCellIndexBitSet()
                                    & ~strongLinkCellIndex2.ToCellIndexBitSet()
                                    & ~wingCellIndex1.ToCellIndexBitSet()
                                    & ~wingCellIndex2.ToCellIndexBitSet();
                                var excludableCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(cellDigitB) & excludableCellRegionBitMask;
                                if (excludableCellIndexBitSet != 0)
                                {
                                    // 排除対象の数字の候補が存在する。

                                    yield return
                                        GetOperationObject(
                                            cellDigitA,
                                            cellDigitB,
                                            strongLinkCellIndex1,
                                            strongLinkCellIndex2,
                                            wingCellIndex1,
                                            wingCellIndex2,
                                            (strongLinkHouseName, strongLinkCellIndexBitMask),
                                            GetCommonHouse(strongLinkCellIndex1, wingCellIndex1),
                                            GetCommonHouse(strongLinkCellIndex2, wingCellIndex2),
                                            excludableCellRegionBitMask,
                                            excludableCellIndexBitSet);
                                }
                            }

                            scanningWingCellIndexBitSet2 &= ~wingCellIndex2.ToCellIndexBitSet();
                        }
                    }

                    scanningWingCellIndexBitSet1 &= ~wingCellIndex1.ToCellIndexBitSet();
                }
            }

            static IEnumerable<(string strongLinkHouseName, UInt128 strongLinkCellIndexBitMask, SudokuBoardCellDigit cellDigit, SudokuBoardCellIndex strongLinkCellIndex1, SudokuBoardCellIndex strongLinkCellIndex2)> EnumerateStringLinks(SudokuBoardWorkspace ws)
            {
                for (var cellDigit = SudokuBoardCellDigit.MinValue; cellDigit <= SudokuBoardCellDigit.MaxValue; ++cellDigit)
                {
                    var cellIndexBitSetByDigit = ws.GetUndeterminedCellIndexBitSet(cellDigit);

                    for (var row = SudokuBoardCellRow.MinValue; row <= SudokuBoardCellRow.MaxValue; ++row)
                    {
                        var rowHouseBitMask = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row);
                        var strongLinkCellIndexBitSet = cellIndexBitSetByDigit & rowHouseBitMask;
                        if (strongLinkCellIndexBitSet.GetPopCount() == 2)
                        {
                            var (cellIndex1, cellIndex2) = strongLinkCellIndexBitSet.SplitAsPairCellIndexes();
                            yield return (row.ToHouseName(), rowHouseBitMask, cellDigit, cellIndex1, cellIndex2);
                        }
                    }

                    for (var column = SudokuBoardCellColumn.MinValue; column <= SudokuBoardCellColumn.MaxValue; ++column)
                    {
                        var columnHouseBitMask = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column);
                        var strongLinkCellIndexBitSet = cellIndexBitSetByDigit & columnHouseBitMask;
                        if (strongLinkCellIndexBitSet.GetPopCount() == 2)
                        {
                            var (cellIndex1, cellIndex2) = strongLinkCellIndexBitSet.SplitAsPairCellIndexes();
                            yield return (column.ToHouseName(), columnHouseBitMask, cellDigit, cellIndex1, cellIndex2);
                        }
                    }

                    for (var block = SudokuBoardCellBlock.MinValue; block <= SudokuBoardCellBlock.MaxValue; ++block)
                    {
                        var blockHouseBitMask = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block);
                        var strongLinkCellIndexBitSet = cellIndexBitSetByDigit & blockHouseBitMask;
                        if (strongLinkCellIndexBitSet.GetPopCount() == 2)
                        {
                            var (cellIndex1, cellIndex2) = strongLinkCellIndexBitSet.SplitAsPairCellIndexes();
                            yield return (block.ToHouseName(), blockHouseBitMask, cellDigit, cellIndex1, cellIndex2);
                        }
                    }
                }
            }

            static (string commonHouseName, UInt128 commonHouseBitMask) GetCommonHouse(SudokuBoardCellIndex cellIndex1, SudokuBoardCellIndex cellIndex2)
            {
                var (column1, row1, block1) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex1);
                var (column2, row2, block2) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex2);
                if (row1 == row2)
                    return (row1.ToHouseName(), SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1));
                else if (column1 == column2)
                    return (column1.ToHouseName(), SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column1));
                else if (block1 == block2)
                    return (block1.ToHouseName(), SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block1));
                else
                    throw new ApplicationException();
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigit cellNoteDigitA,
                SudokuBoardCellDigit cellNoteDigitB,
                SudokuBoardCellIndex strongLinkCellIndex1,
                SudokuBoardCellIndex strongLinkCellIndex2,
                SudokuBoardCellIndex wingCellIndex1,
                SudokuBoardCellIndex wingCellIndex2,
                (string houseName, UInt128 cellIndexBitMask) strongLinkHouse,
                (string houseName, UInt128 cellIndexBitMask) wingHouse1,
                (string houseName, UInt128 cellIndexBitMask) wingHouse2,
                UInt128 excludableCellRegionBitMask,
                UInt128 excludableCellBitSet)
            {
                var keyCellIndexBitSet =
                    strongLinkCellIndex1.ToCellIndexBitSet()
                    | strongLinkCellIndex2.ToCellIndexBitSet()
                    | wingCellIndex1.ToCellIndexBitSet()
                    | wingCellIndex2.ToCellIndexBitSet();
                var wingHouseBitMask = wingHouse1.cellIndexBitMask | wingHouse2.cellIndexBitMask;
                return
                    new WWingOperation(
                        excludableCellBitSet.EnumerateAsCellNotes(cellNoteDigitB),
                        keyCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((strongLinkHouse.cellIndexBitMask & ~keyCellIndexBitSet & ~excludableCellRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                            .Concat((wingHouseBitMask & ~strongLinkHouse.cellIndexBitMask & ~keyCellIndexBitSet & ~excludableCellRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat(excludableCellRegionBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        Enumerable.Empty<(SudokuBoardCellPositionDigit, SudokuBoardCellNoteEffect)>()
                            .Append((new SudokuBoardCellPositionDigit(strongLinkCellIndex1, cellNoteDigitA), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(strongLinkCellIndex2, cellNoteDigitA), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(wingCellIndex1, cellNoteDigitA), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(wingCellIndex2, cellNoteDigitA), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(wingCellIndex1, cellNoteDigitB), SudokuBoardCellNoteEffect.PositivelyHilightedType2))
                            .Append((new SudokuBoardCellPositionDigit(wingCellIndex2, cellNoteDigitB), SudokuBoardCellNoteEffect.PositivelyHilightedType2)),
                        GetDescriptionBuilder(
                            cellNoteDigitA,
                            cellNoteDigitB,
                            strongLinkCellIndex1,
                            strongLinkCellIndex2,
                            wingCellIndex1,
                            wingCellIndex2,
                            strongLinkHouse.houseName,
                            wingHouse1.houseName,
                            wingHouse2.houseName));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit cellNoteDigitA,
                    SudokuBoardCellDigit cellNoteDigitB,
                    SudokuBoardCellIndex strongLinkCellIndex1,
                    SudokuBoardCellIndex strongLinkCellIndex2,
                    SudokuBoardCellIndex wingCellIndex1,
                    SudokuBoardCellIndex wingCellIndex2,
                    string strongLinkHouseName,
                    string wingHouseName1,
                    string wingHouseName2)
                {
                    return
                        () =>
                        {
                            var cellNoteDigitTextA = cellNoteDigitA.ToCellDigitText();
                            var cellNoteDigitTextB = cellNoteDigitB.ToCellDigitText();
                            var cellNoteDigitTextA_B = string.Join(", ", (cellNoteDigitA.ToCellDigitBitSet() | cellNoteDigitB.ToCellDigitBitSet()).EnumerateAsCellDigitTexts());
                            var strongLinkCellPositionText1 = strongLinkCellIndex1.ToFriendlyString();
                            var strongLinkCellPositionText2 = strongLinkCellIndex2.ToFriendlyString();
                            var wingCellPositionText1 = wingCellIndex1.ToFriendlyString();
                            var wingCellPositionText2 = wingCellIndex2.ToFriendlyString();
                            return
                                $"{strongLinkHouseName}で数字の候補に {cellNoteDigitTextA} があるのは{strongLinkCellPositionText1}のマスと{strongLinkCellPositionText2}のマスの二つだけです。\n" +
                                $"{wingCellPositionText1}のマスは{strongLinkCellPositionText1}のマスと同じ{wingHouseName1}に存在し、その数字の候補は {cellNoteDigitTextA_B} だけです。\n" +
                                $"{wingCellPositionText2}のマスは{strongLinkCellPositionText2}のマスと同じ{wingHouseName2}に存在し、その数字の候補も {cellNoteDigitTextA_B} だけです。\n" +
                                $"\n" +
                                $"{strongLinkHouseName}で {cellNoteDigitTextA} が入り得るのは{strongLinkCellPositionText1}のマスと{strongLinkCellPositionText2}のマスのどちらかだけなので、" +
                                $"{cellNoteDigitTextA} がどちらのマスに入るかの場合分けをしてみます。\n" +
                                $"a) {strongLinkCellPositionText1}のマスに {cellNoteDigitTextA} が入る場合、{wingHouseName1}の他のマスには {cellNoteDigitTextA} は入り得ないので、{wingCellPositionText1}のマスには {cellNoteDigitTextB} が入ります。\n" +
                                $"b) {strongLinkCellPositionText2}のマスに {cellNoteDigitTextA} が入る場合、{wingHouseName2}の他のマスには {cellNoteDigitTextA} は入り得ないので、{wingCellPositionText2}のマスには {cellNoteDigitTextB} が入ります。\n" +
                                $"つまり、{wingCellPositionText1}のマスと{wingCellPositionText2}のマスのどちらかには必ず {cellNoteDigitTextB} が入ります。\n" +
                                $"\n" +
                                $"したがって、{wingCellPositionText1}のマスおよび{wingCellPositionText2}のマスとハウスを共有する他のマスには {cellNoteDigitTextB} は入り得ないので、" +
                                $"それらのマスの数字の候補から {cellNoteDigitTextB} を排除します。";
                        };
                }
            }
        }
    }
}
