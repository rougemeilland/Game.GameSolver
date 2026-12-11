using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.SudokuSolver
{
    internal interface ISudokuBoardCellsSetInitializable
    {
        bool IsDetermined(SudokuBoardCellIndex cellIndex);
        SudokuBoardCellDigit GetDeterminedCellDigit(SudokuBoardCellIndex cellIndex);
        SudokuBoardCellDigitBitSet GetCellNoteDigitBitSet(SudokuBoardCellIndex cellIndex);
        bool DetermineCell(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit);
        bool RemoveNote(SudokuBoardCellIndex cellIndex, SudokuBoardCellDigit digit);
    }
}
