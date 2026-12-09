using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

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
        [Pure]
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
        /// <returns>
        /// セルの位置とそのセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> のシーケンスを返します。
        /// </returns>
        [Pure]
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
        [Pure]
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
        /// 以下のメンバーのタプルのシーケンスを返します。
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
        [Pure]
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
                ushort minAdditionalCellNoteCount = 0,
                ushort maxAdditionalCellNoteCount = 7)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(minAdditionalCellNoteCount <= maxAdditionalCellNoteCount);
#endif
            var minCellNoteCount = (ushort)(2 + minAdditionalCellNoteCount);
            var maxCellNoteCount = (ushort)(2 + maxAdditionalCellNoteCount);
            for (var scanningCellIndexBitSet13 = SudokuBoardCellGeometry.AllCellIndexBitSet & ~ws.DeterminedCellBitSet; scanningCellIndexBitSet13 != 0;)
            {
                var cellIndex13 = scanningCellIndexBitSet13.GetOneCellIndex();
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(cellIndex13));
#endif
                var cellNoteDigitBitSet13 = ws.GetCellNoteDigitBitSet(cellIndex13);
                if (cellNoteDigitBitSet13.GetPopCount() == 2)
                {
                    var (column3, row1, _) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex13);
                    var rowHouseBitMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                    var columnHouseBitMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                    var (digit1, digit2) = cellNoteDigitBitSet13.SplitAsPairCellDigits();
                    var rectangleCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(digit1) & ws.GetUndeterminedCellIndexBitSet(digit2);
                    for (var scanningCellIndexBitSet24 = rectangleCellIndexBitSet & SudokuBoardCellGeometry.GetDeadlyPatternRectangleOppositeAngleCellBitMask(cellIndex13); scanningCellIndexBitSet24 != 0;)
                    {
                        var cellIndex24 = scanningCellIndexBitSet24.GetOneCellIndex();
#if DEBUG
                        System.Diagnostics.Debug.Assert(cellIndex24 != cellIndex13);
                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(cellIndex24));
#endif
                        var (column4, row2, _) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex24);
#if DEBUG
                        System.Diagnostics.Debug.Assert(row1 != row2);
                        System.Diagnostics.Debug.Assert(column3 != column4);
                        System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetBlock(cellIndex13) != SudokuBoardCellGeometry.GetBlock(cellIndex24));
#endif
                        var rowHouseBitMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                        var columnHouseBitMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                        var cellNoteDigitBitSet24 = ws.GetCellNoteDigitBitSet(cellIndex24);
#if DEBUG
                        System.Diagnostics.Debug.Assert((cellNoteDigitBitSet13 & ~cellNoteDigitBitSet24) == SudokuBoardCellDigitBitSet.None);
