using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    internal partial class UniqueRectangleTypeThreeOperation
    {
        #region EnumerateMatchPatternByHouse2

        /// <summary>
        /// 同盟の数が 2 のユニーク・レクタングル タイプ3の適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="additionalDigitBitSet">
        /// レクタングルの二つのセルの追加の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="allianceHouseBitSet">
        /// レクタングルを構成するセルを除いた同盟の対象のハウスに含まれるセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="allianceCellIndexBuffer">
        /// ユニーク・レクタングル タイプ3の適用対象のセルの位置を格納するための一時的なバッファです。個のバッファのサイズは 7 以上である必要があります。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ3を適用可能な配置の情報を示す以下のメンバーを持つタプルの列挙子を返します。
        /// <list type="bullet">
        /// <item>
        /// <term>allianceMemberCellBitSet</term>
        /// <description>レクタングルを構成するセルを除いた同盟の二つのメンバーのセルの位置のビット集合を示す <see cref="UInt128"/> 値です。この集合のサイズは 1 です。</description>
        /// </item>
        /// <item>
        /// <term>allianceCellNoteDigitBitSet</term>
        /// <description>同盟の二つの数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。この集合のサイズは 2 です。</description>
        /// </item>
        /// <item>
        /// <term>excludableCellNotes</term>
        /// <description>同盟によって排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値の配列です。</description>
        /// </item>
        /// </list>
        /// </returns>
        private static IEnumerable<(UInt128 allianceMemberCellBitSet, SudokuBoardCellDigitBitSet allianceCellNoteDigitBitSet, ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes)> EnumerateUniqueRectangleTypeThreeFormsByHouse2(
            SudokuBoardWorkspace ws,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            UInt128 allianceHouseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(allianceCellIndexBuffer.Length >= 7);
#endif
            const ushort NUMBER_OF_ALLIANCE_MEMBERS = 2;
#if DEBUG
            System.Diagnostics.Debug.Assert(NUMBER_OF_ALLIANCE_MEMBERS <= _MAX_ALLIANCE_MEMBER_COUNT);
#endif
            // レクタングルの二つのセルの追加の数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS を越えている場合は列挙を中断する。
            if (additionalDigitBitSet.GetPopCount() > NUMBER_OF_ALLIANCE_MEMBERS)
                yield break;

            // ハウス内で、レクタングルを構成するセルを除いて数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS 以下のセルを抽出する。
            var allianceMemBerCellIndexes = ExtractAllianceMemberCells(ws, NUMBER_OF_ALLIANCE_MEMBERS, allianceHouseBitSet, allianceCellIndexBuffer);

            // 抽出出来たセルの数が NUMBER_OF_ALLIANCE_MEMBERS - 1 未満であれば列挙を中断する。
            if (allianceMemBerCellIndexes.Length < NUMBER_OF_ALLIANCE_MEMBERS - 1)
                yield break;
            for (var keyIndex1 = 0; keyIndex1 < allianceMemBerCellIndexes.Length; ++keyIndex1)
            {
                var allianceMemBerCellIndex1 = allianceMemBerCellIndexes.Span[keyIndex1];
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex1));
#endif
                var allianceMemBerCellNoteBitSet = ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex1) | additionalDigitBitSet;
                if (allianceMemBerCellNoteBitSet.GetPopCount() == NUMBER_OF_ALLIANCE_MEMBERS)
                {
                    // レクタングルの一部となっている仮想セルも含め、合計 2 個のセルの数字の候補の和集合のサイズが 2 である。
                    // => ユニーク・レクタングル タイプ3 が成立している。

                    var allianceMemberCellBitSet =
                        allianceMemBerCellIndex1.ToCellIndexBitSet();
                    var excludableCellNotes =
                        (allianceHouseBitSet & ~ws.DeterminedCellBitSet & ~allianceMemberCellBitSet)
                        .EnumerateAsCellIndexes()
                        .SelectMany(cellIndex => (ws.GetCellNoteDigitBitSet(cellIndex) & allianceMemBerCellNoteBitSet).EnumerateAsCellNotes(cellIndex))
                        .ToArray();
                    if (excludableCellNotes.Length > 0)
                    {
                        // 排除対象の数字の候補が存在する。

                        yield return (allianceMemberCellBitSet, allianceMemBerCellNoteBitSet, excludableCellNotes);
                    }
                }
            }
        }

        #endregion

        #region EnumerateMatchPatternByHouse3

        /// <summary>
        /// 同盟の数が 3 のユニーク・レクタングル タイプ3の適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="additionalDigitBitSet">
        /// レクタングルの二つのセルの追加の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="allianceHouseBitSet">
        /// レクタングルを構成するセルを除いた同盟の対象のハウスに含まれるセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="allianceCellIndexBuffer">
        /// ユニーク・レクタングル タイプ3の適用対象のセルの位置を格納するための一時的なバッファです。個のバッファのサイズは 7 以上である必要があります。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ3を適用可能な配置の情報を示す以下のメンバーを持つタプルの列挙子を返します。
        /// <list type="bullet">
        /// <item>
        /// <term>allianceMemberCellBitSet</term>
        /// <description>レクタングルを構成するセルを除いた同盟の三つのメンバーのセルの位置のビット集合を示す <see cref="UInt128"/> 値です。この集合のサイズは 2 です。</description>
        /// </item>
        /// <item>
        /// <term>allianceCellNoteDigitBitSet</term>
        /// <description>同盟の三つの数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。この集合のサイズは 3 です。</description>
        /// </item>
        /// <item>
        /// <term>excludableCellNotes</term>
        /// <description>同盟によって排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値の配列です。</description>
        /// </item>
        /// </list>
        /// </returns>
        private static IEnumerable<(UInt128 allianceMemberCellBitSet, SudokuBoardCellDigitBitSet allianceCellNoteDigitBitSet, ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes)> EnumerateUniqueRectangleTypeThreeFormsByHouse3(
            SudokuBoardWorkspace ws,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            UInt128 allianceHouseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(allianceCellIndexBuffer.Length >= 7);
#endif
            const ushort NUMBER_OF_ALLIANCE_MEMBERS = 3;
#if DEBUG
            System.Diagnostics.Debug.Assert(NUMBER_OF_ALLIANCE_MEMBERS <= _MAX_ALLIANCE_MEMBER_COUNT);
#endif
            // レクタングルの二つのセルの追加の数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS を越えている場合は列挙を中断する。
            if (additionalDigitBitSet.GetPopCount() > NUMBER_OF_ALLIANCE_MEMBERS)
                yield break;

            // ハウス内で、レクタングルを構成するセルを除いて数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS 以下のセルを抽出する。
            var allianceMemBerCellIndexes = ExtractAllianceMemberCells(ws, NUMBER_OF_ALLIANCE_MEMBERS, allianceHouseBitSet, allianceCellIndexBuffer);

            // 抽出出来たセルの数が NUMBER_OF_ALLIANCE_MEMBERS - 1 未満であれば列挙を中断する。
            if (allianceMemBerCellIndexes.Length < NUMBER_OF_ALLIANCE_MEMBERS - 1)
                yield break;
            for (var keyIndex1 = 0; keyIndex1 < allianceMemBerCellIndexes.Length - 1; ++keyIndex1)
            {
                var allianceMemBerCellIndex1 = allianceMemBerCellIndexes.Span[keyIndex1];
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex1));
#endif
                var allianceMemBerCellNoteBitSet1_1 = ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex1);
                if (allianceMemBerCellNoteBitSet1_1.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                {
                    for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < allianceMemBerCellIndexes.Length; ++keyIndex2)
                    {
                        var allianceMemBerCellIndex2 = allianceMemBerCellIndexes.Span[keyIndex2];
#if DEBUG
                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex2));
