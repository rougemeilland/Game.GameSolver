using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// 隠れレクタングルのオペレーションのクラスです。
    /// </summary>
    internal sealed class HiddenRectangleOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private HiddenRectangleOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "隠れレクタングル (Hidden Rectangle)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能な隠れレクタングルの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// 隠れレクタングルの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// 隠れレクタングルが適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2 が存在し、かつ
            // 3) R1 と C1 の交点のセル (P11) の数字の候補は D1, D2 のみであり、かつ
            // 4) R1 と C2 の交点のセル (P12) と R2 と C1 の交点のセル (P21) の数字の候補は D1, D2 および一つ以上の他の数字を含んでおり、かつ
            // 6) 以下の条件のうちどちらかだけが成立し、かつ
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // 7) R2, C2 の何れのハウスにおいても数字の候補に D1 を含むのは R2 と C2 の交点のセル (P22) のみである場合。
            // このような状況において、P22 に入る数字が D1 であると仮定する。
            // R2 において P22 の数字が D1 であるので、P21 の数字は D1 ではあり得ず D2 が入る。
            // 同様に、C2 において 、P12 の数字が D1 であるので、P21 の数字は D1 ではあり得ず D2 が入る。
            // その結果、R1 または C1 において P11 に D2 は入り得ないので、P11 に D1 が入る。
            // つまり、禁じ手パターンが成立する。
            // したがって、P22 に D1 は入り得ないので、P22 の数字の候補から D1 を排除できる。
            // ※ 禁じ手パターンの詳細については以下の URL を参照。
            //    https://github.com/rougemeilland/Game.GameSolver/blob/main/Docs/About-Deadly-Pattern.txt

            // 禁じ手パターンの候補を列挙する。
            foreach (var (row1, row2, column3, column4, cell13, cell14, cell23, cell24) in ws.EnumerateUniqueRectanglePatterns())
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(cell13.cellNoteDigitBitSet.GetPopCount() == 2);
                System.Diagnostics.Debug.Assert(cell14.cellNoteDigitBitSet.GetPopCount() >= 2);
                System.Diagnostics.Debug.Assert(cell23.cellNoteDigitBitSet.GetPopCount() >= 2);
                System.Diagnostics.Debug.Assert(cell24.cellNoteDigitBitSet.GetPopCount() >= 2);
