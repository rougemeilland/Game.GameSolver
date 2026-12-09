using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// アボイダブル・レクタングル タイプ2のオペレーションのクラスです。
    /// </summary>
    internal sealed class AvoidableRectangleTypeTwoOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private AvoidableRectangleTypeTwoOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "アボイダブル・レクタングル タイプ2 (Avoidable Rectangle Type 2)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なアボイダブル・レクタングル タイプ2の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// アボイダブル・レクタングル タイプ2の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// アボイダブル・レクタングル タイプ2が適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2, D3 が存在し、かつ
            // 3) R1, R2 と C1, C2 の合計四つの交点のセルは何れも初期配置において数字が未確定であり (注1)、かつ
            // 4) R1, R2 と C1, C2 の合計四つの交点のセルのうち少なくとも一つのセルは数字が確定しており、かつ
            // 5) R1 と C1, C2 の交点の二つのセルは D1, D2 の何れかで確定しているかあるいは未確定で数字の候補に D1, D2 どちらかまたは両方の身を含んでおり、かつ
            // 6) R2 と C1, C2 の交点の二つのセルは未確定で数字の候補は D1, D2 どちらかあるいは両方に加えて D3 のみであり、かつ
            // 7) 以下の条件のうちどちらかだけが成立する場合。
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // このような状況において、R2 と C1, C2 の交点の二つのセルの何れにも D3 が入らないと仮定すると禁じ手パターンが成立してしまい複数解が存在してしまうので、R2 と C1, C2 の交点の二つのセルの何れかには D3 が入る。
            // したがって、R2 と C1, C2 の交点の二つのセルとハウスを共有する他のセルには D3 は入り得ないので、それらのセルの数字の候補から D3 を排除できる。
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
                // ※ 上記の論法は行と列を言い換えても成立する。

                var rectangleDigitBitSet = rectangleDigitA.ToCellDigitBitSet() | rectangleDigitB.ToCellDigitBitSet();
#if DEBUG
                System.Diagnostics.Debug.Assert((cell14.rectangleDigitBitSet & ~rectangleDigitBitSet) == SudokuBoardCellDigitBitSet.None);
                System.Diagnostics.Debug.Assert((cell23.rectangleDigitBitSet & ~rectangleDigitBitSet) == SudokuBoardCellDigitBitSet.None);
                System.Diagnostics.Debug.Assert((cell24.rectangleDigitBitSet & ~rectangleDigitBitSet) == SudokuBoardCellDigitBitSet.None);
