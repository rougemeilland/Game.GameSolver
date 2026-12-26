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
            for (var scanningPivotCellIndexBitSet = undeterminedCellIndexBitSet; scanningPivotCellIndexBitSet.IsAny();)
            {
                var pivotCellIndex = scanningPivotCellIndexBitSet.GetOneCellIndex();
                var pivotCellIndexBitSet = pivotCellIndex.ToCellIndexBitSet();
                var pivotCellNoteDigitBitSet = ws.GetCellNoteDigitBitSet(pivotCellIndex);
                if (pivotCellNoteDigitBitSet.GetPopCount() == 3)
                {
                    for (var scanningCellNoteDigitZBitSet = pivotCellNoteDigitBitSet; scanningCellNoteDigitZBitSet.IsAny();)
                    {
                        var cellNoteDigitZ = scanningCellNoteDigitZBitSet.GetOneCellDigit();
                        var cellNoteDigitZBitSet = cellNoteDigitZ.ToCellDigitBitSet();
                        var (cellNoteDigitX, cellNoteDigitY) = (pivotCellNoteDigitBitSet & ~cellNoteDigitZBitSet).SplitAsPairCellDigits();
                        var xWingCellNoteDigitBitSet = cellNoteDigitX.ToCellDigitBitSet() | cellNoteDigitZBitSet;
                        var yWingCellNoteDigitBitSet = cellNoteDigitY.ToCellDigitBitSet() | cellNoteDigitZBitSet;
#if DEBUG
                        System.Diagnostics.Debug.Assert(cellNoteDigitX != cellNoteDigitY);
#endif
                        var visibleFromPivotCellIndexBitMask = pivotCellIndex.GetVisibleCellIndexBitMask() & ~pivotCellIndexBitSet;
                        for (var scanningXWingCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(cellNoteDigitX) & ws.GetUndeterminedCellIndexBitSet(cellNoteDigitZ) & visibleFromPivotCellIndexBitMask; scanningXWingCellIndexBitSet.IsAny();)
                        {
                            var xWingCellIndex = scanningXWingCellIndexBitSet.GetOneCellIndex();
#if DEBUG
                            System.Diagnostics.Debug.Assert(xWingCellIndex != pivotCellIndex);
#endif
                            if (ws.GetCellNoteDigitBitSet(xWingCellIndex) == xWingCellNoteDigitBitSet)
                            {
                                for (var scanningYWingCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(cellNoteDigitY) & ws.GetUndeterminedCellIndexBitSet(cellNoteDigitZ) & visibleFromPivotCellIndexBitMask; scanningYWingCellIndexBitSet.IsAny();)
                                {
                                    var yWingCellIndex = scanningYWingCellIndexBitSet.GetOneCellIndex();
#if DEBUG
                                    System.Diagnostics.Debug.Assert(yWingCellIndex != pivotCellIndex && yWingCellIndex != xWingCellIndex);
#endif
                                    if (ws.GetCellNoteDigitBitSet(yWingCellIndex) == yWingCellNoteDigitBitSet)
                                    {
                                        var excludableCellRegionBitMask =
                                            pivotCellIndex.GetVisibleCellIndexBitMask()
                                            & xWingCellIndex.GetVisibleCellIndexBitMask()
                                            & yWingCellIndex.GetVisibleCellIndexBitMask()
                                            & ~pivotCellIndex.ToCellIndexBitSet()
                                            & ~xWingCellIndex.ToCellIndexBitSet()
                                            & ~yWingCellIndex.ToCellIndexBitSet();
                                        var excludableCellIndexBitSet = excludableCellRegionBitMask & ws.GetUndeterminedCellIndexBitSet(cellNoteDigitZ);
                                        if (excludableCellIndexBitSet.IsAny())
                                        {
                                            var (_, xWingHouseName, xWingHouseBitMask) = pivotCellIndex.GetCommonHouse(xWingCellIndex);
                                            var (_, yWingHouseName, yWingHouseBitMask) = pivotCellIndex.GetCommonHouse(yWingCellIndex);
#if DEBUG
                                            System.Diagnostics.Debug.Assert(!string.IsNullOrEmpty(xWingHouseName));
                                            System.Diagnostics.Debug.Assert(!string.IsNullOrEmpty(yWingHouseName));
                                            System.Diagnostics.Debug.Assert(xWingHouseBitMask.IsAny());
                                            System.Diagnostics.Debug.Assert(yWingHouseBitMask.IsAny());
#endif
                                            yield return
                                                GetOperationObject(
                                                    cellNoteDigitX,
                                                    cellNoteDigitY,
                                                    cellNoteDigitZ,
                                                    pivotCellIndex,
                                                    xWingCellIndex,
                                                    yWingCellIndex,
                                                    (xWingHouseName, xWingHouseBitMask),
                                                    (yWingHouseName, yWingHouseBitMask),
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
