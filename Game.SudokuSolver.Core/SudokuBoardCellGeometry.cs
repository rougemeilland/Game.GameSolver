using System;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace Game.SudokuSolver
{
    /// <summary>
    /// 数独の盤面の一般的な計算・検索のヘルパークラスです。
    /// </summary>
    internal partial class SudokuBoardCellGeometry
    {
        /// <summary>
        /// 全てのセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </summary>
        public static readonly UInt128 AllCellIndexBitSet = new(0x000000000001ffff, 0xffffffffffffffff);

        /// <summary>
        /// 指定された行のハウスのビットマスクを取得します。
        /// </summary>
        /// <param name="row">
        /// 列を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// 指定された行ハウスのビットマスクを示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetRowCellIndexBitMask(SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            return _rowHouseCellsBitSetsByRow[row - SudokuBoardCellRow.One];
        }

        /// <summary>
        /// 指定されたセルの行ハウスのビットマスクを取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの番号を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// 指定された行ハウスのビットマスクを示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetRowCellIndexBitMask(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex < SudokuBoardCellIndex.MinValue | cellIndex > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif

            return _rowHouseCellsBitSetsByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue];
        }

        /// <summary>
        /// 指定された行のハウスのビットマスクを取得します。
        /// </summary>
        /// <param name="column">
        /// 行を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </param>
        /// <returns>
        /// 指定された行ハウスのビットマスクを示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetColumnCellIndexBitMask(SudokuBoardCellColumn column)
        {
#if DEBUG
            if (column is < SudokuBoardCellColumn.MinValue or > SudokuBoardCellColumn.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(column));
#endif

            return _columnHouseCellsBitSetsByColumn[column - SudokuBoardCellColumn.One];
        }

        /// <summary>
        /// 指定されたセルの列ハウスのビットマスクを取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの行を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// 指定された行ハウスのビットマスクを示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetColumnCellIndexBitMask(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif

            return _columnHouseCellsBitSetsByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue];
        }

        /// <summary>
        /// 指定されたブロックのハウスのビットマスクを取得します。
        /// </summary>
        /// <param name="block">
        /// ブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたブロックハウスのビットマスクを示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetBlockCellIndexBitMask(SudokuBoardCellBlock block)
        {
#if DEBUG
            if (block is < SudokuBoardCellBlock.MinValue or > SudokuBoardCellBlock.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(block));
#endif

            return _blockHouseCellsBitSetsByBlock[block - SudokuBoardCellBlock.FirstValue];
        }

        /// <summary>
        /// 指定されたセルを矩形の角の一つに持ち得る全ての禁止パターン (Deadly Pattern) の対角のセルの位置のビット集合を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// <paramref name="cellIndex"/> で指定されたセルを矩形の角の一つに持ち得る全ての禁止パターン (Deadly Pattern) の対角のセルの位置のビット集合を示す <see cref="UInt128"/> 値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetDeadlyPatternRectangleOppositeAngleCellBitMask(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif

            return _deadlyPatternsRectangleOppositeAngleCellBitMasks[cellIndex - SudokuBoardCellIndex.FirstValue];
        }

        /// <summary>
        /// 指定された行と列にあるセルのブロックハウスのビットマスクを取得します。
        /// </summary>
        /// <param name="column">
        /// セルの列を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </param>
        /// <param name="row">
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたセルが属するブロックハウスのビットマスクを示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetBlockCellIndexBitMask(SudokuBoardCellColumn column, SudokuBoardCellRow row)
        {
#if DEBUG
            if (column is < SudokuBoardCellColumn.MinValue or > SudokuBoardCellColumn.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(column));
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            var cellIndex = _cellIndexByRowColumn[((row - SudokuBoardCellRow.One) << 4) | (column - SudokuBoardCellColumn.One)];
#if DEBUG
            System.Diagnostics.Debug.Assert(cellIndex is >= SudokuBoardCellIndex.MinValue and <= SudokuBoardCellIndex.MaxValue);
#endif
            return _blockHouseCellsBitSetsByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue];
        }

        /// <summary>
        /// 指定されたセルのブロックハウスのビットマスクを取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたセルが属するブロックハウスのビットマスクを示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetBlockCellIndexBitMask(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif

            return _blockHouseCellsBitSetsByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue];
        }

        /// <summary>
        /// 指定されたセルの行ハウス、列ハウス、ブロックハウスのビットマスクの和集合を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたセルの行ハウス、列ハウス、ブロックハウスのビットマスクの和集合を示す <see cref="UInt128"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static UInt128 GetVisibleCellIndexBitMask(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif

            return _visibleCellsBitSetsByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue];
        }

        /// <summary>
        /// 指定されたブロックと重なる列のうちひとつの列を取得します。
        /// </summary>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="columnOffset">
        /// ブロックと重なる列のうちのひとつを示す <see cref="SudokuBoardCellBlockColumn"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたブロックと重なる列を示す <see cref="SudokuBoardCellColumn"/>値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static SudokuBoardCellColumn GetColumn(SudokuBoardCellBlock block, SudokuBoardCellBlockColumn columnOffset)
        {
#if DEBUG
            if (block is < SudokuBoardCellBlock.MinValue or > SudokuBoardCellBlock.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(block));
            if (columnOffset is < SudokuBoardCellBlockColumn.MinValue or > SudokuBoardCellBlockColumn.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(columnOffset));
#endif

            return _columnsByBlock[block - SudokuBoardCellBlock.FirstValue][columnOffset - SudokuBoardCellBlockColumn.Zero];
        }

        /// <summary>
        /// 指定されたブロックと重なる行のうちひとつの行を取得します。
        /// </summary>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="rowOffset">
        /// ブロックと重なる行のうちのひとつを示す <see cref="SudokuBoardCellBlockRow"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたブロックと重なる行を示す <see cref="SudokuBoardCellColumn"/>値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static SudokuBoardCellRow GetRow(SudokuBoardCellBlock block, SudokuBoardCellBlockRow rowOffset)
        {
#if DEBUG
            if (block is < SudokuBoardCellBlock.MinValue or > SudokuBoardCellBlock.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(block));
            if (rowOffset is < SudokuBoardCellBlockRow.MinValue or > SudokuBoardCellBlockRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(rowOffset));
#endif

            return _rowsByBlock[block - SudokuBoardCellBlock.FirstValue][rowOffset - SudokuBoardCellBlockRow.Zero];
        }

        /// <summary>
        /// 指定された列と重なるブロックの配列を取得します。
        /// </summary>
        /// <param name="column">
        /// 指定された列を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </param>
        /// <returns>
        /// ブロックを示す <see cref="SudokuBoardCellBlock"/> の配列です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static ReadOnlyMemory<SudokuBoardCellBlock> GetBlocks(SudokuBoardCellColumn column)
        {
#if DEBUG
            if (column is < SudokuBoardCellColumn.MinValue or > SudokuBoardCellColumn.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(column));
#endif

            return new ReadOnlyMemory<SudokuBoardCellBlock>(_blocksByColumn[column - SudokuBoardCellColumn.One]);
        }

        /// <summary>
        /// 指定された行と重なるブロックの配列を取得します。
        /// </summary>
        /// <param name="row">
        /// 指定された行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// ブロックを示す <see cref="SudokuBoardCellBlock"/> の配列です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static ReadOnlyMemory<SudokuBoardCellBlock> GetBlocks(SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            return new ReadOnlyMemory<SudokuBoardCellBlock>(_blocksByRow[row - SudokuBoardCellRow.One]);
        }

        /// <summary>
        /// 指定された列に含まれるセルの位置の配列を取得します。
        /// </summary>
        /// <param name="column">
        /// 指定された列を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </param>
        /// <returns>
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> の配列です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static ReadOnlyMemory<SudokuBoardCellIndex> GetCellIndexes(SudokuBoardCellColumn column)
        {
#if DEBUG
            if (column is < SudokuBoardCellColumn.MinValue or > SudokuBoardCellColumn.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(column));
#endif

            return new ReadOnlyMemory<SudokuBoardCellIndex>(_cellIndexesByColumn[column - SudokuBoardCellColumn.One]);
        }

        /// <summary>
        /// 指定された行に含まれるセルの位置の配列を取得します。
        /// </summary>
        /// <param name="row">
        /// 指定された行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> の配列です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static ReadOnlyMemory<SudokuBoardCellIndex> GetCellIndexes(SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            return new ReadOnlyMemory<SudokuBoardCellIndex>(_cellIndexesByRow[row - SudokuBoardCellRow.One]);
        }

        /// <summary>
        /// 指定されたブロックに含まれるセルの位置の配列を取得します。
        /// </summary>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <returns>
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> の配列です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static ReadOnlyMemory<SudokuBoardCellIndex> GetCellIndexes(SudokuBoardCellBlock block)
        {
#if DEBUG
            if (block is < SudokuBoardCellBlock.MinValue or > SudokuBoardCellBlock.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(block));
#endif

            return new ReadOnlyMemory<SudokuBoardCellIndex>(_cellIndexesByBlock[block - SudokuBoardCellBlock.FirstValue]);
        }

        /// <summary>
        /// 指定されたセルの行と列に対応するセルの番号を取得します。
        /// </summary>
        /// <param name="column">
        /// セルの列を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </param>
        /// <param name="row">
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// セルの番号を示す <see cref="int"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static SudokuBoardCellIndex GetCellIndex(SudokuBoardCellColumn column, SudokuBoardCellRow row)
        {
#if DEBUG
            if (column is < SudokuBoardCellColumn.MinValue or > SudokuBoardCellColumn.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(column));
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            var cellIndex = _cellIndexByRowColumn[((row - SudokuBoardCellRow.One) << 4) | (column - SudokuBoardCellColumn.One)];
#if DEBUG
            System.Diagnostics.Debug.Assert(cellIndex is >= SudokuBoardCellIndex.MinValue and <= SudokuBoardCellIndex.MaxValue);
#endif
            return cellIndex;
        }

        /// <summary>
        /// 指定されたセルの列を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの列を示す <see cref="SudokuBoardCellColumn"/> 値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static SudokuBoardCellColumn GetColumn(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return _columnRowBlockByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue].column;
        }

        /// <summary>
        /// 指定されたセルの行を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static SudokuBoardCellRow GetRow(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return _columnRowBlockByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue].row;
        }

        /// <summary>
        /// 指定されたセルのブロックを取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの行を示す <see cref="SudokuBoardCellBlock"/> 値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static SudokuBoardCellBlock GetBlock(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return _columnRowBlockByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue].block;
        }

        /// <summary>
        /// 指定されたセルの行と列、ブロックを取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの列を示す <see cref="int"/> 値と行を示す <see cref="int"/> 値、ブロックを示す <see cref="SudokuBoardCellBlock"/> 値の組を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static (SudokuBoardCellColumn column, SudokuBoardCellRow row, SudokuBoardCellBlock block) GetColumnRowBlock(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return _columnRowBlockByCellIndex[cellIndex - SudokuBoardCellIndex.FirstValue];
        }

        /// <summary>
        /// 指定されたセルの列に存在し得るフィンのセルの位置の集合とそのブロックの配列を取得します。
        /// </summary>
        /// <param name="column">
        /// セルの列を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </param>
        /// <returns>
        /// フィンのセルの位置の集合を示す <see cref="UInt128"/> 値とフィンが存在するブロックを示す <see cref="SudokuBoardCellBlock"/> 値のタプルの配列を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static ReadOnlyMemory<(UInt128 finCellIndexBitMask, SudokuBoardCellBlock finBlock)> GetFinCellPatterns(SudokuBoardCellColumn column)
        {
#if DEBUG
            if (column is < SudokuBoardCellColumn.MinValue or > SudokuBoardCellColumn.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(column));
#endif
            return _finColumnHouseMaskByColumn[column - SudokuBoardCellColumn.One];
        }

        /// <summary>
        /// 指定されたセルの行に存在し得るフィンのセルの位置の集合とそのブロックの配列を取得します。
        /// </summary>
        /// <param name="row">
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// フィンのセルの位置の集合を示す <see cref="UInt128"/> 値とフィンが存在するブロックを示す <see cref="SudokuBoardCellBlock"/> 値のタプルの配列を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public static ReadOnlyMemory<(UInt128 finCellIndexBitMask, SudokuBoardCellBlock finBlock)> GetFinCellPatterns(SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif
            return _finColumnHouseMaskByRow[row - SudokuBoardCellRow.One];
        }
    }
}
