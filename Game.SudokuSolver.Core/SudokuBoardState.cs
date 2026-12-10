using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Game.GameSolver;
using Game.SudokuSolver.Operations.Basic;
using Game.SudokuSolver.Operations.BeginnerClass;
using Game.SudokuSolver.Operations.EasyClass;
using Game.SudokuSolver.Operations.ExtremeClass;
using Game.SudokuSolver.Operations.HardClass;
using Game.SudokuSolver.Operations.InsaneClass;
using Game.SudokuSolver.Operations.MediumClass;
using Game.SudokuSolver.Operations.NonstandardClass;

namespace Game.SudokuSolver
{
    /// <summary>
    /// 数独の盤面の状態のクラスです。
    /// </summary>
    public sealed class SudokuBoardState
        : GameBoardState<SudokuBoardState, SudokuBoardOperation>
    {
        private sealed class CellCollection
            : IReadOnlySudokuBoardCellCollection
        {
            private readonly SudokuBoardCell[] _cells;

            public CellCollection(SudokuBoardCell[] cells)
            {
#if DEBUG
                System.Diagnostics.Debug.Assert(cells.Length == SudokuBoardCellIndex.MaxValue - SudokuBoardCellIndex.MinValue + 1);
#endif
                _cells = cells;
            }

            public SudokuBoardCell this[SudokuBoardCellIndex index]
            {
                get
                {
#if DEBUG
                    if (index is < SudokuBoardCellIndex.MinValue or > SudokuBoardCellIndex.MaxValue)
                        throw new ArgumentOutOfRangeException(nameof(index));
#endif

                    return _cells[index - SudokuBoardCellIndex.MinValue];
                }
            }

            public int Length => _cells.Length;
        }

        private readonly SudokuBoardCellsSet _cells;
        private readonly SudokuBoardOperationType _highPriorityOperation;
        private readonly SudokuGameBoardOptions _options;

        /// <summary>
        /// 指定されたセルの数字のコレクションによって数独の盤面の状態を初期化します。
        /// </summary>
        /// <param name="initialCellDigits">
        /// <para>
        /// 数独の初期盤面のセルの数字を示す <see cref="string"/> オブジェクトの配列です。
        /// </para>
        /// <para>
        /// <paramref name="initialCellDigits"/> のサイズは 81 でなければなりません。
        /// </para>
        /// <para>
        /// 数独の盤面のあるセルの位置が R 行 C 列である場合、それに対応する <paramref name="initialCellDigits"/> のインデックス値は R * 9 + C です。
        /// </para>
        /// <para>
        /// 配列の要素は以下の何れかでなければなりません。
        /// <list type="bullet">
        /// <item>
        /// <term>空文字列 (<see cref="string.Empty"/>)</term>
        /// <description>その位置のセルの数字が不明であることを示します。</description>
        /// </item>
        /// <item>
        /// <term>"1" から "9" までの数字の長さ 1 の文字列</term>
        /// <description>その位置のセルはその数字に確定していることを示します。</description>
        /// </item>
        /// </list>
        /// </para>
        /// </param>
        /// <param name="highPriorityOperation">
        /// 優先的に適用される手順を示す <see cref="SudokuBoardOperationType"/> 値です。
        /// 通常は、このパラメタには <see cref="SudokuBoardOperationType.None"/> を指定します。
        /// 省略時の既定値は <see cref="SudokuBoardOperationType.None"/> です。
        /// </param>
        /// <param name="initialExcludedCellNotes">
        /// <para>
        /// 初期配置と同時に排除しておかなければならないセルの数字の候補のリストを示す <see cref="string"/> オブジェクトです。省略時の既定値は空文字列です。
        /// </para>
        /// <para>
        /// この文字列のフォーマットは、"&lt;行&gt;&lt;列&gt;&lt;数字&gt;" の三つの数字をそのまま連結したものをセミコロン ';' で区切ったものです。
        /// 行、列、数字は何れも 1 から 9 までの値です。
        /// 指定するセルの数字の候補が特にない場合には空文字列を指定します。
        /// </para>
        /// </param>
        /// <param name="options">
        /// 数独の盤面および解法に関するオプションを示す <see cref="SudokuGameBoardOptions"/> 値です。省略時の既定値は <see cref="SudokuGameBoardOptions.None"/> です。
        /// </param>
        /// <exception cref="ArgumentException">
        /// <paramref name="initialCellDigits"/> のサイズが 81 ではありません。
        /// </exception>
        internal SudokuBoardState(
            ReadOnlySpan<string> initialCellDigits,
            SudokuBoardOperationType highPriorityOperation = SudokuBoardOperationType.None,
            string initialExcludedCellNotes = "",
            SudokuGameBoardOptions options = SudokuGameBoardOptions.None)
        {
            const int TOTAL_NUMBER_OF_CELLS = SudokuBoardCellIndex.MaxValue - SudokuBoardCellIndex.MinValue + 1;

#if DEBUG
            _highPriorityOperation = highPriorityOperation;
#endif

            if (initialCellDigits.Length != TOTAL_NUMBER_OF_CELLS)
                throw new ArgumentException($"The size of the Sudoku cell array must be {TOTAL_NUMBER_OF_CELLS}.", nameof(initialCellDigits));

            _cells = new SudokuBoardCellsSet(initialCellDigits);
            if (initialExcludedCellNotes.Length > 0)
            {
                foreach (var term in initialExcludedCellNotes.Split(';', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (term.Length != 3 || term[0] is < '1' or > '9' || term[1] is < '1' or > '9' || term[2] is < '1' or > '9')
                        throw new ArgumentException($"The format of '{initialExcludedCellNotes}' is incorrect.", nameof(initialExcludedCellNotes));
                    var row = term[0] - '1' + SudokuBoardCellRow.One;
                    var column = term[1] - '1' + SudokuBoardCellColumn.One;
                    var digit = term[2] - '1' + SudokuBoardCellDigit.One;
                    _ = _cells.RemoveNote(SudokuBoardCellGeometry.GetCellIndex(column, row), digit);
                }
            }

            _options = options;
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"SudokuBoardState: step={StepCount}, totalNoteCount={GetTotalCellNoteCount()}");
#endif
        }

        /// <summary>
        /// 指定された数独の解決の状況を一手進めた状態にするコンストラクタです。
        /// </summary>
        /// <param name="state">
        /// 数独の盤面の解決の元の状況を示す <see cref="SudokuBoardState"/> オブジェクトです。
        /// </param>
        /// <param name="operation">
        /// 数独の盤面に適用する定石を示す <see cref="SudokuBoardOperation"/> オブジェクトです。
        /// </param>
        internal SudokuBoardState(SudokuBoardState state, SudokuBoardOperation operation)
            : base(state, operation)
        {
            _cells = operation.Execute(state._cells);
            _highPriorityOperation = state._highPriorityOperation;
            _options = state._options;
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"SudokuBoardState: step={StepCount}, totalNoteCount={GetTotalCellNoteCount()}");
#endif
        }

