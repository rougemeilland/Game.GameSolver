using System;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace Game.SudokuSolver
{
    /// <summary>
    /// 数独の盤面のセルの数字および数字の候補の状態を示すクラスです。
    /// </summary>
    internal sealed partial class SudokuBoardCellsSet
        : ISudokuBoardCellsSetInitializable
    {
        private const ushort _CELL_COUNT = SudokuBoardCellIndex.MaxValue - SudokuBoardCellIndex.MinValue + 1;
        private const ushort _IS_DETERMINED = 1 << 9;
        private const ushort _ALL_NOTE_BIT_MASK = (1 << 9) - 1;
        private const ushort _ALL_BIT_MASK = _IS_DETERMINED | _ALL_NOTE_BIT_MASK;

        private readonly UInt128 _initialDigitsBitSet;
        private readonly ushort[] _cells = new ushort[_CELL_COUNT];

        /// <summary>
        /// コンストラクタです。
        /// </summary>
        /// <param name="sudokuBoardLayout">
        /// <para>
        /// 数独の盤面のセルの数字を示す <see cref="string"/> オブジェクトです。
        /// 以下のフォーマットを使用できます。
        /// </para>
        /// <para>
        /// 左上のマスから右へ、一行ずつ順番にマスの数字を ',' (カンマ) または ' ' (空白) で区切って 81 個分並べた文字列です。
        /// 数字で埋まっていないマスは '0' あるいは '.' (ピリオド) で表します。
        /// 二つ以上の数字の候補があるマスは連続した数字で表します。
        /// </para>
        /// <para>
        /// 数字の候補の記載が必要ない場合は、マスの区切り文字の ',' (カンマ) および ' ' (空白) を省略できます。
        /// </para>
        /// <para>
        /// オプションとして、':' (コロン) または改行文字で区切って前述の文字列を二つ記述することが出来ます。この場合、前半が初期配置を意味し、後半が後から埋めた数字を意味します。
        /// </para>
        /// </param>
        public SudokuBoardCellsSet(string sudokuBoardLayout)
        {
            _initialDigitsBitSet = 0;
            _cells.AsSpan().Fill(_ALL_NOTE_BIT_MASK);

#if DEBUG
            var returned = true;
            try
            {
#endif
                _initialDigitsBitSet = ParseSudokuBoardLayoutString(this, sudokuBoardLayout);
#if DEBUG
            }
            catch (Exception)
            {
                returned = false;
                throw;
            }
            finally
            {
                if (returned)
                    ValidateInternalState();
            }
#endif
        }

        private SudokuBoardCellsSet(UInt128 isInitialDigitsBitSet, ushort[] cells)
        {
            ArgumentNullException.ThrowIfNull(cells);
            if (cells.Length != _CELL_COUNT)
                throw new ArgumentException($"The size of the cell array must be {_CELL_COUNT}.", nameof(cells));

#if DEBUG
            var returned = true;
            try
            {
#endif
                _initialDigitsBitSet = isInitialDigitsBitSet;
                cells.CopyTo(_cells, 0);
#if DEBUG
            }
            catch (Exception)
            {
                returned = false;
                throw;
            }
            finally
            {
                if (returned)
                    ValidateInternalState();
            }
#endif
        }

        /// <summary>
        /// 指定されたセルの数字が確定されているかどうかを調べます。
        /// </summary>
        /// <param name="cellIndex">
        /// 指定されたセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたセルの数字が確定されていれば <see langword="true"/>、そうではないのなら <see langword="false"/> です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public bool IsDetermined(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return (_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & _IS_DETERMINED) != 0;
        }

        /// <summary>
        /// 指定されたセルの数字が盤面の初期配置で確定されているかどうかを調べます。
        /// </summary>
        /// <param name="cellIndex">
        /// 指定されたセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <returns>
        /// 指定されたセルの数字が盤面の初期配置で確定されていれば <see langword="true"/>、そうではないのなら <see langword="false"/> です。
        /// </returns>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public bool IsInitiallyDetermined(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
#endif
            return (_initialDigitsBitSet & cellIndex.ToCellIndexBitSet()) != 0;
        }

        /// <summary>
        /// 数字が確定している指定されたセルの値を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// 指定されたセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <value>
        /// 指定されたセルの値を示す <see cref="SudokuBoardCellDigit"/> 値を返します。
        /// </value>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public SudokuBoardCellDigit GetDeterminedCellDigit(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
            System.Diagnostics.Debug.Assert(IsDetermined(cellIndex));