#endif
                if (cell14.cellNoteDigitBitSet.GetPopCount() > 2 && cell23.cellNoteDigitBitSet.GetPopCount() > 2)
                {
                    // cell13 に追加の数字はなく、cell14 と cell23 には追加の数字がある。

                    for (var scanningLockedRectangleDigit = cell13.cellNoteDigitBitSet; scanningLockedRectangleDigit != SudokuBoardCellDigitBitSet.None;)
                    {
                        var lockedRectangleDigit = scanningLockedRectangleDigit.GetOneCellDigit();
                        var lockedRectangleDigitCellBitSet = ws.GetUndeterminedCellIndexBitSet(lockedRectangleDigit);
                        var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                        var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                        if ((lockedRectangleDigitCellBitSet & rowHouseMask2).GetPopCount() == 2 && (lockedRectangleDigitCellBitSet & columnHouseMask4).GetPopCount() == 2)
                        {
                            // row2, column4 の二つのハウスの何れにおいても、lockedRectangleDigit を数字の候補として含むセルが 2 個しかない。
                            // => 隠れレクタングル が成立している。
                            // => cell24 の数字の候補から lockedRectangleDigit を排除可能である。

                            var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell13.cellIndex));
                            var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell14.cellIndex));
                            var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell23.cellIndex));
                            var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell24.cellIndex));
                            yield return
                                GetOperationObject(
                                    lockedRectangleDigit,
                                    (cell13.cellNoteDigitBitSet & ~lockedRectangleDigit.ToCellDigitBitSet()).AsSingleCellDigit(),
                                    rowHouseMask2 | columnHouseMask4,
                                    SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1) | SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3),
                                    (blockHouseMask13 & blockHouseMask14)
                                        | (blockHouseMask23 & blockHouseMask24)
                                        | (blockHouseMask13 & blockHouseMask23)
                                        | (blockHouseMask14 & blockHouseMask24),
                                    cell13.cellIndex,
                                    cell14.cellIndex,
                                    cell23.cellIndex,
                                    cell24.cellIndex,
                                    (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                    (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                    (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                    (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
                        }

                        scanningLockedRectangleDigit &= ~lockedRectangleDigit.ToCellDigitBitSet();
                    }
                }
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigit lockedRectangleDigit,
                SudokuBoardCellDigit anotherRectangleDigit,
                UInt128 strongLinkRectangleHouseMask,
                UInt128 weakLinkRectangleHouseMask,
                UInt128 blockHouseMask,
                SudokuBoardCellIndex baseRectangleCellIndex,
                SudokuBoardCellIndex anotherRectangleDigitCellIndex14,
                SudokuBoardCellIndex anotherRectangleDigitCellIndex23,
                SudokuBoardCellIndex excludableRectangleCellIndex,
                (string houseName, int order) rowHouse1,
                (string houseName, int order) rowHouse2,
                (string houseName, int order) columnHouse3,
                (string houseName, int order) columnHouse4)
            {
                var rectangleCellIndexBitSet =
                    baseRectangleCellIndex.ToCellIndexBitSet()
                    | anotherRectangleDigitCellIndex14.ToCellIndexBitSet()
                    | anotherRectangleDigitCellIndex23.ToCellIndexBitSet()
                    | excludableRectangleCellIndex.ToCellIndexBitSet();
                return
                    new HiddenRectangleOperation(
                        Enumerable.Empty<SudokuBoardCellPositionDigit>()
                            .Append(new SudokuBoardCellPositionDigit(excludableRectangleCellIndex, anotherRectangleDigit)),
                        rectangleCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((strongLinkRectangleHouseMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                            .Concat((weakLinkRectangleHouseMask & ~strongLinkRectangleHouseMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseMask & ~weakLinkRectangleHouseMask & ~strongLinkRectangleHouseMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4)),
                        (rectangleCellIndexBitSet & ~excludableRectangleCellIndex.ToCellIndexBitSet()).EnumerateAsCellNoteEffects(lockedRectangleDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType1)
                            .Concat(rectangleCellIndexBitSet.EnumerateAsCellNoteEffects(anotherRectangleDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType2)),
                        GetDescriptionBuilder(
                            lockedRectangleDigit,
                            anotherRectangleDigit,
                            baseRectangleCellIndex,
                            anotherRectangleDigitCellIndex14,
                            anotherRectangleDigitCellIndex23,
                            excludableRectangleCellIndex,
                            rowHouse1,
                            rowHouse2,
                            columnHouse3,
                            columnHouse4));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit lockedRectangleDigit,
                    SudokuBoardCellDigit anotherRectangleDigit,
                    SudokuBoardCellIndex baseRectangleCellIndex,
                    SudokuBoardCellIndex anotherRectangleDigitCellIndex14,
                    SudokuBoardCellIndex anotherRectangleDigitCellIndex23,
                    SudokuBoardCellIndex excludableRectangleCellIndex,
                    (string houseName, int order) rowHouse1,
                    (string houseName, int order) rowHouse2,
                    (string houseName, int order) columnHouse3,
                    (string houseName, int order) columnHouse4)
                {
                    return
                        () =>
                        {
                            var rectangleDigitsText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<SudokuBoardCellDigit>()
                                    .Append(lockedRectangleDigit)
                                    .Append(anotherRectangleDigit)
                                    .OrderBy(digit => digit)
                                    .Select(digit => digit.ToCellDigitText()));
                            var lockedRectangleDigitText = lockedRectangleDigit.ToCellDigitText();
                            var anotherRectangleDigitText = anotherRectangleDigit.ToCellDigitText();
                            var baseRectangleCellPositionText = baseRectangleCellIndex.ToFriendlyString();
                            var rectangleCellPositionText14 = anotherRectangleDigitCellIndex14.ToFriendlyString();
                            var rectangleCellPositionText23 = anotherRectangleDigitCellIndex23.ToFriendlyString();
                            var excludableRectangleCellPositionText = excludableRectangleCellIndex.ToFriendlyString();
                            var rowHouseNamesText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<(string houseName, int order)>()
                                    .Append(rowHouse1)
                                    .Append(rowHouse2)
                                    .OrderBy(item => item.order)
                                    .Select(item => item.houseName));
                            var columnHouseNamesText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<(string houseName, int order)>()
                                    .Append(columnHouse3)
                                    .Append(columnHouse4)
                                    .OrderBy(item => item.order)
                                    .Select(item => item.houseName));
                            return
                                $"これは、解が一つしかない数独の盤面でのみ利用できる手法です。\n" +
                                $"\n" +
                                $"以下の条件が成立しているので、隠れレクタングルが成立しています。\n" +
                                $"1) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスのうち{baseRectangleCellPositionText}マスの数字の候補は {rectangleDigitsText} のみであり、かつ\n" +
                                $"2) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスのうち{rectangleCellPositionText14}と{rectangleCellPositionText23}のマスは各々数字の候補に {rectangleDigitsText} に加えて一つ以上の数字を含んでおり、かつ\n" +
                                $"3) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスのうち{excludableRectangleCellPositionText}のマスは数字の候補に {rectangleDigitsText} を含んでおり、かつ\n" +
                                $"3) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっており、かつ\n" +
                                $"4) {rowHouse2.houseName}, {columnHouse4.houseName} の何れにおいても {lockedRectangleDigitText} を数字の候補に持つマスは {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスの何れかのみである。\n" +
                                $"\n" +
                                $"ここで、「{excludableRectangleCellPositionText}のマスに {anotherRectangleDigitText} が入る」という仮定をしてみます。\n" +
                                $"すると{rowHouse2.houseName}において{excludableRectangleCellPositionText}のマスの他に {lockedRectangleDigitText} が入り得るのは{rectangleCellPositionText23}のマスだけなので、{rectangleCellPositionText14}のマスに {lockedRectangleDigitText}が入ります。\n" +
                                $"同様に、{columnHouse4.houseName}において{excludableRectangleCellPositionText}のマスの他に {lockedRectangleDigitText} が入り得るのは{rectangleCellPositionText14}のマスだけなので、{rectangleCellPositionText14}のマスに {lockedRectangleDigitText} が入ります。\n" +
                                $"その結果、{baseRectangleCellPositionText}のマスに {lockedRectangleDigitText} は入り得ないので {anotherRectangleDigitText} が入ります。\n" +
                                $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                                $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                $"「{excludableRectangleCellPositionText}のマスに {anotherRectangleDigitText} が入る」という仮定が誤っていることになります。\n" +
                                $"\n" +
                                $"したがって、" +
                                $"{excludableRectangleCellPositionText}のマスに {anotherRectangleDigitText} は入り得ないので、" +
                                $"{excludableRectangleCellPositionText}のマスの数字の候補から {anotherRectangleDigitText} を排除します。";
                        };
                }
            }
        }
    }
}