#endif
                        var allianceMemBerCellNoteBitSet = allianceMemBerCellNoteBitSet1_1 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex2) | additionalDigitBitSet;
                        if (allianceMemBerCellNoteBitSet.GetPopCount() == NUMBER_OF_ALLIANCE_MEMBERS)
                        {
                            // レクタングルの一部となっている仮想セルも含め、合計 3 個のセルの数字の候補の和集合のサイズが 3 である。
                            // => ユニーク・レクタングル タイプ3 が成立している。

                            var allianceMemberCellBitSet =
                                allianceMemBerCellIndex1.ToCellIndexBitSet()
                                | allianceMemBerCellIndex2.ToCellIndexBitSet();
                            var excludableCellNotes =
                                (allianceHouseBitSet & ~ws.DeterminedCellBitSet & ~allianceMemberCellBitSet)
                                .EnumerateAsCellIndexes()
                                .SelectMany(cellIndex => (ws.GetCellNoteDigitBitSet(cellIndex) & allianceMemBerCellNoteBitSet).EnumerateAsCellNotes(cellIndex))
                                .ToArray();
                            if (excludableCellNotes.Length > 0)
                            {
                                // 排除対象の数字の候補が存在する。

                                yield return (allianceMemberCellBitSet, allianceMemBerCellNoteBitSet, excludableCellNotes);
                            }
                        }
                    }
                }
            }
        }

        #endregion

        #region EnumerateMatchPatternByHouse4

        /// <summary>
        /// 同盟の数が 4 のユニーク・レクタングル タイプ3の適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="additionalDigitBitSet">
        /// レクタングルの二つのセルの追加の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="allianceHouseBitSet">
        /// レクタングルを構成するセルを除いた同盟の対象のハウスに含まれるセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="allianceCellIndexBuffer">
        /// ユニーク・レクタングル タイプ3の適用対象のセルの位置を格納するための一時的なバッファです。個のバッファのサイズは 7 以上である必要があります。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ3を適用可能な配置の情報を示す以下のメンバーを持つタプルの列挙子を返します。
        /// <list type="bullet">
        /// <item>
        /// <term>allianceMemberCellBitSet</term>
        /// <description>レクタングルを構成するセルを除いた同盟の四つのメンバーのセルの位置のビット集合を示す <see cref="UInt128"/> 値です。この集合のサイズは 3 です。</description>
        /// </item>
        /// <item>
        /// <term>allianceCellNoteDigitBitSet</term>
        /// <description>同盟の四つの数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。この集合のサイズは 4 です。</description>
        /// </item>
        /// <item>
        /// <term>excludableCellNotes</term>
        /// <description>同盟によって排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値の配列です。</description>
        /// </item>
        /// </list>
        /// </returns>
        private static IEnumerable<(UInt128 allianceMemberCellBitSet, SudokuBoardCellDigitBitSet allianceCellNoteDigitBitSet, ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes)> EnumerateUniqueRectangleTypeThreeFormsByHouse4(
            SudokuBoardWorkspace ws,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            UInt128 allianceHouseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(allianceCellIndexBuffer.Length >= 7);
#endif
            const ushort NUMBER_OF_ALLIANCE_MEMBERS = 4;
#if DEBUG
            System.Diagnostics.Debug.Assert(NUMBER_OF_ALLIANCE_MEMBERS <= _MAX_ALLIANCE_MEMBER_COUNT);
#endif
            // レクタングルの二つのセルの追加の数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS を越えている場合は列挙を中断する。
            if (additionalDigitBitSet.GetPopCount() > NUMBER_OF_ALLIANCE_MEMBERS)
                yield break;

            // ハウス内で、レクタングルを構成するセルを除いて数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS 以下のセルを抽出する。
            var allianceMemBerCellIndexes = ExtractAllianceMemberCells(ws, NUMBER_OF_ALLIANCE_MEMBERS, allianceHouseBitSet, allianceCellIndexBuffer);

            // 抽出出来たセルの数が NUMBER_OF_ALLIANCE_MEMBERS - 1 未満であれば列挙を中断する。
            if (allianceMemBerCellIndexes.Length < NUMBER_OF_ALLIANCE_MEMBERS - 1)
                yield break;
            for (var keyIndex1 = 0; keyIndex1 < allianceMemBerCellIndexes.Length - 2; ++keyIndex1)
            {
                var allianceMemBerCellIndex1 = allianceMemBerCellIndexes.Span[keyIndex1];
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex1));
#endif
                var allianceMemBerCellNoteBitSet1_1 = ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex1);
                if (allianceMemBerCellNoteBitSet1_1.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                {
                    for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < allianceMemBerCellIndexes.Length - 1; ++keyIndex2)
                    {
                        var allianceMemBerCellIndex2 = allianceMemBerCellIndexes.Span[keyIndex2];
#if DEBUG
                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex2));
