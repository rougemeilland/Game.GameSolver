//#define TRACE_COLORING
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// シンプルカラーリングのオペレーションのクラスです。
    /// </summary>
    internal sealed class ColoringOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private const int _MAX_CHAIN_COUNT = 42; // = ⌈ 81 (全てのセルの数) / 2 (一つのチェーンに含まれるセル数の最小値) ⌉
        private const string COLOR_NAME_A = "茶色";
        private const string COLOR_NAME_B = "オレンジ色";
        private const string COLOR_NAME_C = "紫色";
        private const string COLOR_NAME_D = "黄色";

        private enum ColoringColorType
        {
            None = 0,
            ColorA,
            ColorB,
        }

        /// <summary>
        /// カラーリングによって数字の候補を排除する方法を示す列挙体です。
        /// </summary>
        private enum ColoringActionType
        {
            /// <summary>
            /// なし
            /// </summary>
            None = 0,

            /// <summary>
            /// カラーの罠 (Color Trap)
            /// </summary>
            /// <remarks>
            /// 数字の候補 D について共役関係にある二色で塗り分けられている盤面について、以下の条件が成立しているセル P の数字の候補から D を排除します。
            /// <list type="number">
            /// <item>P がどの色にも塗られておらず、かつ</item>
            /// <item>P が色Aの何れかのセルと同じハウスに存在し、かつ</item>
            /// <item>P が色Bの何れかのセルと同じハウスに存在する場合。</item>
            /// </list>
            /// その根拠は、「色Aの全てのセルに D が入る」と「色Bの全てのセルに D が入る」のどちらかが必ず成立するので、どちらが成立しても上記の条件を満たす P には D は入り得ないからです。
            /// </remarks>
            ColorTrap,

            /// <summary>
            /// カラーの矛盾 (Color Wrap)
            /// </summary>
            /// <remarks>
            /// 数字の候補 D について共役関係にある二色で塗り分けられている盤面について、同色に塗られている二つのセルが同一ハウスに存在する組み合わせが存在する場合はその色に塗られている全てのセルの数字の候補から D を排除します。
            /// </remarks>
            ColorWrap,

            /// <summary>
            /// カラー・ウィング (Color Wing)
            /// </summary>
            /// <remarks>
            /// <para>
            /// 数字の候補 D について共役関係にある二色で塗り分けられたセルの集合が二組ある盤面について、その集合を C1, C2 とし、C1 の色を色A/色B、C2 の色を色C/色Dとします。
            /// </para>
            /// <para>
            /// 同じハウスに色Aのセルと色Cのセルが存在する組み合わせが存在する場合、色Aと色Cは同時に D は入り得ないので、色Bと色Dのどちらかには必ず D が入ります。
            /// </para>
            /// <para>
            /// 色Bのセルと色Dのセルの両方から見える塗られていないセルが存在する場合そのセルには D は入り得ないので、色Bおよび色Dとハウスを共有する塗られていないセルの数字の候補から D を排除します。
            /// </para>
            /// </remarks>
            ColorWing,

            /// <summary>
            /// カラーによる矛盾 (Color Contradiction)
            /// </summary>
            /// <remarks>
            /// <para>
            /// 数字の候補 D について共役関係にある二色で塗り分けられたセルの集合が二組ある盤面について、その集合を C1, C2 とし、C1 の色を色A/色B、C2 の色を色C/色Dとします。
            /// </para>
            /// <para>
            /// ある色Cのセルから色Aのセルと色Bのセルが両方とも見える組み合わせが存在する場合、色Aと色Bのどちらかには必ず D が入るので、色Cのセルには D は入り得ません。
            /// </para>
            /// <para>
            /// したがって、色Cに塗られたすべてのセルの数字の候補から D を排除します。
            /// </para>
            /// </remarks>
            ColorContradiction,
        }

        private ColoringOperation(
            ColoringActionType coloringAction,
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                  coloringAction switch
                  {
                      ColoringActionType.ColorTrap => "カラーの罠 (Color Trap)",
                      ColoringActionType.ColorWrap => "カラーの矛盾 (Color Wrap)",
                      ColoringActionType.ColorWing => "カラー・ウィング (Color Wing)",
                      ColoringActionType.ColorContradiction => "カラーによる矛盾 (Color Contradiction)",
                      _ => throw new ApplicationException(),
                  },
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なシンプルカラーリングの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// シンプルカラーリングの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// シンプルカラーリングが適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // まず、数字 D を候補に持つ全てのセルについて、強リンク (あるハウス内に数字の候補に数字 D が存在するセルが二つしか存在しない状態) で結ばれた二つのセル (Pa1, Pb1) が存在するとする。
            // そして、Pa1 を色Aで塗り、Pb1 を色Bで塗る。
            // 次に、Pb1 と強リンクで結ばれたセル Pa2 を探し、Pa2 を色Aで塗る。
            // 更に、Pa2 と強リンクで結ばれたセル Pb2 を探し、Pb2 を色Bで塗る。
            // 以降も同様に強リンクで結ばれたセルのチェーンを交互に色Aと色Bで塗り分ける。
            // このようにして塗り分けられた結果、「色Aで塗られた全てのセルに D が入る」と「色Bで塗られた全てのセルに D が入る」のどちらかだけが成立する。
            // この性質を利用して、以下の何れかの条件を満たすセルの数字の候補から D を排除できる。
            // a) カラーの罠
            //   1) どの色にも塗られていないあるセル Pe に対して、
            //   2) 何れかのハウスに Pe と色Aで塗られた何れかのセルが存在し、かつ
            //   3) 何れかのハウスに Pe と色Bで塗られた何れかのセルが存在する場合。
            //   => 色Aで塗られたセルと色Bで塗られたセルの何れかには必ず D が入るので、上記の条件を満たすセル Pe には D は入り得ない。
            // b) カラーの矛盾
            //   同色に染められた複数のセルが同一ハウスに存在する場合、その色に染められたセルには D は入り得ない。
            //   ※ その色に染められた全てのセルに D が入ると同一ハウス内の複数のセルに D が入ることになってしまうため。

            var colorChains = ArrayPool<(UInt128 paintedCellIndexBitSetA, UInt128 paintedCellIndexBitSetB)>.Shared.Rent(_MAX_CHAIN_COUNT);
            var lengthOfcolorChains = 0;
            try
            {
                for (var digit = SudokuBoardCellDigit.MinValue; digit <= SudokuBoardCellDigit.MaxValue; ++digit)
                {
                    var sourceCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(digit);

                    lengthOfcolorChains = 0;
                    var paintedCcorrectly = true;
                    {
                        var unpaintedCellIndexBitSet = sourceCellIndexBitSet;
                        var chainedCellIndexBitSet = UInt128.Zero;
                        while (true)
                        {
                            var (action, paintedCellIndexBitSetA, paintedCellIndexBitSetB, excludableCellIndexBitSet) =
                                FindPaintedCellsChain(
                                    sourceCellIndexBitSet,
                                    chainedCellIndexBitSet);
#if DEBUG
                            ValidateColoring(sourceCellIndexBitSet, paintedCellIndexBitSetA, paintedCellIndexBitSetB);
#endif
                            var paintedCellIndexBitSet = paintedCellIndexBitSetA | paintedCellIndexBitSetB;
                            unpaintedCellIndexBitSet &= ~paintedCellIndexBitSet;
                            if (paintedCellIndexBitSet.IsEmpty())
                                break;

                            if (action == ColoringActionType.ColorTrap)
                            {
                                paintedCcorrectly = false;
                                yield return
                                    GetOperationObjectForColorTrap(
                                        digit,
                                        paintedCellIndexBitSetA,
                                        paintedCellIndexBitSetB,
                                        excludableCellIndexBitSet);
                            }

                            if (action == ColoringActionType.ColorWrap)
                            {
                                paintedCcorrectly = false;
                                yield return
                                    GetOperationObjectForColorWrap(
                                        digit,
                                        paintedCellIndexBitSetA,
                                        paintedCellIndexBitSetB);
                            }

                            colorChains[lengthOfcolorChains++] = (paintedCellIndexBitSetA, paintedCellIndexBitSetB);
                            chainedCellIndexBitSet |= paintedCellIndexBitSetA | paintedCellIndexBitSetB;
                        }
                    }

                    if (paintedCcorrectly && lengthOfcolorChains >= 2)
                    {
                        // 全てのチェーンにおいて問題は検出されず、かつ塗ることが出来たチェーンの数が 2 以上である

                        for (var chainIndex1 = 0; chainIndex1 < lengthOfcolorChains; ++chainIndex1)
                        {
                            var (paintedCellIndexBitSet1A, paintedCellIndexBitSet1B) = colorChains[chainIndex1];
                            var visibleCellsUnionBitMask1A = paintedCellIndexBitSet1A.ToVisibleCellsUnionBitMask() & ~paintedCellIndexBitSet1A;
                            var visibleCellsUnionBitMask1B = paintedCellIndexBitSet1B.ToVisibleCellsUnionBitMask() & ~paintedCellIndexBitSet1B;
                            for (var chainIndex2 = 0; chainIndex2 < lengthOfcolorChains; ++chainIndex2)
                            {
                                if (chainIndex1 != chainIndex2)
                                {
                                    var (paintedCellIndexBitSet2A, paintedCellIndexBitSet2B) = colorChains[chainIndex2];
                                    var visibleCellsUnionBitMask2A = paintedCellIndexBitSet2A.ToVisibleCellsUnionBitMask() & ~paintedCellIndexBitSet2A;
                                    var visibleCellsUnionBitMask2B = paintedCellIndexBitSet2B.ToVisibleCellsUnionBitMask() & ~paintedCellIndexBitSet2B;

                                    {
                                        // カラー・ウィングの検出を試みる。

                                        if ((visibleCellsUnionBitMask1A & paintedCellIndexBitSet2A).IsAny())
                                        {
                                            // 色1Aのセルと色2Aのセルが同じハウスに存在する組み合わせが存在する。
                                            // => 色1Bと色2Bの両方から見える色1A/1B/2A/2B以外のセルが排除対象となる。

                                            var excludableCellRegionBitMask =
                                                visibleCellsUnionBitMask1B
                                                & visibleCellsUnionBitMask2B
                                                & ~paintedCellIndexBitSet1A
                                                & ~paintedCellIndexBitSet2A;
                                            var excludableCellIndexBitSet = sourceCellIndexBitSet & excludableCellRegionBitMask;
                                            if (excludableCellIndexBitSet.IsAny())
                                            {
                                                // 排除対象の数字の候補が存在する。

                                                yield return
                                                    GetOperationObjectForColorWing(
                                                        digit,
                                                        paintedCellIndexBitSet1A,
                                                        paintedCellIndexBitSet1B,
                                                        paintedCellIndexBitSet2A,
                                                        paintedCellIndexBitSet2B,
                                                        excludableCellRegionBitMask,
                                                        excludableCellIndexBitSet);
                                            }
                                        }

                                        if ((visibleCellsUnionBitMask1A & paintedCellIndexBitSet2B).IsAny())
                                        {
                                            // 色1Aのセルと色2Bのセルが同じハウスに存在する組み合わせが存在する。
                                            // => 色1Bと色2Aの両方から見える色1A/1B/2A/2B以外のセルが排除対象となる。

                                            var excludableCellRegionBitMask =
                                                visibleCellsUnionBitMask1B
                                                & visibleCellsUnionBitMask2A
                                                & ~paintedCellIndexBitSet1A
                                                & ~paintedCellIndexBitSet2B;
                                            var excludableCellIndexBitSet = sourceCellIndexBitSet & excludableCellRegionBitMask;
                                            if (excludableCellIndexBitSet.IsAny())
                                            {
                                                // 排除対象の数字の候補が存在する。

                                                yield return
                                                    GetOperationObjectForColorWing(
                                                        digit,
                                                        paintedCellIndexBitSet1A,
                                                        paintedCellIndexBitSet1B,
                                                        paintedCellIndexBitSet2B,
                                                        paintedCellIndexBitSet2A,
                                                        excludableCellRegionBitMask,
                                                        excludableCellIndexBitSet);
                                            }
                                        }

                                        if ((visibleCellsUnionBitMask1B & paintedCellIndexBitSet2A).IsAny())
                                        {
                                            // 色1Bのセルと色2Aのセルが同じハウスに存在する組み合わせが存在する。
                                            // => 色1Aと色2Bの両方から見える色1A/1B/2A/2B以外のセルが排除対象となる。

                                            var excludableCellRegionBitMask =
                                                visibleCellsUnionBitMask1A
                                                & visibleCellsUnionBitMask2B
                                                & ~paintedCellIndexBitSet1B
                                                & ~paintedCellIndexBitSet2A;
                                            var excludableCellIndexBitSet = sourceCellIndexBitSet & excludableCellRegionBitMask;
                                            if (excludableCellIndexBitSet.IsAny())
                                            {
                                                // 排除対象の数字の候補が存在する。

                                                yield return
                                                    GetOperationObjectForColorWing(
                                                        digit,
                                                        paintedCellIndexBitSet1B,
                                                        paintedCellIndexBitSet1A,
                                                        paintedCellIndexBitSet2A,
                                                        paintedCellIndexBitSet2B,
                                                        excludableCellRegionBitMask,
                                                        excludableCellIndexBitSet);
                                            }
                                        }

                                        if ((visibleCellsUnionBitMask1B & paintedCellIndexBitSet2B).IsAny())
                                        {
                                            // 色1Bのセルと色2Bのセルが同じハウスに存在する組み合わせが存在する。
                                            // => 色1Aと色2Aの両方から見える色1A/1B/2A/2B以外のセルが排除対象となる。

                                            var excludableCellRegionBitMask =
                                                visibleCellsUnionBitMask1A
                                                & visibleCellsUnionBitMask2A
                                                & ~paintedCellIndexBitSet1B
                                                & ~paintedCellIndexBitSet2B;
                                            var excludableCellIndexBitSet = sourceCellIndexBitSet & excludableCellRegionBitMask;
                                            if (excludableCellIndexBitSet.IsAny())
                                            {
                                                // 排除対象の数字の候補が存在する。

                                                yield return
                                                    GetOperationObjectForColorWing(
                                                        digit,
                                                        paintedCellIndexBitSet1B,
                                                        paintedCellIndexBitSet1A,
                                                        paintedCellIndexBitSet2B,
                                                        paintedCellIndexBitSet2A,
                                                        excludableCellRegionBitMask,
                                                        excludableCellIndexBitSet);
                                            }
                                        }
                                    }

                                    {
                                        // カラーによる矛盾の検出を試みる。

                                        if ((visibleCellsUnionBitMask1A & paintedCellIndexBitSet2A).IsAny() && (visibleCellsUnionBitMask1B & paintedCellIndexBitSet2A).IsAny())
                                        {
                                            // 色1Aのセルと色1Bのセルの両方が見える位置に色2Aのセルが存在する組み合わせが存在する。
                                            // => 色2Aのセルが排除対象となる。

                                            yield return
                                                    GetOperationObjectForColorContradiction(
                                                        digit,
                                                        paintedCellIndexBitSet1A,
                                                        paintedCellIndexBitSet1B,
                                                        paintedCellIndexBitSet2A,
                                                        paintedCellIndexBitSet2B);
                                        }

                                        if ((visibleCellsUnionBitMask1A & paintedCellIndexBitSet2B).IsAny() && (visibleCellsUnionBitMask1B & paintedCellIndexBitSet2B).IsAny())
                                        {
                                            // 色1Aのセルと色1Bのセルの両方が見える位置に色2Aのセルが存在する組み合わせが存在する。
                                            // => 色2Bのセルが排除対象となる。

                                            yield return
                                                    GetOperationObjectForColorContradiction(
                                                        digit,
                                                        paintedCellIndexBitSet1A,
                                                        paintedCellIndexBitSet1B,
                                                        paintedCellIndexBitSet2B,
                                                        paintedCellIndexBitSet2A);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            finally
            {
                ArrayPool<(UInt128 paintedCellIndexBitSetA, UInt128 paintedCellIndexBitSetB)>.Shared.Return(colorChains);
            }

            static (ColoringActionType action, UInt128 paintedCellIndexBitSetA, UInt128 paintedCellIndexBitSetB, UInt128 excludableCellIndexBitSet)
                FindPaintedCellsChain(
                    UInt128 sourceCellIndexBitSet,
                    UInt128 exceptCellIndexBitSet)
            {
                var (paintedCellIndexBitSetA, paintedCellIndexBitSetB) = PaintCells(sourceCellIndexBitSet, exceptCellIndexBitSet);
                if (paintedCellIndexBitSetA.IsEmpty() && paintedCellIndexBitSetB.IsEmpty())
                {
                    // 塗れるセルがない場合

                    return (ColoringActionType.None, paintedCellIndexBitSetA, paintedCellIndexBitSetA, default);
                }

#if DEBUG
                ValidateColoring(sourceCellIndexBitSet, paintedCellIndexBitSetA, paintedCellIndexBitSetB);
#endif
                var unpaintedCellIndexBitSet = sourceCellIndexBitSet & ~(paintedCellIndexBitSetA | paintedCellIndexBitSetB);

                {
                    // カラーの罠の検出を試みる。
                    var excludableCellRegionBitMask =
                        paintedCellIndexBitSetA.ToVisibleCellsUnionBitMask()
                        & paintedCellIndexBitSetB.ToVisibleCellsUnionBitMask()
                        & ~paintedCellIndexBitSetA
                        & ~paintedCellIndexBitSetB;
                    var excludableCellIndexBitSet = unpaintedCellIndexBitSet & excludableCellRegionBitMask;
                    if (excludableCellIndexBitSet.IsAny())
                    {
                        // カラーの罠によって排除可能なセルが存在する

#if DEBUG
                        System.Diagnostics.Debug.Assert(excludableCellRegionBitMask.IsAny());
                        System.Diagnostics.Debug.Assert(excludableCellIndexBitSet.IsAny());
#endif

                        return
                            (
                                ColoringActionType.ColorTrap,
                                paintedCellIndexBitSetA,
                                paintedCellIndexBitSetB,
                                excludableCellIndexBitSet);
                    }
                }

                {
                    // 色Aについてカラーの矛盾の検出を試みる。
                    var (foundColorWrapA, columnHouseBitSetA, rowHouseBitSetA, blockHouseBitSetA) = FindColorWrap(paintedCellIndexBitSetA);
                    if (foundColorWrapA)
                    {
                        // 色Aでカラーの矛盾を検出した

                        var weakLinkHouseBitMask =
                            columnHouseBitSetA.ToHouseCellIndexBitMask()
                            | rowHouseBitSetA.ToHouseCellIndexBitMask()
                            | blockHouseBitSetA.ToHouseCellIndexBitMask();
#if DEBUG
                        System.Diagnostics.Debug.Assert(weakLinkHouseBitMask.IsAny());
#endif
                        return
                            (
                                ColoringActionType.ColorWrap,
                                paintedCellIndexBitSetA,
                                paintedCellIndexBitSetB,
                                default);
                    }
                }

                {
                    // 色Bについてカラーの矛盾の検出を試みる。
                    var (foundColorWrapB, columnHouseBitSetB, rowHouseBitSetB, blockHouseBitSetB) = FindColorWrap(paintedCellIndexBitSetB);
                    if (foundColorWrapB)
                    {
                        // 色Bでカラーの矛盾を検出した

                        var weakLinkHouseBitMask =
                            columnHouseBitSetB.ToHouseCellIndexBitMask()
                            | rowHouseBitSetB.ToHouseCellIndexBitMask()
                            | blockHouseBitSetB.ToHouseCellIndexBitMask();
#if DEBUG
                        System.Diagnostics.Debug.Assert(weakLinkHouseBitMask.IsAny());
#endif
                        return
                            (
                                ColoringActionType.ColorWrap,
                                paintedCellIndexBitSetB,
                                paintedCellIndexBitSetA,
                                default);
                    }
                }

                return (ColoringActionType.None, paintedCellIndexBitSetA, paintedCellIndexBitSetB, default);
            }

            static (UInt128 paintedCellIndexBitSetA, UInt128 paintedCellIndexBitSetB) PaintCells(UInt128 sourceCellIndexBitSet, UInt128 chainedCellIndexBitSet)
            {
                var unpaintedCellIndexBitSet = sourceCellIndexBitSet & ~chainedCellIndexBitSet;

                // 最初の強リンクのペアを探す。
                var (foundStrongLink, paintedCellIndexBitSetA, paintedCellIndexBitSetB) = FindOneStrongLink(sourceCellIndexBitSet, unpaintedCellIndexBitSet);
                if (!foundStrongLink)
                {
                    // 最初の強リンクのペアが見つからなかった場合

                    // 空集合を返す。
                    return (UInt128.Zero, UInt128.Zero);
                }

                // 最初の強リンクのペアが見つかった場合

                // 最初に見つかった強リンクのペアを除いたセルの中から強リンクのチェーンを構築する。
                unpaintedCellIndexBitSet &= ~(paintedCellIndexBitSetA | paintedCellIndexBitSetB);

                // 未解決の最初の端点として最初に見つかった強リンクの端点を設定する。
                var pendingEndpointCellIndexBitSetA = paintedCellIndexBitSetA;
                var pendingEndpointCellIndexBitSetB = paintedCellIndexBitSetB;

                // 未解決の端点がなくなるまで繰り返す。
                while (pendingEndpointCellIndexBitSetA.IsAny() || pendingEndpointCellIndexBitSetB.IsAny())
                {
                    // 色Aで塗られた未解決の端点と強リンクで結ばれたセルを探して色Bで塗る。
                    while (pendingEndpointCellIndexBitSetA.IsAny())
                    {
                        var paintingCellIndexA = pendingEndpointCellIndexBitSetA.GetOneCellIndex();
                        var anotherOfStrongLinkedCellIndexBitSet =
                            EnumerateStrongLinkedCellIndex(sourceCellIndexBitSet, paintingCellIndexA)
                            & unpaintedCellIndexBitSet
                            & ~paintedCellIndexBitSetA
                            & ~paintedCellIndexBitSetB;
                        paintedCellIndexBitSetB |= anotherOfStrongLinkedCellIndexBitSet;
                        pendingEndpointCellIndexBitSetB |= anotherOfStrongLinkedCellIndexBitSet;
                        unpaintedCellIndexBitSet &= ~anotherOfStrongLinkedCellIndexBitSet;
                        pendingEndpointCellIndexBitSetA &= ~paintingCellIndexA.ToCellIndexBitSet();
#if DEBUG
                        ValidateColoring(sourceCellIndexBitSet, paintedCellIndexBitSetA, paintedCellIndexBitSetB);
#endif
                    }

                    // 色Bで塗られた未解決の端点と強リンクで結ばれたセルを探して色Aで塗る。
                    while (pendingEndpointCellIndexBitSetB.IsAny())
                    {
                        var paintingCellIndexB = pendingEndpointCellIndexBitSetB.GetOneCellIndex();
                        var anotherOfStrongLinkedCellIndexBitSet =
                            EnumerateStrongLinkedCellIndex(sourceCellIndexBitSet, paintingCellIndexB)
                            & unpaintedCellIndexBitSet
                            & ~paintedCellIndexBitSetA
                            & ~paintedCellIndexBitSetB;
                        paintedCellIndexBitSetA |= anotherOfStrongLinkedCellIndexBitSet;
                        pendingEndpointCellIndexBitSetA |= anotherOfStrongLinkedCellIndexBitSet;
                        unpaintedCellIndexBitSet &= ~anotherOfStrongLinkedCellIndexBitSet;
                        pendingEndpointCellIndexBitSetB &= ~paintingCellIndexB.ToCellIndexBitSet();
#if DEBUG
                        ValidateColoring(sourceCellIndexBitSet, paintedCellIndexBitSetA, paintedCellIndexBitSetB);
#endif
                    }
                }

                // 全ての未解決の端点が解決した

                // 塗られたセルのビット集合を返す。
                return (paintedCellIndexBitSetA, paintedCellIndexBitSetB);
            }

            static (bool foundStrongLink, UInt128 strongLinkedCellIndexBitSet1, UInt128 strongLinkedCellIndexBitSet2)
                FindOneStrongLink(
                    UInt128 sourceCellIndexBitSet,
                    UInt128 unpaintedCellIndexBitSet)
            {
                for (var scanningEndpointCellIndexBitSet1 = unpaintedCellIndexBitSet; scanningEndpointCellIndexBitSet1.IsAny();)
                {
                    var endpointCellIndex1 = scanningEndpointCellIndexBitSet1.GetOneCellIndex();
                    var endpointCellIndexBitSet1 = endpointCellIndex1.ToCellIndexBitSet();

                    var (column, row, block) = SudokuBoardCellGeometry.GetColumnRowBlock(endpointCellIndex1);
                    var rowHouseBitSet = sourceCellIndexBitSet & row.GetRowHouseBitMask();
                    if (rowHouseBitSet.GetPopCount() == 2 && (rowHouseBitSet & ~unpaintedCellIndexBitSet).IsEmpty())
                    {
                        var endpointCellIndexBitSet2 = rowHouseBitSet & ~endpointCellIndexBitSet1;
#if DEBUG
                        System.Diagnostics.Debug.Assert(endpointCellIndexBitSet2.IsSingleBit());
#endif
                        return (true, endpointCellIndexBitSet1, endpointCellIndexBitSet2);
                    }

                    var columnHouseBitSet = sourceCellIndexBitSet & column.GetColumnHouseBitMask();
                    if (columnHouseBitSet.GetPopCount() == 2 && (columnHouseBitSet & ~unpaintedCellIndexBitSet).IsEmpty())
                    {
                        var endpointCellIndexBitSet2 = columnHouseBitSet & ~endpointCellIndexBitSet1;
#if DEBUG
                        System.Diagnostics.Debug.Assert(endpointCellIndexBitSet2.IsSingleBit());
#endif
                        return (true, endpointCellIndexBitSet1, endpointCellIndexBitSet2);
                    }

                    var blockHouseBitSet = sourceCellIndexBitSet & block.GetBlockHouseBitMask();
                    if (blockHouseBitSet.GetPopCount() == 2 && (blockHouseBitSet & ~unpaintedCellIndexBitSet).IsEmpty())
                    {
                        var endpointCellIndexBitSet2 = blockHouseBitSet & ~endpointCellIndexBitSet1;
#if DEBUG
                        System.Diagnostics.Debug.Assert(endpointCellIndexBitSet2.IsSingleBit());
#endif
                        return (true, endpointCellIndexBitSet1, endpointCellIndexBitSet2);
                    }

                    scanningEndpointCellIndexBitSet1 &= ~endpointCellIndexBitSet1;
                }

                return (false, default, default);
            }

            static UInt128 EnumerateStrongLinkedCellIndex(UInt128 sourceCellIndexBitSet, SudokuBoardCellIndex oneOfStrongLinkedCellIndex)
            {
                var (column, row, block) = SudokuBoardCellGeometry.GetColumnRowBlock(oneOfStrongLinkedCellIndex);
                var columnHouseBitSet = sourceCellIndexBitSet & column.GetColumnHouseBitMask();
                var rowHouseBitSet = sourceCellIndexBitSet & row.GetRowHouseBitMask();
                var blockHouseBitSet = sourceCellIndexBitSet & block.GetBlockHouseBitMask();
                var strongLinkedCellIndexBitSet = UInt128.Zero;
                if (columnHouseBitSet.GetPopCount() == 2)
                    strongLinkedCellIndexBitSet |= columnHouseBitSet;
                if (rowHouseBitSet.GetPopCount() == 2)
                    strongLinkedCellIndexBitSet |= rowHouseBitSet;
                if (blockHouseBitSet.GetPopCount() == 2)
                    strongLinkedCellIndexBitSet |= blockHouseBitSet;
                return strongLinkedCellIndexBitSet;
            }

            static (bool foundColorWrap, SudokuBoardCellColumnBitSet columnHouseBitSet, SudokuBoardCellRowBitSet rowHouseBitSet, SudokuBoardCellBlockBitSet blockHouseBitSet) FindColorWrap(UInt128 paintedCellIndexBitSet)
            {
                var columnHouseBitSet = SudokuBoardCellColumnBitSet.None;
                var rowHouseBitSet = SudokuBoardCellRowBitSet.None;
                var blockHouseBitSet = SudokuBoardCellBlockBitSet.None;
                for (var column = SudokuBoardCellColumn.MinValue; column <= SudokuBoardCellColumn.MaxValue; ++column)
                {
                    if ((paintedCellIndexBitSet & column.GetColumnHouseBitMask()).GetPopCount() >= 2)
                        columnHouseBitSet |= column.ToCellColumnBitSet();
                }

                for (var row = SudokuBoardCellRow.MinValue; row <= SudokuBoardCellRow.MaxValue; ++row)
                {
                    if ((paintedCellIndexBitSet & row.GetRowHouseBitMask()).GetPopCount() >= 2)
                        rowHouseBitSet |= row.ToCellRowBitSet();
                }

                for (var block = SudokuBoardCellBlock.MinValue; block <= SudokuBoardCellBlock.MaxValue; ++block)
                {
                    if ((paintedCellIndexBitSet & block.GetBlockHouseBitMask()).GetPopCount() >= 2)
                        blockHouseBitSet |= block.ToCellBlockBitSet();
                }

                return (columnHouseBitSet.IsAny() || rowHouseBitSet.IsAny() || blockHouseBitSet.IsAny(), columnHouseBitSet, rowHouseBitSet, blockHouseBitSet);
            }

            static SudokuBoardOperation GetOperationObjectForColorTrap(
                SudokuBoardCellDigit digit,
                UInt128 paintedCellIndexBitSetA,
                UInt128 paintedCellIndexBitSetB,
                UInt128 excludableCellIndexBitSet)
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetA.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetB.IsAny());
                System.Diagnostics.Debug.Assert(excludableCellIndexBitSet.IsAny());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetB).IsEmpty());
                System.Diagnostics.Debug.Assert(((paintedCellIndexBitSetA | paintedCellIndexBitSetB) & excludableCellIndexBitSet).IsEmpty());
#endif
                var paintedCellIndexBitSet = paintedCellIndexBitSetA | paintedCellIndexBitSetB;
                var weakLinkHouseBitMask = UInt128.Zero;
                for (var scanningExcludableCellIndexBitSet = excludableCellIndexBitSet; scanningExcludableCellIndexBitSet.IsAny();)
                {
                    var excludableCellIndex = scanningExcludableCellIndexBitSet.GetOneCellIndex();
                    var paintedCellIndexA = (paintedCellIndexBitSetA & excludableCellIndex.GetVisibleCellIndexBitMask()).GetOneCellIndex();
                    var paintedCellIndexB = (paintedCellIndexBitSetB & excludableCellIndex.GetVisibleCellIndexBitMask()).GetOneCellIndex();
                    weakLinkHouseBitMask |=
                        excludableCellIndex.GetCommonHouse(paintedCellIndexA).houseBitMask
                        | excludableCellIndex.GetCommonHouse(paintedCellIndexB).houseBitMask;
                    scanningExcludableCellIndexBitSet &= ~excludableCellIndex.ToCellIndexBitSet();
                }

                weakLinkHouseBitMask &= ~paintedCellIndexBitSet;

                return
                    new ColoringOperation(
                        ColoringActionType.ColorTrap,
                        excludableCellIndexBitSet.EnumerateAsCellNotes(digit),
                        weakLinkHouseBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.WeakLinked1)
                            .Concat(paintedCellIndexBitSetA.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeA))
                            .Concat(paintedCellIndexBitSetB.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeB)),
                        paintedCellIndexBitSet.EnumerateAsCellNotes(digit).ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                        GetDescriptionBuilder(
                            digit,
                            paintedCellIndexBitSetA,
                            paintedCellIndexBitSetB,
                            excludableCellIndexBitSet));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit digit,
                    UInt128 paintedCellIndexBitSetA,
                    UInt128 paintedCellIndexBitSetB,
                    UInt128 excludableCellIndexBitSet)
                {
                    return
                        () =>
                        {
                            var digitText = digit.ToCellDigitText();
                            var paintedCellPositionsTextA = string.Join(", ", paintedCellIndexBitSetA.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextB = string.Join(", ", paintedCellIndexBitSetB.EnumerateAsCellPositionTexts());
                            var excludableCellPositionsText = string.Join(", ", excludableCellIndexBitSet.EnumerateAsCellPositionTexts());
                            return
                                $"{CreateColoringOverviewAB(digitText)}" +
                                $"\n" +
                                $"この盤面では、以下のマスが塗られています。\n" +
                                $"[{COLOR_NAME_A}]: {paintedCellPositionsTextA}\n" +
                                $"[{COLOR_NAME_B}]: {paintedCellPositionsTextB}\n" +
                                $"\n" +
                                $"{COLOR_NAME_A}で塗られたマスと{COLOR_NAME_B}で塗られたマスの何れかには必ず {digitText} が入ります。\n" +
                                $"したがって、" +
                                $"もし以下の条件が成立するマスがあればそのマスには {digitText} が入り得ないので、" +
                                $"そのマスの数字の候補から {digitText} を排除します。\n" +
                                $"1) {digitText} が数字の候補に存在し、かつ\n" +
                                $"2) どちらの色にも塗られておらず、かつ\n" +
                                $"3) {COLOR_NAME_A}で塗られた何れかのマスと何れかのハウスを共有しており、かつ\n" +
                                $"4) {COLOR_NAME_B}で塗られた何れかのマスと何れかのハウスを共有している。";
                        };
                }
            }

            static SudokuBoardOperation GetOperationObjectForColorWrap(
                SudokuBoardCellDigit digit,
                UInt128 paintedCellIndexBitSetA,
                UInt128 paintedCellIndexBitSetB)
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetA.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetB.IsAny());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetB).IsEmpty());
#endif
                var commonHouseName = string.Empty;
                var commonHouseBitMask = UInt128.Zero;
                var paintedCellIndexBitSet = paintedCellIndexBitSetA | paintedCellIndexBitSetB;
                var commonHouseCellIndexBitSetA = UInt128.Zero;
                for (var scanningPaintedCellIndexBitSetA1 = paintedCellIndexBitSetA; scanningPaintedCellIndexBitSetA1.IsAny();)
                {
                    var paintedCellIndexA1 = scanningPaintedCellIndexBitSetA1.GetOneCellIndex();

                    var paintedCellIndexBitSetA2 = paintedCellIndexBitSetA & paintedCellIndexA1.GetVisibleCellIndexBitMask() & ~paintedCellIndexA1.ToCellIndexBitSet();
                    if (paintedCellIndexBitSetA2.IsAny())
                    {
                        (_, commonHouseName, commonHouseBitMask) = paintedCellIndexA1.GetCommonHouse(paintedCellIndexBitSetA2.GetOneCellIndex());
                        commonHouseCellIndexBitSetA = paintedCellIndexBitSetA & commonHouseBitMask;
                        commonHouseBitMask &= ~paintedCellIndexBitSet;
                        break;
                    }

                    scanningPaintedCellIndexBitSetA1 &= ~paintedCellIndexA1.ToCellIndexBitSet();
                }

