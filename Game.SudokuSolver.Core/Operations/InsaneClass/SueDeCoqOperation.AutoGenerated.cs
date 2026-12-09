using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.InsaneClass
{
    internal partial class SueDeCoqOperation
    {
        #region EnumerateMatchedPatternsByHouse4

        /// <summary>
        /// キーとなるセルの数が 4 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 4 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse4(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 4, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 4 個以下のセルが 4 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 4)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 3; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 2; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 1; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length; ++keyIndex4)
                        {
                            // キーとなるすべてのセルの位置の和集合
                            var allKeyCellBitSet = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();

                            // ブロックに属するキーセルの位置の集合
                            var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                            // ラインに属するキーセルの位置の集合
                            var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                            // 交差部に属するキーセルの位置の集合
                            var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                            // ブロックウィングに属するキーセルの位置の集合
                            var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                            // ラインウィングに属するキーセルの位置の集合
                            var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                            // 交差部の各セルの数字の候補の和集合
                            var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                            // ブロックウィングの各キーセルの数字の候補の和集合
                            var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                            // ラインウィングの各キーセルの数字の候補の和集合
                            var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                            // 以下の条件で、スー・デ・コック法が成立する。
                            // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                            // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                            // 3) 以下の数の合計が 4 に等しい場合。
                            //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                            //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                            //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                            // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                            if (intersectionKeyCellBitSet != 0
                                && blockWingKeyCellBitSet != 0
                                && lineWingKeyCellBitSet != 0
                                && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 4)
                            {
                                // この時点でスー・デ・コック法の条件が成立している。

                                // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                var excludedCellNotesInBlock =
                                    SearchCellNotes(
                                        ws,
                                        blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                        blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                        excludedCellNotesBuffer);

                                // ライン内で排除可能な数字の候補とそのセル位置を求める
                                var excludedCellNotesInLine =
                                    SearchCellNotes(
                                        ws,
                                        lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                        lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                        excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                // 排除可能な数字の候補の存在を確認する
                                if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                {
                                    // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                    // => Su de Coq 法を適用する。

                                    var excludedCellNotes =
                                        excludedCellNotesInBlock.ToArray()
                                        .Concat(excludedCellNotesInLine.ToArray());

                                    yield return
                                        new SueDeCoqOperation(
                                            excludedCellNotes,
                                            intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                            ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                            GetDescriptionBuilder(
                                                blockHouseName,
                                                lineHouseName,
                                                allKeyCellBitSet,
                                                blockKeyCellBitSet,
                                                lineKeyCellBitSet,
                                                intersectionKeyCellBitSet,
                                                blockWingKeyCellBitSet,
                                                lineWingKeyCellBitSet,
                                                intersectionKeyDigitBitSet,
                                                blockWingKeyDigitBitSet,
                                                lineWingKeyDigitBitSet));
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、四つのマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、四つの数字 ({allKeyDigitsText}) は重複せず四つのマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、四つの数字 ({allKeyDigitsText}) は重複せず四つのマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse5

        /// <summary>
        /// キーとなるセルの数が 5 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 5 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse5(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 5, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 5 個以下のセルが 5 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 5)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 4; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 3; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 2; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 1; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length; ++keyIndex5)
                            {
                                // キーとなるすべてのセルの位置の和集合
                                var allKeyCellBitSet = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();

                                // ブロックに属するキーセルの位置の集合
                                var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                // ラインに属するキーセルの位置の集合
                                var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                // 交差部に属するキーセルの位置の集合
                                var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                // ブロックウィングに属するキーセルの位置の集合
                                var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                // ラインウィングに属するキーセルの位置の集合
                                var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                // 交差部の各セルの数字の候補の和集合
                                var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                // ブロックウィングの各キーセルの数字の候補の和集合
                                var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                // ラインウィングの各キーセルの数字の候補の和集合
                                var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                // 以下の条件で、スー・デ・コック法が成立する。
                                // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                // 3) 以下の数の合計が 5 に等しい場合。
                                //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                if (intersectionKeyCellBitSet != 0
                                    && blockWingKeyCellBitSet != 0
                                    && lineWingKeyCellBitSet != 0
                                    && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                    && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 5)
                                {
                                    // この時点でスー・デ・コック法の条件が成立している。

                                    // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                    var excludedCellNotesInBlock =
                                        SearchCellNotes(
                                            ws,
                                            blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                            blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                            excludedCellNotesBuffer);

                                    // ライン内で排除可能な数字の候補とそのセル位置を求める
                                    var excludedCellNotesInLine =
                                        SearchCellNotes(
                                            ws,
                                            lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                            lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                            excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                    // 排除可能な数字の候補の存在を確認する
                                    if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                    {
                                        // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                        // => Su de Coq 法を適用する。

                                        var excludedCellNotes =
                                            excludedCellNotesInBlock.ToArray()
                                            .Concat(excludedCellNotesInLine.ToArray());

                                        yield return
                                            new SueDeCoqOperation(
                                                excludedCellNotes,
                                                intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                    .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                    .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                    .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                    .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                    .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                GetDescriptionBuilder(
                                                    blockHouseName,
                                                    lineHouseName,
                                                    allKeyCellBitSet,
                                                    blockKeyCellBitSet,
                                                    lineKeyCellBitSet,
                                                    intersectionKeyCellBitSet,
                                                    blockWingKeyCellBitSet,
                                                    lineWingKeyCellBitSet,
                                                    intersectionKeyDigitBitSet,
                                                    blockWingKeyDigitBitSet,
                                                    lineWingKeyDigitBitSet));
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、五つのマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、五つの数字 ({allKeyDigitsText}) は重複せず五つのマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、五つの数字 ({allKeyDigitsText}) は重複せず五つのマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse6

        /// <summary>
        /// キーとなるセルの数が 6 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 6 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse6(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 6, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 6 個以下のセルが 6 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 6)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 5; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 4; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 3; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 2; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 1; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length; ++keyIndex6)
                                {
                                    // キーとなるすべてのセルの位置の和集合
                                    var allKeyCellBitSet = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();

                                    // ブロックに属するキーセルの位置の集合
                                    var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                    // ラインに属するキーセルの位置の集合
                                    var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                    // 交差部に属するキーセルの位置の集合
                                    var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                    // ブロックウィングに属するキーセルの位置の集合
                                    var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                    // ラインウィングに属するキーセルの位置の集合
                                    var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                    // 交差部の各セルの数字の候補の和集合
                                    var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                    // ブロックウィングの各キーセルの数字の候補の和集合
                                    var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                    // ラインウィングの各キーセルの数字の候補の和集合
                                    var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                    // 以下の条件で、スー・デ・コック法が成立する。
                                    // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                    // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                    // 3) 以下の数の合計が 6 に等しい場合。
                                    //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                    //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                    //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                    // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                    if (intersectionKeyCellBitSet != 0
                                        && blockWingKeyCellBitSet != 0
                                        && lineWingKeyCellBitSet != 0
                                        && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                        && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 6)
                                    {
                                        // この時点でスー・デ・コック法の条件が成立している。

                                        // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                        var excludedCellNotesInBlock =
                                            SearchCellNotes(
                                                ws,
                                                blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                excludedCellNotesBuffer);

                                        // ライン内で排除可能な数字の候補とそのセル位置を求める
                                        var excludedCellNotesInLine =
                                            SearchCellNotes(
                                                ws,
                                                lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                        // 排除可能な数字の候補の存在を確認する
                                        if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                        {
                                            // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                            // => Su de Coq 法を適用する。

                                            var excludedCellNotes =
                                                excludedCellNotesInBlock.ToArray()
                                                .Concat(excludedCellNotesInLine.ToArray());

                                            yield return
                                                new SueDeCoqOperation(
                                                    excludedCellNotes,
                                                    intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                        .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                        .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                        .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                    ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                        .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                        .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                    GetDescriptionBuilder(
                                                        blockHouseName,
                                                        lineHouseName,
                                                        allKeyCellBitSet,
                                                        blockKeyCellBitSet,
                                                        lineKeyCellBitSet,
                                                        intersectionKeyCellBitSet,
                                                        blockWingKeyCellBitSet,
                                                        lineWingKeyCellBitSet,
                                                        intersectionKeyDigitBitSet,
                                                        blockWingKeyDigitBitSet,
                                                        lineWingKeyDigitBitSet));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、六つのマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、六つの数字 ({allKeyDigitsText}) は重複せず六つのマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、六つの数字 ({allKeyDigitsText}) は重複せず六つのマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse7

        /// <summary>
        /// キーとなるセルの数が 7 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 7 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse7(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 7, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 7 個以下のセルが 7 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 7)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 6; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 5; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 4; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 3; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 2; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length - 1; ++keyIndex6)
                                {
                                    var keyCellBitSet1_6 = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();
                                    for (var keyIndex7 = keyIndex6 + 1; keyIndex7 < keyCellIIndexes.Length; ++keyIndex7)
                                    {
                                        // キーとなるすべてのセルの位置の和集合
                                        var allKeyCellBitSet = keyCellBitSet1_6 | keyCellIIndexes.Span[keyIndex7].ToCellIndexBitSet();

                                        // ブロックに属するキーセルの位置の集合
                                        var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                        // ラインに属するキーセルの位置の集合
                                        var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                        // 交差部に属するキーセルの位置の集合
                                        var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                        // ブロックウィングに属するキーセルの位置の集合
                                        var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                        // ラインウィングに属するキーセルの位置の集合
                                        var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                        // 交差部の各セルの数字の候補の和集合
                                        var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                        // ブロックウィングの各キーセルの数字の候補の和集合
                                        var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                        // ラインウィングの各キーセルの数字の候補の和集合
                                        var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                        // 以下の条件で、スー・デ・コック法が成立する。
                                        // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                        // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                        // 3) 以下の数の合計が 7 に等しい場合。
                                        //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                        //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                        //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                        // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                        if (intersectionKeyCellBitSet != 0
                                            && blockWingKeyCellBitSet != 0
                                            && lineWingKeyCellBitSet != 0
                                            && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                            && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 7)
                                        {
                                            // この時点でスー・デ・コック法の条件が成立している。

                                            // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                            var excludedCellNotesInBlock =
                                                SearchCellNotes(
                                                    ws,
                                                    blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                    blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                    excludedCellNotesBuffer);

                                            // ライン内で排除可能な数字の候補とそのセル位置を求める
                                            var excludedCellNotesInLine =
                                                SearchCellNotes(
                                                    ws,
                                                    lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                    lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                    excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                            // 排除可能な数字の候補の存在を確認する
                                            if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                            {
                                                // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                                // => Su de Coq 法を適用する。

                                                var excludedCellNotes =
                                                    excludedCellNotesInBlock.ToArray()
                                                    .Concat(excludedCellNotesInLine.ToArray());

                                                yield return
                                                    new SueDeCoqOperation(
                                                        excludedCellNotes,
                                                        intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                            .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                            .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                            .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                        ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                            .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                            .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                        GetDescriptionBuilder(
                                                            blockHouseName,
                                                            lineHouseName,
                                                            allKeyCellBitSet,
                                                            blockKeyCellBitSet,
                                                            lineKeyCellBitSet,
                                                            intersectionKeyCellBitSet,
                                                            blockWingKeyCellBitSet,
                                                            lineWingKeyCellBitSet,
                                                            intersectionKeyDigitBitSet,
                                                            blockWingKeyDigitBitSet,
                                                            lineWingKeyDigitBitSet));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、七つのマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、七つの数字 ({allKeyDigitsText}) は重複せず七つのマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、七つの数字 ({allKeyDigitsText}) は重複せず七つのマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse8

        /// <summary>
        /// キーとなるセルの数が 8 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 8 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse8(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 8, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 8 個以下のセルが 8 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 8)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 7; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 6; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 5; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 4; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 3; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length - 2; ++keyIndex6)
                                {
                                    var keyCellBitSet1_6 = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();
                                    for (var keyIndex7 = keyIndex6 + 1; keyIndex7 < keyCellIIndexes.Length - 1; ++keyIndex7)
                                    {
                                        var keyCellBitSet1_7 = keyCellBitSet1_6 | keyCellIIndexes.Span[keyIndex7].ToCellIndexBitSet();
                                        for (var keyIndex8 = keyIndex7 + 1; keyIndex8 < keyCellIIndexes.Length; ++keyIndex8)
                                        {
                                            // キーとなるすべてのセルの位置の和集合
                                            var allKeyCellBitSet = keyCellBitSet1_7 | keyCellIIndexes.Span[keyIndex8].ToCellIndexBitSet();

                                            // ブロックに属するキーセルの位置の集合
                                            var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                            // ラインに属するキーセルの位置の集合
                                            var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                            // 交差部に属するキーセルの位置の集合
                                            var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                            // ブロックウィングに属するキーセルの位置の集合
                                            var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                            // ラインウィングに属するキーセルの位置の集合
                                            var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                            // 交差部の各セルの数字の候補の和集合
                                            var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                            // ブロックウィングの各キーセルの数字の候補の和集合
                                            var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                            // ラインウィングの各キーセルの数字の候補の和集合
                                            var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                            // 以下の条件で、スー・デ・コック法が成立する。
                                            // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                            // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                            // 3) 以下の数の合計が 8 に等しい場合。
                                            //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                            //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                            //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                            // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                            if (intersectionKeyCellBitSet != 0
                                                && blockWingKeyCellBitSet != 0
                                                && lineWingKeyCellBitSet != 0
                                                && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                                && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 8)
                                            {
                                                // この時点でスー・デ・コック法の条件が成立している。

                                                // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                                var excludedCellNotesInBlock =
                                                    SearchCellNotes(
                                                        ws,
                                                        blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                        blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                        excludedCellNotesBuffer);

                                                // ライン内で排除可能な数字の候補とそのセル位置を求める
                                                var excludedCellNotesInLine =
                                                    SearchCellNotes(
                                                        ws,
                                                        lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                        lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                        excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                                // 排除可能な数字の候補の存在を確認する
                                                if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                                {
                                                    // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                                    // => Su de Coq 法を適用する。

                                                    var excludedCellNotes =
                                                        excludedCellNotesInBlock.ToArray()
                                                        .Concat(excludedCellNotesInLine.ToArray());

                                                    yield return
                                                        new SueDeCoqOperation(
                                                            excludedCellNotes,
                                                            intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                                .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                                .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                                .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                            ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                                .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                                .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                            GetDescriptionBuilder(
                                                                blockHouseName,
                                                                lineHouseName,
                                                                allKeyCellBitSet,
                                                                blockKeyCellBitSet,
                                                                lineKeyCellBitSet,
                                                                intersectionKeyCellBitSet,
                                                                blockWingKeyCellBitSet,
                                                                lineWingKeyCellBitSet,
                                                                intersectionKeyDigitBitSet,
                                                                blockWingKeyDigitBitSet,
                                                                lineWingKeyDigitBitSet));
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、八つのマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、八つの数字 ({allKeyDigitsText}) は重複せず八つのマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、八つの数字 ({allKeyDigitsText}) は重複せず八つのマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse9

        /// <summary>
        /// キーとなるセルの数が 9 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 9 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse9(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 9, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 9 個以下のセルが 9 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 9)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 8; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 7; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 6; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 5; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 4; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length - 3; ++keyIndex6)
                                {
                                    var keyCellBitSet1_6 = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();
                                    for (var keyIndex7 = keyIndex6 + 1; keyIndex7 < keyCellIIndexes.Length - 2; ++keyIndex7)
                                    {
                                        var keyCellBitSet1_7 = keyCellBitSet1_6 | keyCellIIndexes.Span[keyIndex7].ToCellIndexBitSet();
                                        for (var keyIndex8 = keyIndex7 + 1; keyIndex8 < keyCellIIndexes.Length - 1; ++keyIndex8)
                                        {
                                            var keyCellBitSet1_8 = keyCellBitSet1_7 | keyCellIIndexes.Span[keyIndex8].ToCellIndexBitSet();
                                            for (var keyIndex9 = keyIndex8 + 1; keyIndex9 < keyCellIIndexes.Length; ++keyIndex9)
                                            {
                                                // キーとなるすべてのセルの位置の和集合
                                                var allKeyCellBitSet = keyCellBitSet1_8 | keyCellIIndexes.Span[keyIndex9].ToCellIndexBitSet();

                                                // ブロックに属するキーセルの位置の集合
                                                var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                                // ラインに属するキーセルの位置の集合
                                                var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                                // 交差部に属するキーセルの位置の集合
                                                var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                                // ブロックウィングに属するキーセルの位置の集合
                                                var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                                // ラインウィングに属するキーセルの位置の集合
                                                var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                                // 交差部の各セルの数字の候補の和集合
                                                var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                                // ブロックウィングの各キーセルの数字の候補の和集合
                                                var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                                // ラインウィングの各キーセルの数字の候補の和集合
                                                var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                                // 以下の条件で、スー・デ・コック法が成立する。
                                                // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                                // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                                // 3) 以下の数の合計が 9 に等しい場合。
                                                //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                                //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                                if (intersectionKeyCellBitSet != 0
                                                    && blockWingKeyCellBitSet != 0
                                                    && lineWingKeyCellBitSet != 0
                                                    && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                                    && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 9)
                                                {
                                                    // この時点でスー・デ・コック法の条件が成立している。

                                                    // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                                    var excludedCellNotesInBlock =
                                                        SearchCellNotes(
                                                            ws,
                                                            blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                            blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                            excludedCellNotesBuffer);

                                                    // ライン内で排除可能な数字の候補とそのセル位置を求める
                                                    var excludedCellNotesInLine =
                                                        SearchCellNotes(
                                                            ws,
                                                            lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                            lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                            excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                                    // 排除可能な数字の候補の存在を確認する
                                                    if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                                    {
                                                        // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                                        // => Su de Coq 法を適用する。

                                                        var excludedCellNotes =
                                                            excludedCellNotesInBlock.ToArray()
                                                            .Concat(excludedCellNotesInLine.ToArray());

                                                        yield return
                                                            new SueDeCoqOperation(
                                                                excludedCellNotes,
                                                                intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                                    .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                                    .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                                    .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                                ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                                    .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                                    .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                                GetDescriptionBuilder(
                                                                    blockHouseName,
                                                                    lineHouseName,
                                                                    allKeyCellBitSet,
                                                                    blockKeyCellBitSet,
                                                                    lineKeyCellBitSet,
                                                                    intersectionKeyCellBitSet,
                                                                    blockWingKeyCellBitSet,
                                                                    lineWingKeyCellBitSet,
                                                                    intersectionKeyDigitBitSet,
                                                                    blockWingKeyDigitBitSet,
                                                                    lineWingKeyDigitBitSet));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、九つのマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、九つの数字 ({allKeyDigitsText}) は重複せず九つのマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、九つの数字 ({allKeyDigitsText}) は重複せず九つのマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse10

        /// <summary>
        /// キーとなるセルの数が 10 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 10 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse10(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 10, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 10 個以下のセルが 10 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 10)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 9; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 8; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 7; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 6; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 5; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length - 4; ++keyIndex6)
                                {
                                    var keyCellBitSet1_6 = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();
                                    for (var keyIndex7 = keyIndex6 + 1; keyIndex7 < keyCellIIndexes.Length - 3; ++keyIndex7)
                                    {
                                        var keyCellBitSet1_7 = keyCellBitSet1_6 | keyCellIIndexes.Span[keyIndex7].ToCellIndexBitSet();
                                        for (var keyIndex8 = keyIndex7 + 1; keyIndex8 < keyCellIIndexes.Length - 2; ++keyIndex8)
                                        {
                                            var keyCellBitSet1_8 = keyCellBitSet1_7 | keyCellIIndexes.Span[keyIndex8].ToCellIndexBitSet();
                                            for (var keyIndex9 = keyIndex8 + 1; keyIndex9 < keyCellIIndexes.Length - 1; ++keyIndex9)
                                            {
                                                var keyCellBitSet1_9 = keyCellBitSet1_8 | keyCellIIndexes.Span[keyIndex9].ToCellIndexBitSet();
                                                for (var keyIndex10 = keyIndex9 + 1; keyIndex10 < keyCellIIndexes.Length; ++keyIndex10)
                                                {
                                                    // キーとなるすべてのセルの位置の和集合
                                                    var allKeyCellBitSet = keyCellBitSet1_9 | keyCellIIndexes.Span[keyIndex10].ToCellIndexBitSet();

                                                    // ブロックに属するキーセルの位置の集合
                                                    var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                                    // ラインに属するキーセルの位置の集合
                                                    var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                                    // 交差部に属するキーセルの位置の集合
                                                    var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                                    // ブロックウィングに属するキーセルの位置の集合
                                                    var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                                    // ラインウィングに属するキーセルの位置の集合
                                                    var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                                    // 交差部の各セルの数字の候補の和集合
                                                    var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                                    // ブロックウィングの各キーセルの数字の候補の和集合
                                                    var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                                    // ラインウィングの各キーセルの数字の候補の和集合
                                                    var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                                    // 以下の条件で、スー・デ・コック法が成立する。
                                                    // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                                    // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                                    // 3) 以下の数の合計が 10 に等しい場合。
                                                    //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                                    //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                    //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                    // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                                    if (intersectionKeyCellBitSet != 0
                                                        && blockWingKeyCellBitSet != 0
                                                        && lineWingKeyCellBitSet != 0
                                                        && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                                        && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 10)
                                                    {
                                                        // この時点でスー・デ・コック法の条件が成立している。

                                                        // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                                        var excludedCellNotesInBlock =
                                                            SearchCellNotes(
                                                                ws,
                                                                blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                                blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                                excludedCellNotesBuffer);

                                                        // ライン内で排除可能な数字の候補とそのセル位置を求める
                                                        var excludedCellNotesInLine =
                                                            SearchCellNotes(
                                                                ws,
                                                                lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                                lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                                excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                                        // 排除可能な数字の候補の存在を確認する
                                                        if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                                        {
                                                            // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                                            // => Su de Coq 法を適用する。

                                                            var excludedCellNotes =
                                                                excludedCellNotesInBlock.ToArray()
                                                                .Concat(excludedCellNotesInLine.ToArray());

                                                            yield return
                                                                new SueDeCoqOperation(
                                                                    excludedCellNotes,
                                                                    intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                                        .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                                        .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                                        .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                                    ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                                        .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                                        .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                                    GetDescriptionBuilder(
                                                                        blockHouseName,
                                                                        lineHouseName,
                                                                        allKeyCellBitSet,
                                                                        blockKeyCellBitSet,
                                                                        lineKeyCellBitSet,
                                                                        intersectionKeyCellBitSet,
                                                                        blockWingKeyCellBitSet,
                                                                        lineWingKeyCellBitSet,
                                                                        intersectionKeyDigitBitSet,
                                                                        blockWingKeyDigitBitSet,
                                                                        lineWingKeyDigitBitSet));
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、10個のマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、10個の数字 ({allKeyDigitsText}) は重複せず10個のマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、10個の数字 ({allKeyDigitsText}) は重複せず10個のマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse11

        /// <summary>
        /// キーとなるセルの数が 11 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 11 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse11(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 11, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 11 個以下のセルが 11 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 11)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 10; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 9; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 8; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 7; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 6; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length - 5; ++keyIndex6)
                                {
                                    var keyCellBitSet1_6 = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();
                                    for (var keyIndex7 = keyIndex6 + 1; keyIndex7 < keyCellIIndexes.Length - 4; ++keyIndex7)
                                    {
                                        var keyCellBitSet1_7 = keyCellBitSet1_6 | keyCellIIndexes.Span[keyIndex7].ToCellIndexBitSet();
                                        for (var keyIndex8 = keyIndex7 + 1; keyIndex8 < keyCellIIndexes.Length - 3; ++keyIndex8)
                                        {
                                            var keyCellBitSet1_8 = keyCellBitSet1_7 | keyCellIIndexes.Span[keyIndex8].ToCellIndexBitSet();
                                            for (var keyIndex9 = keyIndex8 + 1; keyIndex9 < keyCellIIndexes.Length - 2; ++keyIndex9)
                                            {
                                                var keyCellBitSet1_9 = keyCellBitSet1_8 | keyCellIIndexes.Span[keyIndex9].ToCellIndexBitSet();
                                                for (var keyIndex10 = keyIndex9 + 1; keyIndex10 < keyCellIIndexes.Length - 1; ++keyIndex10)
                                                {
                                                    var keyCellBitSet1_10 = keyCellBitSet1_9 | keyCellIIndexes.Span[keyIndex10].ToCellIndexBitSet();
                                                    for (var keyIndex11 = keyIndex10 + 1; keyIndex11 < keyCellIIndexes.Length; ++keyIndex11)
                                                    {
                                                        // キーとなるすべてのセルの位置の和集合
                                                        var allKeyCellBitSet = keyCellBitSet1_10 | keyCellIIndexes.Span[keyIndex11].ToCellIndexBitSet();

                                                        // ブロックに属するキーセルの位置の集合
                                                        var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                                        // ラインに属するキーセルの位置の集合
                                                        var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                                        // 交差部に属するキーセルの位置の集合
                                                        var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                                        // ブロックウィングに属するキーセルの位置の集合
                                                        var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                                        // ラインウィングに属するキーセルの位置の集合
                                                        var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                                        // 交差部の各セルの数字の候補の和集合
                                                        var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                                        // ブロックウィングの各キーセルの数字の候補の和集合
                                                        var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                                        // ラインウィングの各キーセルの数字の候補の和集合
                                                        var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                                        // 以下の条件で、スー・デ・コック法が成立する。
                                                        // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                                        // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                                        // 3) 以下の数の合計が 11 に等しい場合。
                                                        //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                                        //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                        //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                        // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                                        if (intersectionKeyCellBitSet != 0
                                                            && blockWingKeyCellBitSet != 0
                                                            && lineWingKeyCellBitSet != 0
                                                            && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                                            && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 11)
                                                        {
                                                            // この時点でスー・デ・コック法の条件が成立している。

                                                            // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                                            var excludedCellNotesInBlock =
                                                                SearchCellNotes(
                                                                    ws,
                                                                    blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                                    blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                                    excludedCellNotesBuffer);

                                                            // ライン内で排除可能な数字の候補とそのセル位置を求める
                                                            var excludedCellNotesInLine =
                                                                SearchCellNotes(
                                                                    ws,
                                                                    lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                                    lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                                    excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                                            // 排除可能な数字の候補の存在を確認する
                                                            if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                                            {
                                                                // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                                                // => Su de Coq 法を適用する。

                                                                var excludedCellNotes =
                                                                    excludedCellNotesInBlock.ToArray()
                                                                    .Concat(excludedCellNotesInLine.ToArray());

                                                                yield return
                                                                    new SueDeCoqOperation(
                                                                        excludedCellNotes,
                                                                        intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                                            .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                                            .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                                            .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                                        ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                                            .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                                            .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                                        GetDescriptionBuilder(
                                                                            blockHouseName,
                                                                            lineHouseName,
                                                                            allKeyCellBitSet,
                                                                            blockKeyCellBitSet,
                                                                            lineKeyCellBitSet,
                                                                            intersectionKeyCellBitSet,
                                                                            blockWingKeyCellBitSet,
                                                                            lineWingKeyCellBitSet,
                                                                            intersectionKeyDigitBitSet,
                                                                            blockWingKeyDigitBitSet,
                                                                            lineWingKeyDigitBitSet));
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、11個のマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、11個の数字 ({allKeyDigitsText}) は重複せず11個のマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、11個の数字 ({allKeyDigitsText}) は重複せず11個のマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse12

        /// <summary>
        /// キーとなるセルの数が 12 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 12 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse12(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 12, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 12 個以下のセルが 12 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 12)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 11; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 10; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 9; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 8; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 7; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length - 6; ++keyIndex6)
                                {
                                    var keyCellBitSet1_6 = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();
                                    for (var keyIndex7 = keyIndex6 + 1; keyIndex7 < keyCellIIndexes.Length - 5; ++keyIndex7)
                                    {
                                        var keyCellBitSet1_7 = keyCellBitSet1_6 | keyCellIIndexes.Span[keyIndex7].ToCellIndexBitSet();
                                        for (var keyIndex8 = keyIndex7 + 1; keyIndex8 < keyCellIIndexes.Length - 4; ++keyIndex8)
                                        {
                                            var keyCellBitSet1_8 = keyCellBitSet1_7 | keyCellIIndexes.Span[keyIndex8].ToCellIndexBitSet();
                                            for (var keyIndex9 = keyIndex8 + 1; keyIndex9 < keyCellIIndexes.Length - 3; ++keyIndex9)
                                            {
                                                var keyCellBitSet1_9 = keyCellBitSet1_8 | keyCellIIndexes.Span[keyIndex9].ToCellIndexBitSet();
                                                for (var keyIndex10 = keyIndex9 + 1; keyIndex10 < keyCellIIndexes.Length - 2; ++keyIndex10)
                                                {
                                                    var keyCellBitSet1_10 = keyCellBitSet1_9 | keyCellIIndexes.Span[keyIndex10].ToCellIndexBitSet();
                                                    for (var keyIndex11 = keyIndex10 + 1; keyIndex11 < keyCellIIndexes.Length - 1; ++keyIndex11)
                                                    {
                                                        var keyCellBitSet1_11 = keyCellBitSet1_10 | keyCellIIndexes.Span[keyIndex11].ToCellIndexBitSet();
                                                        for (var keyIndex12 = keyIndex11 + 1; keyIndex12 < keyCellIIndexes.Length; ++keyIndex12)
                                                        {
                                                            // キーとなるすべてのセルの位置の和集合
                                                            var allKeyCellBitSet = keyCellBitSet1_11 | keyCellIIndexes.Span[keyIndex12].ToCellIndexBitSet();

                                                            // ブロックに属するキーセルの位置の集合
                                                            var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                                            // ラインに属するキーセルの位置の集合
                                                            var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                                            // 交差部に属するキーセルの位置の集合
                                                            var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                                            // ブロックウィングに属するキーセルの位置の集合
                                                            var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                                            // ラインウィングに属するキーセルの位置の集合
                                                            var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                                            // 交差部の各セルの数字の候補の和集合
                                                            var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                                            // ブロックウィングの各キーセルの数字の候補の和集合
                                                            var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                                            // ラインウィングの各キーセルの数字の候補の和集合
                                                            var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                                            // 以下の条件で、スー・デ・コック法が成立する。
                                                            // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                                            // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                                            // 3) 以下の数の合計が 12 に等しい場合。
                                                            //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                                            //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                            //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                            // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                                            if (intersectionKeyCellBitSet != 0
                                                                && blockWingKeyCellBitSet != 0
                                                                && lineWingKeyCellBitSet != 0
                                                                && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                                                && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 12)
                                                            {
                                                                // この時点でスー・デ・コック法の条件が成立している。

                                                                // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                                                var excludedCellNotesInBlock =
                                                                    SearchCellNotes(
                                                                        ws,
                                                                        blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                                        blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                                        excludedCellNotesBuffer);

                                                                // ライン内で排除可能な数字の候補とそのセル位置を求める
                                                                var excludedCellNotesInLine =
                                                                    SearchCellNotes(
                                                                        ws,
                                                                        lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                                        lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                                        excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                                                // 排除可能な数字の候補の存在を確認する
                                                                if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                                                {
                                                                    // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                                                    // => Su de Coq 法を適用する。

                                                                    var excludedCellNotes =
                                                                        excludedCellNotesInBlock.ToArray()
                                                                        .Concat(excludedCellNotesInLine.ToArray());

                                                                    yield return
                                                                        new SueDeCoqOperation(
                                                                            excludedCellNotes,
                                                                            intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                                                .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                                                .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                                                .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                                            ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                                                .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                                                .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                                            GetDescriptionBuilder(
                                                                                blockHouseName,
                                                                                lineHouseName,
                                                                                allKeyCellBitSet,
                                                                                blockKeyCellBitSet,
                                                                                lineKeyCellBitSet,
                                                                                intersectionKeyCellBitSet,
                                                                                blockWingKeyCellBitSet,
                                                                                lineWingKeyCellBitSet,
                                                                                intersectionKeyDigitBitSet,
                                                                                blockWingKeyDigitBitSet,
                                                                                lineWingKeyDigitBitSet));
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、12個のマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、12個の数字 ({allKeyDigitsText}) は重複せず12個のマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、12個の数字 ({allKeyDigitsText}) は重複せず12個のマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion

        #region EnumerateMatchedPatternsByHouse13

        /// <summary>
        /// キーとなるセルの数が 13 のスー・デ・コックの適用を試みて、成功した適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <param name="block">
        /// 指定されたブロックを示す <see cref="SudokuBoardCellBlock"/> 値です。
        /// </param>
        /// <param name="blockHouseMask">
        /// ブロックに属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="lineHouseMask">
        /// ライン (行または列) に属するセルの位置のビット集合を示す <see cref="UInt128"/> 値です。
        /// </param>
        /// <param name="blockHouseName">
        /// ブロックハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="lineHouseName">
        /// ラインハウスの名称を示す <see cref="string"/> オブジェクトです。
        /// </param>
        /// <param name="keyCellIIndexesBuffer">
        /// セルの位置を示す <see cref="SudokuBoardCellIndex"/> 値を格納する作業用の配列です。配列のサイズは 15 以上でなければなりません。15 はラインハウスとブロックハウスに属するセルの数です。
        /// </param>
        /// <param name="excludedCellNotesBuffer">
        /// 排除可能なセルの数字の候補を示す <see cref="SudokuBoardCellPositionDigit"/> 値を格納する作業用の配列です。配列のサイズは 135 以上でなければなりません。135 はラインハウスとブロックハウスに属するセルの数字の候補の数の最大値です。(15 * 9 == 135)
        /// </param>
        /// <returns>
        /// スー・デ・コックの適用の適用方法の詳細を示す <see cref="SueDeCoqOperation"/> オブジェクトのシーケンスを返します。
        /// </returns>
        /// <remarks>
        /// <para>
        /// 指定されたブロックとそのブロックと交差する指定されたラインに対して、キーとなるセルと数字の数が 13 のスー・デ・コック法の適用を試みます。
        /// </para>
        /// <para>
        /// 以下にメソッド中で使用されている用語の説明を示します。
        /// <list type="bullet">
        /// <item>
        /// <term>ライン</term>
        /// <description>行または列のことです。</description>
        /// </item>
        /// <item>
        /// <term>ブロックウィング</term>
        /// <description>指定されたライン上以外の指定されたブロック上の領域です。</description>
        /// </item>
        /// <item>
        /// <term>ラインウィング</term>
        /// <description>指定されたブロック上以外の指定されたライン上の領域です。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </remarks>
        private static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatternsByHouse13(
            SudokuBoardWorkspace ws,
            SudokuBoardCellBlock block,
            UInt128 blockHouseMask,
            UInt128 lineHouseMask,
            string blockHouseName,
            string lineHouseName,
            Memory<SudokuBoardCellIndex> keyCellIIndexesBuffer,
            Memory<SudokuBoardCellPositionDigit> excludedCellNotesBuffer)
        {
#if DEBUG
            System.Diagnostics.Debug.Assert(keyCellIIndexesBuffer.Length >= 15);
            System.Diagnostics.Debug.Assert(excludedCellNotesBuffer.Length >= 135);
#endif

            var bothHouseMask = blockHouseMask | lineHouseMask;
            var intersectionCellBitMask = blockHouseMask & lineHouseMask;
            var blockWingCellBitMask = blockHouseMask & ~lineHouseMask;
            var lineWingCellBitMask = lineHouseMask & ~blockHouseMask;

            // 数字が排他関係である可能性があるセルを抽出する
            var keyCellIIndexes = ExtractKeyCells(ws, 13, bothHouseMask, keyCellIIndexesBuffer);

            // ハウス内の未確定かつ数字の候補が 13 個以下のセルが 13 個未満の場合、セルの数字が排他関係ではあり得ないので、検索を中断する
            if (keyCellIIndexes.Length < 13)
                yield break;

            for (var keyIndex1 = 0; keyIndex1 < keyCellIIndexes.Length - 12; ++keyIndex1)
            {
                var keyCellBitSet1_1 = keyCellIIndexes.Span[keyIndex1].ToCellIndexBitSet();
                for (var keyIndex2 = keyIndex1 + 1; keyIndex2 < keyCellIIndexes.Length - 11; ++keyIndex2)
                {
                    var keyCellBitSet1_2 = keyCellBitSet1_1 | keyCellIIndexes.Span[keyIndex2].ToCellIndexBitSet();
                    for (var keyIndex3 = keyIndex2 + 1; keyIndex3 < keyCellIIndexes.Length - 10; ++keyIndex3)
                    {
                        var keyCellBitSet1_3 = keyCellBitSet1_2 | keyCellIIndexes.Span[keyIndex3].ToCellIndexBitSet();
                        for (var keyIndex4 = keyIndex3 + 1; keyIndex4 < keyCellIIndexes.Length - 9; ++keyIndex4)
                        {
                            var keyCellBitSet1_4 = keyCellBitSet1_3 | keyCellIIndexes.Span[keyIndex4].ToCellIndexBitSet();
                            for (var keyIndex5 = keyIndex4 + 1; keyIndex5 < keyCellIIndexes.Length - 8; ++keyIndex5)
                            {
                                var keyCellBitSet1_5 = keyCellBitSet1_4 | keyCellIIndexes.Span[keyIndex5].ToCellIndexBitSet();
                                for (var keyIndex6 = keyIndex5 + 1; keyIndex6 < keyCellIIndexes.Length - 7; ++keyIndex6)
                                {
                                    var keyCellBitSet1_6 = keyCellBitSet1_5 | keyCellIIndexes.Span[keyIndex6].ToCellIndexBitSet();
                                    for (var keyIndex7 = keyIndex6 + 1; keyIndex7 < keyCellIIndexes.Length - 6; ++keyIndex7)
                                    {
                                        var keyCellBitSet1_7 = keyCellBitSet1_6 | keyCellIIndexes.Span[keyIndex7].ToCellIndexBitSet();
                                        for (var keyIndex8 = keyIndex7 + 1; keyIndex8 < keyCellIIndexes.Length - 5; ++keyIndex8)
                                        {
                                            var keyCellBitSet1_8 = keyCellBitSet1_7 | keyCellIIndexes.Span[keyIndex8].ToCellIndexBitSet();
                                            for (var keyIndex9 = keyIndex8 + 1; keyIndex9 < keyCellIIndexes.Length - 4; ++keyIndex9)
                                            {
                                                var keyCellBitSet1_9 = keyCellBitSet1_8 | keyCellIIndexes.Span[keyIndex9].ToCellIndexBitSet();
                                                for (var keyIndex10 = keyIndex9 + 1; keyIndex10 < keyCellIIndexes.Length - 3; ++keyIndex10)
                                                {
                                                    var keyCellBitSet1_10 = keyCellBitSet1_9 | keyCellIIndexes.Span[keyIndex10].ToCellIndexBitSet();
                                                    for (var keyIndex11 = keyIndex10 + 1; keyIndex11 < keyCellIIndexes.Length - 2; ++keyIndex11)
                                                    {
                                                        var keyCellBitSet1_11 = keyCellBitSet1_10 | keyCellIIndexes.Span[keyIndex11].ToCellIndexBitSet();
                                                        for (var keyIndex12 = keyIndex11 + 1; keyIndex12 < keyCellIIndexes.Length - 1; ++keyIndex12)
                                                        {
                                                            var keyCellBitSet1_12 = keyCellBitSet1_11 | keyCellIIndexes.Span[keyIndex12].ToCellIndexBitSet();
                                                            for (var keyIndex13 = keyIndex12 + 1; keyIndex13 < keyCellIIndexes.Length; ++keyIndex13)
                                                            {
                                                                // キーとなるすべてのセルの位置の和集合
                                                                var allKeyCellBitSet = keyCellBitSet1_12 | keyCellIIndexes.Span[keyIndex13].ToCellIndexBitSet();

                                                                // ブロックに属するキーセルの位置の集合
                                                                var blockKeyCellBitSet = allKeyCellBitSet & blockHouseMask;
                                                                // ラインに属するキーセルの位置の集合
                                                                var lineKeyCellBitSet = allKeyCellBitSet & lineHouseMask;
                                                                // 交差部に属するキーセルの位置の集合
                                                                var intersectionKeyCellBitSet = allKeyCellBitSet & intersectionCellBitMask;
                                                                // ブロックウィングに属するキーセルの位置の集合
                                                                var blockWingKeyCellBitSet = allKeyCellBitSet & blockWingCellBitMask;
                                                                // ラインウィングに属するキーセルの位置の集合
                                                                var lineWingKeyCellBitSet = allKeyCellBitSet & lineWingCellBitMask;
                                                                // 交差部の各セルの数字の候補の和集合
                                                                var intersectionKeyDigitBitSet = GetUnionDigitBitSet(ws, intersectionKeyCellBitSet);
                                                                // ブロックウィングの各キーセルの数字の候補の和集合
                                                                var blockWingKeyDigitBitSet = GetUnionDigitBitSet(ws, blockWingKeyCellBitSet);
                                                                // ラインウィングの各キーセルの数字の候補の和集合
                                                                var lineWingKeyDigitBitSet = GetUnionDigitBitSet(ws, lineWingKeyCellBitSet);

                                                                // 以下の条件で、スー・デ・コック法が成立する。
                                                                // 1) 交差部、ブロックウィング、ラインウィングの何れにも一つ以上のキーセルが存在し、かつ
                                                                // 2) 交差部上の任意のキーセル C、ブロックウィング上の任意のキーセルCb、ラインウィング上の任意のキーセル Cr において、全ての C, Cb, Cr の組み合わせにおいて C, Cb, Cr の全てに含まれる数字の候補が存在せず、かつ
                                                                // 3) 以下の数の合計が 13 に等しい場合。
                                                                //   a) 交差部の各キーセルの数字の候補の和集合の要素の数
                                                                //   b) ブロックウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                                //   b) ラインウィングの各キーセルの数字の候補の和集合から交差部の各キーセルの数字の候補の和集合を除いた集合の要素の数
                                                                // 参考文献: https://www20.big.or.jp/~morm-e/puzzle/techniques/number_place/sdc_generalization/#same_extra_candidates
                                                                if (intersectionKeyCellBitSet != 0
                                                                    && blockWingKeyCellBitSet != 0
                                                                    && lineWingKeyCellBitSet != 0
                                                                    && (intersectionKeyDigitBitSet & blockWingKeyDigitBitSet & lineWingKeyDigitBitSet) == SudokuBoardCellDigitBitSet.None
                                                                    && intersectionKeyDigitBitSet.GetPopCount() + (blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() + (lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).GetPopCount() == 13)
                                                                {
                                                                    // この時点でスー・デ・コック法の条件が成立している。

                                                                    // ブロック内で排除可能な数字の候補とそのセル位置を求める
                                                                    var excludedCellNotesInBlock =
                                                                        SearchCellNotes(
                                                                            ws,
                                                                            blockHouseMask & ~(intersectionKeyCellBitSet | blockWingKeyCellBitSet),
                                                                            blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet),
                                                                            excludedCellNotesBuffer);

                                                                    // ライン内で排除可能な数字の候補とそのセル位置を求める
                                                                    var excludedCellNotesInLine =
                                                                        SearchCellNotes(
                                                                            ws,
                                                                            lineHouseMask & ~(intersectionKeyCellBitSet | lineWingKeyCellBitSet),
                                                                            lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet),
                                                                            excludedCellNotesBuffer[excludedCellNotesInBlock.Length..]);

                                                                    // 排除可能な数字の候補の存在を確認する
                                                                    if (excludedCellNotesInBlock.Length + excludedCellNotesInLine.Length > 0)
                                                                    {
                                                                        // ブロックあるいはラインで排除可能な数字の候補が存在する場合
                                                                        // => Su de Coq 法を適用する。

                                                                        var excludedCellNotes =
                                                                            excludedCellNotesInBlock.ToArray()
                                                                            .Concat(excludedCellNotesInLine.ToArray());

                                                                        yield return
                                                                            new SueDeCoqOperation(
                                                                                excludedCellNotes,
                                                                                intersectionKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedBlinkingType2AndType3)
                                                                                    .Concat(blockWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                                                                                    .Concat(lineWingKeyCellBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                                                                                    .Concat((bothHouseMask & ~allKeyCellBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                                                                                ws.EnumerateAsCellNoteEffects(blockKeyCellBitSet, blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType2)
                                                                                    .Concat(ws.EnumerateAsCellNoteEffects(lineKeyCellBitSet, lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType3))
                                                                                    .Concat(ws.EnumerateAsCellNoteEffects(allKeyCellBitSet, ~blockWingKeyDigitBitSet & ~lineWingKeyDigitBitSet | intersectionKeyDigitBitSet, SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                                                                                GetDescriptionBuilder(
                                                                                    blockHouseName,
                                                                                    lineHouseName,
                                                                                    allKeyCellBitSet,
                                                                                    blockKeyCellBitSet,
                                                                                    lineKeyCellBitSet,
                                                                                    intersectionKeyCellBitSet,
                                                                                    blockWingKeyCellBitSet,
                                                                                    lineWingKeyCellBitSet,
                                                                                    intersectionKeyDigitBitSet,
                                                                                    blockWingKeyDigitBitSet,
                                                                                    lineWingKeyDigitBitSet));
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static Func<string> GetDescriptionBuilder(
                string blockHouseName,
                string lineHouseName,
                UInt128 allKeyCellBitSet,
                UInt128 blockKeyCellBitSet,
                UInt128 lineKeyCellBitSet,
                UInt128 intersectionKeyCellBitSet,
                UInt128 blockWingKeyCellBitSet,
                UInt128 lineWingKeyCellBitSet,
                SudokuBoardCellDigitBitSet intersectionKeyDigitBitSet,
                SudokuBoardCellDigitBitSet blockWingKeyDigitBitSet,
                SudokuBoardCellDigitBitSet lineWingKeyDigitBitSet)
            {
                return
                    () =>
                    {
                        var keyCellPositionsText =
                            string.Join(
                                ", ",
                                allKeyCellBitSet
                                .EnumerateAsCellPositionTexts());
                        var blockKeyCellPositionsText = string.Join(", ", blockKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineKeyCellPositionsText = string.Join(", ", lineKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var intersectionKeyCellPositionsText = string.Join(", ", intersectionKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockWingKeyCellPositionsText = string.Join(", ", blockWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var lineWingKeyCellPositionsText = string.Join(", ", lineWingKeyCellBitSet.EnumerateAsCellPositionTexts());
                        var blockOnlyKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~lineWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var lineOnlyKeyDigitsText = string.Join(", ", (lineWingKeyDigitBitSet | (intersectionKeyDigitBitSet & ~blockWingKeyDigitBitSet)).EnumerateAsCellDigitTexts());
                        var intersectionKeyDigitsText = string.Join(", ", intersectionKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var blockWingKeyDigitsText = string.Join(", ", blockWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var lineWingKeyDigitsText = string.Join(", ", lineWingKeyDigitBitSet.EnumerateAsCellDigitTexts());
                        var bothWingKeyDigitsText = string.Join(", ", (blockWingKeyDigitBitSet & lineWingKeyDigitBitSet).EnumerateAsCellDigitTexts());
                        var allKeyDigitsText =
                            string.Join(
                                ", ",
                                intersectionKeyDigitBitSet.EnumerateAsCellDigits()
                                .Concat((blockWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .Concat((lineWingKeyDigitBitSet & ~intersectionKeyDigitBitSet).EnumerateAsCellDigits())
                                .OrderBy(digit => digit)
                                .Select(digit => digit.ToCellDigitText()));
                        return
                            $"{blockHouseName}と{lineHouseName}において、13個のマス ({keyCellPositionsText}) に注目します。\n" +
                            $"このうち、交差部 ({blockHouseName}と{lineHouseName}が重なっている部分) のマス ({intersectionKeyCellPositionsText}) の候補の数字は {intersectionKeyDigitsText} で、" +
                            $"ブロックウィング ({blockHouseName}のうち{lineHouseName}ではない部分) のマス ({blockWingKeyCellPositionsText}) の候補の数字は {blockWingKeyDigitsText}、" +
                            $"ラインウィング ({lineHouseName}のうち{blockHouseName}のマス ({lineWingKeyCellPositionsText}) の候補の数字は {lineWingKeyDigitsText} です。\n" +
                            $"{(
                                bothWingKeyDigitsText.Length > 0
                                ? $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字 {bothWingKeyDigitsText} が存在しますが、これらの数字は交差部のマス {intersectionKeyCellPositionsText} の数字の候補には存在せず、数字 {bothWingKeyDigitsText} がどこに入るかはブロックウィングのマスとライトウィングのマスの間で互いに干渉することはないので便宜上は別々の数字として扱うことが出来、13個の数字 ({allKeyDigitsText}) は重複せず13個のマス ({keyCellPositionsText}) の何れかにしか入り得ないと言えます。\n"
                                : $"ブロックウィングのマス {blockWingKeyCellPositionsText} とラインウィングのマス {lineWingKeyCellPositionsText} の数字の候補には共通の数字が存在しないため、13個の数字 ({allKeyDigitsText}) は重複せず13個のマス ({keyCellPositionsText}) の何れかにしか入り得ません。\n"
                            )}" +
                            $"したがって、" +
                            $"ラインウィング内のマス {lineWingKeyCellPositionsText} にしか出現しない数字の候補を除いた数字 ({blockOnlyKeyDigitsText}) を {blockKeyCellPositionsText} を除くブロック内のマスの数字の候補から排除し、" +
                            $"ブロックウィング内のマス {blockWingKeyCellPositionsText} のマスにしか出現しない数字の候補を除いた数字 ({lineOnlyKeyDigitsText}) をライン内の {lineKeyCellPositionsText} 以外のマスの数字の候補から排除します。";
                    };
            }
        }

        #endregion
    }
}
