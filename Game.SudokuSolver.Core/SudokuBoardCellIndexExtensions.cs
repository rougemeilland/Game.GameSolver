using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Text;

namespace Game.SudokuSolver
{
    internal static class SudokuBoardCellIndexExtensions
    {
        /// <summary>
        /// 与えられたセルの位置に対応するビット集合を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの位置のビットマスクを示す <see cref="UInt128"/> 値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        internal static UInt128 ToCellIndexBitSet(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif

            return UInt128.One << (cellIndex - SudokuBoardCellIndex.FirstValue);
        }

        /// <summary>
        /// 与えられた位置のセルの列を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの列を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SudokuBoardCellColumn GetColumn(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return SudokuBoardCellGeometry.GetColumn(cellIndex);
        }

        /// <summary>
        /// 与えられた位置のセルの行を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SudokuBoardCellRow GetRow(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return SudokuBoardCellGeometry.GetRow(cellIndex);
        }

        /// <summary>
        /// 与えられた位置のセルのブロックを取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルのブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static SudokuBoardCellBlock GetBlock(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return SudokuBoardCellGeometry.GetBlock(cellIndex);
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 GetColumnHouseBitMask(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return SudokuBoardCellGeometry.GetColumnCellIndexBitMask(cellIndex);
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 GetRowHouseBitMask(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return SudokuBoardCellGeometry.GetRowCellIndexBitMask(cellIndex);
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 GetBlockHouseBitMask(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return SudokuBoardCellGeometry.GetBlockCellIndexBitMask(cellIndex);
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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 GetVisibleCellIndexBitMask(this SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return SudokuBoardCellGeometry.GetVisibleCellIndexBitMask(cellIndex);
        }

        /// <summary>
        /// 指定された二つのセルの共通のハウスのうちの一つの名前とビットマスクを取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <param name="anotherCellIndex">
        /// もう一つのセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// <paramref name="cellIndex"/> と <paramref name="anotherCellIndex"/> の二つのセルの共通のハウスのうちの一つについて、以下のメンバーを持つタプルを返します。
        /// <list type="bullet">
        /// <item>
        /// <term>houseType</term>
        /// <description>ハウスの種別を示す <see cref="SudokuBoardHouseType"/> 値</description>
        /// </item>
        /// <item>
        /// <term>houseName</term>
        /// <description>ハウスの名前を示す <see cref="string"/> オブジェクト</description>
        /// </item>
        /// <item>
        /// <term>houseBitMask</term>
        /// <description>ハウスのビットマスクを示す <see cref="UInt128"/> 値</description>
        /// </item>
        /// </list>
        /// </returns>
        [Pure]
        public static (SudokuBoardHouseType houseType, string houseName, UInt128 houseBitMask) GetCommonHouse(this SudokuBoardCellIndex cellIndex, SudokuBoardCellIndex anotherCellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
            if (anotherCellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            var (column1, row1, block1) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex);
            var (column2, row2, block2) = SudokuBoardCellGeometry.GetColumnRowBlock(anotherCellIndex);
            if (row1 == row2)
                return (SudokuBoardHouseType.Row, row1.ToHouseName(), row1.GetRowHouseBitMask());
            else if (column1 == column2)
                return (SudokuBoardHouseType.Column, column1.ToHouseName(), column1.GetColumnHouseBitMask());
            else if (block1 == block2)
                return (SudokuBoardHouseType.Block, block1.ToHouseName(), block1.GetBlockHouseBitMask());
            else
                return (SudokuBoardHouseType.Unknown, string.Empty, default);
        }

        /// <summary>
        /// 指定された二つのセルの共通のハウスの名前とビットマスクを列挙します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <param name="anotherCellIndex">
        /// もう一つのセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// 以下のメンバーを持つタプルのシーケンスを返します。
        /// <list type="bullet">
        /// <item>
        /// <term>houseType</term>
        /// <description><paramref name="cellIndex"/> と <paramref name="anotherCellIndex"/> の二つのセルの共通のハウスの種別を示す <see cref="SudokuBoardHouseType"/> 値</description>
        /// </item>
        /// <item>
        /// <term>houseName</term>
        /// <description><paramref name="cellIndex"/> と <paramref name="anotherCellIndex"/> の二つのセルの共通のハウスの名前を示す <see cref="string"/> オブジェクト</description>
        /// </item>
        /// <item>
        /// <term>houseBitMask</term>
        /// <description><paramref name="cellIndex"/> と <paramref name="anotherCellIndex"/> の二つのセルの共通のハウスのビットマスクを示す <see cref="UInt128"/> 値</description>
        /// </item>
        /// </list>
        /// </returns>
        [Pure]
        public static IEnumerable<(SudokuBoardHouseType houseType, string houseName, UInt128 houseBitMask)> EnumerateCommonHouse(this SudokuBoardCellIndex cellIndex, SudokuBoardCellIndex anotherCellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
            if (anotherCellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            var (column1, row1, block1) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex);
            var (column2, row2, block2) = SudokuBoardCellGeometry.GetColumnRowBlock(anotherCellIndex);
            if (block1 == block2)
                yield return (SudokuBoardHouseType.Block, block1.ToHouseName(), block1.GetBlockHouseBitMask());
            if (row1 == row2)
                yield return (SudokuBoardHouseType.Row, row1.ToHouseName(), row1.GetRowHouseBitMask());
            if (column1 == column2)
                yield return (SudokuBoardHouseType.Column, column1.ToHouseName(), column1.GetColumnHouseBitMask());
        }

        /// <summary>
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を読みやすい文字列に変換します。
        /// </summary>
        /// <param name="cellIndex">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// セルの位置を示す <see cref="string"/> オブジェクトを返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static string ToFriendlyString(this SudokuBoardCellIndex cellIndex)
        {
            var (column, row, _) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex);
            return (column, row).ToFriendlyString();
        }

        /// <summary>
        /// セルの番号のコレクションをセルの位置のコレクションに変換します。
        /// </summary>
        /// <param name="cellIndexes">
        /// セルの番号を示す <see cref="SudokuBoardCellIndex"/> 値のシーケンスです。
        /// </param>
        /// <returns>
        /// セルの位置を示す <see cref="SudokuBoardCellPosition"/> 値のシーケンスを返します。
        /// </returns>
        [Pure]
        internal static IEnumerable<SudokuBoardCellPosition> ToCellPositions(this IEnumerable<SudokuBoardCellIndex> cellIndexes)
        {
            foreach (var cellIndex in cellIndexes)
                yield return new SudokuBoardCellPosition(cellIndex);
        }

        /// <summary>
        /// セルの番号のコレクションをセルの位置を示す文字列のコレクションに変換します。
        /// </summary>
        /// <param name="cellIndexes">
        /// セルの番号を示す <see cref="SudokuBoardCellIndex"/> 値のシーケンスです。
        /// </param>
        /// <returns>
        /// セルの位置を示す <see cref="string"/> オブジェクトのシーケンスを返します。
        /// </returns>
        [Pure]
        internal static IEnumerable<string> ToCellPositionTexts(this IEnumerable<SudokuBoardCellIndex> cellIndexes)
        {
            foreach (var cellIndex in cellIndexes)
                yield return cellIndex.ToFriendlyString();
        }

        /// <summary>
        /// セルの番号のコレクションをセルの位置と数字のコレクションに変換します。
        /// </summary>
        /// <param name="cellIndexes">
        /// セルの番号を示す <see cref="SudokuBoardCellIndex"/> 値のシーケンスです。
        /// </param>
        /// <param name="cellDigit">
        /// セルの数字を示す <see cref="SudokuBoardCellDigit"/> 値です。
        /// </param>
        /// <returns>
        /// セルの位置と数字を示す <see cref="SudokuBoardCellPositionDigit"/> 値のシーケンスを返します。
        /// </returns>
        [Pure]
        internal static IEnumerable<SudokuBoardCellPositionDigit> ToCells(this IEnumerable<SudokuBoardCellIndex> cellIndexes, SudokuBoardCellDigit cellDigit)
        {
            foreach (var cellIndex in cellIndexes)
                yield return new SudokuBoardCellPositionDigit(cellIndex, cellDigit);
        }

        /// <summary>
        /// セルの番号のコレクションを読みやすい文字列のコレクションに変換します。
        /// </summary>
        /// <param name="cellIndexes">
        /// セルの番号を示す <see cref="SudokuBoardCellIndex"/> 値のシーケンスです。
        /// </param>
        /// <returns>
        /// セル番号の読みやすい文字列を示す <see cref="string"/> オブジェクトのシーケンスを返します。
        /// </returns>
        [Pure]
        internal static IEnumerable<string> ToFriendlyStrings(this IEnumerable<SudokuBoardCellIndex> cellIndexes)
        {
            foreach (var cellIndex in cellIndexes)
                yield return cellIndex.ToFriendlyString();
        }
    }
}