#endif
                        var allianceMemBerCellNoteBitSet1_2 = allianceMemBerCellNoteBitSet1_1 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex2);
                        if (allianceMemBerCellNoteBitSet1_2.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                        {
                            for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < allianceMemBerCellIndexes.Length; ++keyIndex3)
                            {
                                var allianceMemBerCellIndex3 = allianceMemBerCellIndexes.Span[keyIndex3];
#if DEBUG
                                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex3));
#endif
                                var allianceMemBerCellNoteBitSet = allianceMemBerCellNoteBitSet1_2 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex3) | additionalDigitBitSet;
                                if (allianceMemBerCellNoteBitSet.GetPopCount() == NUMBER_OF_ALLIANCE_MEMBERS)
                                {
                                    // レクタングルの一部となっている仮想セルも含め、合計 4 個のセルの数字の候補の和集合のサイズが 4 である。
                                    // => ユニーク・レクタングル タイプ3 が成立している。

                                    var allianceMemberCellBitSet =
                                        allianceMemBerCellIndex1.ToCellIndexBitSet()
                                        | allianceMemBerCellIndex2.ToCellIndexBitSet()
                                        | allianceMemBerCellIndex3.ToCellIndexBitSet();
                                    var excludableCellNotes =
                                        (allianceHouseBitSet & ~ws.DeterminedCellBitSet & ~allianceMemberCellBitSet)
                                        .EnumerateAsCellIndexes()
                                        .SelectMany(cellIndex => (ws.GetCellNoteDigitBitSet(cellIndex) & allianceMemBerCellNoteBitSet).EnumerateAsCellNotes(cellIndex))
                                        .ToArray();
                                    if (excludableCellNotes.Length > 0)
                                    {
                                        // 排除対象の数字の候補が存在する。

                                        yield return (allianceMemberCellBitSet, allianceMemBerCellNoteBitSet, excludableCellNotes);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        #endregion

        #region EnumerateMatchPatternByHouse5

        /// <summary>
        /// 同盟の数が 5 のユニーク・レクタングル タイプ3の適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="additionalDigitBitSet">
        /// レクタングルの二つのセルの追加の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="allianceHouseBitSet">
        /// レクタングルを構成するセルを除いた同盟の対象のハウスに含まれるセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="allianceCellIndexBuffer">
        /// ユニーク・レクタングル タイプ3の適用対象のセルの位置を格納するための一時的なバッファです。個のバッファのサイズは 7 以上である必要があります。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ3を適用可能な配置の情報を示す以下のメンバーを持つタプルの列挙子を返します。
        /// <list type="bullet">
        /// <item>
        /// <term>allianceMemberCellBitSet</term>
        /// <description>レクタングルを構成するセルを除いた同盟の五つのメンバーのセルの位置のビット集合を示す <see cref="UInt128"/> 値です。この集合のサイズは 4 です。</description>
        /// </item>
        /// <item>
        /// <term>allianceCellNoteDigitBitSet</term>
        /// <description>同盟の五つの数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。この集合のサイズは 5 です。</description>
        /// </item>
        /// <item>
        /// <term>excludableCellNotes</term>
        /// <description>同盟によって排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値の配列です。</description>
        /// </item>
        /// </list>
        /// </returns>
        private static IEnumerable<(UInt128 allianceMemberCellBitSet, SudokuBoardCellDigitBitSet allianceCellNoteDigitBitSet, ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes)> EnumerateUniqueRectangleTypeThreeFormsByHouse5(
            SudokuBoardWorkspace ws,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            UInt128 allianceHouseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(allianceCellIndexBuffer.Length >= 7);
#endif
            const ushort NUMBER_OF_ALLIANCE_MEMBERS = 5;
#if DEBUG
            System.Diagnostics.Debug.Assert(NUMBER_OF_ALLIANCE_MEMBERS <= _MAX_ALLIANCE_MEMBER_COUNT);
#endif
            // レクタングルの二つのセルの追加の数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS を越えている場合は列挙を中断する。
            if (additionalDigitBitSet.GetPopCount() > NUMBER_OF_ALLIANCE_MEMBERS)
                yield break;

            // ハウス内で、レクタングルを構成するセルを除いて数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS 以下のセルを抽出する。
            var allianceMemBerCellIndexes = ExtractAllianceMemberCells(ws, NUMBER_OF_ALLIANCE_MEMBERS, allianceHouseBitSet, allianceCellIndexBuffer);

            // 抽出出来たセルの数が NUMBER_OF_ALLIANCE_MEMBERS - 1 未満であれば列挙を中断する。
            if (allianceMemBerCellIndexes.Length < NUMBER_OF_ALLIANCE_MEMBERS - 1)
                yield break;
            for (var keyIndex1 = 0; keyIndex1 < allianceMemBerCellIndexes.Length - 3; ++keyIndex1)
            {
                var allianceMemBerCellIndex1 = allianceMemBerCellIndexes.Span[keyIndex1];
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex1));
#endif
                var allianceMemBerCellNoteBitSet1_1 = ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex1);
                if (allianceMemBerCellNoteBitSet1_1.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                {
                    for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < allianceMemBerCellIndexes.Length - 2; ++keyIndex2)
                    {
                        var allianceMemBerCellIndex2 = allianceMemBerCellIndexes.Span[keyIndex2];
#if DEBUG
                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex2));
#endif
                        var allianceMemBerCellNoteBitSet1_2 = allianceMemBerCellNoteBitSet1_1 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex2);
                        if (allianceMemBerCellNoteBitSet1_2.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                        {
                            for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < allianceMemBerCellIndexes.Length - 1; ++keyIndex3)
                            {
                                var allianceMemBerCellIndex3 = allianceMemBerCellIndexes.Span[keyIndex3];
#if DEBUG
                                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex3));
