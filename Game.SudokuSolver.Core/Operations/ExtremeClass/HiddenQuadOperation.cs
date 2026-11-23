using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// 隠れ四国同盟のオペレーションのクラスです。
    /// </summary>
    internal sealed class HiddenQuadOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private HiddenQuadOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "隠れ四国同盟 (Hidden Quadruple)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能な隠れ四国同盟の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// 隠れ四国同盟の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// 隠れ四国同盟が適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // あるハウス H と ある四つの数字 D1, D2, D3, D4 とある四つのセル C1, C2, C3, C4 に対して、
            // H 内に数字の候補として D1, D2, D3, D4 の何れかを持つセルが C1, C2, C3, C4 のみの場合
            // => C1, C2, C3, C4 の数字はそれぞれ D1, D2, D3, D4 の何れかであるので、C1, C2, C3, C4 の D1, S2, D3, D4 以外の数字の候補を排除することが出来る。

            // ブロックハウスの検索
            for (var block = SudokuBoardCellBlock.MinValue; block <= SudokuBoardCellBlock.MaxValue; ++block)
            {
                var operations =
                    EnumerateMatchedPatternsByHouse(
                        ws,
                        SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block),
                        block.ToHouseName(),
                        SudokuBoardCellGeometry.GetCellIndexes(block).Span);
                foreach (var operation in operations)
                    yield return operation;
            }

            // 行ハウスの検索
            for (var row = SudokuBoardCellRow.MinValue; row <= SudokuBoardCellRow.MaxValue; ++row)
            {
                var operations =
                    EnumerateMatchedPatternsByHouse(
                        ws,
                        SudokuBoardCellGeometry.GetRowCellIndexBitSet(row),
                        row.ToHouseName(),
                        SudokuBoardCellGeometry.GetCellIndexes(row).Span);
                foreach (var operation in operations)
                    yield return operation;
            }

            // 列ハウスの検索
            for (var column = SudokuBoardCellColumn.MinValue; column <= SudokuBoardCellColumn.MaxValue; ++column)
            {
                var operations =
                    EnumerateMatchedPatternsByHouse(
                        ws,
                        SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column),
                        column.ToHouseName(),
                        SudokuBoardCellGeometry.GetCellIndexes(column).Span);
                foreach (var operation in operations)
                    yield return operation;
            }

            static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse(SudokuBoardWorkspace ws, UInt128 houseMask, string houseName, ReadOnlySpan<SudokuBoardCellIndex> houseCellIndexes)
            {
                for (var keyCellDigitA = SudokuBoardCellDigit.MinValue; keyCellDigitA <= SudokuBoardCellDigit.MaxValue - 3; ++keyCellDigitA)
                {
                    var keyCellIndexBitSetA = ws.GetCellIndexBitSet(keyCellDigitA) & houseMask;
                    if (keyCellIndexBitSetA != 0)
                    {
                        // 指定されたハウスにおいて、keyCellDigitA が何れかのセルの数字の候補に存在する
                        for (var keyCellDigitB = keyCellDigitA + 1; keyCellDigitB <= SudokuBoardCellDigit.MaxValue - 2; ++keyCellDigitB)
                        {
                            var keyCellIndexBitSetB = ws.GetCellIndexBitSet(keyCellDigitB) & houseMask;
                            if (keyCellIndexBitSetB != 0)
                            {
                                // 指定されたハウスにおいて、keyCellDigitB が何れかのセルの数字の候補に存在する
                                for (var keyCellDigitC = keyCellDigitB + 1; keyCellDigitC <= SudokuBoardCellDigit.MaxValue - 1; ++keyCellDigitC)
                                {
                                    var keyCellIndexBitSetC = ws.GetCellIndexBitSet(keyCellDigitC) & houseMask;
                                    if (keyCellIndexBitSetC != 0)
                                    {
                                        // 指定されたハウスにおいて、keyCellDigitC が何れかのセルの数字の候補に存在する
                                        for (var keyCellDigitD = keyCellDigitC + 1; keyCellDigitD <= SudokuBoardCellDigit.MaxValue; ++keyCellDigitD)
                                        {
                                            var keyCellIndexBitSetD = ws.GetCellIndexBitSet(keyCellDigitD) & houseMask;
                                            if (keyCellIndexBitSetD != 0)
                                            {
                                                // 指定されたハウスにおいて、keyCellDigitD が何れかのセルの数字の候補に存在する
                                                var keyCellIndexBitSet = keyCellIndexBitSetA | keyCellIndexBitSetB | keyCellIndexBitSetC | keyCellIndexBitSetD;
                                                if (keyCellIndexBitSet.GetPopCount() == 4u)
                                                {
                                                    // あるハウスにおいて、ある四つの数字が四つのセルのみの候補に存在する
                                                    // => 隠れ四国同盟が成立している
                                                    // ただし、隠れ四国同盟によって排除可能な数字の候補を持つセルが存在するかどうかはまだわからない。

                                                    // 隠れ四国同盟のセルの位置を求める
                                                    var (keyCellIndex1, keyCellIndex2, keyCellIndex3, keyCellIndex4) = keyCellIndexBitSet.SplitAsQuadCellIndexes();

                                                    var keyCellDigitBitSet = keyCellDigitA.ToCellDigitBitSet() | keyCellDigitB.ToCellDigitBitSet() | keyCellDigitC.ToCellDigitBitSet() | keyCellDigitD.ToCellDigitBitSet();
                                                    var keyCellNoteDigitBitSet1 = ws.GetCellNoteDigitBitSet(keyCellIndex1);
                                                    var keyCellNoteDigitBitSet2 = ws.GetCellNoteDigitBitSet(keyCellIndex2);
                                                    var keyCellNoteDigitBitSet3 = ws.GetCellNoteDigitBitSet(keyCellIndex3);
                                                    var keyCellNoteDigitBitSet4 = ws.GetCellNoteDigitBitSet(keyCellIndex4);
                                                    var excludedCellDigitBitSet1 = keyCellNoteDigitBitSet1 & ~keyCellDigitBitSet;
                                                    var excludedCellDigitBitSet2 = keyCellNoteDigitBitSet2 & ~keyCellDigitBitSet;
                                                    var excludedCellDigitBitSet3 = keyCellNoteDigitBitSet3 & ~keyCellDigitBitSet;
                                                    var excludedCellDigitBitSet4 = keyCellNoteDigitBitSet4 & ~keyCellDigitBitSet;
                                                    var excludedCellDigitBitSet = excludedCellDigitBitSet1 | excludedCellDigitBitSet2 | excludedCellDigitBitSet3 | excludedCellDigitBitSet4;
                                                    if (excludedCellDigitBitSet != 0)
                                                    {
                                                        // この時点で、隠れ四国同盟によって排除される数字の候補が存在する

                                                        var excludedCellNotes =
                                                            excludedCellDigitBitSet1.EnumerateAsCellNotes(keyCellIndex1)
                                                            .Concat(excludedCellDigitBitSet2.EnumerateAsCellNotes(keyCellIndex2))
                                                            .Concat(excludedCellDigitBitSet3.EnumerateAsCellNotes(keyCellIndex3))
                                                            .Concat(excludedCellDigitBitSet4.EnumerateAsCellNotes(keyCellIndex4));
                                                        var highlightedCellNotes =
                                                            (keyCellNoteDigitBitSet1 & keyCellDigitBitSet).EnumerateAsCellNotes(keyCellIndex1)
                                                            .Concat((keyCellNoteDigitBitSet2 & keyCellDigitBitSet).EnumerateAsCellNotes(keyCellIndex2))
                                                            .Concat((keyCellNoteDigitBitSet3 & keyCellDigitBitSet).EnumerateAsCellNotes(keyCellIndex3))
                                                            .Concat((keyCellNoteDigitBitSet4 & keyCellDigitBitSet).EnumerateAsCellNotes(keyCellIndex4));
                                                        yield return
                                                            new HiddenQuadOperation(
                                                                excludedCellNotes,
                                                                keyCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                                                                    .Concat((houseMask & ~keyCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2)),
                                                                highlightedCellNotes.ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                                                                GetDescriptionBuilder(
                                                                    houseName,
                                                                    keyCellIndex1,
                                                                    keyCellIndex2,
                                                                    keyCellIndex3,
                                                                    keyCellIndex4,
                                                                    keyCellDigitBitSet));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                static Func<string> GetDescriptionBuilder(
                    string houseName,
                    SudokuBoardCellIndex keyCellIndex1,
                    SudokuBoardCellIndex keyCellIndex2,
                    SudokuBoardCellIndex keyCellIndex3,
                    SudokuBoardCellIndex keyCellIndex4,
                    SudokuBoardCellDigitBitSet keyCellDigitBitSet)
                {
                    return
                        () =>
                        {
                            var keyCellDigitCharsText = string.Join(", ", keyCellDigitBitSet.EnumerateAsCellDigitTexts());
                            var keyCellPositionsText =
                                string.Join(
                                    ", ",
                                    (keyCellIndex1.ToCellIndexBitSet() | keyCellIndex2.ToCellIndexBitSet() | keyCellIndex3.ToCellIndexBitSet() | keyCellIndex4.ToCellIndexBitSet())
                                        .EnumerateAsCellPositionTexts());
                            return
                                $"{houseName}において、四つの数字 {keyCellDigitCharsText} の何れかを候補として含むマスは {keyCellPositionsText} の四つしかないので、" +
                                $"これらのマスには必ず {keyCellDigitCharsText} の何れかが入り、他の数字は入り得ません。\n" +
                                $"したがって、四つのマス {keyCellPositionsText} の数字の候補から {keyCellDigitCharsText} 以外の数字を排除します。";
                        };
                }
            }
        }
    }
}
