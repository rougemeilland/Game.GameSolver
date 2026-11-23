using System;
using System.Collections.Generic;
using System.Linq;
using Game.GameSolver;

namespace Game.SudokuSolver.Operations.InsaneClass
{
    /// <summary>
    /// 強制チェーンのオペレーションのクラスです。
    /// </summary>
    internal sealed class ForcingChainOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private ForcingChainOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            Func<string> descriptionBuilder)
            : base(
                  "強制チェーン (Forcing Chain)",
                  SudokuBoardDifficultyLevel.Insane,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  [],
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能な強制チェーンの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// 強制チェーンの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// 強制チェーンが適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // あるセル C と C の数字の候補のひとつ D において、
            // C の数字を仮に D と仮定して論証を続ける。
            // 論証の結果が失敗であれば D が C の数字の候補であることは排除することが出来る。

            // 【アルゴリズム】
            // 1. セル C と C の数字の候補 D を任意に選ぶ。
            // 2. C の数字を D に仮に確定して論証を続ける。
            // 3. 論証が失敗した場合、C の数字の候補から D を排除して、強制チェーンを完了する。
            // 4. 論証が成功した場合は、別の C と D の組み合わせを探して 2 から繰り返す。
            // 5. 全てのセルの全ての数字の候補に対して論証に失敗した場合、強制チェーンは失敗とする。

            // 全ての未確定セルと数字の候補を洗い出して配列化する。
            var targetItems =
                (~ws.DeterminedCellBitSet & SudokuBoardCellGeometry.AllCellIndexBitSet)
                .EnumerateAsCellIndexes()
                .Select(cellIndex => (cellIndex, visibleCellsBitSet: SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(cellIndex), notes: ws.GetCellNoteDigitBitSet(cellIndex)))
                .SelectMany(cell => cell.notes.EnumerateAsCellDigits(), (cell, cellNoteDigit) => (cell.cellIndex, cellNoteDigit, cellNoteCount: cell.notes.GetPopCount(), excludedCellNoteCount: (ws.GetCellIndexBitSet(cellNoteDigit) & cell.visibleCellsBitSet).GetPopCount()))
                .OrderBy(item => item.cellNoteCount)
                .ThenByDescending(item => item.excludedCellNoteCount)
                .ThenBy(item => item.cellIndex)
                .ThenBy(item => item.cellNoteDigit)
#if DEBUG
                .Select(item =>
                {
                    System.Diagnostics.Debug.Assert(ws.CanCetermineCell(item.cellIndex, item.cellNoteDigit));
                    return item;
                })
#endif
                .Select(item => (item.cellIndex, item.cellNoteDigit));

            // 現在の盤面を文字列の配列に変換する
            var gameBoardSource = new string[SudokuBoardCellIndex.MaxValue - SudokuBoardCellIndex.MinValue + 1];
            for (var index = 0; index < gameBoardSource.Length; ++index)
            {
                gameBoardSource[index] =
                    ws.IsDetermined(index + SudokuBoardCellIndex.FirstValue)
                    ? ws.GetDeterminedCellDigit(index + SudokuBoardCellIndex.FirstValue).ToCellDigitText(false)
                    : string.Empty;
            }

            // 現在の盤面のすべての未確定セルの位置と数字の候補の組み合わせに対して仮確定を行った上で論証を試みる
            foreach (var (cellIndex, cellNoteDigit) in targetItems)
            {
                // あるセルとある数字の候補を仮に確定する
                var copyOfGameBoardSource = new string[gameBoardSource.Length];
                gameBoardSource.AsSpan().CopyTo(copyOfGameBoardSource);
                copyOfGameBoardSource[cellIndex - SudokuBoardCellIndex.FirstValue] = cellNoteDigit.ToCellDigitText(false);

                // 現在の盤面に仮に数字を確定させた盤面を元に新たに数独の盤面を作成して、論証を試みる
                var gameBoard = new SudokuGameBoard(copyOfGameBoardSource);
                var solutions = gameBoard.Solve(1);
                if (solutions.ActualSolutionCount > 0)
                {
                    var solution = solutions.Solutions.Single();
                    if (solution.Status == GameBoardStatus.Failed)
                    {
                        // 論証に失敗した場合
                        var excludedCellNote = new SudokuBoardCellPositionDigit(cellIndex, cellNoteDigit);
                        yield return
                            new ForcingChainOperation(
                                Enumerable.Empty<SudokuBoardCellPositionDigit>().Append(excludedCellNote),
                                Enumerable.Empty<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)>().Append((cellIndex, SudokuBoardCellBackgroundEffect.PrimaryPositivelyHighlighted)),
                                GetDescriptionBuilder(cellIndex, cellNoteDigit));

                        // パフォーマンスの観点から、強制チェーンは最初のひとつの要素を返して打ち切る。
                        yield break;
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit cellNoteDigit)
            {
                return
                    () =>
                    {
                        var excludedCellNotePosiionText = cellIndex.ToFriendlyString();
                        var excludedCellNoteDigitText = cellNoteDigit.ToCellDigitText();
                        return
                            $"{excludedCellNotePosiionText}のマスの数字が {excludedCellNoteDigitText} であると仮定して解答を求めようとしたところ失敗しました。\n" +
                            $"失敗の原因は{excludedCellNotePosiionText}のマスの数字が {excludedCellNoteDigitText} と仮定したことであるため、" +
                            $"{excludedCellNotePosiionText}のマスの数字は {excludedCellNoteDigitText} ではあり得ません。\n" +
                            $"したがって、{excludedCellNotePosiionText}のマスの数字の候補から {excludedCellNoteDigitText} を排除します。";
                    };
            }
        }
    }
}