#if DEBUG
                System.Diagnostics.Debug.Assert(commonHouseCellIndexBitSetA.GetPopCount() >= 2);
                System.Diagnostics.Debug.Assert(!string.IsNullOrEmpty(commonHouseName));
                System.Diagnostics.Debug.Assert(commonHouseBitMask.IsAny());
#endif

                return
                    new ColoringOperation(
                        ColoringActionType.ColorWrap,
                        paintedCellIndexBitSetA.EnumerateAsCellNotes(digit),
                        commonHouseBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.WeakLinked1)
                            .Concat(paintedCellIndexBitSetA.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeA))
                            .Concat(paintedCellIndexBitSetB.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeB)),
                        paintedCellIndexBitSetB.EnumerateAsCellNotes(digit).ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                        GetDescriptionBuilder(
                            digit,
                            paintedCellIndexBitSetA,
                            paintedCellIndexBitSetB,
                            commonHouseCellIndexBitSetA,
                            commonHouseName));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit digit,
                    UInt128 paintedCellIndexBitSetA,
                    UInt128 paintedCellIndexBitSetB,
                    UInt128 commonHouseCellIndexBitSetA,
                    string commonHouseName)
                {
                    return
                        () =>
                        {
                            var digitText = digit.ToCellDigitText();
                            var paintedCellPositionsTextA = string.Join(", ", paintedCellIndexBitSetA.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextB = string.Join(", ", paintedCellIndexBitSetB.EnumerateAsCellPositionTexts());
                            var commonHouseCellPotisionTextsA = string.Join(", ", commonHouseCellIndexBitSetA.EnumerateAsCellPositionTexts());
                            return
                                $"{CreateColoringOverviewAB(digitText)}" +
                                $"\n" +
                                $"この盤面では、以下のマスが塗られています。\n" +
                                $"[{COLOR_NAME_A}]: {paintedCellPositionsTextA}\n" +
                                $"[{COLOR_NAME_B}]: {paintedCellPositionsTextB}\n" +
                                $"\n" +
                                $"{commonHouseName}で{COLOR_NAME_A}に塗られたマス ({commonHouseCellPotisionTextsA}) が複数存在しますが、" +
                                $"もし{COLOR_NAME_A}で塗られたマスに {digitText} が入ると仮定すると{commonHouseName}の複数のマスに {digitText} が入ることになってしまうので、" +
                                $"{COLOR_NAME_A}で塗られたマスに {digitText} は入り得ません。\n" +
                                $"したがって、{COLOR_NAME_A}で塗られたすべてのマスの数字の候補から {digitText} を排除します。";
                        };
                }
            }

            static SudokuBoardOperation GetOperationObjectForColorWing(
                SudokuBoardCellDigit digit,
                UInt128 paintedCellIndexBitSetA,
                UInt128 paintedCellIndexBitSetB,
                UInt128 paintedCellIndexBitSetC,
                UInt128 paintedCellIndexBitSetD,
                UInt128 excludableCellRegionBitMask,
                UInt128 excludableCellIndexBitSet)
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetA.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetB.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetC.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetD.IsAny());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetB).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetC).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetD).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetB & paintedCellIndexBitSetC).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetB & paintedCellIndexBitSetD).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetC & paintedCellIndexBitSetD).IsEmpty());
                System.Diagnostics.Debug.Assert(excludableCellRegionBitMask.IsAny());
                System.Diagnostics.Debug.Assert(excludableCellIndexBitSet.IsAny());
                System.Diagnostics.Debug.Assert(((paintedCellIndexBitSetA | paintedCellIndexBitSetB | paintedCellIndexBitSetC | paintedCellIndexBitSetD) & excludableCellRegionBitMask).IsEmpty());
                System.Diagnostics.Debug.Assert((excludableCellIndexBitSet & ~excludableCellRegionBitMask).IsEmpty());
