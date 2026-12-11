using System;
using Game.GameSolver;

namespace Game.SudokuSolver
{
    /// <summary>
    /// 数独の盤面のクラスです。
    /// </summary>
    public class SudokuGameBoard
        : GameBoard<SudokuBoardState, SudokuBoardOperation>
    {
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
        public SudokuGameBoard(string sudokuBoardLayout,
            SudokuBoardOperationType highPriorityOperation = SudokuBoardOperationType.None,
            string initialExcludedCellNotes = "",
            SudokuGameBoardOptions options = SudokuGameBoardOptions.None)
            : base(CreateInitialState(sudokuBoardLayout, highPriorityOperation, initialExcludedCellNotes, options))
        {
        }

        internal SudokuGameBoard(SudokuBoardState sourceState, SudokuBoardCellIndex determinedCellIndex, SudokuBoardCellDigit determinedCellDigit)
            : base(CreateInitialState(sourceState, determinedCellIndex, determinedCellDigit))
        {
        }

        /// <summary>
        /// 数独の盤面の解を求めます。
        /// </summary>
        /// <param name="maxSolutionCount">
        /// 求める解答の数の最大値です。
        /// </param>
        /// <returns>
        /// 数独の解を示す <see cref="SudokuSolutionCollection"/> オブジェクトを返します。
        /// </returns>
        public SudokuSolutionCollection Solve(int maxSolutionCount = 100)
            => new(SolveCore(maxSolutionCount));

        private static Lazy<SudokuBoardState> CreateInitialState(string sudokuBoardLayout,
            SudokuBoardOperationType highPriorityOperation,
            string initialExcludedCellNotes,
            SudokuGameBoardOptions options)
            => new(() => new SudokuBoardState(sudokuBoardLayout, highPriorityOperation, initialExcludedCellNotes, options));

        private static Lazy<SudokuBoardState> CreateInitialState(SudokuBoardState source, SudokuBoardCellIndex determinedCellIndex, SudokuBoardCellDigit determinedCellDigit)
            => new(() => new SudokuBoardState(source, determinedCellIndex, determinedCellDigit));
    }
}