#endif
                        var cellNoteDigitBitCount24 = cellNoteDigitBitSet24.GetPopCount();
                        if (cellNoteDigitBitCount24 >= minCellNoteCount && cellNoteDigitBitCount24 <= maxCellNoteCount)
                        {
                            // 列挙の重複を除外するための条件
                            if (cellNoteDigitBitCount24 != 2 || cellIndex24 > cellIndex13)
                            {
                                var cellIndexBitSet14 = rectangleCellIndexBitSet & rowHouseBitMask1 & columnHouseBitMask4;
                                var cellIndexBitSet23 = rectangleCellIndexBitSet & rowHouseBitMask2 & columnHouseBitMask3;
                                if (cellIndexBitSet14 != 0 && cellIndexBitSet23 != 0)
                                {
#if DEBUG
                                    System.Diagnostics.Debug.Assert(cellIndexBitSet14.IsSingleBit());
                                    System.Diagnostics.Debug.Assert(cellIndexBitSet23.IsSingleBit());
#endif
                                    var cellIndex14 = cellIndexBitSet14.AsSingleCellIndex();
                                    var cellIndex23 = cellIndexBitSet23.AsSingleCellIndex();
#if DEBUG
                                    System.Diagnostics.Debug.Assert(cellIndex14 != cellIndex13);
                                    System.Diagnostics.Debug.Assert(cellIndex14 != cellIndex24);
                                    System.Diagnostics.Debug.Assert(cellIndex23 != cellIndex13);
                                    System.Diagnostics.Debug.Assert(cellIndex23 != cellIndex24);
                                    System.Diagnostics.Debug.Assert(cellIndex23 != cellIndex14);
                                    System.Diagnostics.Debug.Assert(
                                        SudokuBoardCellGeometry.GetBlock(cellIndex14) == SudokuBoardCellGeometry.GetBlock(cellIndex13)
                                        || SudokuBoardCellGeometry.GetBlock(cellIndex23) == SudokuBoardCellGeometry.GetBlock(cellIndex13));
                                    System.Diagnostics.Debug.Assert(!ws.IsDetermined(cellIndex14));
                                    System.Diagnostics.Debug.Assert(!ws.IsDetermined(cellIndex24));
#endif
                                    var cellNoteDigitBitSet14 = ws.GetCellNoteDigitBitSet(cellIndex14);
                                    var cellNoteDigitBitSet23 = ws.GetCellNoteDigitBitSet(cellIndex23);
#if DEBUG
                                    System.Diagnostics.Debug.Assert((cellNoteDigitBitSet13 & ~cellNoteDigitBitSet14) == SudokuBoardCellDigitBitSet.None);
                                    System.Diagnostics.Debug.Assert((cellNoteDigitBitSet13 & ~cellNoteDigitBitSet23) == SudokuBoardCellDigitBitSet.None);
#endif
                                    var cellNoteDigitBitCount14 = cellNoteDigitBitSet14.GetPopCount();
                                    var cellNoteDigitBitCount23 = cellNoteDigitBitSet23.GetPopCount();
                                    if (cellNoteDigitBitCount14 >= minCellNoteCount
                                        && cellNoteDigitBitCount23 >= minCellNoteCount
                                        && cellNoteDigitBitCount14 <= maxCellNoteCount
                                        && cellNoteDigitBitCount23 <= maxCellNoteCount)
                                    {
                                        // 列挙の重複を除外するための条件
                                        if ((cellNoteDigitBitCount14 != 2 || cellIndex14 > cellIndex13)
                                            && (cellNoteDigitBitCount23 != 2 || cellIndex23 > cellIndex13))
                                        {
                                            yield return
                                            (
                                                row1,
                                                row2,
                                                column3,
                                                column4,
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

                        scanningCellIndexBitSet24 &= ~cellIndex24.ToCellIndexBitSet();
                    }
                }

                scanningCellIndexBitSet13 &= ~cellIndex13.ToCellIndexBitSet();
            }
        }

        /// <summary>
        /// アボイダブルレクタングルを構成するセルの配置の候補を列挙します。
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
        /// 以下のメンバーのタプルのシーケンスを返します。
        /// <list type="bullet">
        /// <item>
        /// <term>row1</term>
        /// <description>アボイダブルレクタングルを構成する行を示す <see cref="SudokuBoardCellRow"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>row2</term>
        /// <description>アボイダブルレクタングルを構成するもう一つの行を示す <see cref="SudokuBoardCellRow"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>column3</term>
        /// <description>アボイダブルレクタングルを構成する列を示す <see cref="SudokuBoardCellColumn"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>column4</term>
        /// <description>アボイダブルレクタングルを構成するもう一つの列を示す <see cref="SudokuBoardCellColumn"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>rectangleDigitA</term>
        /// <description>アボイダブルレクタングルが禁止パターンになるために必要な数字のひとつを示す <see cref="SudokuBoardCellDigit"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>rectangleDigitB</term>
        /// <description>アボイダブルレクタングルが禁止パターンになるために必要なもう一つの数字を示す <see cref="SudokuBoardCellDigit"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>cellIndex13</term>
        /// <description>
        /// <para>
        /// row1 と column3 の交点のセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </para>
        /// <para>
        /// cell13 は常に初期配置以外で rectangleDigitA に確定しています。
        /// </para>
        /// </description>
        /// </item>
        /// <item>
        /// <term>cell14</term>
        /// <description>
        /// row1 と column4 の交点のセルに関する、以下のメンバーのタプルです。
        /// <list type="bullet">
        /// <item>
        /// <term>cellIndex</term>
        /// <description>セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>rectangleDigitBitSet</term>
        /// <description>
        /// <para>
        /// レクタングルを構成する数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </para>
        /// <para>
        /// セルの数字が初期配置以外で rectangleDigitA あるいは rectangleDigitB で確定している場合は、その数字を一つだけ含みます。
        /// </para>
        /// <para>
        /// セルの数字が未確定である場合は rectangleDigitA, rectangleDigitB のどちらかまたは両方を含みます。
        /// </para>
        /// </description>
        /// </item>
        /// <item>
        /// <term>additionalDigitBitSet</term>
        /// <description>
        /// <para>
        /// 追加の数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </para>
        /// <para>
        /// セルの数字が未確定である場合のみ rectangleDigitA および rectangleDigitB を除く数字の候補の全てを含みます。
        /// </para>
        /// <para>
        /// 集合の大きさは <paramref name="minAdditionalCellNoteCount"/> 以上 <paramref name="maxAdditionalCellNoteCount"/> 以下です。
        /// </para>
        /// </description>
        /// </item>
        /// </list>
        /// </description>
        /// </item>
        /// <item>
        /// <term>cell23</term>
        /// <description>
        /// row2 と column3 の交点のセルに関する、以下のメンバーのタプルです。
        /// <list type="bullet">
        /// <item>
        /// <term>cellIndex</term>
        /// <description>セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>rectangleDigitBitSet</term>
        /// <description>
        /// <para>
        /// レクタングルを構成する数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </para>
        /// <para>
        /// セルの数字が初期配置以外で rectangleDigitA あるいは rectangleDigitB で確定している場合は、その数字を一つだけ含みます。
        /// </para>
        /// <para>
        /// セルの数字が未確定である場合は rectangleDigitA, rectangleDigitB のどちらかまたは両方を含みます。
        /// </para>
        /// </description>
        /// </item>
        /// <item>
        /// <term>additionalDigitBitSet</term>
        /// <description>
        /// <para>
        /// 追加の数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </para>
        /// <para>
        /// セルの数字が未確定である場合のみ rectangleDigitA および rectangleDigitB を除く数字の候補の全てを含みます。
        /// </para>
        /// <para>
        /// 集合の大きさは <paramref name="minAdditionalCellNoteCount"/> 以上 <paramref name="maxAdditionalCellNoteCount"/> 以下です。
        /// </para>
        /// </description>
        /// </item>
        /// </list>
        /// </description>
        /// </item>
        /// <item>
        /// <term>cell24</term>
        /// <description>
        /// row2 と column4 の交点のセルに関する、以下のメンバーのタプルです。
        /// <list type="bullet">
        /// <item>
        /// <term>cellIndex</term>
        /// <description>セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。</description>
        /// </item>
        /// <item>
        /// <term>rectangleDigitBitSet</term>
        /// <description>
        /// <para>
        /// レクタングルを構成する数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </para>
        /// <para>
        /// セルの数字が初期配置以外で rectangleDigitA あるいは rectangleDigitB で確定している場合は、その数字を一つだけ含みます。
        /// </para>
        /// <para>
        /// セルの数字が未確定である場合は rectangleDigitA, rectangleDigitB のどちらかまたは両方を含みます。
        /// </para>
        /// </description>
        /// </item>
        /// <item>
        /// <term>additionalDigitBitSet</term>
        /// <description>
        /// <para>
        /// 追加の数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </para>
        /// <para>
        /// セルの数字が未確定である場合のみ rectangleDigitA および rectangleDigitB を除く数字の候補の全てを含みます。
        /// </para>
        /// <para>
        /// 集合の大きさは <paramref name="minAdditionalCellNoteCount"/> 以上 <paramref name="maxAdditionalCellNoteCount"/> 以下です。
        /// </para>
        /// </description>
        /// </item>
        /// </list>
        /// </description>
        /// </item>
        /// </list>
        /// </returns>
        [Pure]
        internal static IEnumerable<(
            SudokuBoardCellRow row1,
            SudokuBoardCellRow row2,
            SudokuBoardCellColumn column3,
            SudokuBoardCellColumn column4,
            SudokuBoardCellDigit rectangleDigitA,
            SudokuBoardCellDigit rectangleDigitB,
            SudokuBoardCellIndex cellIndex13,
            (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet rectangleDigitBitSet, SudokuBoardCellDigitBitSet additionalDigitBitSet) cell14,
            (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet rectangleDigitBitSet, SudokuBoardCellDigitBitSet additionalDigitBitSet) cell23,
            (SudokuBoardCellIndex cellIndex, SudokuBoardCellDigitBitSet rectangleDigitBitSet, SudokuBoardCellDigitBitSet additionalDigitBitSet) cell24
            )>
            EnumerateAvoidableRectanglePatterns(
                this SudokuBoardWorkspace ws,
                ushort minAdditionalCellNoteCount = 0,
                ushort maxAdditionalCellNoteCount = 8)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(minAdditionalCellNoteCount <= maxAdditionalCellNoteCount);
#endif
            // 初期配置以外で確定している cell13 を探す。
            for (var scanningCellIndexBitSet13 = ws.DeterminedCellBitSet & ~ws.InitiallyDeterminedCellBitSet; scanningCellIndexBitSet13 != 0;)
            {
                var cellIndex13 = scanningCellIndexBitSet13.GetOneCellIndex();
                var rectangleDigitA = ws.GetDeterminedCellDigit(cellIndex13);
                var (column3, row1, block13) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex13);
                var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);

                // 確定済/未確定を問わず cell13 と同じ数字を含むセル cell24 を探す。
                for (var scanningCellIndexBitSet24 = ws.GetUpdatedCellIndexBitSet(rectangleDigitA) & SudokuBoardCellGeometry.GetDeadlyPatternRectangleOppositeAngleCellBitMask(cellIndex13); scanningCellIndexBitSet24 != 0;)
                {
                    var cellIndex24 = scanningCellIndexBitSet24.GetOneCellIndex();
#if DEBUG
                    System.Diagnostics.Debug.Assert(cellIndex24 != cellIndex13);
#endif
                    var (isInitiallyDetermined24, isDetermined24, cellDigitBitSet24) = GetCellDetail(ws, cellIndex24);
#if DEBUG
                    System.Diagnostics.Debug.Assert(!isInitiallyDetermined24);
                    System.Diagnostics.Debug.Assert((cellDigitBitSet24 & rectangleDigitA.ToCellDigitBitSet()) != SudokuBoardCellDigitBitSet.None);
#endif
                    if (isDetermined24 || cellDigitBitSet24.GetPopCount() >= 2)
                    {
                        // cell24 は確定済かあるいは数字の候補が 2 個以上である。
                        // ※ 未確定かつ数字の候補が1個のみのケースは、より簡単な定石 (Naked Single) を適用可能であるため除外する。

                        // 多重ヒットを防ぐために、cell24 が確定済で cell24 の位置が cell13 より前であるケースを除外する。
                        if (!isDetermined24 || cellIndex24 > cellIndex13)
                        {
                            var (column4, row2, block24) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex24);
#if DEBUG
                            System.Diagnostics.Debug.Assert(row1 != row2);
                            System.Diagnostics.Debug.Assert(column3 != column4);
#endif
                            var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                            var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                            var cellIndex14 = SudokuBoardCellGeometry.GetCellIndex(column4, row1);
                            var cellIndex23 = SudokuBoardCellGeometry.GetCellIndex(column3, row2);
#if DEBUG
                            System.Diagnostics.Debug.Assert(cellIndex14 != cellIndex13);
                            System.Diagnostics.Debug.Assert(cellIndex14 != cellIndex24);
                            System.Diagnostics.Debug.Assert(cellIndex23 != cellIndex13);
                            System.Diagnostics.Debug.Assert(cellIndex23 != cellIndex24);
                            System.Diagnostics.Debug.Assert(cellIndex23 != cellIndex14);
#endif

                            // cell13 と cell14 が同一ブロックになく、かつ cell13 と cell23 が同一ブロックにない場合、禁止パターンの条件を満たさないので除外する。」
                            if (SudokuBoardCellGeometry.GetBlock(cellIndex14) == block13 || SudokuBoardCellGeometry.GetBlock(cellIndex23) == block13)
                            {
                                var (isInitiallyDetermined14, isDetermined14, cellDigitBitSet14) = GetCellDetail(ws, cellIndex14);
                                var (isInitiallyDetermined23, isDetermined23, cellDigitBitSet23) = GetCellDetail(ws, cellIndex23);
#if DEBUG
                                System.Diagnostics.Debug.Assert((cellDigitBitSet14 & rectangleDigitA.ToCellDigitBitSet()) == SudokuBoardCellDigitBitSet.None);
                                System.Diagnostics.Debug.Assert((cellDigitBitSet23 & rectangleDigitA.ToCellDigitBitSet()) == SudokuBoardCellDigitBitSet.None);
#endif

                                // cell14 あるいは cell23 が初期配置で確定しているケースを排除する。
                                // cell24, cell114, cell23 の全てが確定しているケースを除外する。
                                // cell14 または cell23 が未確定かつ数字の候補が 2 個未満のケースを除外する。(そのケースはより簡単な定石 (Naked Single) を適用可能であるため)
                                // 多重ヒットを防ぐために、cell14 が確定済で cell14 の位置が cell13 より前であるケースを除外する。
                                // 多重ヒットを防ぐために、cell23 が確定済で cell23 の位置が cell13 より前であるケースを除外する。
                                if (!isInitiallyDetermined14 && !isInitiallyDetermined23
                                    && (!isDetermined24 || !isDetermined14 || !isDetermined23)
                                    && (isDetermined14 || cellDigitBitSet14.GetPopCount() >= 2)
                                    && (isDetermined23 || cellDigitBitSet23.GetPopCount() >= 2)
                                    && (!isDetermined14 || cellIndex14 > cellIndex13)
                                    && (!isDetermined23 || cellIndex23 > cellIndex13))
                                {
                                    for (var scanningRectangleDigitBitSetB = cellDigitBitSet14 & cellDigitBitSet23; scanningRectangleDigitBitSetB != SudokuBoardCellDigitBitSet.None;)
                                    {
                                        var rectangleDigitB = scanningRectangleDigitBitSetB.GetOneCellDigit();
                                        var rectangleDigitBitSet = rectangleDigitA.ToCellDigitBitSet() | rectangleDigitB.ToCellDigitBitSet();

                                        // 追加の数字の数が指定された数の範囲外であるケースを除外する。
                                        var additionalDigitBitSet14 = cellDigitBitSet14 & ~rectangleDigitBitSet;
                                        var additionalDigitBitSet23 = cellDigitBitSet23 & ~rectangleDigitBitSet;
                                        var additionalDigitBitSet24 = cellDigitBitSet24 & ~rectangleDigitBitSet;
                                        if (additionalDigitBitSet14.GetPopCount() >= minAdditionalCellNoteCount
                                            && additionalDigitBitSet23.GetPopCount() >= minAdditionalCellNoteCount
                                            && additionalDigitBitSet24.GetPopCount() >= minAdditionalCellNoteCount
                                            && additionalDigitBitSet14.GetPopCount() <= maxAdditionalCellNoteCount
                                            && additionalDigitBitSet23.GetPopCount() <= maxAdditionalCellNoteCount
                                            && additionalDigitBitSet24.GetPopCount() <= maxAdditionalCellNoteCount)
                                        {
                                            var rectangleDigitBitSet14 = cellDigitBitSet14 & rectangleDigitBitSet;
                                            var rectangleDigitBitSet23 = cellDigitBitSet23 & rectangleDigitBitSet;
                                            var rectangleDigitBitSet24 = cellDigitBitSet24 & rectangleDigitBitSet;
#if DEBUG
                                            System.Diagnostics.Debug.Assert((rectangleDigitBitSet14 & rectangleDigitBitSet) != SudokuBoardCellDigitBitSet.None);
                                            System.Diagnostics.Debug.Assert((rectangleDigitBitSet23 & rectangleDigitBitSet) != SudokuBoardCellDigitBitSet.None);
                                            System.Diagnostics.Debug.Assert((rectangleDigitBitSet24 & rectangleDigitBitSet) != SudokuBoardCellDigitBitSet.None);
#endif

                                            yield return
                                            (
                                                row1,
                                                row2,
                                                column3,
                                                column4,
                                                rectangleDigitA,
                                                rectangleDigitB,
                                                cellIndex13,
                                                (cellIndex14, rectangleDigitBitSet14, additionalDigitBitSet14),
                                                (cellIndex23, rectangleDigitBitSet23, additionalDigitBitSet23),
                                                (cellIndex24, rectangleDigitBitSet24, additionalDigitBitSet24)
                                            );
                                        }

                                        scanningRectangleDigitBitSetB &= ~rectangleDigitB.ToCellDigitBitSet();
                                    }
                                }
                            }
                        }
                    }

                    scanningCellIndexBitSet24 &= ~cellIndex24.ToCellIndexBitSet();
                }

                scanningCellIndexBitSet13 &= ~cellIndex13.ToCellIndexBitSet();
            }

            static (bool isInitiallyDetermined, bool isDetermined, SudokuBoardCellDigitBitSet cellDigitBitSet) GetCellDetail(SudokuBoardWorkspace ws, SudokuBoardCellIndex cellIndex)
            {
                return
                    !ws.IsDetermined(cellIndex)
                    ? (false, false, ws.GetCellNoteDigitBitSet(cellIndex))
                    : ws.IsLaterDetermined(cellIndex)
                    ? (false, true, ws.GetDeterminedCellDigit(cellIndex).ToCellDigitBitSet())
                    : (true, true, SudokuBoardCellDigitBitSet.None);
            }
        }
    }
}