#endif
                var paintedCellIndexBitSet = paintedCellIndexBitSetA | paintedCellIndexBitSetB | paintedCellIndexBitSetC | paintedCellIndexBitSetD;
                var commonHouseCellIndexA = SudokuBoardCellIndex.Undefined;
                var commonHouseCellIndexC = SudokuBoardCellIndex.Undefined;
                for (var scanningCellIndexBitSetA = paintedCellIndexBitSetA; scanningCellIndexBitSetA.IsAny();)
                {
                    var cellIndexA = scanningCellIndexBitSetA.GetOneCellIndex();

                    var cellIndexBitSetC = paintedCellIndexBitSetC & cellIndexA.GetVisibleCellIndexBitMask();
                    if (cellIndexBitSetC.IsAny())
                    {
                        commonHouseCellIndexA = cellIndexA;
                        commonHouseCellIndexC = cellIndexBitSetC.GetOneCellIndex();
                        break;
                    }

                    scanningCellIndexBitSetA &= ~cellIndexA.ToCellIndexBitSet();
                }

                var (_, commonHouseName, commonHouseBitMaskAC) = commonHouseCellIndexA.GetCommonHouse(commonHouseCellIndexC);
                commonHouseBitMaskAC &= ~(paintedCellIndexBitSet | excludableCellIndexBitSet);
