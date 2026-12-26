namespace Game.SudokuSolver
{
    /// <summary>
    /// 数独の定石の種類を示す列挙体です。
    /// </summary>
    public enum SudokuBoardOperationType
    {
        /// <summary>
        /// None
        /// </summary>
        None = 0,

        #region BeginnerClass

        /// <summary>
        /// Full House
        /// </summary>
        FullHouse,

        #endregion

        #region EasyClass

        /// <summary>
        ///  Hidden Single
        /// </summary>
        HiddenSingle,

        /// <summary>
        /// Naked Single
        /// </summary>
        NakedSingle,

        #endregion

        #region MediumClass

        /// <summary>
        /// Box Line Reduction
        /// </summary>
        BoxLineReduction,

        /// <summary>
        ///  Naked Pair
        /// </summary>
        NakedPair,

        /// <summary>
        /// Naked Triple
        /// </summary>
        NakedTriple,

        /// <summary>
        /// Pointing
        /// </summary>
        Pointing,

        #endregion

        #region HardClass

        /// <summary>
        /// BUG+1
        /// </summary>
        BivalueUniversalGravePlusOne,

        /// <summary>
        /// Hidden Pair
        /// </summary>
        HiddenPair,

        /// <summary>
        /// Naked Quad
        /// </summary>
        NakedQuad,

        /// <summary>
        /// Skyscraper
        /// </summary>
        Skyscraper,

        /// <summary>
        /// Swordfish
        /// </summary>
        Swordfish,

        /// <summary>
        /// 2 String Kite
        /// </summary>
        TwoStringKite,

        /// <summary>
        /// Unique Rectangle Type 4
        /// </summary>
        UniqueRectangleTypeFour,

        /// <summary>
        /// Unique Rectangle Type 1
        /// </summary>
        UniqueRectangleTypeOne,

        /// <summary>
        /// Unique Rectangle Type 2
        /// </summary>
        UniqueRectangleTypeTwo,

        /// <summary>
        /// X-Wing
        /// </summary>
        XWing,

        #endregion

        #region ExtremeClass

        /// <summary>
        /// Avoidable Rectangle Type 1
        /// </summary>
        AvoidableRectangleTypeOne,

        /// <summary>
        /// Avoidable Rectangle Type 2
        /// </summary>
        AvoidableRectangleTypeTwo,

        /// <summary>
        /// Coloring
        /// </summary>
        Coloring,

        /// <summary>
        /// Color Trap - Simple Coloring
        /// </summary>
        ColorTrap = Coloring,

        /// <summary>
        /// Color Wrap - Simple Coloring
        /// </summary>
        ColorWrap = Coloring,

        /// <summary>
        /// Color Wing - Multiple Coloring
        /// </summary>
        ColorWing = Coloring,

        /// <summary>
        /// Color Contradiction - Multiple Coloring
        /// </summary>
        ColorContradiction = Coloring,

        /// <summary>
        /// Dual Empty Rectangle
        /// </summary>
        DualEmptyRectangle,

        /// <summary>
        /// Empty Rectangle
        /// </summary>
        EmptyRectangle,

        /// <summary>
        /// Finned Jellyfish
        /// </summary>
        FinnedJellyfish,

        /// <summary>
        /// Finned Swordfish
        /// </summary>
        FinnedSwordfish,

        /// <summary>
        /// Finned X-Wing
        /// </summary>
        FinnedXWing,

        /// <summary>
        /// Hidden Quad
        /// </summary>
        HiddenQuad,

        /// <summary>
        /// Hidden Rectangle
        /// </summary>
        HiddenRectangle,

        /// <summary>
        /// Hidden Triple
        /// </summary>
        HiddenTriple,

        /// <summary>
        /// Jellyfish
        /// </summary>
        Jellyfish,

        /// <summary>
        /// Sashimi Jellyfish
        /// </summary>
        SashimiJellyfish,

        /// <summary>
        /// Sashimi Swordfish
        /// </summary>
        SashimiSwordfish,

        /// <summary>
        /// Sashimi X-Wing
        /// </summary>
        SashimiXWing,

        /// <summary>
        /// Unique Rectangle Type 5
        /// </summary>
        UniqueRectangleTypeFive,

        /// <summary>
        /// Unique Rectangle Type 6
        /// </summary>
        UniqueRectangleTypeSix,

        /// <summary>
        /// Unique Rectangle Type 3
        /// </summary>
        UniqueRectangleTypeThree,

        /// <summary>
        /// W-Wing
        /// </summary>
        WWing,

        /// <summary>
        /// XY-Wing
        /// </summary>
        XYWing,

        /// <summary>
        /// XYZ-Wing
        /// </summary>
        XYZWing,

        #endregion

        #region InsaneClass

        /// <summary>
        /// Su de Coq
        /// </summary>
        SueDeCoq,

        #endregion
    }
}
