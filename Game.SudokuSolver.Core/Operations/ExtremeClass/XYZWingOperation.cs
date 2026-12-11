using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// XYZ-Wingのオペレーションのクラスです。
    /// </summary>
    internal sealed class XYZWingOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private XYZWingOperation(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "XYZ-Wing",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なXYZ-Wingの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// XYZ-Wingの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// XYZ-Wingが適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある三つのセル P, Px, Py と 三つの数字 Dx, Dy, Dz, に対して、
            // 1) P の数字の候補が Dx, Dy, Dz のみであり、かつ
            // 2) Px は P と何れかのハウスを共有しており、かつ
            // 3) Px の数字の候補が Dx, Dz のみであり、かつ
            // 4) Py は P と何れかのハウスを共有しており、かつ
            // 5) Py の数字の候補が Dy, Dz のみである場合。
            // => もし、P の数字が Dx である場合、Px には Dx は入り得ないので、Px には Dz が入る。
            //    もし、P の数字が Dx ではない場合 (つまり Dy である場合)、Py には Dy は入り得ないので、Py には Dz が入る。
            //    P に入る数字が Dx, Dy, Dz のどれになるにしろ、P, Px, Py の何れかのセルには Dz が入るので、P および Px および Py と ハウスを共有する他のセルの数字は Dz ではあり得ない。
            //    よって、P および Px および Py と ハウスを共有する他のセルの数字の候補から Dz を排除出来る。

            var undeterminedCellIndexBitSet = SudokuBoardCellGeometry.AllCellIndexBitSet & ~ws.DeterminedCellBitSet;
            for (var scanningPivotCellIndexBitSet = undeterminedCellIndexBitSet; scanningPivotCellIndexBitSet != 0;)
            {
                var pivotCellIndex = scanningPivotCellIndexBitSet.GetOneCellIndex();
                var pivotCellIndexBitSet = pivotCellIndex.ToCellIndexBitSet();
                var pivotCellNoteDigitBitSet = ws.GetCellNoteDigitBitSet(pivotCellIndex);
                if (pivotCellNoteDigitBitSet.GetPopCount() == 3)
                {
                    for (var scanningCellNoteDigitZBitSet = pivotCellNoteDigitBitSet; scanningCellNoteDigitZBitSet != SudokuBoardCellDigitBitSet.None;)
                    {
                        var cellNoteDigitZ = scanningCellNoteDigitZBitSet.GetOneCellDigit();
                        var cellNoteDigitZBitSet = cellNoteDigitZ.ToCellDigitBitSet();
                        var (cellNoteDigitX, cellNoteDigitY) = (pivotCellNoteDigitBitSet & ~cellNoteDigitZBitSet).SplitAsPairCellDigits();
                        var xWingCellNoteDigitBitSet = cellNoteDigitX.ToCellDigitBitSet() | cellNoteDigitZBitSet;
                        var yWingCellNoteDigitBitSet = cellNoteDigitY.ToCellDigitBitSet() | cellNoteDigitZBitSet;
#if DEBUG
                        System.Diagnostics.Debug.Assert(cellNoteDigitX != cellNoteDigitY);
#endif
                        var visibleFromPivotCellIndexBitMask = SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(pivotCellIndex) & ~pivotCellIndexBitSet;
                        for (var scanningXWingCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(cellNoteDigitX) & ws.GetUndeterminedCellIndexBitSet(cellNoteDigitZ) & visibleFromPivotCellIndexBitMask; scanningXWingCellIndexBitSet != 0;)
                        {
                            var xWingCellIndex = scanningXWingCellIndexBitSet.GetOneCellIndex();
#if DEBUG
                            System.Diagnostics.Debug.Assert(xWingCellIndex != pivotCellIndex);
#endif
                            if (ws.GetCellNoteDigitBitSet(xWingCellIndex) == xWingCellNoteDigitBitSet)
                            {
                                for (var scanningYWingCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(cellNoteDigitY) & ws.GetUndeterminedCellIndexBitSet(cellNoteDigitZ) & visibleFromPivotCellIndexBitMask; scanningYWingCellIndexBitSet != 0;)
                                {
                                    var yWingCellIndex = scanningYWingCellIndexBitSet.GetOneCellIndex();
#if DEBUG
                                    System.Diagnostics.Debug.Assert(yWingCellIndex != pivotCellIndex && yWingCellIndex != xWingCellIndex);
#endif
                                    if (ws.GetCellNoteDigitBitSet(yWingCellIndex) == yWingCellNoteDigitBitSet)
                                    {
                                        var excludableCellRegionBitMask =
                                            SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(pivotCellIndex)
                                            & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(xWingCellIndex)
                                            & SudokuBoardCellGeometry.GetVisibleCellIndexBitSet(yWingCellIndex)
                                            & ~pivotCellIndex.ToCellIndexBitSet()
                                            & ~xWingCellIndex.ToCellIndexBitSet()
                                            & ~yWingCellIndex.ToCellIndexBitSet();
                                        var excludableCellIndexBitSet = excludableCellRegionBitMask & ws.GetUndeterminedCellIndexBitSet(cellNoteDigitZ);
                                        if (excludableCellIndexBitSet != 0)
                                        {
                                            yield return
                                                GetOperationObject(
                                                    cellNoteDigitX,
                                                    cellNoteDigitY,
                                                    cellNoteDigitZ,
                                                    pivotCellIndex,
                                                    xWingCellIndex,
                                                    yWingCellIndex,
                                                    GetCommonHouse(pivotCellIndex, xWingCellIndex),
                                                    GetCommonHouse(pivotCellIndex, yWingCellIndex),
                                                    excludableCellRegionBitMask,
                                                    excludableCellIndexBitSet);
                                        }
                                    }

                                    scanningYWingCellIndexBitSet &= ~yWingCellIndex.ToCellIndexBitSet();
                                }
                            }

                            scanningXWingCellIndexBitSet &= ~xWingCellIndex.ToCellIndexBitSet();
                        }

                        scanningCellNoteDigitZBitSet &= ~cellNoteDigitZBitSet;
                    }
                }

                scanningPivotCellIndexBitSet &= ~pivotCellIndexBitSet;
            }

            static (string commonHouseName, UInt128 commonHouseBitMask) GetCommonHouse(SudokuBoardCellIndex cellIndex1, SudokuBoardCellIndex cellIndex2)
            {
                var (column1, row1, block1) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex1);
                var (column2, row2, block2) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex2);
                if (row1 == row2)
                    return (row1.ToHouseName(), SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1));
                else if (column1 == column2)
                    return (column1.ToHouseName(), SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column1));
                else if (block1 == block2)
                    return (block1.ToHouseName(), SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block1));
                else
                    throw new ApplicationException();
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellDigit cellNoteDigitX,
                SudokuBoardCellDigit cellNoteDigitY,
                SudokuBoardCellDigit cellNoteDigitZ,
                SudokuBoardCellIndex pivotCellIndex,
                SudokuBoardCellIndex xWingCellIndex,
                SudokuBoardCellIndex yWingCellIndex,
                (string houseName, UInt128 cellIndexBitMask) xWingHouse,
                (string houseName, UInt128 cellIndexBitMask) yWingHouse,
                UInt128 excludableCellRegionBitMask,
                UInt128 excludableCellBitSet)
            {
                var keyCellIndexBitSet =
                    pivotCellIndex.ToCellIndexBitSet()
                    | xWingCellIndex.ToCellIndexBitSet()
                    | yWingCellIndex.ToCellIndexBitSet();
                var wingHouseBitMask = xWingHouse.cellIndexBitMask | yWingHouse.cellIndexBitMask;
                return
                    new XYZWingOperation(
                        excludableCellBitSet.EnumerateAsCellNotes(cellNoteDigitZ),
                        keyCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((wingHouseBitMask & ~keyCellIndexBitSet & ~excludableCellRegionBitMask).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat(excludableCellRegionBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        Enumerable.Empty<(SudokuBoardCellPositionDigit, SudokuBoardCellNoteEffect)>()
                            .Append((new SudokuBoardCellPositionDigit(pivotCellIndex, cellNoteDigitX), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(pivotCellIndex, cellNoteDigitY), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(xWingCellIndex, cellNoteDigitX), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(yWingCellIndex, cellNoteDigitY), SudokuBoardCellNoteEffect.PositivelyHilightedType1))
                            .Append((new SudokuBoardCellPositionDigit(pivotCellIndex, cellNoteDigitZ), SudokuBoardCellNoteEffect.PositivelyHilightedType2))
                            .Append((new SudokuBoardCellPositionDigit(xWingCellIndex, cellNoteDigitZ), SudokuBoardCellNoteEffect.PositivelyHilightedType2))
                            .Append((new SudokuBoardCellPositionDigit(yWingCellIndex, cellNoteDigitZ), SudokuBoardCellNoteEffect.PositivelyHilightedType2)),
                        GetDescriptionBuilder(
                            cellNoteDigitX,
                            cellNoteDigitY,
                            cellNoteDigitZ,
                            pivotCellIndex,
                            xWingCellIndex,
                            yWingCellIndex,
                            xWingHouse.houseName,
                            yWingHouse.houseName));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit cellNoteDigitX,
                    SudokuBoardCellDigit cellNoteDigitY,
                    SudokuBoardCellDigit cellNoteDigitZ,
                    SudokuBoardCellIndex pivotCellIndex,
                    SudokuBoardCellIndex xWingCellIndex,
                    SudokuBoardCellIndex yWingCellIndex,
                    string xWingHouseName,
                    string yWingHouseName)
                {
                    return
                        () =>
                        {
                            var cellNoteDigitTextX = cellNoteDigitX.ToCellDigitText();
                            var cellNoteDigitTextY = cellNoteDigitY.ToCellDigitText();
                            var cellNoteDigitTextZ = cellNoteDigitZ.ToCellDigitText();
                            var cellNoteDigitTextX_Y_Z = string.Join(", ", (cellNoteDigitX.ToCellDigitBitSet() | cellNoteDigitY.ToCellDigitBitSet() | cellNoteDigitZ.ToCellDigitBitSet()).EnumerateAsCellDigitTexts());
                            var cellNoteDigitTextX_Y = string.Join(", ", (cellNoteDigitX.ToCellDigitBitSet() | cellNoteDigitY.ToCellDigitBitSet()).EnumerateAsCellDigitTexts());
                            var pivotCellPositionText = pivotCellIndex.ToFriendlyString();
                            var xWingCellPositionText = xWingCellIndex.ToFriendlyString();
                            var yWingCellPositionText = yWingCellIndex.ToFriendlyString();
                            return
                                $"まず、{pivotCellPositionText}のマスに着目します。\n" +
                                $"{pivotCellPositionText}のマスの数字の候補は {cellNoteDigitTextX_Y_Z} の三つのみです。\n" +
                                $"{pivotCellPositionText}のマスと同じハウス ({xWingHouseName}) に存在する{xWingCellPositionText}のマスも数字の候補は二つのみで、" +
                                $"同じく" +
                                $"{pivotCellPositionText}のマスと同じハウス ({yWingHouseName}) に存在する{yWingCellPositionText}のマスも数字の候補が二つのみです。\n" +
                                $"{pivotCellPositionText}のマスの数字の候補 {cellNoteDigitTextZ} は{xWingCellPositionText}のマスと{yWingCellPositionText}のマスの数字の候補にも存在します。\n" +
                                $"他の二つの数字 {cellNoteDigitTextX_Y} のうち、" +
                                $"{cellNoteDigitTextX} は{xWingCellPositionText}のマスの数字の候補にも存在し、" +
                                $"{cellNoteDigitTextY} は{yWingCellPositionText}のマスの数字の候補にも存在します。\n" +
                                $"\n" +
                                $"ここで、{pivotCellPositionText}のマスにどの数字が入るかの場合分けをしてみます。\n" +
                                $"a) {pivotCellPositionText}のマスに {cellNoteDigitTextZ} が入る場合。\n" +
                                $"b) {pivotCellPositionText}のマスに {cellNoteDigitTextX} が入る場合、同じハウスにある{xWingCellPositionText}のマスには {cellNoteDigitTextX} は入り得ないので{xWingCellPositionText}のマスには {cellNoteDigitTextZ} が入ります。\n" +
                                $"c) {pivotCellPositionText}のマスに {cellNoteDigitTextY} が入る場合、同じハウスにある{yWingCellPositionText}のマスには {cellNoteDigitTextY} は入り得ないので{yWingCellPositionText}のマスには {cellNoteDigitTextZ} が入ります。\n" +
                                $"つまり、{pivotCellPositionText}, {xWingCellPositionText}, {yWingCellPositionText} の何れかのマスには必ず {cellNoteDigitTextZ} が入ります。\n" +
                                $"\n" +
                                $"したがって、{pivotCellPositionText}, {xWingCellPositionText}, {yWingCellPositionText} の全てのマスとハウスを共有する他のマスには {cellNoteDigitTextZ} は入り得ないので、" +
                                $"それらのマスの数字の候補から {cellNoteDigitTextZ} を排除します。";
                        };
                }
            }
        }
    }
}