#if DEBUG
                System.Diagnostics.Debug.Assert(commonHouseCellIndexA != SudokuBoardCellIndex.Undefined);
                System.Diagnostics.Debug.Assert(commonHouseCellIndexC != SudokuBoardCellIndex.Undefined);
                System.Diagnostics.Debug.Assert(commonHouseBitMaskAC.IsAny());
                System.Diagnostics.Debug.Assert(!string.IsNullOrEmpty(commonHouseName));
#endif
                return
                    new ColoringOperation(
                        ColoringActionType.ColorWing,
                        excludableCellIndexBitSet.EnumerateAsCellNotes(digit),
                        commonHouseBitMaskAC.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.WeakLinked1)
                            .Concat(paintedCellIndexBitSetA.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeA))
                            .Concat(paintedCellIndexBitSetB.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeB))
                            .Concat(paintedCellIndexBitSetC.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeC))
                            .Concat(paintedCellIndexBitSetD.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeD))
                            .Concat(excludableCellRegionBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        paintedCellIndexBitSet.EnumerateAsCellNotes(digit).ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                        GetDescriptionBuilder(
                            digit,
                            paintedCellIndexBitSetA,
                            paintedCellIndexBitSetB,
                            paintedCellIndexBitSetC,
                            paintedCellIndexBitSetD,
                            commonHouseCellIndexA,
                            commonHouseCellIndexC,
                            commonHouseName,
                            excludableCellRegionBitMask,
                            excludableCellIndexBitSet));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit digit,
                    UInt128 paintedCellIndexBitSetA,
                    UInt128 paintedCellIndexBitSetB,
                    UInt128 paintedCellIndexBitSetC,
                    UInt128 paintedCellIndexBitSetD,
                    SudokuBoardCellIndex commonHouseCellIndexA,
                    SudokuBoardCellIndex commonHouseCellIndexC,
                    string commonHouseName,
                    UInt128 excludableCellRegionBitMask,
                    UInt128 excludableCellIndexBitSet)
                {
                    return
                        () =>
                        {
                            var digitText = digit.ToCellDigitText();
                            var paintedCellPositionsTextA = string.Join(", ", paintedCellIndexBitSetA.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextB = string.Join(", ", paintedCellIndexBitSetB.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextC = string.Join(", ", paintedCellIndexBitSetC.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextD = string.Join(", ", paintedCellIndexBitSetD.EnumerateAsCellPositionTexts());
                            var commonHouseCellPotisionTextA = commonHouseCellIndexA.ToFriendlyString();
                            var commonHouseCellPotisionTextC = commonHouseCellIndexC.ToFriendlyString();
                            return
                                $"{CreateColoringOverviewABCD(digitText)}" +
                                $"\n" +
                                $"この盤面では、以下のマスが塗られています。\n" +
                                $"[{COLOR_NAME_A}]: {paintedCellPositionsTextA}\n" +
                                $"[{COLOR_NAME_B}]: {paintedCellPositionsTextB}\n" +
                                $"[{COLOR_NAME_C}]: {paintedCellPositionsTextC}\n" +
                                $"[{COLOR_NAME_D}]: {paintedCellPositionsTextD}\n" +
                                $"\n" +
                                $"{COLOR_NAME_A}で塗られた{commonHouseCellPotisionTextA}のマスと{COLOR_NAME_C}で塗られた{commonHouseCellPotisionTextC}のマスがともに{commonHouseName}に存在するので、" +
                                $"少なくとも{COLOR_NAME_A}で塗られたマスと{COLOR_NAME_C}で塗られたマスに同時に {digitText} が入ることはあり得ません。\n" +
                                $"そして{COLOR_NAME_A}と{COLOR_NAME_B}の関係と{COLOR_NAME_C}と{COLOR_NAME_D}の関係により、" +
                                $"{COLOR_NAME_B}で塗られたマスと{COLOR_NAME_D}の何れかには必ず {digitText} が入ります。\n" +
                                $"したがって、" +
                                $"もし以下の条件が成立するマスがあればそのマスには {digitText} が入り得ないので、" +
                                $"そのマスの数字の候補から {digitText} を排除します。\n" +
                                $"1) {digitText} が数字の候補に存在し、かつ\n" +
                                $"2) どの色にも塗られておらず、かつ\n" +
                                $"3) {COLOR_NAME_B}で塗られた何れかのマスと何れかのハウスを共有しており、かつ\n" +
                                $"4) {COLOR_NAME_D}で塗られた何れかのマスと何れかのハウスを共有している。";
                        };
                }
            }

            static SudokuBoardOperation GetOperationObjectForColorContradiction(
                SudokuBoardCellDigit digit,
                UInt128 paintedCellIndexBitSetA,
                UInt128 paintedCellIndexBitSetB,
                UInt128 paintedCellIndexBitSetC,
                UInt128 paintedCellIndexBitSetD)
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetA.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetB.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetC.IsAny());
                System.Diagnostics.Debug.Assert(paintedCellIndexBitSetD.IsAny());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetB).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetC).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetA & paintedCellIndexBitSetD).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetB & paintedCellIndexBitSetC).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetB & paintedCellIndexBitSetD).IsEmpty());
                System.Diagnostics.Debug.Assert((paintedCellIndexBitSetC & paintedCellIndexBitSetD).IsEmpty());
