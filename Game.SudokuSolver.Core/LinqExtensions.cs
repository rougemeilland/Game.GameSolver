using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace Game.SudokuSolver
{
    internal static class LinqExtensions
    {
        /// <summary>
        /// 指定された真偽値が真のときだけ二つのシーケンスを結合します。
        /// </summary>
        /// <typeparam name="ELEMENT_T">
        /// シーケンスの要素の型です。
        /// </typeparam>
        /// <param name="first">
        /// 最初のシーケンスのシーケンスです。
        /// </param>
        /// <param name="condition">
        /// 二番目のシーケンスを結合するかどうかの <see cref="bool"/> 値です。
        /// </param>
        /// <param name="second">
        /// 二番目のシーケンスのシーケンスです。
        /// </param>
        /// <returns>
        /// <paramref name="condition"/> が <see langword="true"/> の場合は、<paramref name="first"/> と <paramref name="second"/> を結合したシーケンスを返します。
        /// そうではない場合は、<paramref name="first"/> を返します。
        /// </returns>
        [Pure]
        internal static IEnumerable<ELEMENT_T> ConcatIf<ELEMENT_T>(this IEnumerable<ELEMENT_T> first, bool condition, IEnumerable<ELEMENT_T> second)
        {
            foreach (var element in first)
                yield return element;
            if (condition)
            {
                foreach (var element in second)
                    yield return element;
            }
        }

        /// <summary>
        /// 二つのシーケンスのうち最初のシーケンスが空である場合だけ二つ目のシーケンスを返すシーケンスを取得します。
        /// </summary>
        /// <typeparam name="ELEMENT_T">
        /// シーケンスの要素の型です。
        /// </typeparam>
        /// <param name="first">
        /// 最初のシーケンスです。
        /// </param>
        /// <param name="second">
        /// 二番目のシーケンスです。
        /// </param>
        /// <returns>
        /// <paramref name="first"/> が空でなければ <paramref name="first"/> の要素を、そうではない場合は <paramref name="second"/> の要素を列挙するシーケンスを返します。
        /// </returns>
        [Pure]
        internal static IEnumerable<ELEMENT_T> ConcatIfNone<ELEMENT_T>(this IEnumerable<ELEMENT_T> first, IEnumerable<ELEMENT_T> second)
        {
            using var enumerator1 = first.GetEnumerator();
            if (enumerator1.MoveNext())
            {
                yield return enumerator1.Current;
                while (enumerator1.MoveNext())
                    yield return enumerator1.Current;
            }
            else
            {
                foreach (var item in second)
                    yield return item;
            }
        }

        /// <summary>
        /// 指定されたシーケンスに指定された条件付きで指定された要素を追加します。
        /// </summary>
        /// <typeparam name="ELEMENT_T">
        /// シーケンスの要素の型です。
        /// </typeparam>
        /// <param name="source">
        /// 指定されたシーケンスです。
        /// </param>
        /// <param name="condition">
        /// <paramref name="element"/> を追加するならば <see langword="true"/>、そうでなない場合は <see langword="false"/> です。
        /// </param>
        /// <param name="element">
        /// シーケンスに追加する要素を示す <typeparamref name="ELEMENT_T"/> 型のオブジェクトまたは値です。
        /// </param>
        /// <returns>
        /// <paramref name="condition"/> が <see langword="true"/> である場合は、<paramref name="source"/> の末尾に <paramref name="element"/> が追加されたシーケンスを返します。
        /// そうではない場合は <paramref name="source"/> がそのまま返ります。
        /// </returns>
        [Pure]
        internal static IEnumerable<ELEMENT_T> AppendIf<ELEMENT_T>(this IEnumerable<ELEMENT_T> source, bool condition, ELEMENT_T element)
        {
            using (var enumerator1 = source.GetEnumerator())
            {
                while (enumerator1.MoveNext())
                    yield return enumerator1.Current;
            }

            if (condition)
                yield return element;
        }

        /// <summary>
        /// 指定された <see cref="ReadOnlyMemory{T}"/> 値の全要素のシーケンスを取得します。
        /// </summary>
        /// <typeparam name="ELEMENT_T">
        /// 要素の型です。
        /// </typeparam>
        /// <param name="source">
        /// <see cref="ReadOnlyMemory{T}"/> 値です。
        /// </param>
        /// <returns>
        /// <typeparamref name="ELEMENT_T"/> 型のシーケンスを返します。
        /// </returns>
        [Pure]
        internal static IEnumerable<ELEMENT_T> AsEnumerable<ELEMENT_T>(this ReadOnlyMemory<ELEMENT_T> source)
        {
            for (var index = 0; index < source.Length; ++index)
                yield return source.Span[index];
        }
    }
}