#endif
                                var allianceMemBerCellNoteBitSet1_3 = allianceMemBerCellNoteBitSet1_2 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex3);
                                if (allianceMemBerCellNoteBitSet1_3.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                                {
                                    for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < allianceMemBerCellIndexes.Length; ++keyIndex4)
                                    {
                                        var allianceMemBerCellIndex4 = allianceMemBerCellIndexes.Span[keyIndex4];
#if DEBUG
                                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex4));
#endif
                                        var allianceMemBerCellNoteBitSet = allianceMemBerCellNoteBitSet1_3 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex4) | additionalDigitBitSet;
                                        if (allianceMemBerCellNoteBitSet.GetPopCount() == NUMBER_OF_ALLIANCE_MEMBERS)
                                        {
                                            // レクタングルの一部となっている仮想セルも含め、合計 5 個のセルの数字の候補の和集合のサイズが 5 である。
                                            // => ユニーク・レクタングル タイプ3 が成立している。

                                            var allianceMemberCellBitSet =
                                                allianceMemBerCellIndex1.ToCellIndexBitSet()
                                                | allianceMemBerCellIndex2.ToCellIndexBitSet()
                                                | allianceMemBerCellIndex3.ToCellIndexBitSet()
                                                | allianceMemBerCellIndex4.ToCellIndexBitSet();
                                            var excludableCellNotes =
                                                (allianceHouseBitSet & ~ws.DeterminedCellBitSet & ~allianceMemberCellBitSet)
                                                .EnumerateAsCellIndexes()
                                                .SelectMany(cellIndex => (ws.GetCellNoteDigitBitSet(cellIndex) & allianceMemBerCellNoteBitSet).EnumerateAsCellNotes(cellIndex))
                                                .ToArray();
                                            if (excludableCellNotes.Length > 0)
                                            {
                                                // 排除対象の数字の候補が存在する。

                                                yield return (allianceMemberCellBitSet, allianceMemBerCellNoteBitSet, excludableCellNotes);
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

        #endregion

        #region EnumerateMatchPatternByHouse6

        /// <summary>
        /// 同盟の数が 6 のユニーク・レクタングル タイプ3の適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="additionalDigitBitSet">
        /// レクタングルの二つのセルの追加の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="allianceHouseBitSet">
        /// レクタングルを構成するセルを除いた同盟の対象のハウスに含まれるセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="allianceCellIndexBuffer">
        /// ユニーク・レクタングル タイプ3の適用対象のセルの位置を格納するための一時的なバッファです。個のバッファのサイズは 7 以上である必要があります。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ3を適用可能な配置の情報を示す以下のメンバーを持つタプルの列挙子を返します。
        /// <list type="bullet">
        /// <item>
        /// <term>allianceMemberCellBitSet</term>
        /// <description>レクタングルを構成するセルを除いた同盟の六つのメンバーのセルの位置のビット集合を示す <see cref="UInt128"/> 値です。この集合のサイズは 5 です。</description>
        /// </item>
        /// <item>
        /// <term>allianceCellNoteDigitBitSet</term>
        /// <description>同盟の六つの数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。この集合のサイズは 6 です。</description>
        /// </item>
        /// <item>
        /// <term>excludableCellNotes</term>
        /// <description>同盟によって排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値の配列です。</description>
        /// </item>
        /// </list>
        /// </returns>
        private static IEnumerable<(UInt128 allianceMemberCellBitSet, SudokuBoardCellDigitBitSet allianceCellNoteDigitBitSet, ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes)> EnumerateUniqueRectangleTypeThreeFormsByHouse6(
            SudokuBoardWorkspace ws,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            UInt128 allianceHouseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(allianceCellIndexBuffer.Length >= 7);
#endif
            const ushort NUMBER_OF_ALLIANCE_MEMBERS = 6;
#if DEBUG
            System.Diagnostics.Debug.Assert(NUMBER_OF_ALLIANCE_MEMBERS <= _MAX_ALLIANCE_MEMBER_COUNT);
#endif
            // レクタングルの二つのセルの追加の数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS を越えている場合は列挙を中断する。
            if (additionalDigitBitSet.GetPopCount() > NUMBER_OF_ALLIANCE_MEMBERS)
                yield break;

            // ハウス内で、レクタングルを構成するセルを除いて数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS 以下のセルを抽出する。
            var allianceMemBerCellIndexes = ExtractAllianceMemberCells(ws, NUMBER_OF_ALLIANCE_MEMBERS, allianceHouseBitSet, allianceCellIndexBuffer);

            // 抽出出来たセルの数が NUMBER_OF_ALLIANCE_MEMBERS - 1 未満であれば列挙を中断する。
            if (allianceMemBerCellIndexes.Length < NUMBER_OF_ALLIANCE_MEMBERS - 1)
                yield break;
            for (var keyIndex1 = 0; keyIndex1 < allianceMemBerCellIndexes.Length - 4; ++keyIndex1)
            {
                var allianceMemBerCellIndex1 = allianceMemBerCellIndexes.Span[keyIndex1];
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex1));
#endif
                var allianceMemBerCellNoteBitSet1_1 = ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex1);
                if (allianceMemBerCellNoteBitSet1_1.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                {
                    for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < allianceMemBerCellIndexes.Length - 3; ++keyIndex2)
                    {
                        var allianceMemBerCellIndex2 = allianceMemBerCellIndexes.Span[keyIndex2];
#if DEBUG
                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex2));
#endif
                        var allianceMemBerCellNoteBitSet1_2 = allianceMemBerCellNoteBitSet1_1 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex2);
                        if (allianceMemBerCellNoteBitSet1_2.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                        {
                            for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < allianceMemBerCellIndexes.Length - 2; ++keyIndex3)
                            {
                                var allianceMemBerCellIndex3 = allianceMemBerCellIndexes.Span[keyIndex3];
#if DEBUG
                                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex3));
