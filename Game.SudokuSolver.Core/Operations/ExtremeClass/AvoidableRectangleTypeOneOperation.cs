using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// アボイダブル・レクタングル タイプ1のオペレーションのクラスです。
    /// </summary>
    internal sealed class AvoidableRectangleTypeOneOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private AvoidableRectangleTypeOneOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "アボイダブル・レクタングル タイプ1 (Avoidable Rectangle Type 1)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なアボイダブル・レクタングル タイプ1の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// アボイダブル・レクタングル タイプ1の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// アボイダブル・レクタングル タイプ1が適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2 が存在し、かつ
            // 3) R1, R2 と C1, C2 の合計四つの交点のセルは何れも初期配置において数字が未確定であり (注1)、かつ
            // 4) R1, R2 と C1, C2 の合計四つの交点のセルのうち少なくとも一つのセルは数字が確定しており、かつ
            // 5) R1 と C1 の交点のセル (P11) は D1, D2 の何れかの数字と一つ以上のそれ以外の数字を含む未確定セルであり、かつ
            // 6) R1, R2 と C1, C2 の交点の P11 以外の三つのセルは D1, D2 の何れかで確定しているかあるいは未確定で数字の候補には D1, D2 のみが含まれており、かつ
            // 7) 以下の条件のうちどちらかだけが成立する場合。
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // このような状況において、P11 に D1, D2 の何れかが入ると仮定すると禁じ手パターンが成立してしまい複数解が存在してしまうので、P11 には D1, D2 の何れも入り得ない。
            // したがって、P11 の数字の候補から D1, D2 を排除できる。
            // ※ 禁じ手パターンの詳細については以下の URL を参照。
            //    https://github.com/rougemeilland/Game.GameSolver/blob/main/Docs/About-Deadly-Pattern.txt
            // 注1) 禁じ手パターンの性質はある特定の条件を満たしたマスの数字を互いに入れ替えることによって別の解を作ることが出来ることであるが、
            //      レクタングルを構成するセルのうち一つでも初期配置で確定していると数字の入れ替えができないので別の解が作れない、つまり禁じ手パターンとして成立しない。

            // 禁じ手パターンの候補を列挙する。
            foreach (var (row1, row2, column3, column4, rectangleDigitA, rectangleDigitB, cellIndex13, cell14, cell23, cell24) in ws.EnumerateAvoidableRectanglePatterns())
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(cell14.rectangleDigitBitSet.GetPopCount() > 0);
                System.Diagnostics.Debug.Assert(cell23.rectangleDigitBitSet.GetPopCount() > 0);
                System.Diagnostics.Debug.Assert(cell24.rectangleDigitBitSet.GetPopCount() > 0);
#endif
                // 1) cell13, cell14, cell 23, cell24 は row1, row2 と column3, column4 の交差点上のセルであり、かつ
                // 2) cell13, cell14, cell 23, cell24 の何れも初期配置で確定しているセルではなく、かつ
                // 3) cell13, cell14, cell 23, cell24 の何れも rectangleDigitA と rectangleDigitB の片方または両方の数字を持っており、かつ
                // 4) cell13, cell14, cell 23, cell24 の四つのセルは二つのブロック内に収まっており、かつ
                // 5) 少なくとも cell13 は初期配置以外で rectangleDigitA に確定している。
                // ※ 初期配置以外で確定しているセルは便宜上「数字の候補を 1 個だけ持つ未確定セル」として扱う。

                var rectangleDigitBitSet = rectangleDigitA.ToCellDigitBitSet() | rectangleDigitB.ToCellDigitBitSet();
#if DEBUG
                System.Diagnostics.Debug.Assert((cell14.rectangleDigitBitSet & ~rectangleDigitBitSet) == SudokuBoardCellDigitBitSet.None);
                System.Diagnostics.Debug.Assert((cell23.rectangleDigitBitSet & ~rectangleDigitBitSet) == SudokuBoardCellDigitBitSet.None);
                System.Diagnostics.Debug.Assert((cell24.rectangleDigitBitSet & ~rectangleDigitBitSet) == SudokuBoardCellDigitBitSet.None);