#endif
                var paintedCellIndexBitSet = paintedCellIndexBitSetA | paintedCellIndexBitSetB | paintedCellIndexBitSetC | paintedCellIndexBitSetD;

                var commonHouseCellIndexA = SudokuBoardCellIndex.Undefined;
                var commonHouseCellIndexCA = SudokuBoardCellIndex.Undefined;
                for (var scanningCellIndexBitSetA = paintedCellIndexBitSetA; scanningCellIndexBitSetA.IsAny();)
                {
                    var cellIndexA = scanningCellIndexBitSetA.GetOneCellIndex();

                    var cellIndexBitSetCA = cellIndexA.GetVisibleCellIndexBitMask() & paintedCellIndexBitSetC;
                    if (cellIndexBitSetCA.IsAny())
                    {
                        commonHouseCellIndexA = cellIndexA;
                        commonHouseCellIndexCA = cellIndexBitSetCA.GetOneCellIndex();
                        break;
                    }

                    scanningCellIndexBitSetA &= ~cellIndexA.ToCellIndexBitSet();
                }

                var commonHouseCellIndexB = SudokuBoardCellIndex.Undefined;
                var commonHouseCellIndexCB = SudokuBoardCellIndex.Undefined;
                for (var scanningCellIndexBitSetB = paintedCellIndexBitSetB; scanningCellIndexBitSetB.IsAny();)
                {
                    var cellIndexB = scanningCellIndexBitSetB.GetOneCellIndex();

                    var cellIndexBitSetCB = cellIndexB.GetVisibleCellIndexBitMask() & paintedCellIndexBitSetC;
                    if (cellIndexBitSetCB.IsAny())
                    {
                        commonHouseCellIndexB = cellIndexB;
                        commonHouseCellIndexCB = cellIndexBitSetCB.GetOneCellIndex();
                        break;
                    }

                    scanningCellIndexBitSetB &= ~cellIndexB.ToCellIndexBitSet();
                }