#endif
                                var allianceMemBerCellNoteBitSet1_3 = allianceMemBerCellNoteBitSet1_2 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex3);
                                if (allianceMemBerCellNoteBitSet1_3.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                                {
                                    for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < allianceMemBerCellIndexes.Length - 1; ++keyIndex4)
                                    {
                                        var allianceMemBerCellIndex4 = allianceMemBerCellIndexes.Span[keyIndex4];
#if DEBUG
                                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex4));
#endif
                                        var allianceMemBerCellNoteBitSet1_4 = allianceMemBerCellNoteBitSet1_3 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex4);
                                        if (allianceMemBerCellNoteBitSet1_4.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                                        {
                                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < allianceMemBerCellIndexes.Length; ++keyIndex5)
                                            {
                                                var allianceMemBerCellIndex5 = allianceMemBerCellIndexes.Span[keyIndex5];
#if DEBUG
                                                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex5));
#endif
                                                var allianceMemBerCellNoteBitSet = allianceMemBerCellNoteBitSet1_4 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex5) | additionalDigitBitSet;
                                                if (allianceMemBerCellNoteBitSet.GetPopCount() == NUMBER_OF_ALLIANCE_MEMBERS)
                                                {
                                                    // レクタングルの一部となっている仮想セルも含め、合計 6 個のセルの数字の候補の和集合のサイズが 6 である。
                                                    // => ユニーク・レクタングル タイプ3 が成立している。

                                                    var allianceMemberCellBitSet =
                                                        allianceMemBerCellIndex1.ToCellIndexBitSet()
                                                        | allianceMemBerCellIndex2.ToCellIndexBitSet()
                                                        | allianceMemBerCellIndex3.ToCellIndexBitSet()
                                                        | allianceMemBerCellIndex4.ToCellIndexBitSet()
                                                        | allianceMemBerCellIndex5.ToCellIndexBitSet();
                                                    var excludableCellNotes =
                                                        (allianceHouseBitSet & ~ws.DeterminedCellBitSet & ~allianceMemberCellBitSet)
                                                        .EnumerateAsCellIndexes()
                                                        .SelectMany(cellIndex => (ws.GetCellNoteDigitBitSet(cellIndex) & allianceMemBerCellNoteBitSet).EnumerateAsCellNotes(cellIndex))
                                                        .ToArray();
                                                    if (excludableCellNotes.Length > 0)
                                                    {
                                                        // 排除対象の数字の候補が存在する。

                                                        yield return (allianceMemberCellBitSet, allianceMemBerCellNoteBitSet, excludableCellNotes);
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
            }
        }

        #endregion

        #region EnumerateMatchPatternByHouse7

        /// <summary>
        /// 同盟の数が 7 のユニーク・レクタングル タイプ3の適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="additionalDigitBitSet">
        /// レクタングルの二つのセルの追加の数字の候補のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。
        /// </param>
        /// <param name="allianceHouseBitSet">
        /// レクタングルを構成するセルを除いた同盟の対象のハウスに含まれるセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="allianceCellIndexBuffer">
        /// ユニーク・レクタングル タイプ3の適用対象のセルの位置を格納するための一時的なバッファです。個のバッファのサイズは 7 以上である必要があります。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ3を適用可能な配置の情報を示す以下のメンバーを持つタプルの列挙子を返します。
        /// <list type="bullet">
        /// <item>
        /// <term>allianceMemberCellBitSet</term>
        /// <description>レクタングルを構成するセルを除いた同盟の七つのメンバーのセルの位置のビット集合を示す <see cref="UInt128"/> 値です。この集合のサイズは 6 です。</description>
        /// </item>
        /// <item>
        /// <term>allianceCellNoteDigitBitSet</term>
        /// <description>同盟の七つの数字のビット集合を示す <see cref="SudokuBoardCellDigitBitSet"/> 値です。この集合のサイズは 7 です。</description>
        /// </item>
        /// <item>
        /// <term>excludableCellNotes</term>
        /// <description>同盟によって排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値の配列です。</description>
        /// </item>
        /// </list>
        /// </returns>
        private static IEnumerable<(UInt128 allianceMemberCellBitSet, SudokuBoardCellDigitBitSet allianceCellNoteDigitBitSet, ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes)> EnumerateUniqueRectangleTypeThreeFormsByHouse7(
            SudokuBoardWorkspace ws,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            UInt128 allianceHouseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(allianceCellIndexBuffer.Length >= 7);
#endif
            const ushort NUMBER_OF_ALLIANCE_MEMBERS = 7;
#if DEBUG
            System.Diagnostics.Debug.Assert(NUMBER_OF_ALLIANCE_MEMBERS <= _MAX_ALLIANCE_MEMBER_COUNT);
#endif
            // レクタングルの二つのセルの追加の数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS を越えている場合は列挙を中断する。
            if (additionalDigitBitSet.GetPopCount() > NUMBER_OF_ALLIANCE_MEMBERS)
                yield break;

            // ハウス内で、レクタングルを構成するセルを除いて数字の候補の数が NUMBER_OF_ALLIANCE_MEMBERS 以下のセルを抽出する。
            var allianceMemBerCellIndexes = ExtractAllianceMemberCells(ws, NUMBER_OF_ALLIANCE_MEMBERS, allianceHouseBitSet, allianceCellIndexBuffer);

            // 抽出出来たセルの数が NUMBER_OF_ALLIANCE_MEMBERS - 1 未満であれば列挙を中断する。
            if (allianceMemBerCellIndexes.Length < NUMBER_OF_ALLIANCE_MEMBERS - 1)
                yield break;
            for (var keyIndex1 = 0; keyIndex1 < allianceMemBerCellIndexes.Length - 5; ++keyIndex1)
            {
                var allianceMemBerCellIndex1 = allianceMemBerCellIndexes.Span[keyIndex1];
#if DEBUG
                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex1));
