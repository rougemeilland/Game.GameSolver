using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.HardClass
{
    /// <summary>
    /// ユニーク・レクタングル タイプ4のオペレーションのクラスです。
    /// </summary>
    internal sealed class UniqueRectangleTypeFourOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private UniqueRectangleTypeFourOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "ユニーク・レクタングル タイプ4 (Unique Rectangle Type 4)",
                  SudokuBoardDifficultyLevel.Hard,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なユニーク・レクタングル タイプ4の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ4の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// ユニーク・レクタングル タイプ4が適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2 が存在し、かつ
            // 3) R1, R2 と C1, C2 の合計四つの交点のセルの数字の候補には D1, D2 が含まれており、かつ
            // 4) R1 と C1, C2 の合計二つの交点のセル (P1, P2) の数字の候補に D1, D2 が含まれており、かつ
            // 5) R2 と C1, C2 の合計二つの交点のセルの数字の候補は D1, D2 のみであり、かつ
            // 6) 以下の条件のうちどちらかだけが成立し、かつ
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // 7) P1, P2 が共有するハウス H において、D1 が入り得るのが P1, P2 の何れかのみである場合。
            // このような状況において、P1, P2 の何れかには D2 が入ると仮定すると、P1 と P2 の数字が D1, D2 の何れかになり禁じ手パターンが成立してしまい複数解が存在してしまうので、P1, P2 の何れにも D2 は入り得ない。
            // したがって、P1, P2 の数字の候補から D2 を排除できる。
            // ※ この論法は行と列を言い換えても成立する。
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
                for (var scanningLockedRectangleDigit = cell13.cellNoteDigitBitSet; scanningLockedRectangleDigit != SudokuBoardCellDigitBitSet.None;)
                {
                    var lockedRectangleDigit = scanningLockedRectangleDigit.GetOneCellDigit();
                    var excludableRectangleDigit = (cell13.cellNoteDigitBitSet & ~lockedRectangleDigit.ToCellDigitBitSet()).AsSingleCellDigit();
                    var lockedRectangleDigitCellBitSet = ws.GetUndeterminedCellIndexBitSet(lockedRectangleDigit);

                    var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                    var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                    if (cell14.cellNoteDigitBitSet.GetPopCount() == 2 && (lockedRectangleDigitCellBitSet & rowHouseMask2).GetPopCount() == 2)
                    {
                        // 1) row1 の column3, column4 との交点のセル (cell13, cell14) の数字の候補には追加の数字はなく、かつ
                        // 2) row2 において、レクタングルを構成している数字の一つ  lockedRectangleDigit を候補に持つセルは cell23, cell24 の二つしかない。
                        // => ユニーク・レクタングル タイプ4 が成立しているので、cell23 および cell24 の数字の候補からレクタングルを構成するもう一つの数字 excludableRectangleDigit を排除できる。

                        // ※ 厳密には cell23 と cell24 が同一ブロックにある場合にそのブロック上で数字 lockedRectangleDigit を候補に持つセルが cell23 と cell24 のみである場合に excludableRectangleDigit を排除することもできるが、
                        //    その条件判断を省略してもより発見が容易な他の手法 (ボックスライン・リダクション) によって row2 上のユニーク・レクタングル タイプ4に帰結し結論も同じであるので、本実装ではブロックハウスでのチェックは行わない。

                        var block13 = SudokuBoardCellGeometry.GetBlock(cell13.cellIndex);
                        var block14 = SudokuBoardCellGeometry.GetBlock(cell14.cellIndex);
                        var block23 = SudokuBoardCellGeometry.GetBlock(cell23.cellIndex);
                        var block24 = SudokuBoardCellGeometry.GetBlock(cell24.cellIndex);
                        var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                        var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                        var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block13);
                        var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block14);
                        var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block23);
                        var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block24);
                        var rowHouseMask = rowHouseMask1 | rowHouseMask2;
                        var columnHouseMask = columnHouseMask3 | columnHouseMask4;
                        yield return
                            GetOperationObject(
                                lockedRectangleDigit,
                                excludableRectangleDigit,
                                rowHouseMask & columnHouseMask,
                                rowHouseMask2,
                                rowHouseMask | columnHouseMask,
                                (blockHouseMask13 & blockHouseMask14)
                                    | (blockHouseMask23 & blockHouseMask24)
                                    | (blockHouseMask13 & blockHouseMask23)
                                    | (blockHouseMask14 & blockHouseMask24),
                                (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                row2.ToHouseName());
                    }
                    else if (cell23.cellNoteDigitBitSet.GetPopCount() == 2 && (lockedRectangleDigitCellBitSet & columnHouseMask4).GetPopCount() == 2)
                    {
                        // 1) column3 の row1, row2 との交点のセル (cell13, cell23) の数字の候補には追加の数字はなく、かつ
                        // 2) column4 において、レクタングルを構成している数字の一つ  lockedRectangleDigit を候補に持つセルは cell14, cell24 の二つしかない。
                        // => ユニーク・レクタングル タイプ4 が成立しているので、cell14 および cell24 の数字の候補からレクタングルを構成するもう一つの数字 excludableRectangleDigit を排除できる。

                        // ※ 厳密には cell14 と cell24 が同一ブロックにある場合にそのブロック上で数字 lockedRectangleDigit を候補に持つセルが cell13 と cell24 のみである場合に excludableRectangleDigit を排除することもできるが、
                        //    その条件判断を省略してもより発見が容易な他の手法 (ボックスライン・リダクション) によって column4 上のユニーク・レクタングル タイプ4に帰結し結論も同じであるので、本実装ではブロックハウスでのチェックは行わない。

                        var block13 = SudokuBoardCellGeometry.GetBlock(cell13.cellIndex);
                        var block14 = SudokuBoardCellGeometry.GetBlock(cell14.cellIndex);
                        var block23 = SudokuBoardCellGeometry.GetBlock(cell23.cellIndex);
                        var block24 = SudokuBoardCellGeometry.GetBlock(cell24.cellIndex);
                        var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                        var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                        var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block13);
                        var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block14);
                        var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block23);
                        var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block24);
                        var rowHouseMask = rowHouseMask1 | rowHouseMask2;
                        var columnHouseMask = columnHouseMask3 | columnHouseMask4;
                        yield return
                            GetOperationObject(
                                lockedRectangleDigit,
                                excludableRectangleDigit,
                                rowHouseMask & columnHouseMask,
                                columnHouseMask4,
                                rowHouseMask | columnHouseMask,
                                (blockHouseMask13 & blockHouseMask14)
                                    | (blockHouseMask23 & blockHouseMask24)
                                    | (blockHouseMask13 & blockHouseMask23)
                                    | (blockHouseMask14 & blockHouseMask24),
                                (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                column4.ToHouseName());
                    }
                    else
                    {
                        // ユニーク・レクタングル タイプ4 は成立しない。
                    }

                    scanningLockedRectangleDigit &= ~lockedRectangleDigit.ToCellDigitBitSet();
                }
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigit lockedRectangleDigit,
                SudokuBoardCellDigit excludableRectangleDigit,
                UInt128 rectangleCellIndexBitSet,
                UInt128 lockedHouseBitMask,
                UInt128 linkHouseMask,
                UInt128 blockHouseMask,
                (string houseName, int order) baseLine,
                (string houseName, int order) parallelLineToBaseline,
                (string houseName, int order) coverLine1,
                (string houseName, int order) coverLine2,
                string lockedHouseName)
            {
                return
                    new UniqueRectangleTypeFourOperation(
                        (rectangleCellIndexBitSet & lockedHouseBitMask).EnumerateAsCellNotes(excludableRectangleDigit),
                        rectangleCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((lockedHouseBitMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                            .Concat((linkHouseMask & ~lockedHouseBitMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseMask & ~linkHouseMask & ~lockedHouseBitMask & ~rectangleCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4)),
                        rectangleCellIndexBitSet.EnumerateAsCellNoteEffects(lockedRectangleDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType1)
                            .Concat(rectangleCellIndexBitSet.EnumerateAsCellNoteEffects(excludableRectangleDigit, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                        GetDescriptionBuilder(
                            lockedRectangleDigit,
                            excludableRectangleDigit,
                            rectangleCellIndexBitSet,
                            lockedHouseBitMask,
                            baseLine,
                            parallelLineToBaseline,
                            coverLine1,
                            coverLine2,
                            lockedHouseName));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit lockedRectangleDigit,
                    SudokuBoardCellDigit excludableRectangleDigit,
                    UInt128 rectangleCellIndexBitSet,
                    UInt128 lockedHouseBitMask,
                    (string houseName, int order) baseLine,
                    (string houseName, int order) parallelLineToBaseline,
                    (string houseName, int order) coverLine1,
                    (string houseName, int order) coverLine2,
                    string lockedHouseName)
                {
                    return
                        () =>
                        {
                            var rectangleDigitsText =
                                string.Join(
                                    ", ",
                                    Enumerable.Empty<SudokuBoardCellDigit>()
                                    .Append(lockedRectangleDigit)
                                    .Append(excludableRectangleDigit)
                                    .OrderBy(digit => digit)
                                    .Select(digit => digit.ToCellDigitText()));
                            var lockedRectangleDigitText = lockedRectangleDigit.ToCellDigitText();
                            var anotherRectangleDigitText = excludableRectangleDigit.ToCellDigitText();
                            var rectangleCellPositionsText = string.Join(", ", rectangleCellIndexBitSet.EnumerateAsCellPositionTexts());
                            var baseLineCornerCellPositionsText = string.Join(", ", (rectangleCellIndexBitSet & lockedHouseBitMask).EnumerateAsCellPositionTexts());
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
                                $"以下の条件が成立しているので、ユニーク・レクタングル タイプ4が成立しています。\n" +
                                $"1) {parallelLineToBaseline.houseName} で {coverLineHouseNamesText} との交差点の二つのマスの数字の候補は {rectangleDigitsText} のみで、かつ\n" +
                                $"2) {baseLine.houseName} で {coverLineHouseNamesText} との交差点 ({baseLineCornerCellPositionsText}) の二つの何れのマスの数字の候補にも {rectangleDigitsText} が存在し、かつ\n" +
                                $"3) {baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっており、かつ\n" +
                                $"4) {lockedHouseName}で数字 {lockedRectangleDigitText} を候補に持つマスは {baseLineCornerCellPositionsText} の二つのみである\n" +
                                $"\n" +
                                $"ここで、「{baseLineCornerCellPositionsText}のどちらかのマスに {anotherRectangleDigitText} が入る」という仮定をしてみます。\n" +
                                $"{lockedHouseName}において {lockedRectangleDigitText} は {baseLineCornerCellPositionsText} のどちらかのマスにしか入り得ないので、" +
                                $"{baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点にある四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                                $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                                $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                $"「{baseLineCornerCellPositionsText}のどちらかのマスに {anotherRectangleDigitText} が入る」という仮定が誤っていることになります。\n" +
                                $"\n" +
                                $"したがって、{baseLineCornerCellPositionsText}のどちらのマスにも {anotherRectangleDigitText} は入り得ないので、" +
                                $"{baseLineCornerCellPositionsText} の両方のマスの数字の候補から {anotherRectangleDigitText} を排除します。";
                        };
                }
            }
        }
    }
}