#if DEBUG
                System.Diagnostics.Debug.Assert(commonHouseCellIndexA != SudokuBoardCellIndex.Undefined);
                System.Diagnostics.Debug.Assert(commonHouseCellIndexB != SudokuBoardCellIndex.Undefined);
                System.Diagnostics.Debug.Assert(commonHouseCellIndexCA != SudokuBoardCellIndex.Undefined);
                System.Diagnostics.Debug.Assert(commonHouseCellIndexCB != SudokuBoardCellIndex.Undefined);
#endif
                var (_, commonHouseNameAC, commonHouseBitMaskAC) = commonHouseCellIndexA.GetCommonHouse(commonHouseCellIndexCA);
                var (_, commonHouseNameBC, commonHouseBitMaskBC) = commonHouseCellIndexB.GetCommonHouse(commonHouseCellIndexCB);
#if DEBUG
                System.Diagnostics.Debug.Assert(commonHouseBitMaskAC.IsAny());
                System.Diagnostics.Debug.Assert(commonHouseBitMaskBC.IsAny());
                System.Diagnostics.Debug.Assert(!string.IsNullOrEmpty(commonHouseNameAC));
                System.Diagnostics.Debug.Assert(!string.IsNullOrEmpty(commonHouseNameBC));
#endif

                var weakLinkHouseBitMask = (commonHouseBitMaskAC | commonHouseBitMaskBC) & ~paintedCellIndexBitSet;