#endif
                var allianceMemBerCellNoteBitSet1_1 = ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex1);
                if (allianceMemBerCellNoteBitSet1_1.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                {
                    for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < allianceMemBerCellIndexes.Length - 4; ++keyIndex2)
                    {
                        var allianceMemBerCellIndex2 = allianceMemBerCellIndexes.Span[keyIndex2];
#if DEBUG
                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex2));
#endif
                        var allianceMemBerCellNoteBitSet1_2 = allianceMemBerCellNoteBitSet1_1 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex2);
                        if (allianceMemBerCellNoteBitSet1_2.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                        {
                            for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < allianceMemBerCellIndexes.Length - 3; ++keyIndex3)
                            {
                                var allianceMemBerCellIndex3 = allianceMemBerCellIndexes.Span[keyIndex3];
#if DEBUG
                                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex3));
#endif
                                var allianceMemBerCellNoteBitSet1_3 = allianceMemBerCellNoteBitSet1_2 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex3);
                                if (allianceMemBerCellNoteBitSet1_3.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                                {
                                    for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < allianceMemBerCellIndexes.Length - 2; ++keyIndex4)
                                    {
                                        var allianceMemBerCellIndex4 = allianceMemBerCellIndexes.Span[keyIndex4];
#if DEBUG
                                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex4));
