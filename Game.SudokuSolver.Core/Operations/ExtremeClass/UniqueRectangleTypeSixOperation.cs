using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// ユニーク・レクタングル タイプ6のオペレーションのクラスです。
    /// </summary>
    internal sealed class UniqueRectangleTypeSixOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private UniqueRectangleTypeSixOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "ユニーク・レクタングル タイプ6 (Unique Rectangle Type 6)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なユニーク・レクタングル タイプ6の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ6の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// ユニーク・レクタングル タイプ6が適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2 が存在し、かつ
            // 3) R1 と C1 の交点のセル (P11) と R2 と C2 の交点のセル (P22) の数字の候補は D1, D2 のみであり、かつ
            // 4) R1 と C2 の交点のセル (P12) と R2 と C1 の交点のセル (P21) の数字の候補は D1, D2 および一つ以上の他の数字を含んでおり、かつ
            // 6) 以下の条件のうちどちらかだけが成立し、かつ
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // 7) R1, R2, C1, C2 の何れのハウスにおいても数字の候補に D1 を含むのは R1, R2 と C1, C2 の交点の四つのセルの何れかのみである場合。
            // このような状況において、P11 に入る数字が D1 であると仮定する。
            // R1 において P11 の数字が D1 であるので、P12 の数字は D1 ではあり得ず D2 が入る。
            // 同様に、C2 において 、P11 の数字が D1 であるので、P21 の数字は D1 ではあり得ず D2 が入る。
            // その結果、R2 または C2 において D1 が入り得るマスが P22 だけになってしまうので、P22 には D1 が入る。
            // つまり、禁じ手パターンが成立する。
            // P22 に D1 が入ると仮定した場合でも同様の論法で禁じ手パターンが成立する。
            // したがって、P11 と P22 の何れにも D1 は入り得ないので、P11 と P12 の数字の候補から D1 を排除できる。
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
                if (cell14.cellNoteDigitBitSet.GetPopCount() > 2 && cell23.cellNoteDigitBitSet.GetPopCount() > 2 && cell24.cellNoteDigitBitSet.GetPopCount() == 2)
                {
                    // cell13 と cell24 に追加の数字はなく、cell14 と cell23 には追加の数字がある。

                    for (var scanningLockedRectangleDigit = cell13.cellNoteDigitBitSet; scanningLockedRectangleDigit != SudokuBoardCellDigitBitSet.None;)
                    {
                        var lockedRectangleDigit = scanningLockedRectangleDigit.GetOneCellDigit();
                        var lockedRectangleDigitCellBitSet = ws.GetUndeterminedCellIndexBitSet(lockedRectangleDigit);
                        var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                        var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                        var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                        var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                        var rowHouseMask = rowHouseMask1 | rowHouseMask2;
                        var columnHouseMask = columnHouseMask3 | columnHouseMask4;
                        var lineHouseMask = rowHouseMask | columnHouseMask;
                        if ((lockedRectangleDigitCellBitSet & lineHouseMask).GetPopCount() == 4)
                        {
                            // row1, row2, column3, column4 の四つの何れかのハウスにおいて、lockedRectangleDigit を数字の候補として含むセルが合計 4 個しかない。
                            // => ユニーク・レクタングル タイプ6 が成立している。
                            // => cell14 と cell23 の数字の候補から lockedRectangleDigit を排除可能である。

                            var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell13.cellIndex));
                            var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell14.cellIndex));
                            var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell23.cellIndex));
                            var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell24.cellIndex));
                            yield return
                                GetOperationObject(
                                    lockedRectangleDigit,
                                    (cell13.cellNoteDigitBitSet & ~lockedRectangleDigit.ToCellDigitBitSet()).AsSingleCellDigit(),
                                    cell13.cellIndex,
                                    cell24.cellIndex,
                                    cell14.cellIndex,
                                    cell23.cellIndex,
                                    rowHouseMask | columnHouseMask,
                                    (blockHouseMask13 & blockHouseMask14)
                                        | (blockHouseMask23 & blockHouseMask24)
                                        | (blockHouseMask13 & blockHouseMask23)
                                        | (blockHouseMask14 & blockHouseMask24),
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
                SudokuBoardCellIndex noAdditionalDigitCellRectangleCellIndex13,
                SudokuBoardCellIndex noAdditionalDigitCellRectangleCellIndex24,
                SudokuBoardCellIndex additionalDigitCellRectangleCellIndex14,
                SudokuBoardCellIndex additionalDigitCellRectangleCellIndex23,
                UInt128 linkHouseMask,
                UInt128 blockHouseMask,
                (string houseName, int order) rowHouse1,
                (string houseName, int order) rowHouse2,
                (string houseName, int order) columnHouse3,
                (string houseName, int order) columnHouse4)
            {
                var noAdditionalDigitCellRectangleCellIndexBitSet =
                    noAdditionalDigitCellRectangleCellIndex13.ToCellIndexBitSet()
                    | noAdditionalDigitCellRectangleCellIndex24.ToCellIndexBitSet();
                var additionalDigitCellRectangleCellIndexBitSet =
                    additionalDigitCellRectangleCellIndex14.ToCellIndexBitSet()
                    | additionalDigitCellRectangleCellIndex23.ToCellIndexBitSet();
                var rectangleCellIndexBitSet =
                    noAdditionalDigitCellRectangleCellIndexBitSet
                    | additionalDigitCellRectangleCellIndexBitSet;
                return
                    new UniqueRectangleTypeSixOperation(
                        additionalDigitCellRectangleCellIndexBitSet.EnumerateAsCellNotes(lockedRectangleDigit),
                        rectangleCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((linkHouseMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                            .Concat((blockHouseMask & ~linkHouseMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4)),
                        noAdditionalDigitCellRectangleCellIndexBitSet.EnumerateAsCellNoteEffects(lockedRectangleDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType1)
                            .Concat(rectangleCellIndexBitSet.EnumerateAsCellNoteEffects(anotherRectangleDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType2)),
                        GetDescriptionBuilder(
                            lockedRectangleDigit,
                            anotherRectangleDigit,
                            noAdditionalDigitCellRectangleCellIndex13,
                            noAdditionalDigitCellRectangleCellIndex24,
                            additionalDigitCellRectangleCellIndex14,
                            additionalDigitCellRectangleCellIndex23,
                            rowHouse1,
                            rowHouse2,
                            columnHouse3,
                            columnHouse4));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit lockedRectangleDigit,
                    SudokuBoardCellDigit anotherRectangleDigit,
                    SudokuBoardCellIndex noAdditionalDigitCellRectangleCellIndex13,
                    SudokuBoardCellIndex noAdditionalDigitCellRectangleCellIndex24,
                    SudokuBoardCellIndex additionalDigitCellRectangleCellIndex14,
                    SudokuBoardCellIndex additionalDigitCellRectangleCellIndex23,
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
                            var additionalDigitCellRectangleCellPositionsText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<SudokuBoardCellIndex>()
                                    .Append(additionalDigitCellRectangleCellIndex14)
                                    .Append(additionalDigitCellRectangleCellIndex23)
                                    .OrderBy(cellIndex => cellIndex)
                                    .Select(cellIndex => cellIndex.ToFriendlyString()));
                            var noAdditionalDigitCellRectangleCellPositionsText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<SudokuBoardCellIndex>()
                                    .Append(noAdditionalDigitCellRectangleCellIndex13)
                                    .Append(noAdditionalDigitCellRectangleCellIndex24)
                                    .OrderBy(cellIndex => cellIndex)
                                    .Select(cellIndex => cellIndex.ToFriendlyString()));
                            var additionalDigitCellRectangleCellPositionText14 = additionalDigitCellRectangleCellIndex14.ToFriendlyString();
                            var additionalDigitCellRectangleCellPositionText23 = additionalDigitCellRectangleCellIndex23.ToFriendlyString();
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
                                $"以下の条件が成立しているので、ユニーク・レクタングル タイプ6が成立しています。\n" +
                                $"1) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスのうち {additionalDigitCellRectangleCellPositionsText} の二つのマスの数字の候補に {rectangleDigitsText} 以外の数字が一つ以上含まれていており、かつ\n" +
                                $"2) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスのうち {noAdditionalDigitCellRectangleCellPositionsText} の二つのマスの数字の候補は {rectangleDigitsText} のみであり、かつ\n" +
                                $"3) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっており、かつ\n" +
                                $"4) {rowHouseNamesText}, {columnHouseNamesText} の何れにおいても {lockedRectangleDigitText} を数字の候補に持つマスは {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスの何れかのみである。\n" +
                                $"\n" +
                                $"ここで、「{additionalDigitCellRectangleCellPositionText14}のマスに {lockedRectangleDigitText} が入る」という仮定をしてみます。\n" +
                                $"すると同じ行または列にある {noAdditionalDigitCellRectangleCellPositionsText} のどちらのマスの数字も {lockedRectangleDigitText} ではあり得ないので {anotherRectangleDigitText} が入ります。\n" +
                                $"その結果、{rowHouse2.houseName}および{columnHouse3.houseName}で{lockedRectangleDigitText}が入り得るマスが{additionalDigitCellRectangleCellPositionText23}だけになるので、" +
                                $"{additionalDigitCellRectangleCellPositionText23}には {lockedRectangleDigitText} が入ります。\n" +
                                $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                                $"同様の論法で、「{additionalDigitCellRectangleCellPositionText23}のマスに {lockedRectangleDigitText} が入る」と仮定した場合でも" +
                                $"{additionalDigitCellRectangleCellPositionText14}のマスに {lockedRectangleDigitText} が入ることになり、これもまた禁じ手パターンの配置となります。\n" +
                                $"解が一つしかない数独の盤面ではこれらの状況はあってはならないので、" +
                                $"「{additionalDigitCellRectangleCellPositionText14}のマスに {lockedRectangleDigitText} が入る」と「{additionalDigitCellRectangleCellPositionText23}のマスに {lockedRectangleDigitText} が入る」の" +
                                $"どちらの仮定も誤っていることになります。\n" +
                                $"\n" +
                                $"したがって、{additionalDigitCellRectangleCellPositionsText}のどちらのマスにも {lockedRectangleDigitText} は入り得ないので、" +
                                $"{additionalDigitCellRectangleCellPositionsText} の両方のマスの数字の候補から {lockedRectangleDigitText} を排除します。";
                        };
                }
            }
        }
    }
}
