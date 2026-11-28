using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Game.SudokuSolver
{
    internal static class SudokuBoardWorkspaceExtensions
    {
        /// <summary>
        /// 指定されたセルの位置の配列から n 国同盟のメンバーになり得るセルの位置を抽出します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="countOfAllianceMembers">
        /// 同盟のメンバー数です。
        /// </param>
        /// <param name="sourceCellsIndexes">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値の配列です。
        /// </param>
        /// <param name="allianceMemberCellsBuffer">
        /// 同盟の候補になり得るセルの位置を <see cref="SudokuBoardCellIndex"/> 値を格納するためのバッファです。
        /// </param>
        /// <returns>
        /// <paramref name="allianceMemberCellsBuffer"/> に格納された実際の要素の範囲を示す <see cref="ReadOnlyMemory{T}"/> 値です。
        /// </returns>
        /// <remarks>
        /// <para>
        /// <paramref name="allianceMemberCellsBuffer"/> に格納される要素は以下の条件を満たしていますが、確実に n 国同盟のメンバーであるとは限らないことに注意してください。
        /// </para>
        /// <para>
        /// <list type="number">
        /// <item>未確定のセルであり、かつ</item>
        /// <item>数字の候補の数が <paramref name="countOfAllianceMembers"/> で指定された値以下であるセル。</item>
        /// </list>
        /// </para>
        /// </remarks>
        public static ReadOnlyMemory<SudokuBoardCellIndex> ExtractMembersOfAlliance(this SudokuBoardWorkspace ws, int countOfAllianceMembers, ReadOnlyMemory<SudokuBoardCellIndex> sourceCellsIndexes, Memory<SudokuBoardCellIndex> allianceMemberCellsBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(allianceMemberCellsBuffer.Length >= sourceCellsIndexes.Length);
#endif
            var sourceBuffer = sourceCellsIndexes.Span;
            var destinationBuffer = allianceMemberCellsBuffer.Span;
            var length = 0;
            for (var index = 0; index < sourceCellsIndexes.Length; ++index)
            {
                if (!ws.IsDetermined(sourceBuffer[index]) && ws.GetCellNoteDigitBitSet(sourceBuffer[index]).GetPopCount() <= countOfAllianceMembers)
                    destinationBuffer[length++] = sourceBuffer[index];
            }

            return allianceMemberCellsBuffer[..length];
        }

        /// <summary>
        /// 指定されたセルの集合から各セルの数字の候補を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="cellIndexBitSet">
        /// セルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="cellNoteDigitBitMask">
        /// セルの数字の候補に適用するビットマスクを示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <returns></returns>
        internal static IEnumerable<SudokuBoardCellPositionDigit> EnumerateCellNotes(this SudokuBoardWorkspace ws, UInt128 cellIndexBitSet, SudokuBoardCellDigitBitSet cellNoteDigitBitMask)
        {
            for (var scanningCellIndexBitSet = cellIndexBitSet; scanningCellIndexBitSet != 0;)
            {
                var cellIndex = scanningCellIndexBitSet.GetOneCellIndex();
                if (!ws.IsDetermined(cellIndex))
                {
                    for (var scanningCellDigitBitSet = ws.GetCellNoteDigitBitSet(cellIndex) & cellNoteDigitBitMask; scanningCellDigitBitSet != SudokuBoardCellDigitBitSet.None;)
                    {
                        var cellNoteDigit = scanningCellDigitBitSet.GetOneCellDigit();
                        yield return new SudokuBoardCellPositionDigit(cellIndex, cellNoteDigit);
                        scanningCellDigitBitSet &= ~cellNoteDigit.ToCellDigitBitSet();
                    }
                }

                scanningCellIndexBitSet &= ~cellIndex.ToCellIndexBitSet();
            }
        }

        /// <summary>
        /// 指定されたセル位置のビット集合と数字のマスクからセルの文字の数字の候補を抽出して、セルの数字の候補の表示効果とのペアのシーケンスを取得します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="cellIndexBitSet">
        /// セルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="cellNoteBitMask">
        /// セルの数字の候補を抽出するためのビットマスクを示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="effect"></param>
        /// セルの数字の表示効果を示す <see cref="SudokuBoardCellNoteEffect"/> 値です。
        /// <returns>
        /// セルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値とセルの数字の候補の表示効果を示す <see cref="SudokuBoardCellNoteEffect"/> のペアのシーケンスを返します。
        /// </returns>
        internal static IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> EnumerateAsCellNoteEffects(this SudokuBoardWorkspace ws, UInt128 cellIndexBitSet, SudokuBoardCellDigitBitSet cellNoteBitMask, SudokuBoardCellNoteEffect effect)
        {
            while (cellIndexBitSet != 0)
            {
                var cellIndex = cellIndexBitSet.GetOneCellIndex();
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(cellIndex));
#endif
                var cellNoteDigitBitSet = ws.GetCellNoteDigitBitSet(cellIndex) & cellNoteBitMask;
                while (cellNoteDigitBitSet != 0)
                {
                    var cellNoteDigit = cellNoteDigitBitSet.GetOneCellDigit();
                    yield return (new SudokuBoardCellPositionDigit(cellIndex, cellNoteDigit), effect);

                    cellNoteDigitBitSet &= ~cellNoteDigit.ToCellDigitBitSet();
                }

                cellIndexBitSet &= ~cellIndex.ToCellIndexBitSet();
            }
        }

        /// <summary>
        /// ユニークレクタングルを構成するセルの配置の候補を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="minAdditionalCellNoteCount">
        /// 追加の数字の候補の数の最小値を示す 0 以上 7 以下の <see cref="ushort"/> 値です。
        /// <paramref name="maxAdditionalCellNoteCount"/> より大きい値は指定できません。
        /// 省略時の既定値は 0 です。
        /// </param>
        /// <param name="maxAdditionalCellNoteCount">
        /// 追加の数字の候補の数の最大値を示す 0 以上 7 以下の <see cref="ushort"/> 値です。
        /// <paramref name="minAdditionalCellNoteCount"/> より小さい値は指定できません。
        /// 省略時の既定値は 7 です。
        /// </param>
        /// <returns>
        /// 以下のメンバーのタプルの列挙子を返します。
        /// <list type="bullet">
        /// <item>
        /// <term>row1</term>
        /// <description>ユニークレクタングルを構成する行を示す <see cref="SudokuBoardCellRow"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>row2</term>
        /// <description>ユニークレクタングルを構成するもう一つの行を示す <see cref="SudokuBoardCellRow"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>column3</term>
        /// <description>ユニークレクタングルを構成する列を示す <see cref="SudokuBoardCellColumn"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>column4</term>
        /// <description>ユニークレクタングルを構成するもう一つの列を示す <see cref="SudokuBoardCellColumn"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>cell13</term>
        /// <description>row1 と column3 の交点のセルについて、セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値と 2 個の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値のタプルです。</description>
        /// </item>
        /// <item>
        /// <term>cell14</term>
        /// <description>row1 と column4 の交点のセルについて、セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値と cell13 の数字の候補を含む 2 + <paramref name="minAdditionalCellNoteCount"/> 個以上 2 + <paramref name="maxAdditionalCellNoteCount"/> 以下の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値のタプルです。</description>
        /// </item>
        /// <item>
        /// <term>cell23</term>
        /// <description>row2 と column3 の交点のセルについて、セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値と cell13 の数字の候補を含む 2 + <paramref name="minAdditionalCellNoteCount"/> 個以上 2 + <paramref name="maxAdditionalCellNoteCount"/> 以下の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値のタプルです。</description>
        /// </item>
        /// <item>
        /// <term>cell24</term>
        /// <description>row2 と column4 の交点のセルについて、セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値と cell13 の数字の候補を含む 2 + <paramref name="minAdditionalCellNoteCount"/> 個以上 2 + <paramref name="maxAdditionalCellNoteCount"/> 以下の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値のタプルです。</description>
        /// </item>
        /// </list>
        /// </returns>
        internal static IEnumerable<(
            SudokuBoardCellRow row1,
            SudokuBoardCellRow row2,
            SudokuBoardCellColumn column3,
            SudokuBoardCellColumn column4,
            (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet cellNoteDigitBitSet) cell13,
            (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet cellNoteDigitBitSet) cell14,
            (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet cellNoteDigitBitSet) cell23,
            (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet cellNoteDigitBitSet) cell24
            )>
            EnumerateUniqueRectanglePatterns(
            this SudokuBoardWorkspace ws,
            [ConstantExpected(Min = 0, Max = 7)] ushort minAdditionalCellNoteCount = 0,
            [ConstantExpected(Min = 0, Max = 7)] ushort maxAdditionalCellNoteCount = 7)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(minAdditionalCellNoteCount <= maxAdditionalCellNoteCount);
#endif
            for (var cellIndex13 = SudokuBoardCellIndex.MinValue; cellIndex13 <= SudokuBoardCellIndex.MaxValue; ++cellIndex13)
            {
                if (!ws.IsDetermined(cellIndex13))
                {
                    var cellNoteDigitBitSet13 = ws.GetCellNoteDigitBitSet(cellIndex13);
                    if (cellNoteDigitBitSet13.GetPopCount() == 2)
                    {
                        var (digit1, digit2) = cellNoteDigitBitSet13.SplitAsPairCellDigits();
                        var targetCellBitSet = ws.GetUndeterminedCellIndexBitSet(digit1) & ws.GetUndeterminedCellIndexBitSet(digit2);
                        var row1 = SudokuBoardCellGeometry.GetRow(cellIndex13);
                        var rowHouseBitMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                        var rowHouseBitSet1 = targetCellBitSet & rowHouseBitMask1 & ~cellIndex13.ToCellIndexBitSet();
                        var column3 = SudokuBoardCellGeometry.GetColumn(cellIndex13);
                        var columnHouseBitMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                        var columnHouseBitSet3 = targetCellBitSet & columnHouseBitMask3 & ~cellIndex13.ToCellIndexBitSet();
                        if (rowHouseBitSet1 != 0 && columnHouseBitSet3 != 0)
                        {
                            for (var scanningRowBitSet1 = rowHouseBitSet1; scanningRowBitSet1 != 0;)
                            {
                                var cellIndex14 = scanningRowBitSet1.GetOneCellIndex();
#if DEBUG
                                System.Diagnostics.Debug.Assert(cellIndex14 != cellIndex13);
#endif
                                var cellNoteDigitBitSet14 = ws.GetCellNoteDigitBitSet(cellIndex14);
                                var cellNoteDigitBitCount14 = cellNoteDigitBitSet14.GetPopCount();
#if DEBUG
                                System.Diagnostics.Debug.Assert(cellNoteDigitBitCount14 >= 2);
                                System.Diagnostics.Debug.Assert((cellNoteDigitBitSet13 & ~cellNoteDigitBitSet14) == SudokuBoardCellDigitBitSet.None);
#endif
                                if ((minAdditionalCellNoteCount <= 0 || cellNoteDigitBitCount14 >= 2 + minAdditionalCellNoteCount) && (maxAdditionalCellNoteCount >= 7 || cellNoteDigitBitCount14 <= 2 + maxAdditionalCellNoteCount))
                                {
                                    if (cellNoteDigitBitCount14 != 2 || cellIndex14 > cellIndex13) // 列挙の重複を除外するための条件
                                    {
                                        var colummn4 = SudokuBoardCellGeometry.GetColumn(cellIndex14);
                                        var columnHouseBitMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(colummn4);
                                        for (var scanningColumnBitSet3 = columnHouseBitSet3; scanningColumnBitSet3 != 0;)
                                        {
                                            var cellIndex23 = scanningColumnBitSet3.GetOneCellIndex();
#if DEBUG
                                            System.Diagnostics.Debug.Assert(cellIndex23 != cellIndex13 && cellIndex23 != cellIndex14);
#endif
                                            var cellNoteDigitBitSet23 = ws.GetCellNoteDigitBitSet(cellIndex23);
                                            var cellNoteDigitBitCount23 = cellNoteDigitBitSet23.GetPopCount();
#if DEBUG
                                            System.Diagnostics.Debug.Assert(cellNoteDigitBitCount23 >= 2);
                                            System.Diagnostics.Debug.Assert((cellNoteDigitBitSet13 & ~cellNoteDigitBitSet23) == SudokuBoardCellDigitBitSet.None);
#endif
                                            if ((minAdditionalCellNoteCount <= 0 || cellNoteDigitBitCount23 >= 2 + minAdditionalCellNoteCount) && (maxAdditionalCellNoteCount >= 7 || cellNoteDigitBitCount23 <= 2 + maxAdditionalCellNoteCount))
                                            {
                                                if (cellNoteDigitBitCount23 != 2 || cellIndex23 > cellIndex13) // 列挙の重複を除外するための条件
                                                {
                                                    var row2 = SudokuBoardCellGeometry.GetRow(cellIndex23);
                                                    var rowHouseBitMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                                                    var cellIndexBitSet24 = targetCellBitSet & rowHouseBitMask2 & columnHouseBitMask4;
#if DEBUG
                                                    System.Diagnostics.Debug.Assert(cellIndexBitSet24.GetPopCount() is 0 or 1);
#endif
                                                    if (cellIndexBitSet24 != 0)
                                                    {
#if DEBUG
                                                        System.Diagnostics.Debug.Assert(cellIndexBitSet24.IsSingleBit());
#endif
                                                        var cellIndex24 = cellIndexBitSet24.AsSingleCellIndex();
#if DEBUG
                                                        System.Diagnostics.Debug.Assert(cellIndex24 != cellIndex13 && cellIndex24 != cellIndex14 && cellIndex24 != cellIndex23);
#endif
                                                        var cellNoteDigitBitSet24 = ws.GetCellNoteDigitBitSet(cellIndex24);
#if DEBUG
                                                        System.Diagnostics.Debug.Assert((cellNoteDigitBitSet13 & ~cellNoteDigitBitSet24) == SudokuBoardCellDigitBitSet.None);
#endif
                                                        var cellNoteDigitBitCount24 = cellNoteDigitBitSet24.GetPopCount();
                                                        if (cellNoteDigitBitCount24 >= 2 + minAdditionalCellNoteCount && (maxAdditionalCellNoteCount >= 7 || cellNoteDigitBitCount24 <= 2 + maxAdditionalCellNoteCount))
                                                        {
                                                            if (cellNoteDigitBitCount24 != 2 || cellIndex24 > cellIndex13) // 列挙の重複を除外するための条件
                                                            {
                                                                yield return
                                                                    (
                                                                        row1,
                                                                        row2,
                                                                        column3,
                                                                        colummn4,
                                                                        (cellIndex13, cellNoteDigitBitSet13),
                                                                        (cellIndex14, cellNoteDigitBitSet14),
                                                                        (cellIndex23, cellNoteDigitBitSet23),
                                                                        (cellIndex24, cellNoteDigitBitSet24)
                                                                    );
                                                            }
                                                        }
                                                    }
                                                }
                                            }

                                            scanningColumnBitSet3 &= ~cellIndex23.ToCellIndexBitSet();
                                        }
                                    }
                                }

                                scanningRowBitSet1 &= ~cellIndex14.ToCellIndexBitSet();
                            }
                        }
                    }
                }
            }
        }
    }
}
