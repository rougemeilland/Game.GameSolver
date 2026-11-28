using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// ユニーク・レクタングル タイプ3のオペレーションのクラスです。
    /// </summary>
    internal sealed partial class UniqueRectangleTypeThreeOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private const ushort _MAX_HOUSE_SIZE = 9;

        /// <summary>
        /// 同盟のメンバーの最大値を示す <see cref="ushort"/> 値です。
        /// </summary>
        /// <remarks>
        /// 最大値が 7 である理由は、同盟のメンバーのうち一つは二つのセルを仮想化しており、また同盟のメンバー以外に除外対象となるセルが一つ以上存在しなければならず、
        /// その合計セル数がハウスに収容可能な最大セル数 (9) 以下でなければならないためである。
        /// </remarks>
        private const ushort _MAX_ALLIANCE_MEMBER_COUNT = 7;

        private UniqueRectangleTypeThreeOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "ユニーク・レクタングル タイプ3 (Unique Rectangle Type 3)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なユニーク・レクタングル タイプ3の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// ユニーク・レクタングル タイプ3の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトの列挙子を返します。
        /// ユニーク・レクタングル タイプ3が適用可能ではない場合は、空の列挙子を返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) 二つの異なる行 R1, R2 と二つの異なる列 C1, C2 と二つの異なる数字 D1, D2, と D1, D2 の何れも含まない数字の集合 Do が存在し、かつ
            // 3) R1, R2 と C1, C2 の合計四つの交点のセルの数字の候補には D1, D2 が含まれており、かつ
            // 4) R1 と C1, C2 の合計二つの交点のセル (P1, P2) の数字の候補は D1, D2, Do の要素の何れかのみであり、かつ
            // 5) D1, D2 および Do の要素の全ての数字は P1, P2 の何れかの数字の候補に必ず含まれており、かつ
            // 6) R2 と C1, C2 の合計二つの交点のセルの数字の候補は D1, D2 のみであり、かつ
            // 7) 以下の条件のうちどちらかだけが成立し、かつ
            //   a) R1, R2 の両方と交差するブロックが存在する。
            //   b) C1, C2 の両方と交差するブロックが存在する。
            // 8) Do ⊂ Da である数字の集合 Da が存在し、かつ
            // 9) P1, P2 の共通のハウス H に P1, P2 を除いて Da の要素のみを数字の候補に持つセルの集合 Pa, |Pa| = |Da| - 1 が存在する場合。
            // このような状況において、P1, P2 の何れにも Do の何れも入らないと仮定すると禁じ手パターンが成立してしまい複数解が存在してしまうので、P1, P2 の何れにかには Do の何れかが入る。
            // P1, P2 をグループ化してひとつの仮想的なセル Pv と見做すと、Pv には必ず Do の何れかが入ると言える。
            // Pv ∪ Pa の各セルは全て H に存在し、かつその数字はぞれぞれ Da 要素の何れかであり、|Pv ∪ Pa| = |Da| であるので、H ∖ Pv ∖ Pa の要素のセルには Da の何れも入り得ない。
            // したがって、H ∖ Pv ∖ Pa の要素のセルの数字の候補から Da の要素である数字を排除できる。
            // ※ この論法は行と列を言い換えても成立する。
            // ※ 禁じ手パターンの詳細については以下の URL を参照。
            //    https://github.com/rougemeilland/Game.GameSolver/blob/main/Docs/About-Deadly-Pattern.txt

            var keyCellIndexBuffer = ArrayPool<SudokuBoardCellIndex>.Shared.Rent(_MAX_HOUSE_SIZE - 2);
            try
            {

                // 禁じ手パターンの候補を列挙する。
                foreach (var (row1, row2, column3, column4, cell13, cell14, cell23, cell24) in ws.EnumerateUniqueRectanglePatterns())
                {
#if DEBUG
                    System.Diagnostics.Debug.Assert(cell13.cellNoteDigitBitSet.GetPopCount() == 2);
                    System.Diagnostics.Debug.Assert(cell14.cellNoteDigitBitSet.GetPopCount() >= 2);
                    System.Diagnostics.Debug.Assert(cell23.cellNoteDigitBitSet.GetPopCount() >= 2);
                    System.Diagnostics.Debug.Assert(cell24.cellNoteDigitBitSet.GetPopCount() >= 2);
#endif
                    if (cell14.cellNoteDigitBitSet.GetPopCount() == 2)
                    {
                        // row1 の column3, column4 との交点のセルの数字の候補には追加の数字はない。

                        if (cell23.cellNoteDigitBitSet.GetPopCount() > 2 && cell24.cellNoteDigitBitSet.GetPopCount() > 2)
                        {
                            // row2 の column3, column4 との交点のセルには共に追加の数字がある。

                            var additionalDigitBitSet = (cell23.cellNoteDigitBitSet | cell24.cellNoteDigitBitSet) & ~cell13.cellNoteDigitBitSet;

                            // additionalDigitBitSet の要素が 1 個だとユニーク・レクタングル タイプ2の条件と重複するので 2 個以上の場合に限定する。
                            if (additionalDigitBitSet.GetPopCount() >= 2)
                            {
                                // row2 のハウスに対してユニーク・レクタングル タイプ3の成立を試みる。

                                var block13 = SudokuBoardCellGeometry.GetBlock(cell13.cellIndex);
                                var block14 = SudokuBoardCellGeometry.GetBlock(cell14.cellIndex);
                                var block23 = SudokuBoardCellGeometry.GetBlock(cell23.cellIndex);
                                var block24 = SudokuBoardCellGeometry.GetBlock(cell24.cellIndex);
                                var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                                var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                                var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                                var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                                var rowHouseMask = rowHouseMask1 | rowHouseMask2;
                                var columnHouseMask = columnHouseMask3 | columnHouseMask4;
                                var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block13);
                                var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block14);
                                var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block23);
                                var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block24);

                                // row2 上で同盟を探す。
                                foreach (var (allianceMemberCellBitSet, allianceCellNoteDigitBitSet, excludableCellNotes)
                                    in EnumerateUniqueRectangleTypeThreeFormsByHouse(
                                        ws,
                                        additionalDigitBitSet,
                                        rowHouseMask2 & ~cell23.cellIndex.ToCellIndexBitSet() & ~cell24.cellIndex.ToCellIndexBitSet(),
                                        keyCellIndexBuffer))
                                {
                                    yield return
                                        GetOperationObject(
                                            cell13.cellNoteDigitBitSet,
                                            additionalDigitBitSet,
                                            allianceCellNoteDigitBitSet,
                                            rowHouseMask & columnHouseMask,
                                            rowHouseMask2,
                                            allianceMemberCellBitSet,
                                            rowHouseMask | columnHouseMask,
                                            (blockHouseMask13 & blockHouseMask14)
                                                | (blockHouseMask23 & blockHouseMask24)
                                                | (blockHouseMask13 & blockHouseMask23)
                                                | (blockHouseMask14 & blockHouseMask24),
                                            rowHouseMask2,
                                            (((rowHouseMask2 & columnHouseMask) | allianceMemberCellBitSet) & ~ws.DeterminedCellBitSet)
                                                .EnumerateAsCellIndexes()
                                                .SelectMany(cellIndex => ws.GetCellNoteDigitBitSet(cellIndex).EnumerateAsCellNotes(cellIndex))
                                                .ToArray(),
                                            excludableCellNotes,
                                            (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                            (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                            (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                            (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                            row2.ToHouseName());
                                }

                                if (block23 == block24)
                                {
                                    // cell23 と cell24 が同一ブロックに存在する。
                                    // => block23 のハウスに対してユニーク・レクタングル タイプ3の成立を試みる。

                                    // block23 上で同盟を探す。
                                    foreach (var (allianceMemberCellBitSet, allianceCellNoteDigitBitSet, excludableCellNotes)
                                        in EnumerateUniqueRectangleTypeThreeFormsByHouse(
                                            ws,
                                            additionalDigitBitSet,
                                            blockHouseMask23 & ~cell23.cellIndex.ToCellIndexBitSet() & ~cell24.cellIndex.ToCellIndexBitSet(),
                                            keyCellIndexBuffer))
                                    {
                                        yield return
                                            GetOperationObject(
                                                cell13.cellNoteDigitBitSet,
                                                additionalDigitBitSet,
                                                allianceCellNoteDigitBitSet,
                                                rowHouseMask & columnHouseMask,
                                                rowHouseMask2,
                                                allianceMemberCellBitSet,
                                                rowHouseMask | columnHouseMask,
                                                (blockHouseMask13 & blockHouseMask14)
                                                    | (blockHouseMask23 & blockHouseMask24)
                                                    | (blockHouseMask13 & blockHouseMask23)
                                                    | (blockHouseMask14 & blockHouseMask24),
                                                blockHouseMask23,
                                                (((rowHouseMask2 & columnHouseMask) | allianceMemberCellBitSet) & ~ws.DeterminedCellBitSet)
                                                    .EnumerateAsCellIndexes()
                                                    .SelectMany(cellIndex => ws.GetCellNoteDigitBitSet(cellIndex).EnumerateAsCellNotes(cellIndex))
                                                    .ToArray(),
                                                excludableCellNotes,
                                                (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                                (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                                (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                                (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                                block23.ToHouseName());
                                    }
                                }
                            }
                        }
                    }
                    else if (cell23.cellNoteDigitBitSet.GetPopCount() == 2)
                    {
                        // column3 の row1, row2 との交点のセルの数字の候補には追加の数字はない。

                        if (cell14.cellNoteDigitBitSet.GetPopCount() > 2 && cell24.cellNoteDigitBitSet.GetPopCount() > 2)
                        {
                            //cColumn4 の row1, row2 との交点のセルには共に追加の数字がある。

                            var additionalDigitBitSet = (cell14.cellNoteDigitBitSet | cell24.cellNoteDigitBitSet) & ~cell13.cellNoteDigitBitSet;

                            // additionalDigitBitSet の要素が 1 個だとユニーク・レクタングル タイプ2の条件と重複するので 2 個以上の場合に限定する。
                            if (additionalDigitBitSet.GetPopCount() >= 2)
                            {
                                // column4 のハウスに対してユニーク・レクタングル タイプ3の成立を試みる。

                                var block13 = SudokuBoardCellGeometry.GetBlock(cell13.cellIndex);
                                var block14 = SudokuBoardCellGeometry.GetBlock(cell14.cellIndex);
                                var block23 = SudokuBoardCellGeometry.GetBlock(cell23.cellIndex);
                                var block24 = SudokuBoardCellGeometry.GetBlock(cell24.cellIndex);
                                var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
                                var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
                                var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
                                var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
                                var rowHouseMask = rowHouseMask1 | rowHouseMask2;
                                var columnHouseMask = columnHouseMask3 | columnHouseMask4;
                                var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block13);
                                var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block14);
                                var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block23);
                                var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block24);

                                // column4 上で同盟を探す
                                foreach (var (allianceMemberCellBitSet, allianceCellNoteDigitBitSet, excludableCellNotes)
                                    in EnumerateUniqueRectangleTypeThreeFormsByHouse(
                                        ws,
                                        additionalDigitBitSet,
                                        columnHouseMask4 & ~cell14.cellIndex.ToCellIndexBitSet() & ~cell24.cellIndex.ToCellIndexBitSet(),
                                        keyCellIndexBuffer))
                                {
                                    yield return
                                        GetOperationObject(
                                            cell13.cellNoteDigitBitSet,
                                            additionalDigitBitSet,
                                            allianceCellNoteDigitBitSet,
                                            rowHouseMask & columnHouseMask,
                                            columnHouseMask4,
                                            allianceMemberCellBitSet,
                                            rowHouseMask | columnHouseMask,
                                            (blockHouseMask13 & blockHouseMask14)
                                                | (blockHouseMask23 & blockHouseMask24)
                                                | (blockHouseMask13 & blockHouseMask23)
                                                | (blockHouseMask14 & blockHouseMask24),
                                            columnHouseMask4,
                                            (((columnHouseMask4 & rowHouseMask) | allianceMemberCellBitSet) & ~ws.DeterminedCellBitSet)
                                                .EnumerateAsCellIndexes()
                                                .SelectMany(cellIndex => ws.GetCellNoteDigitBitSet(cellIndex).EnumerateAsCellNotes(cellIndex))
                                                .ToArray(),
                                            excludableCellNotes,
                                            (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                            (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                            (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                            (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                            column4.ToHouseName());
                                }

                                if (block14 == block24)
                                {
                                    // cell14 と cell24 が同一ブロックに存在する。
                                    // => block14 のハウスに対してユニーク・レクタングル タイプ3の成立を試みる。

                                    // block14 上で同盟を探す
                                    foreach (var (allianceMemberCellBitSet, allianceCellNoteDigitBitSet, excludableCellNotes)
                                        in EnumerateUniqueRectangleTypeThreeFormsByHouse(
                                            ws,
                                            additionalDigitBitSet,
                                            blockHouseMask14 & ~cell14.cellIndex.ToCellIndexBitSet() & ~cell24.cellIndex.ToCellIndexBitSet(),
                                            keyCellIndexBuffer))
                                    {
                                        yield return
                                            GetOperationObject(
                                                cell13.cellNoteDigitBitSet,
                                                additionalDigitBitSet,
                                                allianceCellNoteDigitBitSet,
                                                rowHouseMask & columnHouseMask,
                                                columnHouseMask4,
                                                allianceMemberCellBitSet,
                                                rowHouseMask | columnHouseMask,
                                                (blockHouseMask13 & blockHouseMask14)
                                                    | (blockHouseMask23 & blockHouseMask24)
                                                    | (blockHouseMask13 & blockHouseMask23)
                                                    | (blockHouseMask14 & blockHouseMask24),
                                                blockHouseMask14,
                                                (((columnHouseMask4 & rowHouseMask) | allianceMemberCellBitSet) & ~ws.DeterminedCellBitSet)
                                                    .EnumerateAsCellIndexes()
                                                    .SelectMany(cellIndex => ws.GetCellNoteDigitBitSet(cellIndex).EnumerateAsCellNotes(cellIndex))
                                                    .ToArray(),
                                                excludableCellNotes,
                                                (column4.ToHouseName(), column4 - SudokuBoardCellColumn.One),
                                                (column3.ToHouseName(), column3 - SudokuBoardCellColumn.One),
                                                (row1.ToHouseName(), row1 - SudokuBoardCellRow.One),
                                                (row2.ToHouseName(), row2 - SudokuBoardCellRow.One),
                                                block14.ToHouseName());
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        // ユニーク・レクタングル タイプ3は成立していない。
                    }
                }
            }
            finally
            {
                ArrayPool<SudokuBoardCellIndex>.Shared.Return(keyCellIndexBuffer);
            }
        }

        private static IEnumerable<(UInt128 allianceMemberCellBitSet, SudokuBoardCellDigitBitSet allianceCellNoteDigitBitSet, ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes)> EnumerateUniqueRectangleTypeThreeFormsByHouse(
            SudokuBoardWorkspace ws,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            UInt128 allianceHouseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
            => EnumerateUniqueRectangleTypeThreeFormsByHouse2(ws, additionalDigitBitSet, allianceHouseBitSet, allianceCellIndexBuffer)
                .Concat(EnumerateUniqueRectangleTypeThreeFormsByHouse3(ws, additionalDigitBitSet, allianceHouseBitSet, allianceCellIndexBuffer))
                .Concat(EnumerateUniqueRectangleTypeThreeFormsByHouse4(ws, additionalDigitBitSet, allianceHouseBitSet, allianceCellIndexBuffer))
                .Concat(EnumerateUniqueRectangleTypeThreeFormsByHouse5(ws, additionalDigitBitSet, allianceHouseBitSet, allianceCellIndexBuffer))
                .Concat(EnumerateUniqueRectangleTypeThreeFormsByHouse6(ws, additionalDigitBitSet, allianceHouseBitSet, allianceCellIndexBuffer))
                .Concat(EnumerateUniqueRectangleTypeThreeFormsByHouse7(ws, additionalDigitBitSet, allianceHouseBitSet, allianceCellIndexBuffer));

        private static ReadOnlyMemory<SudokuBoardCellIndex> ExtractAllianceMemberCells(
            SudokuBoardWorkspace ws,
            ushort numberOfAllianceMembers,
            UInt128 houseBitSet,
            Memory<SudokuBoardCellIndex> allianceCellIndexBuffer)
        {
            var allianceMemBerCellCount = 0;
            for (var scanningCellIndexBitSet = houseBitSet; scanningCellIndexBitSet != 0;)
            {
                var cellindex = scanningCellIndexBitSet.GetOneCellIndex();
                if (!ws.IsDetermined(cellindex))
                {
                    if (ws.GetCellNoteDigitBitSet(cellindex).GetPopCount() <= numberOfAllianceMembers)
                        allianceCellIndexBuffer.Span[allianceMemBerCellCount++] = cellindex;
                }

                scanningCellIndexBitSet &= ~cellindex.ToCellIndexBitSet();
            }

            return allianceCellIndexBuffer[..allianceMemBerCellCount];
        }

        private static UniqueRectangleTypeThreeOperation GetOperationObject(
            SudokuBoardCellDigitBitSet rectangleDigitBitSet,
            SudokuBoardCellDigitBitSet additionalDigitBitSet,
            SudokuBoardCellDigitBitSet allianceDigitBitSet,
            UInt128 rectangleCellIndexBitSet,
            UInt128 baseLineHouseBitMask,
            UInt128 allianceCellIndexBitset,
            UInt128 linkHouseMask,
            UInt128 blockHouseMask,
            UInt128 excludableCellRegionBitMask,
            ReadOnlyMemory<SudokuBoardCellPositionDigit> allianceMemberCellNotes,
            ReadOnlyMemory<SudokuBoardCellPositionDigit> excludableCellNotes,
            (string houseName, int order) baseLine,
            (string houseName, int order) parallelLineToBaseline,
            (string houseName, int order) coverLine1,
            (string houseName, int order) coverLine2,
            string allianceHouseName)
        {
            return
                new UniqueRectangleTypeThreeOperation(
                    excludableCellNotes.AsEnumerable(),
                    rectangleCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                        .Concat((linkHouseMask & ~rectangleCellIndexBitSet & ~excludableCellRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                        .Concat((blockHouseMask & ~linkHouseMask & ~rectangleCellIndexBitSet & ~excludableCellRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4))
                        .Concat(excludableCellRegionBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                    rectangleCellIndexBitSet.EnumerateAsCellIndexes().SelectMany(cellIndex => rectangleDigitBitSet.EnumerateAsCellDigits(), (cellIndex, cellNoteDigit) => (new SudokuBoardCellPositionDigit(cellIndex, cellNoteDigit), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                        .Concat(allianceMemberCellNotes.AsEnumerable().Select(note => (note, SudokuBoardCellNoteEffect.PositivelyHilightedType2))),
                    GetDescriptionBuilder(
                        rectangleDigitBitSet,
                        additionalDigitBitSet,
                        rectangleCellIndexBitSet,
                        baseLineHouseBitMask,
                        allianceDigitBitSet,
                        allianceCellIndexBitset,
                        baseLine,
                        parallelLineToBaseline,
                        coverLine1,
                        coverLine2,
                        allianceHouseName));

            static Func<string> GetDescriptionBuilder(
                SudokuBoardCellDigitBitSet rectangleDigitBitSet,
                SudokuBoardCellDigitBitSet additionalDigitBitSet,
                UInt128 rectangleCellIndexBitSet,
                UInt128 baseLineHouseBitMask,
                SudokuBoardCellDigitBitSet allianceDigitBitSet,
                UInt128 allianceCellIndexBitset,
                (string houseName, int order) baseLine,
                (string houseName, int order) parallelLineToBaseline,
                (string houseName, int order) coverLine1,
                (string houseName, int order) coverLine2,
                string allianceHouseName)
            {
                return
                    () =>
                    {
                        var fullAllianceDigitBitSet = allianceDigitBitSet | additionalDigitBitSet;
                        var allianceCellsCount = allianceCellIndexBitset.GetPopCount();
                        var allianceDigitsCount = fullAllianceDigitBitSet.GetPopCount();
#if DEBUG
                        System.Diagnostics.Debug.Assert(allianceCellsCount + 1 == allianceDigitsCount);
#endif
                        var rectangleDigitsText = string.Join(", ", rectangleDigitBitSet.EnumerateAsCellDigitTexts());
                        var additionalDigitsText = string.Join(", ", additionalDigitBitSet.EnumerateAsCellDigitTexts());
                        var fullAllianceDigitsText = string.Join(", ", fullAllianceDigitBitSet.EnumerateAsCellDigitTexts());
                        var baseLineCornerCellPositionsText = string.Join(", ", (rectangleCellIndexBitSet & baseLineHouseBitMask).EnumerateAsCellPositionTexts());
                        var allianceCellPositionsText = string.Join(", ", allianceCellIndexBitset.EnumerateAsCellPositionTexts());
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
                            $"まず、以下の条件が成立しているのがわかります。\n" +
                            $"1) {parallelLineToBaseline.houseName} で {coverLineHouseNamesText} との交差点の二つのマスの数字の候補は {rectangleDigitsText} のみで、かつ\n" +
                            $"2) {baseLine.houseName} で {coverLineHouseNamesText} との交差点 ({baseLineCornerCellPositionsText}) の二つのマスの数字の候補は {rectangleDigitsText} に加えて {additionalDigitsText} の何れかのみで、かつ\n" +
                            $"3) {baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点の四つのマスは二つのブロック内に収まっている。\n" +
                            $"\n" +
                            $"ここで、「{baseLineCornerCellPositionsText} の何れのマスの数字も {additionalDigitsText} の何れでもない」という仮定をしてみます。\n" +
                            $"すると、{baseLineHouseNamesText} と {coverLineHouseNamesText} の交差点にある四つのマスには二つの数字 {rectangleDigitsText} の何れかのみしか入り得なくなります。\n" +
                            $"これは「禁じ手パターン (Deadly Pattern)」と呼ばれる配置で、複数の解の存在を保証してしまいます。\n" +
                            $"解が一つしかない数独の盤面ではこの状況はあり得ないので、" +
                            $"「{baseLineCornerCellPositionsText} の何れのマスの数字も {additionalDigitsText} の何れでもない」という仮定が誤っていることになります。\n" +
                            $"したがって、{baseLineCornerCellPositionsText} の何れかのマスには必ず {additionalDigitsText} の何れかが入ります。\n" +
                            $"\n" +
                            $"次に、{baseLineCornerCellPositionsText} の二つのマスを「{additionalDigitsText} の何れかが必ず入る一つの『場所』」と捉えてみます。\n" +
                            $"同じ{allianceHouseName}の {allianceCellPositionsText} の {allianceCellsCount} 個のマスも含めて合計 {allianceCellsCount + 1} 個の『場所』に入り得る数字は {allianceDigitsCount} 個の数字 {fullAllianceDigitsText} の何れかだけです。\n" +
                            $"したがって、{allianceHouseName}の他の『場所』(マス) には {fullAllianceDigitsText} の何れも入り得ないので、それらのマスの数字の候補から {fullAllianceDigitsText} を排除します。";
                    };
            }
        }
    }
}