        /// <summary>
        /// 指定された数独の盤面に対して指定されたセルに指定された数字を強制的に確定した状態にするコンストラクタです。
        /// </summary>
        /// <param name="state">
        /// 数独の盤面の解決の元の状況を示す <see cref="SudokuBoardState"/> オブジェクトです。
        /// </param>
        /// <param name="determinedCellIndex">
        /// 確定するセルの位置を示す <see cref="SudokuBoardCellIndex"/> 値です。
        /// </param>
        /// <param name="determinedCellDigit">
        /// 確定するセルの数字を示す <see cref="SudokuBoardCellDigit"/> 値です。
        /// </param>
        /// <exception cref="ApplicationException"></exception>
        internal SudokuBoardState(SudokuBoardState state, SudokuBoardCellIndex determinedCellIndex, SudokuBoardCellDigit determinedCellDigit)
        {
            _cells = state._cells.Clone();
            if (!_cells.DetermineCell(determinedCellIndex, determinedCellDigit))
                throw new ApplicationException();
            _highPriorityOperation = state._highPriorityOperation;
            _options = state._options;
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"SudokuBoardState: step={StepCount}, totalNoteCount={GetTotalCellNoteCount()}");
#endif
        }

        /// <summary>
        /// この盤面のセルのコレクションを取得します。
        /// </summary>
        /// <returns>
        /// セルのコレクションにアクセスするための <see cref="IReadOnlySudokuBoardCellCollection"/> オブジェクトです。
        /// </returns>
        public IReadOnlySudokuBoardCellCollection GetCells()
        {
            var cellsBuffer = new SudokuBoardCell[81];
            var cellBackgroundEffects = LatestOperation is null ? SudokuBoardOperation.EmptyCellBackgroundEffects : LatestOperation.CellBackgroundEffects;
            var cellNoteEffects = LatestOperation is null ? SudokuBoardOperation.EmptyCellNoteEffects : LatestOperation.CellNoteEffects;

            for (var cellIndex = SudokuBoardCellIndex.MinValue; cellIndex <= SudokuBoardCellIndex.MaxValue; ++cellIndex)
            {
                if (!cellBackgroundEffects.TryGetValue(cellIndex, out var backgroundEffect))
                    backgroundEffect = SudokuBoardCellBackgroundEffect.Normal;
                if (_cells.IsDetermined(cellIndex))
                {
                    var latestDeterminedCell = LatestOperation?.DeterminedCell;
                    var latestDeterminedCellIndex =
                        latestDeterminedCell is not null
                        ? (SudokuBoardCellIndex?)latestDeterminedCell.Value.CellIndex
                        : null;
                    var foregroundEffect =
                        latestDeterminedCellIndex is not null && latestDeterminedCellIndex.Value == cellIndex
                        ? SudokuBoardCellForegroundEffect.PositivelyHighlighted
                        : _cells.IsInitiallyDetermined(cellIndex)
                        ? SudokuBoardCellForegroundEffect.Normal
                        : SudokuBoardCellForegroundEffect.Updated;

                    cellsBuffer[cellIndex - SudokuBoardCellIndex.MinValue] =
                        new SudokuBoardDeterminedCell(backgroundEffect, _cells.GetDeterminedCellDigit(cellIndex), foregroundEffect);
                }
                else
                {
                    var enabledCellNoteBitSet = _cells.GetCellNoteDigitBitSet(cellIndex);
                    cellsBuffer[cellIndex - SudokuBoardCellIndex.MinValue] =
                        new SudokuBoardNotDeterminedCell(
                            backgroundEffect,
                            cellNoteDigit =>
                            {
                                if (cellNoteEffects.TryGetValue(cellIndex, cellNoteDigit, out var effect))
                                    return effect;
                                else if ((enabledCellNoteBitSet & cellNoteDigit.ToCellDigitBitSet()) != SudokuBoardCellDigitBitSet.None)
                                    return SudokuBoardCellNoteEffect.Normal;
                                else
                                    return SudokuBoardCellNoteEffect.Hidden;
                            });
                }
            }

            return new CellCollection(cellsBuffer);
        }

        /// <summary>
        /// この盤面の全ての未確定セルの数字のメモの数の合計値を求めます。
        /// </summary>
        /// <returns>
        /// 全ての未確定セルの数字のメモの数の合計値を示す <see cref="int"/> 値です。
        /// </returns>
        /// <remarks>
        /// 未確定セルの数字のメモの数の合計値は定石が適用される度に減少して盤面が完了すれば 0 になるので、進捗確認などの目的で使用することが出来ます。
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetTotalCellNoteCount() => _cells.GetTotalCellNoteCount();

        /// <inheritdoc/>
        protected override ReadOnlyMemory<uint> GenerateUniqueKeySource()
        {
            var cellsKey = _cells.Pack().AsSpan();
            var buffer = new uint[cellsKey.Length + 1];
            buffer[0] = (uint)Status;
            cellsKey.CopyTo(buffer.AsSpan(1));
            return buffer;
        }

        /// <inheritdoc/>
        protected override IEnumerable<SudokuBoardOperation> EnumerateNextOperations()
        {
            var workspace = new SudokuBoardWorkspace(_cells);
            var doNotUseMethodsAssumingUniqueSolution = (_options & SudokuGameBoardOptions.DoNotUseMethodsAssumingSolutionUniqueness) != SudokuGameBoardOptions.None;

            var operation =
                CompleteOperation.MatchPattern(workspace)
                ?? NoNoteOperation.MatchPattern(workspace);
            if (operation is not null)
                return [operation];

            #region High Priority Operation

            if (_highPriorityOperation != SudokuBoardOperationType.None)
            {
                operation =
                    (_highPriorityOperation switch
                    {
                        #region BeginnerClass
                        SudokuBoardOperationType.FullHouse => FullHouseOperation.EnumerateMatchedPatterns(workspace),
                        #endregion
                        #region EasyClass
                        SudokuBoardOperationType.HiddenSingle => HiddenSingleOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.NakedSingle => NakedSingleOperation.EnumerateMatchedPatterns(workspace),
                        #endregion
                        #region MediumClass
                        SudokuBoardOperationType.BoxLineReduction => BoxLineReductionOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.NakedPair => NakedPairOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.NakedTriple => NakedTripleOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.Pointing => PointingOperation.EnumerateMatchedPatterns(workspace),
                        #endregion
                        #region HardClass
                        SudokuBoardOperationType.BivalueUniversalGravePlusOne => BivalueUniversalGravePlusOne.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.HiddenPair => HiddenPairOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.NakedQuad => NakedQuadOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.Skyscraper => SkyscraperOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.Swordfish => SwordfishOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.TwoStringKite => TwoStringKiteOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.UniqueRectangleTypeFour => !doNotUseMethodsAssumingUniqueSolution ? UniqueRectangleTypeFourOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.UniqueRectangleTypeOne => !doNotUseMethodsAssumingUniqueSolution ? UniqueRectangleTypeOneOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.UniqueRectangleTypeTwo => !doNotUseMethodsAssumingUniqueSolution ? UniqueRectangleTypeTwoOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.XWing => XWingOperation.EnumerateMatchedPatterns(workspace),
                        #endregion
                        #region ExtremeClass
                        SudokuBoardOperationType.AvoidableRectangleTypeOne => !doNotUseMethodsAssumingUniqueSolution ? AvoidableRectangleTypeOneOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.AvoidableRectangleTypeTwo => !doNotUseMethodsAssumingUniqueSolution ? AvoidableRectangleTypeTwoOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.EmptyRectangle or SudokuBoardOperationType.DualEmptyRectangle => EmptyRectangleOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.FinnedJellyfish or SudokuBoardOperationType.SashimiJellyfish => FinnedJellyfishOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.FinnedSwordfish or SudokuBoardOperationType.SashimiSwordfish => FinnedSwordfishOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.FinnedXWing or SudokuBoardOperationType.SashimiXWing => FinnedXWingOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.HiddenQuad => HiddenQuadOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.HiddenRectangle => !doNotUseMethodsAssumingUniqueSolution ? HiddenRectangleOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.HiddenTriple => HiddenTripleOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.Jellyfish => JellyfishOperation.EnumerateMatchedPatterns(workspace),
                        SudokuBoardOperationType.UniqueRectangleTypeFive => !doNotUseMethodsAssumingUniqueSolution ? UniqueRectangleTypeFiveOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.UniqueRectangleTypeSix => !doNotUseMethodsAssumingUniqueSolution ? UniqueRectangleTypeSixOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.UniqueRectangleTypeThree => !doNotUseMethodsAssumingUniqueSolution ? UniqueRectangleTypeThreeOperation.EnumerateMatchedPatterns(workspace) : [],
                        SudokuBoardOperationType.XYWing => XYWingOperation.EnumerateMatchedPatterns(workspace),
                        #endregion
                        #region InsaneClass
                        SudokuBoardOperationType.SueDeCoq => SueDeCoqOperation.EnumerateMatchedPatterns(workspace),
                        #endregion
                        _ => [],
                    })
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
                if (operation is not null)
                    return [operation];
            }

            #endregion

            #region BeginnerClass

            operation =
                FullHouseOperation.EnumerateMatchedPatterns(workspace)
#if DEBUG
                .Select(operation =>
                {
                    System.Diagnostics.Debug.Assert(operation.Difficulty == SudokuBoardDifficultyLevel.Beginner);
                    return operation;
                })
#endif
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
            if (operation is not null)
                return [operation];

            #endregion

            #region EasyClass

            operation =
                HiddenSingleOperation.EnumerateMatchedPatterns(workspace)
                .Concat(NakedSingleOperation.EnumerateMatchedPatterns(workspace))
#if DEBUG
                .Select(operation =>
                {
                    System.Diagnostics.Debug.Assert(operation.Difficulty == SudokuBoardDifficultyLevel.Easy);
                    return operation;
                })
#endif
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
            if (operation is not null)
                return [operation];

            #endregion

            #region MediumClass

            operation =
                BoxLineReductionOperation.EnumerateMatchedPatterns(workspace)
                .Concat(NakedPairOperation.EnumerateMatchedPatterns(workspace))
                .Concat(NakedTripleOperation.EnumerateMatchedPatterns(workspace))
                .Concat(PointingOperation.EnumerateMatchedPatterns(workspace))
#if DEBUG
                .Select(operation =>
                {
                    System.Diagnostics.Debug.Assert(operation.Difficulty == SudokuBoardDifficultyLevel.Medium);
                    return operation;
                })
#endif
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
            if (operation is not null)
                return [operation];

            #endregion

            #region HardClass

            operation =
                BivalueUniversalGravePlusOne.EnumerateMatchedPatterns(workspace)
                .Concat(HiddenPairOperation.EnumerateMatchedPatterns(workspace))
                .Concat(NakedQuadOperation.EnumerateMatchedPatterns(workspace))
                .Concat(SkyscraperOperation.EnumerateMatchedPatterns(workspace))
                .Concat(SwordfishOperation.EnumerateMatchedPatterns(workspace))
                .Concat(TwoStringKiteOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, UniqueRectangleTypeFourOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, UniqueRectangleTypeOneOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, UniqueRectangleTypeTwoOperation.EnumerateMatchedPatterns(workspace))
                .Concat(XWingOperation.EnumerateMatchedPatterns(workspace))
#if DEBUG
                .Select(operation =>
                {
                    System.Diagnostics.Debug.Assert(operation.Difficulty == SudokuBoardDifficultyLevel.Hard);
                    return operation;
                })
#endif
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
            if (operation is not null)
                return [operation];

            #endregion

            #region ExtremeClass

            operation =
                Enumerable.Empty<SudokuBoardOperation>()
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, AvoidableRectangleTypeOneOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, AvoidableRectangleTypeTwoOperation.EnumerateMatchedPatterns(workspace))
                .Concat(EmptyRectangleOperation.EnumerateMatchedPatterns(workspace))
                .Concat(FinnedJellyfishOperation.EnumerateMatchedPatterns(workspace))
                .Concat(FinnedSwordfishOperation.EnumerateMatchedPatterns(workspace))
                .Concat(FinnedXWingOperation.EnumerateMatchedPatterns(workspace))
                .Concat(HiddenQuadOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, HiddenRectangleOperation.EnumerateMatchedPatterns(workspace))
                .Concat(HiddenTripleOperation.EnumerateMatchedPatterns(workspace))
                .Concat(JellyfishOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, UniqueRectangleTypeFiveOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, UniqueRectangleTypeSixOperation.EnumerateMatchedPatterns(workspace))
                .ConcatIf(!doNotUseMethodsAssumingUniqueSolution, UniqueRectangleTypeThreeOperation.EnumerateMatchedPatterns(workspace))
                .Concat(XYWingOperation.EnumerateMatchedPatterns(workspace))