#endif

                if (cell24.additionalDigitBitSet.GetPopCount() == 1)
                {
                    if (cell14.additionalDigitBitSet == cell24.additionalDigitBitSet)
                    {
                        if (cell23.additionalDigitBitSet == SudokuBoardCellDigitBitSet.None)
                        {
                            // 1) cell14 と cell24 は共に追加数字が一つのみであり、それらの追加数字は一致しており、かつ
                            // 2) cell23 に追加数字はない。
                            // => cell14 と cell24 の共通のハウスから数字の候補を排除可能なアボイダブル・レクタングル タイプ2が成立している。

                            var excludableCellRegionBitMask =
                                SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell14.cellIndex)
                                & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell24.cellIndex)
                                & ~cell14.cellIndex.ToCellIndexBitSet()
                                & ~cell24.cellIndex.ToCellIndexBitSet();
                            var additionalRectangleDigit = cell24.additionalDigitBitSet.AsSingleCellDigit();
                            var additionalDigitCellIndexBitSet = cell14.cellIndex.ToCellIndexBitSet() | cell24.cellIndex.ToCellIndexBitSet();
                            var excludableCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(additionalRectangleDigit) & excludableCellRegionBitMask;
                            if (excludableCellIndexBitSet != 0)
                            {
                                var (rectangleCellIndexBitSet, lineHouseBitMask, blockHouseBitMask) = DeadlyPatternHelper.GetRectangleBitPatterns(row1, row2, column3, column4);
                                yield return
                                    GetOperationObject(
                                        rectangleDigitBitSet,
                                        rectangleCellIndexBitSet,
                                        additionalDigitCellIndexBitSet,
                                        lineHouseBitMask,
                                        blockHouseBitMask,
                                        Enumerable.Empty<SudokuBoardCellPositionDigit>()
                                            .Append(new SudokuBoardCellPositionDigit(cellIndex13, rectangleDigitA))
                                            .Concat(cell14.rectangleDigitBitSet.EnumerateAsCellNotes(cell14.cellIndex))
                                            .Concat(cell23.rectangleDigitBitSet.EnumerateAsCellNotes(cell23.cellIndex))
                                            .Concat(cell24.rectangleDigitBitSet.EnumerateAsCellNotes(cell24.cellIndex)),
                                        additionalRectangleDigit,
                                        excludableCellRegionBitMask,
                                        excludableCellIndexBitSet,
                                        (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                        (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                        (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                        (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
                            }
                        }
                    }
                    else if (cell23.additionalDigitBitSet == cell24.additionalDigitBitSet)
                    {
                        if (cell14.additionalDigitBitSet == SudokuBoardCellDigitBitSet.None)
                        {
                            // 1) cell23 と cell24 は共に追加数字が一つのみであり、それらの追加数字は一致しており、かつ
                            // 2) cell14 に追加数字はない。
                            // => cell23 と cell24 の共通のハウスから数字の候補を排除可能なアボイダブル・レクタングル タイプ2が成立している。

                            var excludableCellRegionBitMask =
                                SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell23.cellIndex)
                                & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cell24.cellIndex)
                                & ~cell23.cellIndex.ToCellIndexBitSet()
                                & ~cell24.cellIndex.ToCellIndexBitSet();
                            var additionalRectangleDigit = cell24.additionalDigitBitSet.AsSingleCellDigit();
                            var additionalDigitCellIndexBitSet = cell23.cellIndex.ToCellIndexBitSet() | cell24.cellIndex.ToCellIndexBitSet();
                            var excludableCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(additionalRectangleDigit) & excludableCellRegionBitMask;
                            if (excludableCellIndexBitSet != 0)
                            {
                                var (rectangleCellIndexBitSet, lineHouseBitMask, blockHouseBitMask) = DeadlyPatternHelper.GetRectangleBitPatterns(row1, row2, column3, column4);
                                yield return
                                    GetOperationObject(
                                        rectangleDigitBitSet,
                                        rectangleCellIndexBitSet,
                                        additionalDigitCellIndexBitSet,
                                        lineHouseBitMask,
                                        blockHouseBitMask,
                                        Enumerable.Empty<SudokuBoardCellPositionDigit>()
                                            .Append(new SudokuBoardCellPositionDigit(cellIndex13, rectangleDigitA))
                                            .Concat(cell14.rectangleDigitBitSet.EnumerateAsCellNotes(cell14.cellIndex))
                                            .Concat(cell23.rectangleDigitBitSet.EnumerateAsCellNotes(cell23.cellIndex))
                                            .Concat(cell24.rectangleDigitBitSet.EnumerateAsCellNotes(cell24.cellIndex)),
                                        additionalRectangleDigit,
                                        excludableCellRegionBitMask,
                                        excludableCellIndexBitSet,
                                        (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                        (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                        (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                        (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One));
                            }
                        }
                    }
                    else
                    {
                        // アボイダブル・レクタングル タイプ2が成立していない。
                    }
                }
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                UInt128 rectangleCellIndexBitSet,
                UInt128 additionalDigitCellIndexBitSet,
                UInt128 lineHouseBitMask,
                UInt128 blockHouseBitMask,
                IEnumerable<SudokuBoardCellPositionDigit> rectangleCellNotes,
                SudokuBoardCellDigit excludableDigit,
                UInt128 excludableCellIndexBitMask,
                UInt128 excludableCellIndexBitSet,
                (string houseName, int order) rowHouse1,
                (string houseName, int order) rowHouse2,
                (string houseName, int order) columnHouse3,
                (string houseName, int order) columnHouse4)
            {
                return
                    new AvoidableRectangleTypeTwoOperation(
                        excludableCellIndexBitSet.EnumerateAsCellNotes(excludableDigit),
                        (rectangleCellIndexBitSet & ~excludableCellIndexBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((lineHouseBitMask & ~rectangleCellIndexBitSet & ~excludableCellIndexBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseBitMask & ~lineHouseBitMask & ~excludableCellIndexBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4))
                            .Concat(excludableCellIndexBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        rectangleCellNotes.Select(cellNote => (cellNote, SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Concat(additionalDigitCellIndexBitSet.EnumerateAsCellNoteEffects(excludableDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType2)),
                        GetDescriptionBuilder(
                            rectangleDigitBitSet,
                            additionalDigitCellIndexBitSet,
                            excludableDigit,
                            rowHouse1,
                            rowHouse2,
                            columnHouse3,
                            columnHouse4));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                    UInt128 additionalDigitCellIndexBitSet,
                    SudokuBoardCellDigit excludableDigit,
                    (string houseName, int order) rowHouse1,
                    (string houseName, int order) rowHouse2,
                    (string houseName, int order) columnHouse3,
                    (string houseName, int order) columnHouse4)
                {
                    return
                        () =>
                        {
#if DEBUG
                            System.Diagnostics.Debug.Assert(additionalDigitCellIndexBitSet.GetPopCount() == 2);
#endif
                            var rectangleDigitsText = string.Join(", ", rectangleDigitBitSet.EnumerateAsCellDigitTexts());
                            var excludableDigitText = excludableDigit.ToCellDigitText();
                            var additionalDigitCellPositionsText = string.Join(", ", additionalDigitCellIndexBitSet.EnumerateAsCellPositionTexts());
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
                                $"以下の条件が成立しているので、アボイダブル・レクタングル タイプ2が成立しています。\n" +
                                $"1) {rowHouseNamesText} と {columnHouseNamesText} の交差点のうち {additionalDigitCellPositionsText} 以外の二つのマスが以下の条件を満たしており、かつ\n" +
                                $"  a) 初期配置以外で {rectangleDigitsText} の何れかで確定している、または\n" +
                                $"  b) 未確定であり、数字の候補が {rectangleDigitsText} だけである。\n" +
                                $"2) {additionalDigitCellPositionsText} の二つのマスが以下の条件を満たしており、かつ\n" +
                                $"  a) 未確定であり、かつ\n" +
                                $"  b) 数字の候補に {rectangleDigitsText} の少なくともどちらかと {excludableDigitText} のみが存在する。\n" +
                                $"3) {rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっている。\n" +
                                $"\n" +
                                $"ここで、「{additionalDigitCellPositionsText} のどちらのマスの数字も {excludableDigitText} ではない」という仮定をしてみます。\n" +
                                $"すると、{rowHouseNamesText} と {columnHouseNamesText} の交差点の四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                                $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、確実に複数の解が存在します。\n" +
                                $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                $"「{additionalDigitCellPositionsText} のどちらのマスの数字も {excludableDigitText} ではない」という仮定が誤っていることになります。\n" +
                                $"故に、{additionalDigitCellPositionsText} のどちらかには {excludableDigitText} が入ります。\n" +
                                $"\n" +
                                $"したがって、{additionalDigitCellPositionsText} の二つのマスとハウスを共有する他のマスの数字は {excludableDigitText} ではあり得ないので、" +
                                $"それらのマスの数字の候補から {excludableDigitText} を排除します。";
                        };
                }
            }
        }
    }
}