#endif
            return SudokuBoardCellDigit.One + (_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & ~_IS_DETERMINED);
        }

        /// <summary>
        /// 数字が確定していない指定されたセルの数字の候補を取得します。
        /// </summary>
        /// <param name="cellIndex">
        /// 指定されたセルの番号です。列は 0 から 80 までの整数です。
        /// </param>
        /// <value>
        /// 指定されたセルの数字の候補の集合をを示す <see cref="SudokuBoardCellDigitBitSet"/> 値を返します。
        /// </value>
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        public SudokuBoardCellDigitBitSet GetCellNoteDigitBitSet(SudokuBoardCellIndex cellIndex)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
            System.Diagnostics.Debug.Assert(!IsDetermined(cellIndex), $"{cellIndex.ToFriendlyString()} is determined cell.");
#endif
            return (SudokuBoardCellDigitBitSet)(_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & ~_IS_DETERMINED);
        }

        /// <summary>
        /// 盤面に数字の候補が存在しないセルの位置を取得します。
        /// </summary>
        /// <returns>
        /// 数字の候補が存在しないセルの位置のビット集合である <see cref="UInt128"/> 値を返します。
        /// </returns>
        [Pure]
        public UInt128 GetNoNoteCellIndexBitSet()
        {
            var result = UInt128.Zero;
            for (var index = 0; index < _cells.Length; ++index)
            {
                if (_cells[index] == 0)
                    result |= (SudokuBoardCellIndex.FirstValue + index).ToCellIndexBitSet();
            }

            return result;
        }

        /// <summary>
        /// 指定されたセルを指定された数字で確定可能かどうかを調べます。
        /// </summary>
        /// <param name="cellIndex">
        /// 指定されたセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <param name="cellDigit">
        /// セルの数字を示す <see cref="SudokuBoardCellDigit"/> 値です。
        /// </param>
        /// <returns>
        /// セルの数字の確定が可能である場合は <see langword="true"/>、そうではない場合は <see langword="false"/> を返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 以下のような場合は確定不可能です。
        /// <list type="bullet">
        /// <item>指定されたセルの数字が既に確定している場合</item>
        /// <item>指定されたセルの何れかのハウスに同じ数字で確定しているセルが存在する場合</item>
        /// </list>
        /// </para>
        /// </remarks>
        [Pure]
        public bool CanCetermineCell(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit cellDigit)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
            if (cellDigit is < SudokuBoardCellDigit.MinValue or > SudokuBoardCellDigit.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellDigit));