#if DEBUG
                .Select(operation =>
                {
                    System.Diagnostics.Debug.Assert(operation.Difficulty == SudokuBoardDifficultyLevel.Extreme);
                    return operation;
                })
#endif
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
            if (operation is not null)
                return [operation];

            #endregion

            #region InsaneClass

            operation =
                SueDeCoqOperation.EnumerateMatchedPatterns(workspace)
#if DEBUG
                .Select(operation =>
                {
                    System.Diagnostics.Debug.Assert(operation.Difficulty == SudokuBoardDifficultyLevel.Insane);
                    return operation;
                })
#endif
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
            if (operation is not null)
                return [operation];

            #endregion

            #region InsaneClass (Last resort)

            operation =
                ForcingChainOperation.EnumerateMatchedPatterns(workspace, (determinedCellIndex, determinedCellDigit) => new SudokuGameBoard(this, determinedCellIndex, determinedCellDigit))
#if DEBUG
                .Select(operation =>
                {
                    System.Diagnostics.Debug.Assert(operation.Difficulty == SudokuBoardDifficultyLevel.Insane);
                    System.Diagnostics.Debug.Assert(operation is ForcingChainOperation);
                    return operation;
                })
#endif
                .MaxBy(operation => operation.ExcludedCellNotes.Length);
            if (operation is not null)
                return [operation];

            #endregion

            return BruteForceOperation.EnumerateMatchedPatterns(workspace);
        }

        /// <inheritdoc/>
        protected override SudokuBoardState GenerateNextState(SudokuBoardOperation operation) => new(this, operation);
    }
}
