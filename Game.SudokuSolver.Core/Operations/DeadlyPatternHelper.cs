using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Game.SudokuSolver.Operations
{
    internal static class DeadlyPatternHelper
    {
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetRectangleBlockBitMask(SudokuBoardCellIndex cellIndex13, SudokuBoardCellIndex cellIndex14, SudokuBoardCellIndex cellIndex23, SudokuBoardCellIndex cellIndex24)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetRow(cellIndex13) == SudokuBoardCellGeometry.GetRow(cellIndex14));
            System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetRow(cellIndex23) == SudokuBoardCellGeometry.GetRow(cellIndex24));
            System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetColumn(cellIndex13) == SudokuBoardCellGeometry.GetColumn(cellIndex23));
            System.Diagnostics.Debug.Assert(SudokuBoardCellGeometry.GetColumn(cellIndex14) == SudokuBoardCellGeometry.GetColumn(cellIndex24));
#endif
            var blockHouseMask13 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(cellIndex13);
            var blockHouseMask14 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(cellIndex14);
            var blockHouseMask23 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(cellIndex23);
            var blockHouseMask24 = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(cellIndex24);
            return
                (blockHouseMask13 & blockHouseMask14)
                | (blockHouseMask23 & blockHouseMask24)
                | (blockHouseMask13 & blockHouseMask23)
                | (blockHouseMask14 & blockHouseMask24);
        }

        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static (UInt128 rectangleCellIndexBitSet, UInt128 lineHouseBitMask, UInt128 blockHouseBitMask) GetRectangleBitPatterns(SudokuBoardCellRow row1, SudokuBoardCellRow row2, SudokuBoardCellColumn column3, SudokuBoardCellColumn column4)
        {
            var rowHouseMask1 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row1);
            var rowHouseMask2 = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row2);
            var columnHouseMask3 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column3);
            var columnHouseMask4 = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column4);
            var rowHouseMask = rowHouseMask1 | rowHouseMask2;
            var columnHouseMask = columnHouseMask3 | columnHouseMask4;
            var rectangleCellBitSet = rowHouseMask & columnHouseMask;
            var lineHouseBitMask = rowHouseMask | columnHouseMask;
            var blockHouseBitMask =
                GetRectangleBlockBitMask(
                    (rowHouseMask1 & columnHouseMask3).AsSingleCellIndex(),
                    (rowHouseMask1 & columnHouseMask4).AsSingleCellIndex(),
                    (rowHouseMask2 & columnHouseMask3).AsSingleCellIndex(),
                    (rowHouseMask2 & columnHouseMask4).AsSingleCellIndex());
            return (rectangleCellBitSet, lineHouseBitMask, blockHouseBitMask);
        }
    }
}