#endif
                                        var allianceMemBerCellNoteBitSet1_4 = allianceMemBerCellNoteBitSet1_3 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex4);
                                        if (allianceMemBerCellNoteBitSet1_4.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                                        {
                                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < allianceMemBerCellIndexes.Length - 1; ++keyIndex5)
                                            {
                                                var allianceMemBerCellIndex5 = allianceMemBerCellIndexes.Span[keyIndex5];
#if DEBUG
                                                System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex5));
#endif
                                                var allianceMemBerCellNoteBitSet1_5 = allianceMemBerCellNoteBitSet1_4 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex5);
                                                if (allianceMemBerCellNoteBitSet1_5.GetPopCount() <= NUMBER_OF_ALLIANCE_MEMBERS)
                                                {
                                                    for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < allianceMemBerCellIndexes.Length; ++keyIndex6)
                                                    {
                                                        var allianceMemBerCellIndex6 = allianceMemBerCellIndexes.Span[keyIndex6];
#if DEBUG
                                                        System.Diagnostics.Debug.Assert(!ws.IsDetermined(allianceMemBerCellIndex6));
#endif
                                                        var allianceMemBerCellNoteBitSet = allianceMemBerCellNoteBitSet1_5 | ws.GetCellNoteDigitBitSet(allianceMemBerCellIndex6) | additionalDigitBitSet;
                                                        if (allianceMemBerCellNoteBitSet.GetPopCount() == NUMBER_OF_ALLIANCE_MEMBERS)
                                                        {
                                                            // レクタングルの一部となっている仮想セルも含め、合計 7 個のセルの数字の候補の和集合のサイズが 7 である。
                                                            // => ユニーク・レクタングル タイプ3 が成立している。

                                                            var allianceMemberCellBitSet =
                                                                allianceMemBerCellIndex1.ToCellIndexBitSet()
                                                                | allianceMemBerCellIndex2.ToCellIndexBitSet()
                                                                | allianceMemBerCellIndex3.ToCellIndexBitSet()
                                                                | allianceMemBerCellIndex4.ToCellIndexBitSet()
                                                                | allianceMemBerCellIndex5.ToCellIndexBitSet()
                                                                | allianceMemBerCellIndex6.ToCellIndexBitSet();
                                                            var excludableCellNotes =
                                                                (allianceHouseBitSet & ~ws.DeterminedCellBitSet & ~allianceMemberCellBitSet)
                                                                .EnumerateAsCellIndexes()
                                                                .SelectMany(cellIndex => (ws.GetCellNoteDigitBitSet(cellIndex) & allianceMemBerCellNoteBitSet).EnumerateAsCellNotes(cellIndex))
                                                                .ToArray();
                                                            if (excludableCellNotes.Length > 0)
                                                            {
                                                                // 排除対象の数字の候補が存在する。

                                                                yield return (allianceMemberCellBitSet, allianceMemBerCellNoteBitSet, excludableCellNotes);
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
                    }
                }
            }
        }

        #endregion
    }
}
