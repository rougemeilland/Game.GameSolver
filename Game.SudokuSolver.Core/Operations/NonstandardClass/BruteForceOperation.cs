using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.NonstandardClass
{
    /// <summary>
    /// 総当たりのオペレーションのクラスです。
    /// </summary>
    internal sealed class BruteForceOperation
        : SudokuBoardDetermineCellOperation
    {
        private BruteForceOperation(
            SudokuBoardCellPositionDigit determinedCell,
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            Func<string> descriptionBuilder)
            : base(
                  "総当たり (Brute Force)",
                  SudokuBoardDifficultyLevel.Nonstandard,
                  determinedCell,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能な総当たりの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// 総当たりの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// 総当たりが適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある C に対して、
            // C の数字の候補の全てに対して論証を試みる。
            // このパターンは、強制チェーンの手法すら適用できないケース、特に複数の解答が存在するケースを想定している。

            // 全ての未確定セルとそのセルの数字の候補を洗い出して配列化する。
            // 配列の順番は、その数字の候補が確定することによって排除出来る数字の候補の数が多いものを優先とする。
            // ※ excludedCellNoteCount には確定される数字の候補自身も含まれているが、excludedCellNoteCount 同士の比較にしか使用されないため、特に除外はしていない。
            var targetItems =
                (~ws.DeterminedCellBitSet & SudokuBoardCellGeometry.AllCellIndexBitSet)
                .EnumerateAsCellIndexes()
                .Select(cellIndex => (cellIndex, visibleCellsBitSet: SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cellIndex)))
                .SelectMany(cell => ws.GetCellNoteDigitBitSet(cell.cellIndex).EnumerateAsCellDigits(), (cell, cellNoteDigit) => (cell.cellIndex, cellNoteDigit, excludedCellNoteCount: (ws.GetUndeterminedCellIndexBitSet(cellNoteDigit) & cell.visibleCellsBitSet).GetPopCount()))
                .OrderByDescending(item => item.excludedCellNoteCount)
                .ThenBy(item => item.cellIndex)
                .ThenBy(item => item.cellNoteDigit)
                .Select(item => (item.cellIndex, item.cellNoteDigit));
            foreach (var (cellIndex, cellNoteDigit) in targetItems)
            {
                var excludedCellNotes =
                    ws.GetCellIndexBitSetForExcludedNoteDigit(cellIndex, cellNoteDigit)
                    .EnumerateAsCellNotes(cellNoteDigit)
                    .ToArray();
#if DEBUG
                System.Diagnostics.Debug.Assert(ws.CanCetermineCell(cellIndex, cellNoteDigit));
#endif
                yield return
                    new BruteForceOperation(
                        new SudokuBoardCellPositionDigit(cellIndex, cellNoteDigit),
                        excludedCellNotes,
                        Enumerable.Empty<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)>()
                            .ConcatIf(excludedCellNotes.Length > 0, SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cellIndex).EnumerateAsCellIndexes().Select(cellIndex => (cellIndex, SudokuBoardCellBackgroundEffect.NegativelyHighlighted))),
                        GetDescriptionBuilder(ws, cellIndex, cellNoteDigit));

            }

            static Func<string> GetDescriptionBuilder(SudokuBoardWorkspace ws, SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit cellNoteDigit)
            {
                return
                    () =>
                    {
                        var determinedCellPosiionText = cellIndex.ToFriendlyString();
                        var undeterminedCellDigitsText = string.Join(", ", ws.GetCellNoteDigitBitSet(cellIndex).EnumerateAsCellDigitTexts());
                        var determinedCellDigitText = cellNoteDigit.ToCellDigitText();
                        return
                            $"適用できる定石がないため、{determinedCellPosiionText}のマスの数字の候補 {undeterminedCellDigitsText} のうち、" +
                            $"{determinedCellDigitText} を仮に確定します。";
                    };
            }
        }
    }
}
