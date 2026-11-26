using System;

namespace Game.SudokuSolver
{
    /// <summary>
    /// 数独の盤面の配置や解法に関するオプションフラグの列挙体です。
    /// </summary>
    [Flags]
    public enum SudokuGameBoardOptions
    {
        /// <summary>
        /// オプションなし
        /// </summary>
        None = 0,

        /// <summary>
        /// 解の一意性を前提とする定石を使用しない。
        /// </summary>
        DoNotUseMethodsAssumingSolutionUniqueness = 1 << 0,
    }
}