#if DEBUG
                System.Diagnostics.Debug.Assert(weakLinkHouseBitMask.IsAny());
#endif

                return
                    new ColoringOperation(
                        ColoringActionType.ColorContradiction,
                        paintedCellIndexBitSetC.EnumerateAsCellNotes(digit),
                        weakLinkHouseBitMask.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.WeakLinked1)
                            .Concat(paintedCellIndexBitSetA.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeA))
                            .Concat(paintedCellIndexBitSetB.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeB))
                            .Concat(paintedCellIndexBitSetC.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeC))
                            .Concat(paintedCellIndexBitSetD.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PaintedTypeD)),
                        paintedCellIndexBitSet.EnumerateAsCellNotes(digit).ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                        GetDescriptionBuilder(
                            digit,
                            paintedCellIndexBitSetA,
                            paintedCellIndexBitSetB,
                            paintedCellIndexBitSetC,
                            paintedCellIndexBitSetD,
                            commonHouseCellIndexA,
                            commonHouseCellIndexB,
                            commonHouseCellIndexCA,
                            commonHouseCellIndexCB,
                            commonHouseNameAC,
                            commonHouseNameBC));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit digit,
                    UInt128 paintedCellIndexBitSetA,
                    UInt128 paintedCellIndexBitSetB,
                    UInt128 paintedCellIndexBitSetC,
                    UInt128 paintedCellIndexBitSetD,
                    SudokuBoardCellIndex commonHouseCellIndexA,
                    SudokuBoardCellIndex commonHouseCellIndexB,
                    SudokuBoardCellIndex commonHouseCellIndexCA,
                    SudokuBoardCellIndex commonHouseCellIndexCB,
                    string commonHouseNameAC,
                    string commonHouseNameBC)
                {
                    return
                        () =>
                        {
                            var digitText = digit.ToCellDigitText();
                            var paintedCellPositionsTextA = string.Join(", ", paintedCellIndexBitSetA.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextB = string.Join(", ", paintedCellIndexBitSetB.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextC = string.Join(", ", paintedCellIndexBitSetC.EnumerateAsCellPositionTexts());
                            var paintedCellPositionsTextD = string.Join(", ", paintedCellIndexBitSetD.EnumerateAsCellPositionTexts());
                            var commonHouseCellPotisionTextA = commonHouseCellIndexA.ToFriendlyString();
                            var commonHouseCellPotisionTextB = commonHouseCellIndexB.ToFriendlyString();
                            var commonHouseCellPotisionTextCA = commonHouseCellIndexCA.ToFriendlyString();
                            var commonHouseCellPotisionTextCB = commonHouseCellIndexCB.ToFriendlyString();
                            return
                                $"{CreateColoringOverviewABCD(digitText)}" +
                                $"\n" +
                                $"この盤面では、以下のマスが塗られています。\n" +
                                $"[{COLOR_NAME_A}]: {paintedCellPositionsTextA}\n" +
                                $"[{COLOR_NAME_B}]: {paintedCellPositionsTextB}\n" +
                                $"[{COLOR_NAME_C}]: {paintedCellPositionsTextC}\n" +
                                $"[{COLOR_NAME_D}]: {paintedCellPositionsTextD}\n" +
                                $"\n" +
                                $"{COLOR_NAME_C}で塗られた{commonHouseCellPotisionTextCA}のマスは{COLOR_NAME_A}で塗られた{commonHouseCellPotisionTextA}のマスとともに{commonHouseNameAC}に存在し、" +
                                $"{COLOR_NAME_C}で塗られた{commonHouseCellPotisionTextCB}のマスは{COLOR_NAME_B}で塗られた{commonHouseCellPotisionTextB}のマスとともに{commonHouseNameBC}に存在します。\n" +
                                $"もし{COLOR_NAME_C}で塗られたマスに {digitText} が入ると仮定すると、{COLOR_NAME_A}で塗られたマスと{COLOR_NAME_B}で塗られたマスのどちらにも {digitText} が入り得ないことになり、矛盾します。\n" +
                                $"したがって、" +
                                $"{COLOR_NAME_C} で塗られたマスには {digitText} は入り得ないので、" +
                                $"{COLOR_NAME_C}で塗られた全てのマスの数字の候補から {digitText} を排除します。";
                        };
                }
            }
        }

        private static string CreateColoringOverviewAB(string digitText)
            => $"まず、{digitText} に着目して以下の手順で強リンク (あるハウスで数字の候補に {digitText} が存在するマスが二つしかない状態) のマスの連鎖を塗り分けることから始めます。\n" +
                $"1) 強リンクのマスのペア (C1, C2) を見つけ、C1 のマスを{COLOR_NAME_A}、C2 のマスを{COLOR_NAME_B}に塗る、\n" +
                $"2) C2 がペアの片方となる別の強リンクを探し、見つかった強リンクのペアのもう片方のマス C3 を{COLOR_NAME_A}に塗る。\n" +
                $"3) C3 がペアの片方となる別の強リンクを探し、見つかった強リンクのペアのもう片方のマス C4 を{COLOR_NAME_B}に塗る。\n" +
                $"4) (2) 以降の手順を繰り返す。強リンクが見つからなかったら塗り分けを終了する。\n" +
                $"\n" +
                $"このようにして強リンクのペアが常に異なる色になるように{COLOR_NAME_A}と{COLOR_NAME_B}で塗り分けられた連鎖では、" +
                $"以下の何れかだけが必ず成立します。\n" +
                $"a) {COLOR_NAME_A}で塗られたすべてのマスに {digitText} が入る。\n" +
                $"b) {COLOR_NAME_B}で塗られたすべてのマスに {digitText} が入る。\n";

        private static string CreateColoringOverviewABCD(string digitText)
            => $"{CreateColoringOverviewAB(digitText)}" +
                $"\n" +
                $"同様の手順でもう一つの強リンクの連鎖を見つけてその連鎖を{COLOR_NAME_C}と{COLOR_NAME_D}に塗ります。\n" +
                $"{COLOR_NAME_C}と{COLOR_NAME_D}で塗り分けられた連鎖でも、以下の何れかだけが必ず成立します。\n" +
                $"c) {COLOR_NAME_C}で塗られたすべてのマスに {digitText} が入る。\n" +
                $"d) {COLOR_NAME_D}で塗られたすべてのマスに {digitText} が入る。\n";

