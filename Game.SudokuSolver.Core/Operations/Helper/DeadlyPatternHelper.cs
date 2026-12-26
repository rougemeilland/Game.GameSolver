using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Game.SudokuSolver.Operations.Helper
{
    internal static class DeadlyPatternHelper
    {
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetRectangleBlockBitMask(SudokuBoardCellIndex cellIndex13, SudokuBoardCellIndex cellIndex14, SudokuBoardCellIndex cellIndex23, SudokuBoardCellIndex cellIndex24)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(cellIndex13.GetRow() == cellIndex14.GetRow());
            System.Diagnostics.Debug.Assert(cellIndex23.GetRow() == cellIndex24.GetRow());
            System.Diagnostics.Debug.Assert(cellIndex13.GetColumn() == cellIndex23.GetColumn());
            System.Diagnostics.Debug.Assert(cellIndex14.GetColumn() == cellIndex24.GetColumn());
#endif
            var blockHouseMask13 = cellIndex13.GetBlockHouseBitMask();
            var blockHouseMask14 = cellIndex14.GetBlockHouseBitMask();
            var blockHouseMask23 = cellIndex23.GetBlockHouseBitMask();
            var blockHouseMask24 = cellIndex24.GetBlockHouseBitMask();
            return
                blockHouseMask13 & blockHouseMask14
                | blockHouseMask23 & blockHouseMask24
                | blockHouseMask13 & blockHouseMask23
                | blockHouseMask14 & blockHouseMask24;
        }

        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static (UInt128 rectangleCellIndexBitSet, UInt128 lineHouseBitMask, UInt128 blockHouseBitMask) GetRectangleBitPatterns(SudokuBoardCellRow row1, SudokuBoardCellRow row2, SudokuBoardCellColumn column3, SudokuBoardCellColumn column4)
        {
            var rowHouseMask1 = row1.GetRowHouseBitMask();
            var rowHouseMask2 = row2.GetRowHouseBitMask();
            var columnHouseMask3 = column3.GetColumnHouseBitMask();
            var columnHouseMask4 = column4.GetColumnHouseBitMask();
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
