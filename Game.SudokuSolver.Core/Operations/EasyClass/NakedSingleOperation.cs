using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.EasyClass
{
    /// <summary>
    /// ネイキッドシングルのオペレーションのクラスです。
    /// </summary>
    internal sealed class NakedSingleOperation
        : SudokuBoardDetermineCellOperation
    {
        private NakedSingleOperation(
            SudokuBoardCellPositionDigit determinedCell,
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            Func<string> descriptionBuilder)
            : base(
                  "一択マス (Naked Single)",
                  SudokuBoardDifficultyLevel.Easy,
                  determinedCell,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能な一択マスの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// 一択マスの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// 一択マスが適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // あるセル C とある数字 D に対して、
            // C の数字の候補が D ただ一つである場合
            // => C の数字は D で確定する。

            for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex <= SudokuBoardCellIndex.MaxValue; ++cellIndex)
            {
                if (!ws.IsDetermined(cellIndex))
                {
                    var cellNoteDigitBitSet = ws.GetCellNoteDigitBitSet(cellIndex);
                    if (!ws.IsDetermined(cellIndex) && cellNoteDigitBitSet.IsSingleBit())
                    {
                        var cellDigit = cellNoteDigitBitSet.AsSingleCellDigit();
                        var excludedCellNotes =
                            ws.GetCellIndexBitSetForExcludedNoteDigit(cellIndex, cellDigit)
                            .EnumerateAsCellNotes(cellDigit)
                            .ToArray();
#if DEBUG
                        System.Diagnostics.Debug.Assert(ws.CanCetermineCell(cellIndex, cellDigit));
#endif
                        yield return
                            new NakedSingleOperation(
                                new SudokuBoardCellPositionDigit(cellIndex, cellDigit),
                                excludedCellNotes,
                                Enumerable.Empty<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)>()
                                    .ConcatIf(excludedCellNotes.Length > 0, SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cellIndex).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                GetDescriptionBuilder(cellIndex, cellDigit, excludedCellNotes.Length > 0));
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit cellDigit, bool existExcludedCellNotes)
            {
                return
                    () =>
                    {
                        var determinedCellPositionText = cellIndex.ToFriendlyString();
                        var determinedCellDigitText = cellDigit.ToCellDigitText();
                        return
                            $"{determinedCellPositionText}のマスの数字の候補は {determinedCellDigitText} しかないため、" +
                            $"{determinedCellPositionText}の数字は {determinedCellDigitText} に確定します。" +
                            $"{(existExcludedCellNotes ? $"\nそれとともに、確定したマスと同じハウスに属する別のマスの数字の候補から {determinedCellDigitText} を排除します。" : "")}";
                    };
            }
        }
    }
}