#if DEBUG
        private static void ValidateColoring(UInt128 souceCellIndexBitSet, UInt128 paintedCellIndexBitSetA, UInt128 paintedCellIndexBitSetB)
        {
            for (var scanningpaintedCellIndexBitSetA = paintedCellIndexBitSetA; scanningpaintedCellIndexBitSetA.IsAny();)
            {
                var strongLinkedCellIndexA = scanningpaintedCellIndexBitSetA.GetOneCellIndex();
                var (columnA, rowA, blockA) = SudokuBoardCellGeometry.GetColumnRowBlock(strongLinkedCellIndexA);
                var columnHouseBitMaskA = columnA.GetColumnHouseBitMask();
                var rowHouseBitMaskA = rowA.GetRowHouseBitMask();
                var blockHouseBitMaskA = blockA.GetBlockHouseBitMask();
                var columnHouseBitSet = souceCellIndexBitSet & columnHouseBitMaskA;
                var rowHouseBitSet = souceCellIndexBitSet & rowHouseBitMaskA;
                var blockHouseBitSet = souceCellIndexBitSet & blockHouseBitMaskA;
                var success = false;
                if (columnHouseBitSet.GetPopCount() == 2)
                {
                    var strongLinkedCellIndexBitSetB = columnHouseBitSet & ~strongLinkedCellIndexA.ToCellIndexBitSet() & paintedCellIndexBitSetB;
                    if (strongLinkedCellIndexBitSetB.IsSingleBit())
                    {
#if TRACE_COLORING
                        var strongLinkedCellIndexB = strongLinkedCellIndexBitSetB.AsSingleCellIndex();
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnA.ToHouseName()}, (A){strongLinkedCellIndexA.ToFriendlyString()}-(B){strongLinkedCellIndexB.ToFriendlyString()}");
#endif
                        success = true;
                    }
                    else
                    {
#if TRACE_COLORING
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnA.ToHouseName()}, (A){strongLinkedCellIndexA.ToFriendlyString()}-[{columnHouseBitSet.GetPopCount()}--");
#endif
                    }
                }

                if (rowHouseBitSet.GetPopCount() == 2)
                {
                    var strongLinkedCellIndexBitSetB = rowHouseBitSet & ~strongLinkedCellIndexA.ToCellIndexBitSet() & paintedCellIndexBitSetB;
                    if (strongLinkedCellIndexBitSetB.IsSingleBit())
                    {
#if TRACE_COLORING
                        var strongLinkedCellIndexB = strongLinkedCellIndexBitSetB.AsSingleCellIndex();
                        System.Diagnostics.Debug.WriteLine($"Coloring: {rowA.ToHouseName()}, (A){strongLinkedCellIndexA.ToFriendlyString()}-(B){strongLinkedCellIndexB.ToFriendlyString()}");
#endif
                        success = true;
                    }
                    else
                    {
#if TRACE_COLORING
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnA.ToHouseName()}, (A){strongLinkedCellIndexA.ToFriendlyString()}-[{rowHouseBitSet.GetPopCount()}]-");
#endif
                    }
                }

                if (blockHouseBitSet.GetPopCount() == 2)
                {
                    var strongLinkedCellIndexBitSetB = blockHouseBitSet & ~strongLinkedCellIndexA.ToCellIndexBitSet() & paintedCellIndexBitSetB;
                    if (strongLinkedCellIndexBitSetB.IsSingleBit())
                    {
#if TRACE_COLORING
                        var strongLinkedCellIndexB = strongLinkedCellIndexBitSetB.AsSingleCellIndex();
                        System.Diagnostics.Debug.WriteLine($"Coloring: {rowA.ToHouseName()}, (A){strongLinkedCellIndexA.ToFriendlyString()}-(B){strongLinkedCellIndexB.ToFriendlyString()}");
#endif
                        success = true;
                    }
                    else
                    {
#if TRACE_COLORING
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnA.ToHouseName()}, (A){strongLinkedCellIndexA.ToFriendlyString()}-[{blockHouseBitSet.GetPopCount()}]-");
#endif
                    }
                }

                if (!success)
                    throw new ApplicationException();

                scanningpaintedCellIndexBitSetA &= ~strongLinkedCellIndexA.ToCellIndexBitSet();
            }

            for (var scanningpaintedCellIndexBitSetB = paintedCellIndexBitSetB; scanningpaintedCellIndexBitSetB.IsAny();)
            {
                var strongLinkedCellIndexB = scanningpaintedCellIndexBitSetB.GetOneCellIndex();
                var (columnB, rowB, blockB) = SudokuBoardCellGeometry.GetColumnRowBlock(strongLinkedCellIndexB);
                var columnHouseBitMaskB = columnB.GetColumnHouseBitMask();
                var rowHouseBitMaskB = rowB.GetRowHouseBitMask();
                var blockHouseBitMaskB = blockB.GetBlockHouseBitMask();
                var columnHouseBitSet = souceCellIndexBitSet & columnHouseBitMaskB;
                var rowHouseBitSet = souceCellIndexBitSet & rowHouseBitMaskB;
                var blockHouseBitSet = souceCellIndexBitSet & blockHouseBitMaskB;
                var success = false;
                if (columnHouseBitSet.GetPopCount() == 2)
                {
                    var strongLinkedCellIndexBitSetA = columnHouseBitSet & ~strongLinkedCellIndexB.ToCellIndexBitSet() & paintedCellIndexBitSetA;
                    if (strongLinkedCellIndexBitSetA.IsSingleBit())
                    {
#if TRACE_COLORING
                        var strongLinkedCellIndexA = strongLinkedCellIndexBitSetA.AsSingleCellIndex();
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnB.ToHouseName()}, (B){strongLinkedCellIndexB.ToFriendlyString()}-(A){strongLinkedCellIndexA.ToFriendlyString()}");
#endif
                        success = true;
                    }
                    else
                    {
#if TRACE_COLORING
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnB.ToHouseName()}, (B){strongLinkedCellIndexB.ToFriendlyString()}-[{columnHouseBitSet.GetPopCount()}]--");
#endif
                    }
                }

                if (rowHouseBitSet.GetPopCount() == 2)
                {
                    var strongLinkedCellIndexBitSetA = rowHouseBitSet & ~strongLinkedCellIndexB.ToCellIndexBitSet() & paintedCellIndexBitSetA;
                    if (strongLinkedCellIndexBitSetA.IsSingleBit())
                    {
#if TRACE_COLORING
                        var strongLinkedCellIndexA = strongLinkedCellIndexBitSetA.AsSingleCellIndex();
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnB.ToHouseName()}, (B){strongLinkedCellIndexB.ToFriendlyString()}-(A){strongLinkedCellIndexA.ToFriendlyString()}");
#endif
                        success = true;
                    }
                    else
                    {
#if TRACE_COLORING
                        System.Diagnostics.Debug.WriteLine($"Coloring: {columnB.ToHouseName()}, (B){strongLinkedCellIndexB.ToFriendlyString()}-[{rowHouseBitSet.GetPopCount()}]-");
#endif
                    }
                }

                if (blockHouseBitSet.GetPopCount() == 2)
                {
                    var strongLinkedCellIndexBitSetA = blockHouseBitSet & ~strongLinkedCellIndexB.ToCellIndexBitSet() & paintedCellIndexBitSetA;
                    if (strongLinkedCellIndexBitSetA.IsSingleBit())
                    {
#if TRACE_COLORING
                        var strongLinkedCellIndexA = strongLinkedCellIndexBitSetA.AsSingleCellIndex();
                        System.Diagnostics.Debug.WriteLine($"Coloring: {blockB.ToHouseName()}, (B){strongLinkedCellIndexB.ToFriendlyString()}-(A){strongLinkedCellIndexA.ToFriendlyString()}");
#endif
                        success = true;
                    }
                    else
                    {
#if TRACE_COLORING
                        System.Diagnostics.Debug.WriteLine($"Coloring: {blockB.ToHouseName()}, (B){strongLinkedCellIndexB.ToFriendlyString()}-[{rowHouseBitSet.GetPopCount()}]-");
#endif
                    }
                }

                if (!success)
                    throw new ApplicationException();

                scanningpaintedCellIndexBitSetB &= ~strongLinkedCellIndexB.ToCellIndexBitSet();
            }
        }
#endif
    }
}