#endif
                if (cell14.additionalDigitBitSet.GetPopCount() > 0)
                {
                    if (cell23.additionalDigitBitSet.GetPopCount() <= 0 && cell24.additionalDigitBitSet.GetPopCount() <= 0)
                    {
                        // 5) cell14 に追加数字があり、かつ
                        // 6) cell13, cell23, cell24 には追加数字がない。
                        // => cell14 の rectangleDigitA と rectangleDigitB を排除対象とした アボイダブル・レクタングル タイプ1 が成立している。

                        yield return
                            GetOperationObjectByLayout(
                                rectangleDigitBitSet,
                                row1,
                                row2,
                                column4,
                                column3,
                                cell14,
                                (cellIndex13, rectangleDigitA.ToCellDigitBitSet(), SudokuBoardCellDigitBitSet.None),
                                cell24,
                                cell23);
                    }
                }
                else if (cell23.additionalDigitBitSet.GetPopCount() > 0)
                {
                    if (cell14.additionalDigitBitSet.GetPopCount() <= 0 && cell24.additionalDigitBitSet.GetPopCount() <= 0)
                    {
                        // 5) cell23 に追加数字があり、かつ
                        // 6) cell13, cell14, cell24 には追加数字がない。
                        // => cell23 の rectangleDigitA と rectangleDigitB を排除対象とした アボイダブル・レクタングル タイプ1 が成立している。

                        yield return
                            GetOperationObjectByLayout(
                                rectangleDigitBitSet,
                                row2,
                                row1,
                                column3,
                                column4,
                                cell23,
                                cell24,
                                (cellIndex13, rectangleDigitA.ToCellDigitBitSet(), SudokuBoardCellDigitBitSet.None),
                                cell14);
                    }
                }
                else if (cell24.additionalDigitBitSet.GetPopCount() > 0)
                {
                    if (cell14.additionalDigitBitSet.GetPopCount() <= 0 && cell23.additionalDigitBitSet.GetPopCount() <= 0)
                    {
                        // 5) cell24 に追加数字があり、かつ
                        // 6) cell13, cell14, cell23 には追加数字がない。
                        // => cell24 の rectangleDigitA と rectangleDigitB を排除対象とした アボイダブル・レクタングル タイプ1 が成立している。

                        yield return
                            GetOperationObjectByLayout(
                                rectangleDigitBitSet,
                                row2,
                                row1,
                                column4,
                                column3,
                                cell24,
                                cell23,
                                cell14,
                                (cellIndex13, rectangleDigitA.ToCellDigitBitSet(), SudokuBoardCellDigitBitSet.None));
                    }
                }
                else
                {
                    // アボイダブル・レクタングル タイプ1 は成立していない。
                }
            }

            static SudokuBoardOperation GetOperationObjectByLayout(
                SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                SudokuBoardCellRow row1,
                SudokuBoardCellRow row2,
                SudokuBoardCellColumn column3,
                SudokuBoardCellColumn column4,
                (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet rectangleDigitBitSet, SudokuBoardCellDigitBitSet additionalDigitBitSet) cell13,
                (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet rectangleDigitBitSet, SudokuBoardCellDigitBitSet additionalDigitBitSet) cell14,
                (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet rectangleDigitBitSet, SudokuBoardCellDigitBitSet additionalDigitBitSet) cell23,
                (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet rectangleDigitBitSet, SudokuBoardCellDigitBitSet additionalDigitBitSet) cell24)
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetRow(cell13.cellIndex) == row1);
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetColumn(cell13.cellIndex) == column3);
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetRow(cell14.cellIndex) == row1);
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetColumn(cell14.cellIndex) == column4);
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetRow(cell23.cellIndex) == row2);
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetColumn(cell23.cellIndex) == column3);
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetRow(cell24.cellIndex) == row2);
                System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetColumn(cell24.cellIndex) == column4);
                System.Diagnostics.Debug.Assert(cell13.cellIndex != cell14.cellIndex && cell13.cellIndex != cell23.cellIndex && cell13.cellIndex != cell24.cellIndex);
                System.Diagnostics.Debug.Assert(cell14.cellIndex != cell23.cellIndex && cell14.cellIndex != cell24.cellIndex);
                System.Diagnostics.Debug.Assert(cell23.cellIndex != cell24.cellIndex);
                System.Diagnostics.Debug.Assert(cell13.additionalDigitBitSet != SudokuBoardCellDigitBitSet.None);
                System.Diagnostics.Debug.Assert(cell14.additionalDigitBitSet == SudokuBoardCellDigitBitSet.None);
                System.Diagnostics.Debug.Assert(cell23.additionalDigitBitSet == SudokuBoardCellDigitBitSet.None);
                System.Diagnostics.Debug.Assert(cell24.additionalDigitBitSet == SudokuBoardCellDigitBitSet.None);
