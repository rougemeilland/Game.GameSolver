using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.HardClass
{
    /// <summary>
    /// ユニーク・レクタングル タイプ1のオペレーションのクラスです。
    /// </summary>
    internal sealed class UniqueRectangleTypeOneOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private UniqueRectangleTypeOneOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "ユニーク・レクタングル タイプ1 (Unique Rectangle Type 1)",
                  SudokuBoardDifficultyLevel.Hard,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なユニーク・レクタングル タイプ1の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ1の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// ユニーク・レクタングル タイプ1が適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2 が存在し、かつ
            // 3) R1, R2 と C1, C2 の合計四つの交点のセルの数字の候補には D1, D2 が含まれており、かつ
            // 4) R1, R2 と C1, C2 の合計四つの交点のセルのうち三つのセルの数字の候補には D1, D2 以外は存在せず、残りの一つのセル Cp の数字の候補には D1, D2 以外に別の数字 Da が少なくとも一つ以上存在し、かつ
            // 5) 以下の条件のうちどちらかだけが成立する場合。
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // このような状況において、Cp に Da の何れも入らないと仮定すると禁じ手パターンが成立してしまい複数解が存在してしまうので、Cp には必ず Da の何れかが入る。 
            // したがって、Cp から D1, D2 を排除できる。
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
                if (cell14.cellNoteDigitBitSet.GetPopCount() > 2)
                {
                    if (cell23.cellNoteDigitBitSet.GetPopCount() == 2 && cell24.cellNoteDigitBitSet.GetPopCount() == 2)
                    {
#if DEBUG
                        System.Diagnostics.Debug.Assert(cell23.cellNoteDigitBitSet == cell13.cellNoteDigitBitSet);
                        System.Diagnostics.Debug.Assert(cell24.cellNoteDigitBitSet == cell13.cellNoteDigitBitSet);
                        System.Diagnostics.Debug.Assert((cell14.cellNoteDigitBitSet & ~cell13.cellNoteDigitBitSet) != SudokuBoardCellDigitBitSet.None);
                        System.Diagnostics.Debug.Assert((cell13.cellNoteDigitBitSet & ~cell14.cellNoteDigitBitSet) == SudokuBoardCellDigitBitSet.None);
#endif
                        // row1 と column4 の交点のセルにのみ数字の候補が 3 個以上あり、他の交点のセルの数字の候補は 2 個である。
                        // => ユニーク・レクタングル タイプ1が成立している。

                        var (rectangleCellIndexBitSet, lineHouseBitMask, blockHouseBitMask) = DeadlyPatternHelper.GetRectangleBitPatterns(row1, row2, column3, column4);
                        yield return
                            GetOperationObject(
                                cell13.cellNoteDigitBitSet,
                                rectangleCellIndexBitSet & ~cell14.cellIndex.ToCellIndexBitSet(),
                                lineHouseBitMask,
                                blockHouseBitMask,
                                cell14.cellIndex,
                                (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One));
                    }
                }
                else if (cell23.cellNoteDigitBitSet.GetPopCount() > 2)
                {
                    if (cell14.cellNoteDigitBitSet.GetPopCount() == 2 && cell24.cellNoteDigitBitSet.GetPopCount() == 2)
                    {
#if DEBUG
                        System.Diagnostics.Debug.Assert(cell14.cellNoteDigitBitSet == cell13.cellNoteDigitBitSet);
                        System.Diagnostics.Debug.Assert(cell24.cellNoteDigitBitSet == cell13.cellNoteDigitBitSet);
                        System.Diagnostics.Debug.Assert((cell23.cellNoteDigitBitSet & ~cell13.cellNoteDigitBitSet) != SudokuBoardCellDigitBitSet.None);
                        System.Diagnostics.Debug.Assert((cell13.cellNoteDigitBitSet & ~cell23.cellNoteDigitBitSet) == SudokuBoardCellDigitBitSet.None);
#endif
                        // row2 と column3 の交点のセルにのみ数字の候補が 3 個以上あり、他の交点のセルの数字の候補は 2 個である。
                        // => ユニーク・レクタングル タイプ1が成立している。

                        var (rectangleCellIndexBitSet, lineHouseBitMask, blockHouseBitMask) = DeadlyPatternHelper.GetRectangleBitPatterns(row1, row2, column3, column4);
                        yield return
                            GetOperationObject(
                                cell13.cellNoteDigitBitSet,
                                rectangleCellIndexBitSet & ~cell23.cellIndex.ToCellIndexBitSet(),
                                lineHouseBitMask,
                                blockHouseBitMask,
                                cell23.cellIndex,
                                (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
                    }
                }
                else if (cell24.cellNoteDigitBitSet.GetPopCount() > 2)
                {
                    if (cell14.cellNoteDigitBitSet.GetPopCount() == 2 && cell23.cellNoteDigitBitSet.GetPopCount() == 2)
                    {
#if DEBUG
                        System.Diagnostics.Debug.Assert(cell14.cellNoteDigitBitSet == cell13.cellNoteDigitBitSet);
                        System.Diagnostics.Debug.Assert(cell23.cellNoteDigitBitSet == cell13.cellNoteDigitBitSet);
                        System.Diagnostics.Debug.Assert((cell24.cellNoteDigitBitSet & ~cell13.cellNoteDigitBitSet) != SudokuBoardCellDigitBitSet.None);
                        System.Diagnostics.Debug.Assert((cell13.cellNoteDigitBitSet & ~cell24.cellNoteDigitBitSet) == SudokuBoardCellDigitBitSet.None);
#endif
                        // row2 と column4 の交点のセルにのみ数字の候補が 3 個以上あり、他の交点のセルの数字の候補は 2 個である。
                        // => ユニーク・レクタングル タイプ1が成立している。

                        var (rectangleCellIndexBitSet, lineHouseBitMask, blockHouseBitMask) = DeadlyPatternHelper.GetRectangleBitPatterns(row1, row2, column3, column4);
                        yield return
                            GetOperationObject(
                                cell13.cellNoteDigitBitSet,
                                rectangleCellIndexBitSet & ~cell24.cellIndex.ToCellIndexBitSet(),
                                lineHouseBitMask,
                                blockHouseBitMask,
                                cell24.cellIndex,
                                (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One));
                    }
                }
                else
                {
                    // ユニーク・レクタングル タイプ1は成立していない。
                }
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                UInt128 allKeyCellIndexBitSet,
                UInt128 lineHouseMask,
                UInt128 blockHouseMask,
                SudokuBoardCellIndex excludableCellIndex,
                (string houseName, int order) row,
                (string houseName, int order) anotherRow,
                (string houseName, int order) column,
                (string houseName, int order) anotherColumn)
            {
                var excludableCellIndexBitSet = excludableCellIndex.ToCellIndexBitSet();
                return
                    new UniqueRectangleTypeOneOperation(
                        rectangleDigitBitSet.EnumerateAsCellNotes(excludableCellIndex),
                        allKeyCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((lineHouseMask & ~allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseMask & ~lineHouseMask & ~allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4))
                            .Append((excludableCellIndex, SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        allKeyCellIndexBitSet.EnumerateAsCellNoteEffects(rectangleDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1),
                        GetDescriptionBuilder(
                            rectangleDigitBitSet,
                            excludableCellIndex,
                            row,
                            anotherRow,
                            column,
                            anotherColumn));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                    SudokuBoardCellIndex excludableCellIndex,
                    (string houseName, int order) row,
                    (string houseName, int order) anotherRow,
                    (string houseName, int order) column,
                    (string houseName, int order) anotherColumn)
                {
                    return
                        () =>
                        {
                            var rectangleDigitsText = string.Join(", ", rectangleDigitBitSet.EnumerateAsCellDigitTexts());
                            var rowHouseNamesText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<(string houseName, int order)>()
                                    .Append(row)
                                    .Append(anotherRow)
                                    .OrderBy(item => item.order)
                                    .Select(item => item.houseName));
                            var columnHouseNamesText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<(string houseName, int order)>()
                                    .Append(column)
                                    .Append(anotherColumn)
                                    .OrderBy(item => item.order)
                                    .Select(item => item.houseName));
                            var executableCellRowHouseName = row.houseName;
                            var executableCellColumnHouseName = row.houseName;
                            var executableCellPositionText = excludableCellIndex.ToFriendlyString();
                            return
                                $"これは、解が一つしかない数独の盤面でのみ利用できる手法です。\n" +
                                $"\n" +
                                $"以下の条件が成立しているので、ユニーク・レクタングル タイプ1が成立しています。\n" +
                                $"1) {rowHouseNamesText} と {columnHouseNamesText} の交差点のマスの数字の候補は{executableCellPositionText}のマスを除いて全て二つの数字 {rectangleDigitsText} のみであり、かつ\n" +
                                $"2) {executableCellPositionText}のマスの数字の候補には {rectangleDigitsText} に加えて一つ以上の他の数字が存在し、かつ\n" +
                                $"3) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっている。\n" +
                                $"\n" +
                                $"ここで、「{executableCellPositionText}のマスの数字が {rectangleDigitsText} のどちらかである」という仮定をしてみます。\n" +
                                $"すると、{rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                                $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、確実に複数の解が存在します。\n" +
                                $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                $"「{executableCellPositionText}のマスの数字が {rectangleDigitsText} のどちらかである」という仮定が誤っていることになります。\n" +
                                $"\n" +
                                $"したがって、{executableCellPositionText}のマスの数字は {rectangleDigitsText} のどちらでもあり得ないので、" +
                                $"{executableCellPositionText}のマスの数字の候補から {rectangleDigitsText} を排除します。";
                        };
                }
            }
        }
    }
}
