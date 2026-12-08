using System;
using System.Diagnostics.Contracts;

namespace Game.SudokuSolver.GUI.Models
{
    internal static class StringExtensions
    {
        /// <summary>
        /// 81 文字の文字列で表現された数独の盤面を回転させた盤面を示す文字列を取得します。
        /// </summary>
        /// <param name="boardLayout">
        /// 数独の盤面を示す文字列です。
        /// <list type="bullet">
        /// <item>文字列の長さは 81 文字でなければなりません。</item>
        /// <item>文字列に含まれる文字は '0' から '9' の数字の文字でなければなりません。'0' は数独の盤面での空白を意味します。</item>
        /// <item>文字列上の n 番目の位置は、数独の盤面上での (n / 9) 列 (n % 9) 列に対応します。</item>
        /// </list>
        /// </param>
        /// <param name="rotationCount">
        /// 盤面を回転する回数を示す <see cref="uint"/> 値です。
        /// 値は以下の意味を持ちます。
        /// <list type="bullet">
        /// <item>
        /// <term><paramref name="rotationCount"/> % 4 == 0 の場合</term>
        /// <description>回転を行いません。</description>
        /// </item>
        /// <item>
        /// <term><paramref name="rotationCount"/> % 4 == 1 の場合</term>
        /// <description>時計方向に90°回転します。</description>
        /// </item>
        /// <item>
        /// <term><paramref name="rotationCount"/> % 4 == 2 の場合</term>
        /// <description>時計方向に180°回転します。</description>
        /// </item>
        /// <item>
        /// <term><paramref name="rotationCount"/> % 4 == 3 の場合</term>
        /// <description>時計方向に270°回転します。</description>
        /// </item>
        /// </list>
        /// </param>
        /// <returns>
        /// 回転した数独の盤面を示す <see cref="string"/> オブジェクトを返します。
        /// </returns>
        [Pure]
        internal static string RotateSudokuBoardLayout(this string boardLayout, uint rotationCount)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(boardLayout is not null && boardLayout.Length == 81);
#endif
            switch (rotationCount % 4)
            {
                case 0:
                {
                    return boardLayout;
                }
                case 1:
                {
                    var sourceArray = boardLayout.ToCharArray();
                    var destinationArray = new char[81];
                    for (var index = 0; index < sourceArray.Length; ++index)
                        destinationArray[index % 9 * 9 + (8 - index / 9)] = sourceArray[index];

                    return new string(destinationArray);
                }
                case 2:
                {
                    var sourceArray = boardLayout.ToCharArray();
                    var destinationArray = new char[81];
                    for (var index = 0; index < sourceArray.Length; ++index)
                        destinationArray[(8 - index / 9) * 9 + (8 - index % 9)] = sourceArray[index];
                    return new string(destinationArray);
                }
                case 3:
                {
                    var sourceArray = boardLayout.ToCharArray();
                    var destinationArray = new char[81];
                    for (var index = 0; index < sourceArray.Length; ++index)
                        destinationArray[(8 - index % 9) * 9 + index / 9] = sourceArray[index];
                    return new string(destinationArray);
                }
                default:
                    throw new ApplicationException();
            }
        }
    }
}
