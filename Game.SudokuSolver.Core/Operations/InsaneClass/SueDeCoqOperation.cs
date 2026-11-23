using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Game.SudokuSolver.Operations.InsaneClass
{
    /// <summary>
    /// Sue de Coq (スー・デ・コック) のオペレーションのクラスです。
    /// </summary>
    /// <remarks>
    /// <list type="bullet">
    /// <item>
    /// <term>参考文献</term>
    /// <description>
    /// <see href="https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates">【コラム】Sue De Coq の一般化 - 3. 追加候補が重複している！</see>/></description>
    /// </item>
    /// </list>
    /// </remarks>
    internal sealed partial class SueDeCoqOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private SueDeCoqOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "スー・デ・コック (Su de Coq)",
                  SudokuBoardDifficultyLevel.Insane,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なスー・デ・コックの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// スー・デ・コックが適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // 基本的な考え方は、ブロックハウスと、それと交差するライン (行または列) ハウスの上で N 国同盟を作るというもの。
            // ブロックハウスとラインハウスが交差するセルの集合を交差部、ラインハウス上を除くブロックハウス上のセルの集合をブロックウィング、ブロックハウス上を除くラインハウス上のセルの集合をラインウィングと呼称する。
            // 以下の条件で Su de Coq が成立する。
            // 1) 交差部から選んだ数字の候補の数が N 個以下のセルの集合を C とし、かつ
            // 2) ブロックウィングから選んだ数字の候補の数が N 個以下のセルの集合を Cb とし、かつ
            // 3) ラインウィングから選んだ数字の候補の数が N 個以下のセルの集合を Cr とし、かつ
            // 4) C に含まれるセルの数字の候補の和集合を D とし、かつ
            // 5) Cb に含まれるセルの数字の候補の和集合を Db とし、かつ
            // 6) Cr に含まれるセルの数字の候補の和集合を Dr とし、かつ
            // 7) |D| + |Db ＼ D| + |Dr ＼ D| = N であり、かつ
            // 8) D ∩ Db ∩ Dr = Ø (空集合) である場合。
            //
            // 【この条件で Su de Coq が成立する理由】
            // 同一ハウス内のセルの数字は排他的であるので、C ∪ Cb のセルの数字は互いに排他的であり、同じく C ∪ Cr のセルの数字も互いに排他的である。
            // あとは、Cb ∪ Cb のセルの数字も互いに排他的であると示せれば、選ばれた N 個のセルが全て互いに排他的であると言える。
            //
            // そこで、次に、Cb と Cb のセルの数字も互いに排他的、つまり重複することはないことを示す。
            // 任意の数字 d について、以下に場合分けをする。
            // a) d ∉ C, d ∉ Db, d ∉ Dr である場合
            //   => そもそもどのセルにも含まれていないので重複した数字であるはずがない。
            // b) d ∉ C, d ∉ Db, d ∈ Dr である場合
            //   => 自明に重複することはない。
            // c) d ∉ C, d ∈ Db, d ∉ Dr である場合
            //   => 自明に重複することはない。
            // d) d ∉ C, d ∈ Db, d ∈ Dr である場合
            //   => Db と Dr に同じ数字 d が含まれているが、C には含まれていない。
            //      ブロックウィングとラインウィングは共通の領域がないので、例え Cb のどのセルの数字が d であっても Cr のどのセルの数字が d かには全く影響がない。その逆もまた同じである。
            //      例えば d が 5 で、Cb の何れかの数字に 5 が入るのなら、Cr の何れかには 5'(ダッシュ) という名称が似ているだけの別のモノが入ると考えれば、重複していないと考えることが出来る。
            //      それに、実際、条件 7 により、5 と 5' も含めた上で合計 N 個の数字になっている。
            // e) d ∈ C, d ∉ Db, d ∉ Dr である場合
            //   => 自明に重複することはない。
            // f) d ∈ C, d ∉ Db, d ∈ Dr である場合
            //   => 自明に重複することはない。
            // g) d ∈ C, d ∈ Db, d ∉ Dr である場合
            //   => 自明に重複することはない。
            // h) d ∈ C, d ∈ Db, d ∈ Dr である場合
            //   => 条件 8 によりこれはあり得ない。
            //
            // 前述により、全ての数字に対して Cb と Cr の何れのセルに入る数字も排他的であることを示すことが出来たので、
            // C ∪ Cb ∪ Cr 内の何れのセルも同じ数字が入ることはない。(前述のケース d のような 5 と 5' のような数字は別なモノとして扱う)
            //
            // 【排除される数字の候補】
            // ブロックハウスから C ∪ Cb を除くセルの数字の候補からは、d ∈ Db ∪ (D ＼ Dr) である全ての数字 d を排除出来る。
            // ラインハウスからから C ∪ Cr を除くセルの数字の候補からは、d ∈ Dr ∪ (D ＼ Db) である全ての数字 d を排除出来る。

            var keyCellIIndexesBuffer = ArrayPool<SudokuBoardCellIndex>.Shared.Rent(15);
            try
            {
                var excludedCellNotesBuffer = ArrayPool<SudokuBoardCellPositionDigit>.Shared.Rent(135);
                try
                {
                    for (var block = SudokuBoardCellBlock.MinValue; block <= SudokuBoardCellBlock.MaxValue; ++block)
                    {
                        // 行ハウスの検索
                        for (var rowOffset = SudokuBoardCellBlockRow.MinValue; rowOffset <= SudokuBoardCellBlockRow.MaxValue; ++rowOffset)
                        {
                            var row = SudokuBoardCellGeometry.GetRow(block, rowOffset);
                            var operations =
                                EnumerateMatchedPatternsByHouse(
                                    ws,
                                    block,
                                    SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block),
                                    SudokuBoardCellGeometry.GetRowCellIndexBitSet(row),
                                    block.ToHouseName(),
                                    row.ToHouseName(),
                                    keyCellIIndexesBuffer,
                                    excludedCellNotesBuffer);
                            foreach (var operation in operations)
                                yield return operation;
                        }

                        // 列ハウスの検索
                        for (var columnOffset = SudokuBoardCellBlockColumn.MinValue; columnOffset <= SudokuBoardCellBlockColumn.MaxValue; ++columnOffset)
                        {
                            var column = SudokuBoardCellGeometry.GetColumn(block, columnOffset);
                            var operations =
                                EnumerateMatchedPatternsByHouse(
                                    ws,
                                    block,
                                    SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block),
                                    SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column),
                                    block.ToHouseName(),
                                    column.ToHouseName(),
                                    keyCellIIndexesBuffer,
                                    excludedCellNotesBuffer);
                            foreach (var operation in operations)
                                yield return operation;
                        }
                    }
                }
                finally
                {
                    ArrayPool<SudokuBoardCellPositionDigit>.Shared.Return(excludedCellNotesBuffer);
                }
            }
            finally
            {
                ArrayPool<SudokuBoardCellIndex>.Shared.Return(keyCellIIndexesBuffer);

            }

            static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse(
                SudokuBoardWorkspace ws,
                SudokuBoardCellBlock block,
                UInt128 blockHouseMask,
                UInt128 columnOrRowHouseMask,
                string blockHouseName,
                string columnOrRowHouseName,
                Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
                Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(block is >= SudokuBoardCellBlock.MinValue and <= SudokuBoardCellBlock.MaxValue);
#endif
                foreach (var operation in EnumerateMatchedPatternsByHouse4(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse5(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse6(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse7(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse8(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse9(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse10(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse11(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse12(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
                foreach (var operation in EnumerateMatchedPatternsByHouse13(ws, block, blockHouseMask, columnOrRowHouseMask, blockHouseName, columnOrRowHouseName, keyCellIIndexesBuffer, excludedCellNotesBuffer))
                    yield return operation;
            }
        }

        /// <summary>
        /// 指定されたセルの位置のビット集合から、未確定かつ数字の候補が指定された数以下のセルの位置を配列に格納します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="maxCellNoteCount">
        /// セルの数字の候補の数の最大値を示す <see cref="int"/> 値です。
        /// </param>
        /// <param name="cellBitSet">
        /// セルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値の格納先の配列です。
        /// </param>
        /// <returns>
        /// セルの位置を格納した配列とその実際の長さを示す <see cref="ReadOnlyMemory{T}"/> 値です。
        /// </returns>
        private static ReadOnlyMemory<SudokuBoardCellIndex> ExtractKeyCells(SudokuBoardWorkspace ws, [ConstantExpected(Min = 4, Max = 13)] int maxCellNoteCount, UInt128 cellBitSet, Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer)
        {
            var destinationBuffer = keyCellIIndexesBuffer.Span;
            var length = 0;
            while (cellBitSet != 0)
            {
                var cellIndex = cellBitSet.GetOneCellIndex();
                if (!ws.IsDetermined(cellIndex) && (maxCellNoteCount >= 9 || ws.GetCellNoteDigitBitSet(cellIndex).GetPopCount() <= maxCellNoteCount))
                    destinationBuffer[length++] = cellIndex;
                cellBitSet &= ~cellIndex.ToCellIndexBitSet();
            }

            return keyCellIIndexesBuffer[..length];
        }

        /// <summary>
        /// 指定されたセルの位置の集合から、各セルの候補の数字の和集合を取得します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="cellIndexBitSet">
        /// セルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたセルの何れかの候補である数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> です。
        /// </returns>
        private static SudokuBoardCellDigitBitSet GetUnionDigitBitSet(SudokuBoardWorkspace ws, UInt128 cellIndexBitSet)
        {
            var digitBitSet = SudokuBoardCellDigitBitSet.None;
            while (cellIndexBitSet != 0)
            {
                var cellIndex = cellIndexBitSet.GetOneCellIndex();
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(cellIndex));
#endif
                digitBitSet |= ws.GetCellNoteDigitBitSet(cellIndex);
                cellIndexBitSet &= ~cellIndex.ToCellIndexBitSet();
            }

            return digitBitSet;
        }

        /// <summary>
        /// 指定されたセルの位置のビット集合と候補の数字のビット集合から、セルの位置と候補の数字の組み合わせを求めて配列に格納します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="cellIndexBitSet">
        /// セルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="cellNoteDigitBitSet">
        /// セルの数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="cellNoteDigitsBuffer">
        /// セルの位置と数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値の格納先の配列です。
        /// </param>
        /// <returns>
        /// セルの位置を格納した配列とその実際の長さを示す <see cref="Memory{T}"/> 値です。
        /// </returns>
        private static ReadOnlyMemory<SudokuBoardCellPositionDigit> SearchCellNotes(SudokuBoardWorkspace ws, UInt128 cellIndexBitSet, SudokuBoardCellDigitBitSet cellNoteDigitBitSet, Memory<SudokuBoardCellPositionDigit> cellNoteDigitsBuffer)
        {
            var length = 0;
            cellIndexBitSet &= ~ws.DeterminedCellBitSet;
            while (cellIndexBitSet != 0)
            {
                var cellIndex = cellIndexBitSet.GetOneCellIndex();
                var digitBitSet = cellNoteDigitBitSet & ws.GetCellNoteDigitBitSet(cellIndex);
                while (digitBitSet != 0)
                {
                    var digit = digitBitSet.GetOneCellDigit();
                    cellNoteDigitsBuffer.Span[length++] = new SudokuBoardCellPositionDigit(cellIndex, digit);
                    digitBitSet &= ~digit.ToCellDigitBitSet();
                }

                cellIndexBitSet &= ~cellIndex.ToCellIndexBitSet();
            }

            return cellNoteDigitsBuffer[..length];
        }
    }
}
