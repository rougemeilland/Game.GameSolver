using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.HardClass
{
    /// <summary>
    /// X-ウィングのオペレーションのクラスです。
    /// </summary>
    internal sealed class XWingOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        /// <summary>
        /// 行の数の最大値
        /// </summary>
        private const ushort _MAX_ROWS = 9;

        /// <summary>
        /// 列の数の最大値
        /// </summary>
        private const ushort _MAX_COLUMNS = 9;

        /// <summary>
        /// フィッシュの大きさ
        /// </summary>
        private const ushort _FISH_SIZE = 2;

        private XWingOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "X-ウィング (X-Wing)",
                  SudokuBoardDifficultyLevel.Hard,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なX-ウィングの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// X-ウィングの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// X-ウィングが適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある数字 D とある重複しない行 Row1, Row2 とある重複しない列 Col1, Col2 について、
            // 1) Row1 のハウスのセルには Col1, Col2 との二つの交差点のセルにのみ数字の候補 D が存在し、かつ
            // 2) Row2 のハウスのセルには Col1, Col2 との二つの交差点のセルにのみ数字の候補 D が存在する場合。
            // => まず、以下のことが言える。
            //      a) Row1 上において、Col1, Col2 の何れかの交差点のセルに数字 D が入り、かつ
            //      b) Row2 上において、Col1, Col2 の何れかの交差点のセルに数字 D が入る。
            //    仮に、Col1 上の Row1, Row2 との何れの交差点にあるセルにも数字 D が入らないとした場合、数字 D が入ることができるセルが足りなくなってしまう。
            //    そのため、Col1 上の Row1, Row2 との何れかの交差点にあるセルには必ず数字 D が入るので、交差点以外の全てのセルから数字の候補 D を排除できる。
            //    なお、Col2 についても同様である。
            //
            // 注1) 同一行にある数字 D を候補に持つセルの数が 1 の場合、より発見が容易な Hidden Single が適用可能であるため、本実装では 2 個以上の場合のみ考える。
            //
            // ※ Row1, Row2 と Col1, Col2 の合計 4 個の交差点にあるセルの数字の候補には必ず D がある。
            // ※上記の論拠は、行と列を言い換えても成立する。

            // 行ハウスがベースラインの場合
            {
                var keyRowsBuffer = ArrayPool<(SudokuBoardCellRow row, ushort cellCount)>.Shared.Rent(_MAX_ROWS);
                try
                {
                    for (var digit = SudokuBoardCellDigit.MinValue; digit <= SudokuBoardCellDigit.MaxValue; ++digit)
                    {
                        foreach (var operation in EnumerateMatchedPatternsByRowHouse(digit, ws.GetUndeterminedCellIndexBitSet(digit), keyRowsBuffer))
                            yield return operation;
                    }
                }
                finally
                {
                    ArrayPool<(SudokuBoardCellRow row, ushort cellCount)>.Shared.Return(keyRowsBuffer);
                }
            }

            // 列ハウスがベースラインの場合
            {
                var keyColumnsBuffer = ArrayPool<(SudokuBoardCellColumn column, ushort cellCount)>.Shared.Rent(_MAX_COLUMNS);
                try
                {
                    for (var digit = SudokuBoardCellDigit.MinValue; digit <= SudokuBoardCellDigit.MaxValue; ++digit)
                    {
                        foreach (var operation in EnumerateMatchedPatternsByColumnHouse(digit, ws.GetUndeterminedCellIndexBitSet(digit), keyColumnsBuffer))
                            yield return operation;
                    }
                }
                finally
                {
                    ArrayPool<(SudokuBoardCellColumn column, ushort cellCount)>.Shared.Return(keyColumnsBuffer);
                }
            }

            static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByRowHouse(SudokuBoardCellDigit digit, UInt128 allCellIndexBitSet, Memory<(SudokuBoardCellRow row, ushort cellCount)> keyRowsBuffer)
            {
                // X-ウィングを適用できる行を、digit を候補に持つセルがの数の範囲によって抽出する。
                var keyRows = allCellIndexBitSet.ExtractRowsByCellCount(keyRowsBuffer, _FISH_SIZE, _FISH_SIZE);

                // 抽出した行の数が不足している場合はX-ウィングが成立しないので、検索を中断する。
                if (keyRows.Length < _FISH_SIZE)
                    yield break;

                for (var keyIndex1 = 0; keyIndex1 < keyRows.Length - 1; ++keyIndex1)
                {
                    var keyRow1 = keyRows.Span[keyIndex1].row;
#if DEBUG
                    System.Diagnostics.Debug.Assert(keyRows.Span[keyIndex1].cellCount == _FISH_SIZE);
#endif
                    var keyRowHouse1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(keyRow1);
                    var keyRowCellIndexBitSet1 = allCellIndexBitSet & keyRowHouse1;
#if DEBUG
                    System.Diagnostics.Debug.Assert(keyRowCellIndexBitSet1.GetPopCount() == _FISH_SIZE);
#endif
                    var (keyColumn1, keyColumn2) = GetKeyPairColumns(keyRowCellIndexBitSet1);
                    var keyColumnHouse1 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(keyColumn1);
                    var keyColumnHouse2 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(keyColumn2);
                    var keyColumnHouse = keyColumnHouse1 | keyColumnHouse2;
                    for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyRows.Length; ++keyIndex2)
                    {
                        var keyRow2 = keyRows.Span[keyIndex2].row;
#if DEBUG
                        System.Diagnostics.Debug.Assert(keyRows.Span[keyIndex2].cellCount == _FISH_SIZE);
#endif
                        var keyRowHouse2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(keyRow2);
                        var keyRowCellIndexBitSet2 = allCellIndexBitSet & keyRowHouse2;
#if DEBUG
                        System.Diagnostics.Debug.Assert(keyRowCellIndexBitSet2.GetPopCount() == _FISH_SIZE);
#endif
                        if ((keyRowCellIndexBitSet2 & ~keyColumnHouse) == 0)
                        {
                            // 各行に 2 個の数字の候補 D を持つセルがあり、かつそれらの全てのセルはちょうど 2 個の列に収まっている。
                            // => X-ウィングの成立

                            var result =
                                MatchPatternByHouse(
                                    digit,
                                    SudokuBoardHouseType.Row,
                                    SudokuBoardHouseType.Column,
                                    allCellIndexBitSet,
                                    (keyRow1.ToHouseName(), keyRowHouse1, keyRowCellIndexBitSet1),
                                    (keyRow2.ToHouseName(), keyRowHouse2, keyRowCellIndexBitSet2),
                                    (keyColumn1.ToHouseName(), keyColumnHouse1),
                                    (keyColumn2.ToHouseName(), keyColumnHouse2));
                            if (result is not null)
                                yield return result;
                        }
                    }
                }

                static (SudokuBoardCellColumn keyColumn1, SudokuBoardCellColumn keyColumn2) GetKeyPairColumns(UInt128 cellIndexBitSet)
                {
#if DEBUG
                    System.Diagnostics.Debug.Assert(cellIndexBitSet.GetPopCount() == 2);
#endif
                    var cellIndex1 = cellIndexBitSet.GetOneCellIndex();
                    cellIndexBitSet &= ~cellIndex1.ToCellIndexBitSet();
                    var cellIndex2 = cellIndexBitSet.GetOneCellIndex();
#if DEBUG
                    cellIndexBitSet &= ~cellIndex2.ToCellIndexBitSet();
                    System.Diagnostics.Debug.Assert(cellIndexBitSet == 0);
#endif
                    return (SudokuBoardCellGeometry.GetColumn(cellIndex1), SudokuBoardCellGeometry.GetColumn(cellIndex2));
                }
            }

            static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByColumnHouse(SudokuBoardCellDigit digit, UInt128 allCellIndexBitSet, Memory<(SudokuBoardCellColumn column, ushort cellCount)> keyColumnsBuffer)
            {
                // X-ウィングを適用できる列を、digit を候補に持つセルがの数の範囲によって抽出する。
                var keyColumns = allCellIndexBitSet.ExtractColumnsByCellCount(keyColumnsBuffer, _FISH_SIZE, _FISH_SIZE);

                // 抽出した列の数が不足している場合はX-ウィングが成立しないので、検索を中断する。
                if (keyColumns.Length < _FISH_SIZE)
                    yield break;

                for (var keyIndex1 = 0; keyIndex1 < keyColumns.Length - 1; ++keyIndex1)
                {
                    var keyColumn1 = keyColumns.Span[keyIndex1].column;
#if DEBUG
                    System.Diagnostics.Debug.Assert(keyColumns.Span[keyIndex1].cellCount == _FISH_SIZE);
#endif
                    var keyColumnHouse1 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(keyColumn1);
                    var keyColumnCellIndexBitSet1 = allCellIndexBitSet & keyColumnHouse1;
#if DEBUG
                    System.Diagnostics.Debug.Assert(keyColumnCellIndexBitSet1.GetPopCount() == _FISH_SIZE);
#endif
                    var (keyRow1, keyRow2) = GetKeyPairRows(keyColumnCellIndexBitSet1);
                    var keyRowHouse1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(keyRow1);
                    var keyRowHouse2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(keyRow2);
                    var keyRowHouse = keyRowHouse1 | keyRowHouse2;
                    for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyColumns.Length; ++keyIndex2)
                    {
                        var keyColumn2 = keyColumns.Span[keyIndex2].column;
#if DEBUG
                        System.Diagnostics.Debug.Assert(keyColumns.Span[keyIndex2].cellCount == _FISH_SIZE);
#endif
                        var keyColumnHouse2 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(keyColumn2);
                        var keyColumnCellIndexBitSet2 = allCellIndexBitSet & keyColumnHouse2;
#if DEBUG
                        System.Diagnostics.Debug.Assert(keyColumnCellIndexBitSet2.GetPopCount() == _FISH_SIZE);
#endif
                        if ((keyColumnCellIndexBitSet2 & ~keyRowHouse) == 0)
                        {
                            // 各列に 2 個の数字の候補 D を持つセルがあり、かつそれらの全てのセルはちょうど 2 個の行に収まっている。
                            // => X-ウィングの成立

                            var result =
                                MatchPatternByHouse(
                                    digit,
                                    SudokuBoardHouseType.Column,
                                    SudokuBoardHouseType.Row,
                                    allCellIndexBitSet,
                                    (keyColumn1.ToHouseName(), keyColumnHouse1, keyColumnCellIndexBitSet1),
                                    (keyColumn2.ToHouseName(), keyColumnHouse2, keyColumnCellIndexBitSet2),
                                    (keyRow1.ToHouseName(), keyRowHouse1),
                                    (keyRow2.ToHouseName(), keyRowHouse2));
                            if (result is not null)
                                yield return result;
                        }
                    }
                }

                static (SudokuBoardCellRow keyRows1, SudokuBoardCellRow keyRows2) GetKeyPairRows(UInt128 cellIndexBitSet)
                {
#if DEBUG
                    System.Diagnostics.Debug.Assert(cellIndexBitSet.GetPopCount() == 2);
#endif
                    var cellIndex1 = cellIndexBitSet.GetOneCellIndex();
                    cellIndexBitSet &= ~cellIndex1.ToCellIndexBitSet();
                    var cellIndex2 = cellIndexBitSet.GetOneCellIndex();
#if DEBUG
                    cellIndexBitSet &= ~cellIndex2.ToCellIndexBitSet();
                    System.Diagnostics.Debug.Assert(cellIndexBitSet == 0);
#endif
                    return (SudokuBoardCellGeometry.GetRow(cellIndex1), SudokuBoardCellGeometry.GetRow(cellIndex2));
                }
            }

            static SudokuBoardOperation? MatchPatternByHouse(
                SudokuBoardCellDigit digit,
                SudokuBoardHouseType baseLineHouseType,
                SudokuBoardHouseType coverLineHouseType,
                UInt128 allCellIndexBitSet,
                (string houseName, UInt128 houseBitMask, UInt128 cellIndexBitSet) baseLineHouse1,
                (string houseName, UInt128 houseBitMask, UInt128 cellIndexBitSet) baseLineHouse2,
                (string houseName, UInt128 houseBitMask) coverLineHouse1,
                (string houseName, UInt128 houseBitMask) coverLineHouse2)
            {
                var allKeyCellIndexBitSet = baseLineHouse1.cellIndexBitSet | baseLineHouse2.cellIndexBitSet;
#if DEBUG
                System.Diagnostics.Debug.Assert(baseLineHouse1.cellIndexBitSet.GetPopCount() == _FISH_SIZE);
                System.Diagnostics.Debug.Assert(baseLineHouse2.cellIndexBitSet.GetPopCount() == _FISH_SIZE);
                System.Diagnostics.Debug.Assert((coverLineHouse1.houseBitMask & allKeyCellIndexBitSet).GetPopCount() == _FISH_SIZE);
                System.Diagnostics.Debug.Assert((coverLineHouse2.houseBitMask & allKeyCellIndexBitSet).GetPopCount() == _FISH_SIZE);
#endif
                var baseLineHouseBitMask = baseLineHouse1.houseBitMask | baseLineHouse2.houseBitMask;
                var coverLineHouseBitMask = coverLineHouse1.houseBitMask | coverLineHouse2.houseBitMask;
                var excludableCellsRegionBitMask = coverLineHouseBitMask & ~baseLineHouseBitMask;
#if DEBUG
                System.Diagnostics.Debug.Assert((excludableCellsRegionBitMask & ~allKeyCellIndexBitSet) == excludableCellsRegionBitMask, $"{nameof(excludableCellsRegionBitMask)} から {nameof(allKeyCellIndexBitSet)} を除去する必要はない。");
#endif
                var excludableCellIndexBitSet = allCellIndexBitSet & excludableCellsRegionBitMask;
                if (excludableCellIndexBitSet == 0)
                    return null;

                // 排除対象の数字の候補が存在する

                return
                    new XWingOperation(
                        excludableCellIndexBitSet.EnumerateAsCellNotes(digit),
                        allKeyCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat(baseLineHouseBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                            .Concat(excludableCellsRegionBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        allKeyCellIndexBitSet.EnumerateAsCellNotes(digit).ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                        GetDescriptionBuilder(
                            digit,
                            baseLineHouseType,
                            coverLineHouseType,
                            baseLineHouse1.houseName,
                            baseLineHouse2.houseName,
                            coverLineHouse1.houseName,
                            coverLineHouse2.houseName));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit digit,
                    SudokuBoardHouseType baseLineHouseType,
                    SudokuBoardHouseType coverLineHouseType,
                    string baseLineHouseName1,
                    string baseLineHouseName2,
                    string coverLineHouseName1,
                    string coverLineHouseName2)
                {
                    return
                        () =>
                        {
                            var baseLineHouseTypeName =
                                baseLineHouseType switch
                                {
                                    SudokuBoardHouseType.Row => "行",
                                    SudokuBoardHouseType.Column => "列",
                                    _ => throw new ApplicationException(),
                                };
                            var coverLineHouseTypeName =
                                coverLineHouseType switch
                                {
                                    SudokuBoardHouseType.Row => "行",
                                    SudokuBoardHouseType.Column => "列",
                                    _ => throw new ApplicationException(),
                                };
                            var digitText = digit.ToCellDigitText();
                            var baseLineHouseNamesText = $"{baseLineHouseName1}, {baseLineHouseName2}";
                            var coverLineHouseNamesText = $"{coverLineHouseName1}, {coverLineHouseName2}";
                            return
                                $"数字 {digitText} に着目します。\n" +
                                $"{baseLineHouseNamesText} の二つの{baseLineHouseTypeName}のどちらにおいても、" +
                                $"数字の候補に {digitText} が存在するマスは二つの{coverLineHouseTypeName} {coverLineHouseNamesText} との交差点にしか存在しません。\n" +
                                $"実際に {digitText} が入るマスは {baseLineHouseNamesText} の各{baseLineHouseTypeName}の間で各{coverLineHouseTypeName}に重複せずに分散する必要があるので、" +
                                $"{coverLineHouseNamesText} のどちらの{coverLineHouseTypeName}でも {baseLineHouseNamesText} との交差点にあるどちらかのマスには必ず {digitText} が入ります。\n" +
                                $"したがって、" +
                                $"{coverLineHouseNamesText} の各{coverLineHouseTypeName}の {baseLineHouseNamesText} との交差点以外にあるマスには {digitText} は入り得ないので、" +
                                $"それらのマスの数字の候補から {digitText} を排除します。";
                        };
                }
            }
        }
    }
}
