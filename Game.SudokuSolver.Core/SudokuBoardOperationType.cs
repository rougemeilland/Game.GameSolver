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
        /// Unique Rectangle Type 1
        /// </summary>
        UniqueRectangleTypeOne,

        /// <summary>
        /// Unique Rectangle Type 2
        /// </summary>
        UniqueRectangleTypeTwo,

        /// <summary>
        /// Unique Rectangle Type 4
        /// </summary>
        UniqueRectangleTypeFour,

        /// <summary>
        /// X-Wing
        /// </summary>
        XWing,

        #endregion

        #region ExtremeClass

        /// <summary>
        /// Hidden Quad
        /// </summary>
        HiddenQuad,

        /// <summary>
        /// Hidden Triple
        /// </summary>
        HiddenTriple,

        /// <summary>
        /// Jellyfish
        /// </summary>
        Jellyfish,

        /// <summary>
        /// Finned X-Wing
        /// </summary>
        FinnedXWing,

        /// <summary>
        /// Sashimi X-Wing
        /// </summary>
        SashimiXWing = FinnedXWing,

        /// <summary>
        /// Finned Swordfish
        /// </summary>
        FinnedSwordfish,

        /// <summary>
        /// Sashimi Swordfish
        /// </summary>
        SashimiSwordfish = FinnedSwordfish,

        /// <summary>
        /// Finned Jellyfish
        /// </summary>
        FinnedJellyfish,

        /// <summary>
        /// Sashimi Jellyfish
        /// </summary>
        SashimiJellyfish = FinnedJellyfish,

        /// <summary>
        /// Empty Rectangle
        /// </summary>
        EmptyRectangle,

        /// <summary>
        /// Dual Empty Rectangle
        /// </summary>
        DualEmptyRectangle = EmptyRectangle,

        /// <summary>
        /// Unique Rectangle Type 3
        /// </summary>
        UniqueRectangleTypeThree,

        /// <summary>
        /// Unique Rectangle Type 5
        /// </summary>
        UniqueRectangleTypeFive,

        /// <summary>
        /// Unique Rectangle Type 6
        /// </summary>
        UniqueRectangleTypeSix,

        #endregion

        #region InsaneClass

        /// <summary>
        /// Su de Coq
        /// </summary>
        SueDeCoq,

        #endregion
    }
}