#endif
                var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                var rowHouseMask = rowHouseMask1 | rowHouseMask2;
                var columnHouseMask = columnHouseMask3 | columnHouseMask4;
                var lineHouseMask = rowHouseMask | columnHouseMask;
                var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell13.cellIndex));
                var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell14.cellIndex));
                var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell23.cellIndex));
                var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(SudokuBoardCellGeometry.GetBlock(cell24.cellIndex));
                return
                    GetOperationObject(
                        rectangleDigitBitSet,
                        rowHouseMask & columnHouseMask,
                        rowHouseMask | columnHouseMask,
                        (blockHouseMask13 & blockHouseMask14)
                            | (blockHouseMask23 & blockHouseMask24)
                            | (blockHouseMask13 & blockHouseMask23)
                            | (blockHouseMask14 & blockHouseMask24),
                        Enumerable.Empty<SudokuBoardCellPositionDigit>()
                            .Concat(cell13.rectangleDigitBitSet.EnumerateAsCellNotes(cell13.cellIndex))
                            .Concat(cell14.rectangleDigitBitSet.EnumerateAsCellNotes(cell14.cellIndex))
                            .Concat(cell23.rectangleDigitBitSet.EnumerateAsCellNotes(cell23.cellIndex))
                            .Concat(cell24.rectangleDigitBitSet.EnumerateAsCellNotes(cell24.cellIndex)),
                        cell13.cellIndex,
                        cell13.rectangleDigitBitSet,
                        (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                        (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                        (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                        (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                UInt128 rectangleCellIndexBitSet,
                UInt128 linkHouseMask,
                UInt128 blockHouseMask,
                IEnumerable<SudokuBoardCellPositionDigit> rectangleCellNotes,
                SudokuBoardCellIndex excludableCellIndex,
                SudokuBoardCellDigitBitSet excludableDigitBitSet,
                (string houseName, int order) rowHouse1,
                (string houseName, int order) rowHouse2,
                (string houseName, int order) columnHouse3,
                (string houseName, int order) columnHouse4)
            {
                var excludableCellIndexBitSet = excludableCellIndex.ToCellIndexBitSet();
                return
                    new AvoidableRectangleTypeOneOperation(
                        excludableDigitBitSet.EnumerateAsCellNotes(excludableCellIndex),
                        rectangleCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((linkHouseMask & ~rectangleCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseMask & ~linkHouseMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4)),
                        rectangleCellNotes.Select(cellNote => (cellNote, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                        GetDescriptionBuilder(
                            rectangleDigitBitSet,
                            rectangleCellIndexBitSet,
                            excludableCellIndex,
                            excludableDigitBitSet,
                            rowHouse1,
                            rowHouse2,
                            columnHouse3,
                            columnHouse4));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                    UInt128 rectangleCellIndexBitSet,
                    SudokuBoardCellIndex excludableCellIndex,
                    SudokuBoardCellDigitBitSet excludableDigitBitSet,
                    (string houseName, int order) rowHouse1,
                    (string houseName, int order) rowHouse2,
                    (string houseName, int order) columnHouse3,
                    (string houseName, int order) columnHouse4)
                {
                    return
                        () =>
                        {
                            var rectangleDigitsText = string.Join(", ", rectangleDigitBitSet.EnumerateAsCellDigitTexts());
                            var excludableDigitsText = string.Join(", ", excludableDigitBitSet.EnumerateAsCellDigitTexts());
                            var executableCellPositionText = excludableCellIndex.ToFriendlyString();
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

                            if (excludableDigitBitSet.IsSingleBit())
                            {
                                return
                                    $"これは、解が一つしかない数独の盤面でのみ利用できる手法です。\n" +
                                    $"\n" +
                                    $"以下の条件が成立しているので、アボイダブル・レクタングル タイプ1が成立しています。\n" +
                                    $"1) {rowHouseNamesText} と {columnHouseNamesText} の交差点のうち{executableCellPositionText}のマスを除く三つのマスが以下の条件を満たしており、かつ\n" +
                                    $"  a) 初期配置以外で {rectangleDigitsText} の何れかで確定している、または\n" +
                                    $"  b) 未確定であり、数字の候補が {rectangleDigitsText} だけである。\n" +
                                    $"2) {rowHouseNamesText} と {columnHouseNamesText} の交差点のうち{executableCellPositionText}のマスが以下の条件を満たしており、かつ\n" +
                                    $"  a) 未確定であり、かつ\n" +
                                    $"  b) 数字の候補に {rectangleDigitsText} のどちらかまたは両方を含み、かつ\n" +
                                    $"  c) 数字の候補に {rectangleDigitsText} 以外の数字を 1 個以上含む。\n" +
                                    $"3) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっている。\n" +
                                    $"\n" +
                                    $"ここで、「{executableCellPositionText}のマスの数字が {excludableDigitsText} である」という仮定をしてみます。\n" +
                                    $"すると、{rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                                    $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                                    $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                    $"「{executableCellPositionText}のマスの数字が {excludableDigitsText} である」という仮定が誤っていることになります。\n" +
                                    $"\n" +
                                    $"したがって、{executableCellPositionText}のマスの数字は {excludableDigitsText} ではあり得ないので、" +
                                    $"{executableCellPositionText}のマスの数字の候補から {excludableDigitsText} を排除します。";
                            }
                            else
                            {
                                return
                                    $"これは、解が一つしかない数独の盤面でのみ利用できる手法です。\n" +
                                    $"\n" +
                                    $"以下の条件が成立しているので、アボイダブル・レクタングル タイプ1が成立しています。\n" +
                                    $"1) {rowHouseNamesText} と {columnHouseNamesText} の交差点のうち{executableCellPositionText}のマスを除く三つのマスが以下の条件を満たしており、かつ\n" +
                                    $"  a) 初期配置以外で {rectangleDigitsText} の何れかで確定している、または\n" +
                                    $"  b) 未確定であり、数字の候補が {rectangleDigitsText} だけである。\n" +
                                    $"2) {rowHouseNamesText} と {columnHouseNamesText} の交差点のうち{executableCellPositionText}のマスが以下の条件を満たしており、かつ\n" +
                                    $"  a) 未確定であり、かつ\n" +
                                    $"  b) 数字の候補に {rectangleDigitsText} のどちらかまたは両方を含み、かつ\n" +
                                    $"  c) 数字の候補に {rectangleDigitsText} 以外の数字を 1 個以上含む。\n" +
                                    $"3) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっている。\n" +
                                    $"\n" +
                                    $"ここで、「{executableCellPositionText}のマスの数字が {excludableDigitsText} の何れかである」という仮定をしてみます。\n" +
                                    $"すると、{rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                                    $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                                    $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                    $"「{executableCellPositionText}のマスの数字が {excludableDigitsText} の何れかである」という仮定が誤っていることになります。\n" +
                                    $"\n" +
                                    $"したがって、{executableCellPositionText}のマスの数字は {excludableDigitsText} の何れでもあり得ないので、" +
                                    $"{executableCellPositionText}のマスの数字の候補から {excludableDigitsText} を排除します。";
                            }
                        };
                }
            }
        }
    }
}