#endif

            if ((_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & _IS_DETERMINED) != 0)
                return false;
            var determinedCellElement = (ushort)(_IS_DETERMINED | (ushort)cellDigit);
            var otherCellsIndexes = _visibleCellsIndexes[cellIndex - SudokuBoardCellIndex.FirstValue];
            for (var index = 0; index < otherCellsIndexes.Length; ++index)
            {
                if ((_cells[otherCellsIndexes[index]] & _IS_DETERMINED) != 0)
                {
                    if (_cells[otherCellsIndexes[index]] == determinedCellElement)
                        return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 指定されたセルを指定された数字で確定します。
        /// </summary>
        /// <param name="cellIndex">
        /// 指定されたセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <param name="digit">
        /// セルの数字を示す <see cref="SudokuBoardCellDigit"/> 値です。
        /// </param>
        /// <returns>
        /// セルの数字の確定に成功した場合は <see langword="true"/>、そうではない場合は <see langword="false"/> を返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 以下のような場合に確定に失敗します。
        /// <list type="bullet">
        /// <item>指定されたセルの数字が既に確定している場合</item>
        /// <item>指定されたセルの何れかのハウスに同じ数字で確定しているセルが存在する場合</item>
        /// </list>
        /// </para>
        /// </remarks>
        public bool DetermineCell(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
            if (digit is < SudokuBoardCellDigit.MinValue or > SudokuBoardCellDigit.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(digit));

            var returned = true;
            try
            {
#endif
                return DetermineCellCore(cellIndex, digit);
#if DEBUG
            }
            catch (Exception)
            {
                returned = false;
                throw;
            }
            finally
            {
                if (returned)
                    ValidateInternalState();
            }
#endif
        }

        /// <summary>
        /// 指定されたセルの数字の候補から指定された数字を削除します。
        /// </summary>
        /// <param name="cellIndex">
        /// 指定されたセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <param name="digit">
        /// セルの数字を示す <see cref="SudokuBoardCellDigit"/> 値です。
        /// </param>
        /// <returns>
        /// 数字の候補の削除に成功した場合は <see langword="true"/>、そうではない場合は <see langword="false"/> を返します。
        /// <para>
        /// 以下のような場合に数字の候補の削除に失敗します。
        /// <list type="bullet">
        /// <item>
        /// 確定済みのセルから数字の候補の削除を試みた場合
        /// </item>
        /// <item>
        /// 候補にない数字の削除を試みた場合
        /// </item>
        /// </list>
        /// </para>
        /// </returns>
        public bool RemoveNote(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit)
        {
#if DEBUG
            if (cellIndex is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(cellIndex));
            if (digit is < SudokuBoardCellDigit.MinValue or > SudokuBoardCellDigit.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(digit));
#endif

            return RemoveNoteCore(cellIndex, digit);
        }

        /// <summary>
        /// 盤面の状態を文字列にエクスポートします。
        /// </summary>
        /// <returns>
        /// 盤面の状態を示す <see cref="string"/> オブジェクトを返します。
        /// <list type="bullet">
        /// <item>
        /// <term>フォーマット</term>
        /// <description>
        /// 初期配置と現在の配置を各々規定の方式でエンコードした文字列を ':' (コロン) で区切って結合した文字列です。
        /// </description>
        /// </item>
        /// <item>
        /// <term>エンコード方式</term>
        /// <description>
        /// 左上のマスから右へ、一行ずつ順番にマスの数字を ',' (カンマ) で区切って 81 個分並べて一つの文字列にします。
        /// 数字で埋まっていないマスは '0' で表します。
        /// 二つ以上の数字の候補があるマスは連続した数字で表します。
        /// </description>
        /// </item>
        /// </list>
        /// <para>
        /// </para>
        /// </returns>
        [Pure]
        public string ExportSudokuBoardLayout()
        {
            var sb = new StringBuilder(1617);
            for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex <= SudokuBoardCellIndex.MaxValue; ++cellIndex)
            {
                if (IsInitiallyDetermined(cellIndex))
                    _ = sb.Append(GetDeterminedCellDigit(cellIndex).ToCellDigitChar());
                else
                    _ = sb.Append('0');
                if (cellIndex != SudokuBoardCellIndex.MaxValue)
                    _ = sb.Append(',');
            }

            _ = sb.Append(':');
            for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex <= SudokuBoardCellIndex.MaxValue; ++cellIndex)
            {
                if (IsDetermined(cellIndex))
                {
                    _ = sb.Append(GetDeterminedCellDigit(cellIndex).ToCellDigitChar());
                }
                else
                {
                    for (var scanningCellNoteDigitBitSet = GetCellNoteDigitBitSet(cellIndex); scanningCellNoteDigitBitSet != SudokuBoardCellDigitBitSet.None;)
                    {
                        var cellNoteDigit = scanningCellNoteDigitBitSet.GetOneCellDigit();
                        _ = sb.Append(cellNoteDigit.ToCellDigitChar());
                        scanningCellNoteDigitBitSet &= ~cellNoteDigit.ToCellDigitBitSet();
                    }
                }

                if (cellIndex != SudokuBoardCellIndex.MaxValue)
                    _ = sb.Append(',');
            }

            return sb.ToString();
        }

        /// <summary>
        /// 盤面の状態を 32bbit 配列にパックします。
        /// </summary>
        /// <returns>
        /// 盤面の状態がパックされた <see cref="uint"/> の配列です。
        /// </returns>
        /// <remarks>
        /// 配列中の有効なビットの長さは 810 ビット (10 * 81) です。
        /// これを <see cref="uint"/> にパックするため、パック先の配列のサイズは 26 で、最後の要素は 22 ビットだけ余ります。
        /// </remarks>
        [Pure]
        internal uint[] Pack()
        {
            var packedData = PackCore(_cells);

#if DEBUG
            System.Diagnostics.Debug.Assert(UnpackCore(packedData).SequenceEqual(_cells));
#endif
            return packedData;
        }

        /// <summary>
        /// オブジェクトの複製を作成します。
        /// </summary>
        /// <returns>
        /// 複製された <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </returns>
        [Pure]
        internal SudokuBoardCellsSet Clone() => new(_initialDigitsBitSet, _cells);

        private static UInt128 ParseSudokuBoardLayoutString(ISudokuBoardCellsSetInitializable cells, string sudokuBoardLayout)
        {
            var initialDigitsBitSet = UInt128.Zero;
            var match = GetSudokuBoardLayoutPattern().Match(sudokuBoardLayout);
            if (!match.Success)
                throw new ArgumentException("Invalid format string (Invalid characters are included)", nameof(sudokuBoardLayout));
            var initialLayout = match.Groups["initialLayout"].Value;
            var updatedLayoutGroup = match.Groups["updatedLayout"];
            var currentLayout = updatedLayoutGroup.Success ? updatedLayoutGroup.Value : string.Empty;
            var initialLayoutCells = initialLayout.Split(',', ' ');
            if (initialLayoutCells.Length == 1)
            {
                if (initialLayoutCells[0].Length != 81)
                    throw new ArgumentException("Invalid format string (Length of sequence of digits is not 81 in initial layout.)", nameof(sudokuBoardLayout));
                for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex < SudokuBoardCellIndex.MinValue + initialLayoutCells[0].Length; ++cellIndex)
                {
                    var c = initialLayoutCells[0][cellIndex - SudokuBoardCellIndex.MinValue];
                    if (InternalDetermineCellDigit(cells, cellIndex, c, "initial layout"))
                        initialDigitsBitSet |= cellIndex.ToCellIndexBitSet();
                }
            }
            else if (initialLayoutCells.Length == 81)
            {
                for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex < SudokuBoardCellIndex.MinValue + initialLayoutCells.Length; ++cellIndex)
                {
                    var s = initialLayoutCells[cellIndex - SudokuBoardCellIndex.MinValue];
                    if (s.Length == 1)
                    {
                        if (InternalDetermineCellDigit(cells, cellIndex, s[0], "initial layout"))
                            initialDigitsBitSet |= cellIndex.ToCellIndexBitSet();
                    }
                    else
                    {
                        throw new ArgumentException($"There are multiple numbers in the cells in the initial layout.: {GetCellPositionText(cellIndex)} in initial layout, '{s}')", nameof(sudokuBoardLayout));
                    }
                }
            }
            else
            {
                throw new ArgumentException("Invalid format string (Unknown format in initial layout)", nameof(sudokuBoardLayout));
            }

            if (currentLayout.Length > 0)
            {
                var currentLayoutCells = currentLayout.Split(',', ' ');
                if (currentLayoutCells.Length == 1)
                {
                    if (currentLayoutCells[0].Length != 81)
                        throw new ArgumentException("Invalid format string (Length of sequence of digits is not 81 in current layout)", nameof(sudokuBoardLayout));
                    for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex < SudokuBoardCellIndex.MinValue + initialLayoutCells[0].Length; ++cellIndex)
                    {
                        var c = currentLayoutCells[0][cellIndex - SudokuBoardCellIndex.MinValue];
                        if (cells.IsDetermined(cellIndex))
                        {
                            if (c is '.' or '0')
                            {
                                // 空白指定なので何もしない。
                            }
                            else if (c is >= '1' and <= '9')
                            {
                                if (cells.GetDeterminedCellDigit(cellIndex) != SudokuBoardCellDigit.One + (c - '1'))
                                    throw new ArgumentException($"Invalid format string (There are cells where the numbers differ between the initial layout and the current layout.: {GetCellPositionText(cellIndex)})", nameof(sudokuBoardLayout));
                            }
                            else
                            {
                                throw new ArgumentException($"Invalid format string (Unexpected character is found.: {GetCellPositionText(cellIndex)} in current layout, '{c}')", nameof(sudokuBoardLayout));
                            }
                        }
                        else
                        {
                            _ = InternalDetermineCellDigit(cells, cellIndex, c, "current layout");
                        }
                    }
                }
                else if (currentLayoutCells.Length == 81)
                {
                    for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex < SudokuBoardCellIndex.MinValue + initialLayoutCells.Length; ++cellIndex)
                    {
                        var s = currentLayoutCells[cellIndex - SudokuBoardCellIndex.MinValue];
                        if (s.Length == 1)
                        {
                            _ = InternalDetermineCellDigit(cells, cellIndex, s[0], "current layout");
                        }
                        else
                        {
                            if (s.Length > 9)
                                throw new ArgumentException($"Invalid format string (The number of candidate digits for the cell exceeds 9.: {GetCellPositionText(cellIndex)} in current layout, '{s}')", nameof(sudokuBoardLayout));
                            var cellNoteDigitBitSet = SudokuBoardCellDigitBitSet.None;
                            for (var index = 0; index < s.Length; ++index)
                            {
                                var c = s[index];
                                if (c is < '1' or > '9')
                                    throw new ArgumentException($"Invalid format string (Unexpected character is found.: {GetCellPositionText(cellIndex)} in current layout, '{c}')", nameof(sudokuBoardLayout));
                                var digit = c - '1' + SudokuBoardCellDigit.One;
                                var digitBitSet = digit.ToCellDigitBitSet();
                                if ((cellNoteDigitBitSet & digitBitSet) != SudokuBoardCellDigitBitSet.None)
                                    throw new ArgumentException($"Invalid format string (There are duplicate candidates for the number in the cell.: {GetCellPositionText(cellIndex)} in current layout, '{c}')", nameof(sudokuBoardLayout));
                                cellNoteDigitBitSet |= digitBitSet;
                            }

                            for (var scanningCellNoteDigitBitSet = cells.GetCellNoteDigitBitSet(cellIndex) & ~cellNoteDigitBitSet; scanningCellNoteDigitBitSet != SudokuBoardCellDigitBitSet.None;)
                            {
                                var cellNoteDigit = scanningCellNoteDigitBitSet.GetOneCellDigit();
                                _ = cells.RemoveNote(cellIndex, cellNoteDigit);
                                scanningCellNoteDigitBitSet &= ~cellNoteDigit.ToCellDigitBitSet();
                            }
                        }
                    }
                }
                else
                {
                    throw new ArgumentException("Invalid format string (Unknown format in current layout)", nameof(sudokuBoardLayout));
                }
            }

            return initialDigitsBitSet;

            static bool InternalDetermineCellDigit(ISudokuBoardCellsSetInitializable cells, SudokuBoardCellIndex cellIndex, char c, string place)
            {
                if (c is '0' or '.')
                {
                    // 空白のセルなので何もしない。

                    return false;
                }
                else if (c is >= '1' and <= '9')
                {
                    // 一つの数字が指定されている確定済みセル。

                    var digit = c - '1' + SudokuBoardCellDigit.One;
                    if (cells.IsDetermined(cellIndex))
                    {
                        if (cells.GetDeterminedCellDigit(cellIndex) != digit)
                            throw new ArgumentException($"Invalid format string (The cell is already fixed with a different number.: {GetCellPositionText(cellIndex)} in {place}, '{c}')", nameof(sudokuBoardLayout));
                        return true;
                    }
                    else
                    {
                        if (!cells.DetermineCell(cellIndex, digit))
                            throw new ArgumentException($"Invalid format string (There are duplicate numbers within the house: {GetCellPositionText(cellIndex)} in {place}, '{c}')", nameof(sudokuBoardLayout));
                        return true;
                    }
                }
                else
                {
                    throw new ArgumentException($"Invalid format string (Unexpected character found: {GetCellPositionText(cellIndex)} in {place}, '{c}')", nameof(sudokuBoardLayout));
                }
            }

            static string GetCellPositionText(SudokuBoardCellIndex cellIndex)
            {
                var (column, row, _) = SudokuBoardCellGeometry.GetColumnRowBlock(cellIndex);
                return $"R{(char)('1' + row - SudokuBoardCellRow.One)}C{(char)('1' + column - SudokuBoardCellColumn.One)}";
            }
        }

        private bool DetermineCellCore(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit)
        {
            if ((_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & _IS_DETERMINED) != 0)
                return false;
            var determinedCellElement = (ushort)(_IS_DETERMINED | (ushort)digit);
            var cellNoteBitMask = digit.ToCellDigitBitSet();
            var otherCellsIndexes = _visibleCellsIndexes[cellIndex - SudokuBoardCellIndex.FirstValue];
            for (var index = 0; index < otherCellsIndexes.Length; ++index)
            {
                var otherCellIndex = otherCellsIndexes[index];
                if ((_cells[otherCellIndex] & _IS_DETERMINED) != 0)
                {
                    if (_cells[otherCellIndex] == determinedCellElement)
                        return false;
                }
                else
                {
                    if ((_cells[otherCellIndex] & (ushort)cellNoteBitMask) != 0)
                        _cells[otherCellIndex] &= (ushort)~cellNoteBitMask;
                }
            }

            _cells[cellIndex - SudokuBoardCellIndex.FirstValue] = determinedCellElement;
            return true;
        }

        private bool RemoveNoteCore(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit)
        {
#if DEBUG
            var returned = true;
            try
            {
#endif
                var determinedCellValue = (ushort)(_IS_DETERMINED | (ushort)digit);

                // 指定されたセルがまだ確定していないことの確認
                if ((_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & _IS_DETERMINED) != 0)
                    return false;

                var targetDigitMask = digit.ToCellDigitBitSet();

                // 削除対象の数字が候補に存在することの確認
                if ((_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & (ushort)targetDigitMask) == 0)
                    return false;

                // 数字の候補から数字を削除
                _cells[cellIndex - SudokuBoardCellIndex.FirstValue] &= (ushort)~targetDigitMask;

                return true;
#if DEBUG
            }
            catch (Exception)
            {
                returned = false;
                throw;
            }
            finally
            {
                if (returned)
                    ValidateInternalState();
            }
#endif
        }

        private static uint[] PackCore(ushort[] source)
        {
            const int SOURCE_BIT_LENGTH = 10;
            const int DESTINATION_BIT_LENGTH = 32;
            var buffer = new uint[26];
            var destinationIndex = 0;
            var shiftCount = 0;
            for (var sourceIndex = 0; sourceIndex < source.Length; ++sourceIndex)
            {
                buffer[destinationIndex] |= (uint)(source[sourceIndex] << shiftCount);
                shiftCount += SOURCE_BIT_LENGTH;
                if (shiftCount >= DESTINATION_BIT_LENGTH)
                {
                    shiftCount -= DESTINATION_BIT_LENGTH;
                    ++destinationIndex;
                    if (shiftCount > 0)
                        buffer[destinationIndex] |= (uint)(source[sourceIndex] >> (SOURCE_BIT_LENGTH - shiftCount));
                }
            }

            return buffer;
        }

        private static ushort[] UnpackCore(uint[] source)
        {
            const int SOURCE_BIT_LENGTH = 32;
            const int DESTINATION_BIT_LENGTH = 10;
            const ushort DESTINATION_BIT_MASK = (1 << DESTINATION_BIT_LENGTH) - 1;
            var buffer = new ushort[_CELL_COUNT];
            var sourceIndex = 0;
            var shiftCount = 0;
            for (var destinationIndex = 0; destinationIndex < buffer.Length; ++destinationIndex)
            {
                buffer[destinationIndex] |= (ushort)((source[sourceIndex] >> shiftCount) & DESTINATION_BIT_MASK);
                shiftCount += DESTINATION_BIT_LENGTH;
                if (shiftCount >= SOURCE_BIT_LENGTH)
                {
                    shiftCount -= SOURCE_BIT_LENGTH;
                    ++sourceIndex;
                    if (shiftCount > 0)
                        buffer[destinationIndex] |= (ushort)((source[sourceIndex] << (DESTINATION_BIT_LENGTH - shiftCount)) & DESTINATION_BIT_MASK);
                }
            }

            return buffer;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        private void ValidateInternalState()
        {
#if DEBUG
            // 未使用ビットが 0 であることの確認
            for (var index = 9; index < _cells.Length; ++index)
                System.Diagnostics.Debug.Assert((_cells[index] & ~_ALL_BIT_MASK) == 0);

            // 確定している数字の範囲が正しいことの確認
            for (var index = 9; index < _cells.Length; ++index)
            {
                var digit = _cells[index];
                if ((digit & _IS_DETERMINED) != 0)
                {
                    System.Diagnostics.Debug.Assert((digit & ~_IS_DETERMINED) is >= 0 and < 9);
                }
            }

            // 各ハウスで確定済みの値が重複していないことの確認
            for (var cellIndex = 0; cellIndex < _visibleCellsIndexes.Length; ++cellIndex)
            {
                var cellValue = _cells[cellIndex];
                if ((cellValue & _IS_DETERMINED) != 0)
                {
                    var otherCellsIndexes = _visibleCellsIndexes[cellIndex];
                    for (var index = 0; index < otherCellsIndexes.Length; ++index)
                    {
                        var otherCellValue = _cells[otherCellsIndexes[index]];
                        System.Diagnostics.Debug.Assert((otherCellValue & _IS_DETERMINED) == 0 || otherCellValue != cellValue);
                    }
                }
            }

            // 各ハウスで確定済みのセルの数字が候補にないことの確認
            for (var cellIndex = 0; cellIndex < _visibleCellsIndexes.Length; ++cellIndex)
            {
                var cellValue = _cells[cellIndex];
                var otherCellsIndexes = _visibleCellsIndexes[cellIndex];
                if ((cellValue & _IS_DETERMINED) != 0)
                {
                    cellValue &= unchecked((ushort)~_IS_DETERMINED);
                    for (var index = 0; index < otherCellsIndexes.Length; ++index)
                    {
                        var otherCellValue = _cells[otherCellsIndexes[index]];
                        System.Diagnostics.Debug.Assert((otherCellValue & _IS_DETERMINED) != 0 || (otherCellValue & (1u << cellValue)) == 0);
                    }
                }
            }

            // _isInitialDigitsBitSet の整合性の確認
            for (var cellIndexBitSet = _initialDigitsBitSet; cellIndexBitSet != 0;)
            {
                var cellIndex = cellIndexBitSet.GetOneCellIndex();
                System.Diagnostics.Debug.Assert(cellIndex is >= SudokuBoardCellIndex.MinValue and <= SudokuBoardCellIndex.MaxValue);
                var isDetermined = (_cells[cellIndex - SudokuBoardCellIndex.FirstValue] & _IS_DETERMINED) != 0;
                var isInitiallyDetermined = (_initialDigitsBitSet & cellIndex.ToCellIndexBitSet()) != 0;
                System.Diagnostics.Debug.Assert(!(isInitiallyDetermined && !isDetermined));
                cellIndexBitSet &= ~cellIndex.ToCellIndexBitSet();
            }
#endif
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        bool ISudokuBoardCellsSetInitializable.DetermineCell(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit) => DetermineCellCore(cellIndex, digit);

        [MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
        bool ISudokuBoardCellsSetInitializable.RemoveNote(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit) => RemoveNoteCore(cellIndex, digit);

        [GeneratedRegex("^(?<initialLayout>[0-9., ]+)((\r\n|\n|:)(?<updatedLayout>[0-9., ]+))?$", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant)]
        private static partial Regex GetSudokuBoardLayoutPattern();
    }
}
