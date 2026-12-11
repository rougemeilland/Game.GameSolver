using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.HardClass
{
    /// <summary>
    /// BUG+1のオペレーションのクラスです。
    /// </summary>
    internal sealed class BivalueUniversalGravePlusOne
        : SudokuBoardRemoveCellNoteOperation
    {
        private BivalueUniversalGravePlusOne(
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  "BUG+1 (Bivalue Universal Grave + 1)",
                  SudokuBoardDifficultyLevel.Hard,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なBUG+1の適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// BUG+1の適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// BUG+1が適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある盤面上で、以下の条件が成立する状況が存在するとする。
            // 1) 盤面に唯一解の存在が保証されており、かつ
            // 2) あるセル P のある数字の候補 D を除いて、以下の条件が成立する。
            //   a) 全ての未確定セルの数字の候補の数が  2 であり、かつ
            //   b) 全てのハウスの全ての数字の候補において、あるハウス内にある数字の候補が出現するセルの数が 0 個または 2 個である。
            // このような状況において、P に D が入らないと仮定すると BUG パターンが成立してしまい複数解が存在することになるので、P には必ず D が入る。
            // したがって、P から D 以外の数字の候補を排除できる。
            // ※ BUG パターンの詳細については以下の URL を参照。
            //    https://github.com/rougemeilland/Game.GameSolver/blob/main/Docs/About-Bivalue-Universal-Grave.md

            // BUG+1 のパターンを探す。
            var (foundBivalueUniversalGravePlusOneForm, additionalDigitCellIndex, additionalDigit, excludableDigitBitSet) = FindBivalueUniversalGravePlusOneForm(ws);
            if (foundBivalueUniversalGravePlusOneForm)

            {
                yield return
                    GetOperationObject(additionalDigitCellIndex, additionalDigit, excludableDigitBitSet);
            }

            static (
                bool foundBivalueUniversalGravePlusOneForm,
                SudokuBoardCellIndex additionalDigitCellIndex,
                SudokuBoardCellDigit additionalDigit,
                SudokuBoardCellDigitBitSet excludableDigitBitSet)
                FindBivalueUniversalGravePlusOneForm(SudokuBoardWorkspace ws)
            {
                // 数字の候補の数が 3 であるセルを探す。
                var additionalDigitCellIndex = SudokuBoardCellIndex.Undefined;
                var additionalDigitBitSet = SudokuBoardCellDigitBitSet.None;
                for (var scanningCellIndexBitSet = SudokuBoardCellGeometry.AllCellIndexBitSet & ~ws.DeterminedCellBitSet; scanningCellIndexBitSet != 0;)
                {
                    var cellIndex = scanningCellIndexBitSet.GetOneCellIndex();
                    var cellNoteDigitBitSet = ws.GetCellNoteDigitBitSet(cellIndex);
                    if (cellNoteDigitBitSet.GetPopCount() == 2)
                    {
                        // 何もしない。
                    }
                    else if (cellNoteDigitBitSet.GetPopCount() == 3)
                    {
                        // 数字の候補の数が 3 のセルが存在する。

                        if (additionalDigitCellIndex != SudokuBoardCellIndex.Undefined)
                        {
                            // 数字の候補の数が 3 のセルが他にも存在している。

                            // BUG+1 パターンは成立しないので検索を中断する。
                            return (false, default, default, default);
                        }

                        // 数字の候補の数が 3 のセルをマークする。
                        additionalDigitCellIndex = cellIndex;
                        additionalDigitBitSet = cellNoteDigitBitSet;
                    }
                    else
                    {
                        // 追加の数字の候補の数が 2 でも 3 でもないセルが存在する。

                        // BUG+1 パターンは成立しないので検索を中断する。
                        return (false, default, default, default);
                    }

                    scanningCellIndexBitSet &= ~cellIndex.ToCellIndexBitSet();
                }

                if (additionalDigitCellIndex == SudokuBoardCellIndex.Undefined)
                {
                    // 3 個の数字の候補を持つセルが存在しない。

                    // BUG+1 パターンは成立しないので検索を中断する。
                    return (false, default, default, default);
                }

                // 数字の候補の数が 3 のセルが一つだけ存在し、その他のセルの数字の候補の数は 2 である。
#if DEBUG
                System.Diagnostics.Debug.Assert(additionalDigitBitSet.GetPopCount() == 3);
                System.Diagnostics.Debug.Assert(ws.GetCellNoteDigitBitSet(additionalDigitCellIndex) == additionalDigitBitSet);
#endif

                var (additionalDigitCellColumn, additionalDigitCellRow, additionalDigitCellBlock) = SudokuBoardCellGeometry.GetColumnRowBlock(additionalDigitCellIndex);
                var additionalDigitCellRowHouseBitMask = SudokuBoardCellGeometry.GetRowCellIndexBitSet(additionalDigitCellRow);
                var additionalDigitCellColumnHouseBitMask = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(additionalDigitCellColumn);
                var additionalDigitCellBlockHouseBitMask = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(additionalDigitCellBlock);
                var (foundAdditionalDigit, additionalDigit) =
                    FindAdditionalDigit(
                        ws,
                        additionalDigitBitSet,
                        additionalDigitCellRowHouseBitMask,
                        additionalDigitCellColumnHouseBitMask,
                        additionalDigitCellBlockHouseBitMask);
                if (!foundAdditionalDigit)
                {
                    // 追加数字が見つからない。

                    // BUG+1 パターンは成立しないので検索を中断する。
                    return (false, default, default, default);
                }

                // ハウス毎の各数字の候補の数が 2 であることを確認する。
                for (var digit = SudokuBoardCellDigit.MinValue; digit <= SudokuBoardCellDigit.MaxValue; ++digit)
                {
                    var digitBitMask = digit.ToCellDigitBitSet();
                    var cellIndexBitSetByDigit = ws.GetUndeterminedCellIndexBitSet(digit);

                    // 行ハウス
                    for (var row = SudokuBoardCellRow.MinValue; row <= SudokuBoardCellRow.MaxValue; ++row)
                    {
                        if ((row != additionalDigitCellRow || (digitBitMask & additionalDigitBitSet) == SudokuBoardCellDigitBitSet.None)
                            && (cellIndexBitSetByDigit & SudokuBoardCellGeometry.GetRowCellIndexBitSet(row)).GetPopCount() is not 0 and not 2)
                        {
                            // 行ハウスのうち数字の候補に digit が存在するセルの数が 0 でも 2 でもない。
                            // ※ 追加数字があるセルの行でありかつ追加数字があるセルの数字の候補の数字であるケースは既に別の方法でチェック済みであるので除外する。

                            // BUG+1 パターンは成立しないので検索を中断する。
                            return (false, default, default, default);
                        }
                    }

                    // 列ハウス
                    for (var column = SudokuBoardCellColumn.MinValue; column <= SudokuBoardCellColumn.MaxValue; ++column)
                    {
                        if ((column != additionalDigitCellColumn || (digitBitMask & additionalDigitBitSet) == SudokuBoardCellDigitBitSet.None)
                            && (cellIndexBitSetByDigit & SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column)).GetPopCount() is not 0 and not 2)
                        {
                            // 列ハウスのうち数字の候補に digit が存在するセルの数が 0 でも 2 でもない。
                            // ※ 追加数字があるセルの列でありかつ追加数字があるセルの数字の候補の数字であるケースは既に別の方法でチェック済みであるので除外する。

                            // BUG+1 パターンは成立しないので検索を中断する。
                            return (false, default, default, default);
                        }
                    }

                    // ブロックハウス
                    for (var block = SudokuBoardCellBlock.MinValue; block <= SudokuBoardCellBlock.MaxValue; ++block)
                    {
                        if ((block != additionalDigitCellBlock || (digitBitMask & additionalDigitBitSet) == SudokuBoardCellDigitBitSet.None)
                            && (cellIndexBitSetByDigit & SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block)).GetPopCount() is not 0 and not 2)
                        {
                            // ブロックハウスのうち数字の候補に digit が存在するセルの数が 0 でも 2 でもない。
                            // ※ 追加数字があるセルのブロックでありかつ追加数字があるセルの数字の候補の数字であるケースは既に別の方法でチェック済みであるので除外する。

                            // BUG+1 パターンは成立しないので検索を中断する。
                            return (false, default, default, default);
                        }
                    }
                }

                return (true, additionalDigitCellIndex, additionalDigit, additionalDigitBitSet & ~additionalDigit.ToCellDigitBitSet());

                static (bool foundAdditionalDigit, SudokuBoardCellDigit additionalDigit) FindAdditionalDigit(
                    SudokuBoardWorkspace ws,
                    SudokuBoardCellDigitBitSet cellNoteDigitBitSet,
                    UInt128 additionalDigitCellRowHouseBitMask,
                    UInt128 additionalDigitCellColumnHouseBitMask,
                    UInt128 additionalDigitCellBlockHouseBitMask)
                {
#if DEBUG
                    System.Diagnostics.Debug.Assert(cellNoteDigitBitSet.GetPopCount() == 3);
#endif
                    // 全てのハウスにおいて数字の候補にある数字が存在するセルの個数が 2 であれば、その数字は追加数字ではない。
                    // 全てのハウスにおいて数字の候補にある数字が存在するセルの個数が 1 または 3 であれば、その数字は追加数字である。
                    // 上記以外は BUG+1 パターンが不成立である。
                    // ※追加数字は一つだけである。

                    var (cellNoteDigit1, cellNoteDigit2, cellNoteDigit3) = cellNoteDigitBitSet.SplitAsTripleCellDigits();
                    var cellIndexBitSetByDigit1 = ws.GetUndeterminedCellIndexBitSet(cellNoteDigit1);
                    var cellIndexBitSetByDigit2 = ws.GetUndeterminedCellIndexBitSet(cellNoteDigit2);
                    var cellIndexBitSetByDigit3 = ws.GetUndeterminedCellIndexBitSet(cellNoteDigit3);
                    if ((cellIndexBitSetByDigit1 & additionalDigitCellRowHouseBitMask).GetPopCount() is 1 or 3
                        && (cellIndexBitSetByDigit1 & additionalDigitCellColumnHouseBitMask).GetPopCount() is 1 or 3
                        && (cellIndexBitSetByDigit1 & additionalDigitCellBlockHouseBitMask).GetPopCount() is 1 or 3)
                    {
                        return
                            (cellIndexBitSetByDigit2 & additionalDigitCellRowHouseBitMask).GetPopCount() == 2
                                && (cellIndexBitSetByDigit2 & additionalDigitCellColumnHouseBitMask).GetPopCount() == 2
                                && (cellIndexBitSetByDigit2 & additionalDigitCellBlockHouseBitMask).GetPopCount() == 2
                                && (cellIndexBitSetByDigit3 & additionalDigitCellRowHouseBitMask).GetPopCount() == 2
                                && (cellIndexBitSetByDigit3 & additionalDigitCellColumnHouseBitMask).GetPopCount() == 2
                                && (cellIndexBitSetByDigit3 & additionalDigitCellBlockHouseBitMask).GetPopCount() == 2
                            ? (true, cellNoteDigit1)
                            : (false, SudokuBoardCellDigit.MinValue);
                    }
                    else if ((cellIndexBitSetByDigit1 & additionalDigitCellRowHouseBitMask).GetPopCount() == 2
                        && (cellIndexBitSetByDigit1 & additionalDigitCellColumnHouseBitMask).GetPopCount() == 2
                        && (cellIndexBitSetByDigit1 & additionalDigitCellBlockHouseBitMask).GetPopCount() == 2)
                    {
                        if ((cellIndexBitSetByDigit2 & additionalDigitCellRowHouseBitMask).GetPopCount() is 1 or 3
                            && (cellIndexBitSetByDigit2 & additionalDigitCellColumnHouseBitMask).GetPopCount() is 1 or 3
                            && (cellIndexBitSetByDigit2 & additionalDigitCellBlockHouseBitMask).GetPopCount() is 1 or 3)
                        {
                            return
                                (cellIndexBitSetByDigit3 & additionalDigitCellRowHouseBitMask).GetPopCount() == 2
                                    && (cellIndexBitSetByDigit3 & additionalDigitCellColumnHouseBitMask).GetPopCount() == 2
                                    && (cellIndexBitSetByDigit3 & additionalDigitCellBlockHouseBitMask).GetPopCount() == 2
                                ? (true, cellNoteDigit2)
                                : (false, SudokuBoardCellDigit.MinValue);
                        }
                        else if ((cellIndexBitSetByDigit2 & additionalDigitCellRowHouseBitMask).GetPopCount() == 2
                            && (cellIndexBitSetByDigit2 & additionalDigitCellColumnHouseBitMask).GetPopCount() == 2
                            && (cellIndexBitSetByDigit2 & additionalDigitCellBlockHouseBitMask).GetPopCount() == 2)
                        {
                            return
                                (cellIndexBitSetByDigit3 & additionalDigitCellRowHouseBitMask).GetPopCount() is 1 or 3
                                    && (cellIndexBitSetByDigit3 & additionalDigitCellColumnHouseBitMask).GetPopCount() is 1 or 3
                                    && (cellIndexBitSetByDigit3 & additionalDigitCellBlockHouseBitMask).GetPopCount() is 1 or 3
                                    ? (true, cellNoteDigit3)
                                    : (false, SudokuBoardCellDigit.MinValue);
                        }
                        else
                        {
                            return (false, default);
                        }
                    }
                    else
                    {
                        return (false, default);
                    }
                }
            }

            static SudokuBoardOperation GetOperationObject(
                SudokuBoardCellIndex additionalDigitCellIndex,
                SudokuBoardCellDigit additionalDigit,
                SudokuBoardCellDigitBitSet excludableCellNoteDigitBitSet)
            {
                return
                    new BivalueUniversalGravePlusOne(
                        excludableCellNoteDigitBitSet.EnumerateAsCellNotes(additionalDigitCellIndex),
                        Enumerable.Empty<(SudokuBoardCellIndex, SudokuBoardCellBackgroundEffect)>()
                            .Append((additionalDigitCellIndex, SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)),
                        Enumerable.Empty<(SudokuBoardCellPositionDigit, SudokuBoardCellNoteEffect)>()
                            .Append((new SudokuBoardCellPositionDigit(additionalDigitCellIndex, additionalDigit), SudokuBoardCellNoteEffect.PositivelyHilightedType1)),
                        GetDescriptionBuilder(
                            additionalDigitCellIndex,
                            additionalDigit));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellIndex additionalDigitCellIndex,
                    SudokuBoardCellDigit additionalDigit)
                {
                    return
                        () =>
                        {
                            var additionalDigitCellPositionText = additionalDigitCellIndex.ToFriendlyString();
                            var additionalDigitText = additionalDigit.ToCellDigitText();
                            return
                                $"これは、解が一つしかない数独の盤面でのみ利用できる手法です。\n" +
                                $"\n" +
                                $"{additionalDigitCellPositionText}のマスの数字の候補 {additionalDigitText} を除いて以下の条件が成立しているので、BUG+1が成立しています。\n" +
                                $"1) 全ての未確定のマスの数字の候補の数が 2 個であり、かつ\n" +
                                $"2) 全てのハウス (行/列/ブロック) において、各ハウスの数字の候補の出現回数はどの数字についても 2 回または 0 回である。\n" +
                                $"\n" +
                                $"ここで、「{additionalDigitCellPositionText}のマスの数字が {additionalDigitText} ではない」という仮定をしてみます。\n" +
                                $"すると、盤面全体が「BUG (Bivalue Universal Grave)」と呼ばれる配置となり、確実に複数の解が存在します。\n" +
                                $"解が一つしかない数独の盤面ではこの状況はあってはならないので、" +
                                $"「{additionalDigitCellPositionText}のマスの数字が {additionalDigitText} ではない」という仮定が誤っていることになります。\n" +
                                $"\n" +
                                $"したがって、{additionalDigitCellPositionText}のマスには {additionalDigitText} が入るので、" +
                                $"{additionalDigitCellPositionText}のマスの数字の候補から {additionalDigitText} 以外の数字を排除します。";
                        };
                }
            }
        }
    }
}
