using System;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Game.SudokuSolver
{
    internal static class SudokuBoardCellRowExtensions
    {
        private readonly static string[] _friendlyNameTable =
            [.. Enumerable.Range(1, 9).Select(n => $"{n}行目")];

        private readonly static string[] _houseNameTable =
            [.. Enumerable.Range(0, 9).Select(n => (SudokuBoardCellRow.MinValue + n).ToHouseNameCore())];

        /// <summary>
        /// 与えられたセルの行を要素に持つビット集合を取得します。
        /// </summary>
        /// <param name="row">
        /// セルの行を示す <see cref="SudokuBoardCellColumn"/> 値です。
        /// </param>
        /// <returns>
        /// セルの行のビット集合を示す <see cref="SudokuBoardCellRowBitSet"/> 値を返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static SudokuBoardCellRowBitSet ToCellRowBitSet(this SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            return (SudokuBoardCellRowBitSet)(1u << (row - SudokuBoardCellRow.One));
        }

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
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static UInt128 GetRowHouseBitMask(this SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            return SudokuBoardCellGeometry.GetRowCellIndexBitMask(row);
        }

        /// <summary>
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値を読みやすい文字列に変換します。
        /// </summary>
        /// <param name="row">
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// セルの行を示す <see cref="string"/> オブジェクトを返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static string ToFriendlyString(this SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif

            return _friendlyNameTable[row - SudokuBoardCellRow.MinValue];
        }

        /// <summary>
        /// セルの行のハウス名を取得します。
        /// </summary>
        /// <param name="row">
        /// セルの行を示す <see cref="SudokuBoardCellRow"/> 値です。
        /// </param>
        /// <returns>
        /// セルの列のハウス名を示す <see cref="string"/> オブジェクトを返します。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static string ToHouseName(this SudokuBoardCellRow row)
        {
#if DEBUG
            if (row is < SudokuBoardCellRow.MinValue or > SudokuBoardCellRow.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(row));
#endif
            return _houseNameTable[row - SudokuBoardCellRow.MinValue];
        }

        private static string ToHouseNameCore(this SudokuBoardCellRow row)
            => row.ToFriendlyString();
    }
}
