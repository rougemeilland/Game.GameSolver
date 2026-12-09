using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.SudokuSolver.Operations.ExtremeClass
{
    /// <summary>
    /// エンプティ・レクタングルと二重エンプティ・レクタングルのオペレーションのクラスです。
    /// </summary>
    internal sealed class EmptyRectangleOperation
        : SudokuBoardRemoveCellNoteOperation
    {
        private EmptyRectangleOperation(
            bool isDualEmptyRectangle,
            IEnumerable<SudokuBoardCellPositionDigit> excludedCellNotes,
            IEnumerable<(SudokuBoardCellIndex cellIndex, SudokuBoardCellBackgroundEffect effect)> cellBackgroundEffects,
            IEnumerable<(SudokuBoardCellPositionDigit cellNote, SudokuBoardCellNoteEffect effect)> cellNoteEffects,
            Func<string> descriptionBuilder)
            : base(
                    isDualEmptyRectangle ? "二重エンプティ・レクタングル (Dual Empty Rectangle)" : "エンプティ・レクタングル (Empty Rectangle)",
                  SudokuBoardDifficultyLevel.Extreme,
                  excludedCellNotes,
                  cellBackgroundEffects,
                  cellNoteEffects,
                  descriptionBuilder)
        {
        }

        /// <summary>
        /// 指定された盤面に対して可能なエンプティ・レクタングルまたは二重エンプティ・レクタングルの適用方法の詳細を列挙します。
        /// </summary>
        /// <param name="ws">
        /// 盤面の状態を示す <see cref="SudokuBoardWorkspace"/> オブジェクトです。
        /// </param>
        /// <returns>
        /// エンプティ・レクタングルまたは二重エンプティ・レクタングルの適用方法の詳細を示す <see cref="SudokuBoardOperation"/> オブジェクトのシーケンスを返します。
        /// エンプティ・レクタングルと二重エンプティ・レクタングルの何れも適用可能ではない場合は、空のシーケンスを返します。
        /// </returns>
        public static IEnumerable<SudokuBoardOperation> EnumerateMatchedPatterns(SudokuBoardWorkspace ws)
        {
            // 【論拠】
            // ある数字 D とあるブロック Blk と Blk と交差する行 Row1 と列 Col1 について
            // 1) Blk ∖ Col1 ∖ Row1 に属し数字の候補 D を持つセルが存在せず、かつ
            // 2) Blk ∩ Row1 ∖ Col1 に属し数字の候補 D を持つセルが一つ以上存在し、かつ
            // 3) Blk ∩ Col1 ∖ Row1 に属し数字の候補 D を持つセルが一つ以上存在し、かつ
            // 4) Blk と交差しない行 Row2 において数字 D を候補に持つセル (Cell1, Cell2) が二つだけ存在し 、かつ
            // 5) Cell1 が Col1 に存在する場合。
            //  => Cell2 に数字 D が入るかどうかの仮定をする。
            //     a) Cell2 に数字 D が入る場合
            //      => Cell2 とハウスを共有する他のセルには数字 D は入り得ない。
            //     b) (a) ではない場合、つまり Cell2 に数字 D が入らない場合
            //      => Row2 に数字 D が入り得るセルは Cell2 の他には Cell1 しかないので、Cell1 に D が入る。
            //      => Cell1 に D が入るので、Col1 の他のセルには D は入り得ない。
            //      => Blk において Blk ∩ Col1 の各セルは数字 D が入り得ず、他に数字 D が入り得るのは Blk ∩ Row1∖ Col1 の各セルのみなので、それらの何れかに数字 D が入る。
            //      => Blk ∩ Row1∖ Col1 の何れかのセルに数字 D が入るので、少なくとも Row1 ∖ Blk のセルには数字 D は入り得ない。
            //    (a) と (b) の何れが成立するにしろ、以下の条件を満たすセルの数字は D ではあり得ないので、そのセルの数字の候補から D を排除できる。
            //    排除条件1) Cell2 とハウスを共有し、かつ
            //    排除条件2) Row1 ∖ Blk に属するセル。
            //    Cell2 は Blk とは交差しない行 Row2 にあるので、Cell2 が属する列を Col2 とすると、排除対象のセルは Row1 とCol2 の交差点のひとつのセルのみである。
            // ※ 二重エンプティ・レクタングルについて
            //    上記の排除対象のセルを Cell3 とする。
            //    Col2 において数字の候補に D を持つセルが Cell2 と Cell3 のみである場合、前述の論法を利用して Cell3 だけではなく Cell1 の数字の候補からも D を排除できることを導くことが出来る。
            // ※ 上記の論法は行と列を言い換えても成立する。

            for (var digit = SudokuBoardCellDigit.MinValue; digit <= SudokuBoardCellDigit.MaxValue; ++digit)
            {
                var allCellIndexBitSet = ws.GetUndeterminedCellIndexBitSet(digit);
                for (var block = SudokuBoardCellBlock.MinValue; block <= SudokuBoardCellBlock.MaxValue; ++block)
                {
                    var blockHouseBitMask = SudokuBoardCellGeometry.GetBlockCellIndexBitSet(block);
                    for (var blockRowOffset = SudokuBoardCellBlockRow.MinValue; blockRowOffset <= SudokuBoardCellBlockRow.MaxValue; ++blockRowOffset)
                    {
                        var row = SudokuBoardCellGeometry.GetRow(block, blockRowOffset);
                        var rowHouseBitMask = SudokuBoardCellGeometry.GetRowCellIndexBitSet(row);
                        for (var blockColumnOffset = SudokuBoardCellBlockColumn.MinValue; blockColumnOffset <= SudokuBoardCellBlockColumn.MaxValue; ++blockColumnOffset)
                        {
                            var column = SudokuBoardCellGeometry.GetColumn(block, blockColumnOffset);
                            var columnHouseBitMask = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(column);
                            if (IsFormedEmptyRectangleBlock(allCellIndexBitSet, blockHouseBitMask, rowHouseBitMask, columnHouseBitMask))
                            {
                                // block 内の数字の候補 digit を含むセルの配置がエンプティ・レクタングルの条件を満たしている。

                                // row:= brock と交差する行 (intersectedCell1 を含む)
                                // column:= block と交差する列 (intersectedCell2 を含む)
                                // anotherRow:= block と交差しない行 (intersectedCell2, intersectedCell3 を含む)
                                // anotherColumn:= block と交差しない列: (intersectedCell1, intersectedCell3 を含む)
                                // intersectedCell1:= row と anotherColumn の交差点にあるセル
                                // intersectedCell2:= column と anotherRow の交差点にあるセル
                                // intersectedCell3:= anotherColumn と anotherRow の交差点にあるセル
                                // rowOutsideBlock:= row  のうち block と交差しない部分
                                // columnOutsideBlock:= column のうち block と交差しない部分
                                // ※ エンプティ・レクタングルの成立条件
                                // 1) intersectedCell1, intersectedCell2, intersectedCell3 の三つ全てのセルの数字の候補に digit が含まれており、かつ
                                // 2) 以下の何れかの条件が成立した場合。(両方成立した場合は二重エンプティレクタングルが成立する)
                                //   a) anotherRow において数字の候補に digit が含まれるセルが intersectedCell2, intersectedCell3 の二つのみである。
                                //      => この場合 intersectedCell1 の数字の候補 digit が排除対象となる。
                                //   b) anotherColumn において数字の候補に digit が含まれるセルが intersectedCell1, intersectedCell3 の二つのみである。
                                //      => この場合 intersectedCell2 の数字の候補 digit が排除対象となる。

                                var rowOutsideBlockBitSet = allCellIndexBitSet & rowHouseBitMask & ~blockHouseBitMask;
                                var columnOutsideBlockBitSet = allCellIndexBitSet & columnHouseBitMask & ~blockHouseBitMask;

                                if (rowOutsideBlockBitSet != 0 && columnOutsideBlockBitSet != 0)
                                {
                                    // rowOutsideBlock とcolumnOutsideBlock のどちらにも digit を数字の候補に含むセルが一つ以上存在する。

                                    // rowOutsideBlock で 数字の候補 D を含むセルを走査して anotherColumn を探す
                                    for (var scannedRowOutsideBlockBitSet = rowOutsideBlockBitSet; scannedRowOutsideBlockBitSet != 0;)
                                    {
                                        var intersectedCellIndex1 = scannedRowOutsideBlockBitSet.GetOneCellIndex();
                                        var anotherColumn = SudokuBoardCellGeometry.GetColumn(intersectedCellIndex1);
                                        var anotherColumnHouseBitMask = SudokuBoardCellGeometry.GetColumnCellIndexBitSet(anotherColumn);
                                        var anotherColumnHouseBitSet = allCellIndexBitSet & anotherColumnHouseBitMask;
#if DEBUG
                                        System.Diagnostics.Debug.Assert(anotherColumnHouseBitSet.GetPopCount() >= 1);
#endif

                                        // エンプティ・レクタングルの成立のためには anotherColumn に数字の候補に digit 含むセルが 2個 以上存在しなければならない。
                                        if (anotherColumnHouseBitSet.GetPopCount() >= 2)
                                        {

                                            // columnOutsideBlock で 数字の候補 D を含むセルを走査して anotherRow を探す
                                            for (var scannedColumnOutsideBlockBitSet = columnOutsideBlockBitSet; scannedColumnOutsideBlockBitSet != 0;)
                                            {
                                                var intersectedCellIndex2 = scannedColumnOutsideBlockBitSet.GetOneCellIndex();
                                                var anotherRow = SudokuBoardCellGeometry.GetRow(intersectedCellIndex2);
                                                var anotherRowHouseBitMask = SudokuBoardCellGeometry.GetRowCellIndexBitSet(anotherRow);
                                                var anotherRowHouseBitSet = allCellIndexBitSet & anotherRowHouseBitMask;
#if DEBUG
                                                System.Diagnostics.Debug.Assert(anotherRowHouseBitSet.GetPopCount() >= 1);
#endif

                                                // エンプティ・レクタングルの成立のためには anotherRow に数字の候補に digit 含むセルが 2個 以上存在しなければならない。
                                                if (anotherRowHouseBitSet.GetPopCount() >= 2)
                                                {

                                                    var intersectedCellBitMask3 = anotherColumnHouseBitMask & anotherRowHouseBitMask;
#if DEBUG
                                                    System.Diagnostics.Debug.Assert(intersectedCellBitMask3.IsSingleBit());
#endif
                                                    var intersectedCellIndex3 = intersectedCellBitMask3.AsSingleCellIndex();

                                                    if ((allCellIndexBitSet & intersectedCellBitMask3) != 0)
                                                    {
                                                        // anotherColumn と anotherRow の交差点にあるセル intersectedCellIndex3 の数字の候補に digit が含まれている。
                                                        // => intersectedCell1, intersectedCell2, intersectedCell3 の全てのセルの数字の候補に digit が含まれている。

                                                        if (anotherColumnHouseBitSet.GetPopCount() == 2)
                                                        {
                                                            if (anotherRowHouseBitSet.GetPopCount() == 2)
                                                            {
                                                                // anotherRow と anotherColumn のどちらでも数字の候補に digit が含まれるセルの個数が 2 個である。
                                                                // => 二重エンプティ・レクタングルが成立し、intersectedCellIndex1 と intersectedCellIndex2 が排除対象となる。

                                                                yield return
                                                                    MatchPatternByHouseForDualEmptyRectangle(
                                                                        digit,
                                                                        allCellIndexBitSet & (blockHouseBitMask | anotherColumnHouseBitMask | anotherRowHouseBitMask),
                                                                        blockHouseBitMask,
                                                                        anotherColumnHouseBitMask | anotherRowHouseBitMask,
                                                                        columnHouseBitMask | rowHouseBitMask,
                                                                        intersectedCellIndex1.ToCellIndexBitSet() | intersectedCellIndex2.ToCellIndexBitSet(),
                                                                        intersectedCellIndex1,
                                                                        intersectedCellIndex2,
                                                                        intersectedCellIndex3,
                                                                        block.ToHouseName(),
                                                                        column.ToHouseName(),
                                                                        row.ToHouseName(),
                                                                        anotherColumn.ToHouseName(),
                                                                        anotherRow.ToHouseName());
                                                            }
                                                            else
                                                            {
                                                                // anotherColumn でだけ数字の候補に digit が含まれるセルの個数が 2 個である。
                                                                // => エンプティ・レクタングルが成立し、intersectedCell2 が排除対象となる。

                                                                yield return
                                                                    MatchPatternByHouseForEmptyRectangle(
                                                                        digit,
                                                                        allCellIndexBitSet & (blockHouseBitMask | anotherColumnHouseBitMask),
                                                                        blockHouseBitMask,
                                                                        anotherColumnHouseBitMask,
                                                                        columnHouseBitMask | rowHouseBitMask | anotherRowHouseBitMask,
                                                                        intersectedCellIndex2.ToCellIndexBitSet(),
                                                                        intersectedCellIndex1,
                                                                        intersectedCellIndex3,
                                                                        intersectedCellIndex2,
                                                                        block.ToHouseName(),
                                                                        row.ToHouseName(),
                                                                        column.ToHouseName(),
                                                                        anotherColumn.ToHouseName(),
                                                                        anotherRow.ToHouseName());
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (anotherRowHouseBitSet.GetPopCount() == 2)
                                                            {
                                                                // anotherRow でだけ数字の候補に digit が含まれるセルの個数が 2 個である。
                                                                // => エンプティ・レクタングルが成立し、intersectedCell1 が排除対象となる。

                                                                yield return
                                                                    MatchPatternByHouseForEmptyRectangle(
                                                                        digit,
                                                                        allCellIndexBitSet & (blockHouseBitMask | anotherRowHouseBitMask),
                                                                        blockHouseBitMask,
                                                                        anotherRowHouseBitMask,
                                                                        columnHouseBitMask | rowHouseBitMask | anotherColumnHouseBitMask,
                                                                        intersectedCellIndex1.ToCellIndexBitSet(),
                                                                        intersectedCellIndex2,
                                                                        intersectedCellIndex3,
                                                                        intersectedCellIndex1,
                                                                        block.ToHouseName(),
                                                                        column.ToHouseName(),
                                                                        row.ToHouseName(),
                                                                        anotherRow.ToHouseName(),
                                                                        anotherColumn.ToHouseName());
                                                            }
                                                            else
                                                            {
                                                                // anotherRow と anotherColumn のどちらでも数字の候補に digit が含まれるセルの個数が 2 個ではない。
                                                                // エンプティ・レクタングルは成立しない。

                                                                // NOP
                                                            }
                                                        }
                                                    }
                                                }

                                                scannedColumnOutsideBlockBitSet &= ~intersectedCellIndex2.ToCellIndexBitSet();
                                            }
                                        }

                                        scannedRowOutsideBlockBitSet &= ~intersectedCellIndex1.ToCellIndexBitSet();
                                    }
                                }
                            }
                        }
                    }
                }
            }

            static bool IsFormedEmptyRectangleBlock(UInt128 allCellIndexBitSet, UInt128 blockHouseBitMask, UInt128 rowHouseBitMask, UInt128 columnHouseBitMask)
            {
                var blockCellIndexBitSet = allCellIndexBitSet & blockHouseBitMask;
                return
                    (blockCellIndexBitSet & ~(rowHouseBitMask | columnHouseBitMask)) == 0
                    && (blockCellIndexBitSet & rowHouseBitMask & ~columnHouseBitMask) != 0
                    && (blockCellIndexBitSet & columnHouseBitMask & ~rowHouseBitMask) != 0;
            }

            static SudokuBoardOperation MatchPatternByHouseForEmptyRectangle(
                SudokuBoardCellDigit digit,
                UInt128 allKeyCellIndexBitSet,
                UInt128 blockHouseBitMask,
                UInt128 strongLinkHouseBitMask,
                UInt128 weakLinkHouseMask,
                UInt128 excludableCellIndexBitSet,
                SudokuBoardCellIndex strongLinkedLineCellIndex1,
                SudokuBoardCellIndex strongLinkedLineCellIndex2,
                SudokuBoardCellIndex excludableCellIndex,
                string blockHouseName,
                string bridgeLineBetweenStrongLinkLineAndBlockHouseName,
                string bridgeLineBetweenExcludableCellAndAndBlockHouseName,
                string strongLinkedLineOutsideBlockHouseName,
                string weakLinkedLineOutsideBlockHouseName)
            {
                return
                    new EmptyRectangleOperation(
                        false,
                        excludableCellIndexBitSet.EnumerateAsCellNotes(digit),
                        allKeyCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((strongLinkHouseBitMask & ~allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                            .Concat((weakLinkHouseMask & ~strongLinkHouseBitMask & ~allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseBitMask & ~weakLinkHouseMask & ~allKeyCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4))
                            .Concat(excludableCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        (allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellNotes(digit).ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                        GetDescriptionBuilder(
                            digit,
                            strongLinkedLineCellIndex1,
                            strongLinkedLineCellIndex2,
                            excludableCellIndex,
                            blockHouseName,
                            bridgeLineBetweenStrongLinkLineAndBlockHouseName,
                            bridgeLineBetweenExcludableCellAndAndBlockHouseName,
                            strongLinkedLineOutsideBlockHouseName,
                            weakLinkedLineOutsideBlockHouseName));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit digit,
                    SudokuBoardCellIndex strongLinkedLineCellIndex1,
                    SudokuBoardCellIndex strongLinkedLineCellIndex2,
                    SudokuBoardCellIndex excludableCellIndex,
                    string blockHouseName,
                    string bridgeLineBetweenStrongLinkLineAndBlockHouseName,
                    string bridgeLineBetweenExcludableCellAndAndBlockHouseName,
                    string strongLinkedLineOutsideBlockHouseName,
                    string weakLinkedLineOutsideBlockHouseName)
                {
                    return
                        () =>
                        {
                            var digitText = digit.ToCellDigitText();
                            var strongLinkedLineCellPositionText1 = strongLinkedLineCellIndex1.ToFriendlyString();
                            var strongLinkedLineCellPositionText2 = strongLinkedLineCellIndex2.ToFriendlyString();
                            var excludableCellPositionText = excludableCellIndex.ToFriendlyString();
                            return
                                $"数字 {digitText} に着目します。\n" +
                                $"以下の条件が成立しているので、エンプティ・レクタングルが成立しています。\n" +
                                $"1) {blockHouseName}で数字の候補 {digitText} があるマスは{bridgeLineBetweenStrongLinkLineAndBlockHouseName}または{bridgeLineBetweenExcludableCellAndAndBlockHouseName}に収まっており、かつ\n" +
                                $"2) {strongLinkedLineOutsideBlockHouseName}には数字の候補に {digitText} が存在するマスが{bridgeLineBetweenStrongLinkLineAndBlockHouseName}との交差点を含めてちょうど二つだけあり、かつ\n" +
                                $"3) {weakLinkedLineOutsideBlockHouseName}で少なくとも{bridgeLineBetweenExcludableCellAndAndBlockHouseName}との交差点と{strongLinkedLineOutsideBlockHouseName}との交差点の二つのマスの数字の候補に {digitText} が存在する。\n" +
                                $"\n" +
                                $"まず、「{strongLinkedLineCellPositionText2}のマスの数字が {digitText} であるかどうか」の仮定をしてみます。\n" +
                                $"a) {strongLinkedLineCellPositionText2}のマスの数字が {digitText} である場合、" +
                                $"少なくとも{weakLinkedLineOutsideBlockHouseName}の{strongLinkedLineCellPositionText2}以外のマスには {digitText} は入り得ません。\n" +
                                $"b) (a) ではない、つまり{strongLinkedLineCellPositionText2}のマスの数字が {digitText} ではない場合、" +
                                $"{strongLinkedLineOutsideBlockHouseName}で{strongLinkedLineCellPositionText2}のマスの他に {digitText} が入り得るのは{strongLinkedLineCellPositionText1}のマスだけなので、" +
                                $"{strongLinkedLineCellPositionText1}のマスに {digitText} が入り、" +
                                $"{bridgeLineBetweenStrongLinkLineAndBlockHouseName}の他のマスには {digitText} は入り得ません。\n" +
                                $"そして{blockHouseName}において{bridgeLineBetweenStrongLinkLineAndBlockHouseName}以外に {digitText} が入り得るのは{bridgeLineBetweenExcludableCellAndAndBlockHouseName}のマスだけなので、" +
                                $"{blockHouseName}と{bridgeLineBetweenExcludableCellAndAndBlockHouseName}の交差部分の何れかのマスに {digitText} が入り、" +
                                $"{bridgeLineBetweenExcludableCellAndAndBlockHouseName}の他のマスには {digitText} は入り得ません。\n" +
                                $"\n" +
                                $"何れにしろ{weakLinkedLineOutsideBlockHouseName}と{bridgeLineBetweenExcludableCellAndAndBlockHouseName}の交差点にある{excludableCellPositionText}のマスには {digitText} は入り得ないので、" +
                                $"{excludableCellPositionText}のマスの数字の候補から {digitText} を排除します。";
                        };
                }
            }

            static SudokuBoardOperation MatchPatternByHouseForDualEmptyRectangle(
                SudokuBoardCellDigit digit,
                UInt128 allKeyCellIndexBitSet,
                UInt128 blockHouseBitMask,
                UInt128 strongLinkHouseBitMask,
                UInt128 weakLinkHouseMask,
                UInt128 excludableCellIndexBitSet,
                SudokuBoardCellIndex intersectedCellIndex1,
                SudokuBoardCellIndex intersectedCellIndex2,
                SudokuBoardCellIndex intersectedCellIndex3,
                string blockHouseName,
                string columnHouseName,
                string rowHouseName,
                string anotherColumnHouseName,
                string anotherRowHouseName)
            {
                return
                    new EmptyRectangleOperation(
                        true,
                        excludableCellIndexBitSet.EnumerateAsCellNotes(digit),
                        allKeyCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType1)
                            .Concat((strongLinkHouseBitMask & ~allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType2))
                            .Concat((weakLinkHouseMask & ~strongLinkHouseBitMask & ~allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType3))
                            .Concat((blockHouseBitMask & ~weakLinkHouseMask & ~allKeyCellIndexBitSet).EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.PositivelyHighlightedType4))
                            .Concat(excludableCellIndexBitSet.EnumerateAsCellBackgroundEffects(SudokuBoardCellBackgroundEffect.NegativelyHighlighted)),
                        (allKeyCellIndexBitSet & ~excludableCellIndexBitSet).EnumerateAsCellNotes(digit).ToCellNoteEffects(SudokuBoardCellNoteEffect.PrimaryPositivelyHighlighted),
                        GetDescriptionBuilder(
                            digit,
                            intersectedCellIndex1,
                            intersectedCellIndex2,
                            intersectedCellIndex3,
                            blockHouseName,
                            columnHouseName,
                            rowHouseName,
                            anotherColumnHouseName,
                            anotherRowHouseName));

                static Func<string> GetDescriptionBuilder(
                    SudokuBoardCellDigit digit,
                    SudokuBoardCellIndex intersectedCellIndex1,
                    SudokuBoardCellIndex intersectedCellIndex2,
                    SudokuBoardCellIndex intersectedCellIndex3,
                    string blockHouseName,
                    string columnHouseName,
                    string rowHouseName,
                    string anotherColumnHouseName,
                    string anotherRowHouseName)
                {
                    return
                        () =>
                        {
                            var digitText = digit.ToCellDigitText();
                            var intersectedCellPositionText1 = intersectedCellIndex1.ToFriendlyString();
                            var intersectedCellPositionText2 = intersectedCellIndex2.ToFriendlyString();
                            var intersectedCellPositionText3 = intersectedCellIndex3.ToFriendlyString();
                            return
                                $"数字 {digitText} に着目します。\n" +
                                $"以下の条件が成立しているので、二重エンプティ・レクタングルが成立しています。\n" +
                                $"1) {blockHouseName}で数字の候補 {digitText} があるマスは{columnHouseName}または{rowHouseName}に収まっており、かつ\n" +
                                $"2) {anotherRowHouseName}で数字の候補に {digitText} が存在するマスは{columnHouseName}との交差点を含めてちょうど二つだけあり、かつ\n" +
                                $"3) {anotherColumnHouseName}で数字の候補に {digitText} が存在するマスは{rowHouseName}との交差点と{anotherRowHouseName}との交差点の二つのみである。\n" +
                                $"\n" +
                                $"仮に、「{intersectedCellPositionText3}のマスに {digitText} が入らない」と仮定します。\n" +
                                $"{anotherRowHouseName}で{intersectedCellPositionText3}のマスの他に {digitText} が入り得るのは{intersectedCellPositionText2}のマスだけなので、" +
                                $"{intersectedCellPositionText2}のマスに {digitText} が入り、" +
                                $"{columnHouseName} の他のマスには {digitText} は入り得ません。\n" +
                                $"同様に、" +
                                $"{anotherColumnHouseName}で{intersectedCellPositionText3}のマスの他に {digitText} が入り得るのは{intersectedCellPositionText1}のマスだけなので、" +
                                $"{intersectedCellPositionText1}のマスに {digitText} が入り、" +
                                $"{rowHouseName} の他のマスには {digitText} は入り得ません。\n" +
                                $"その結果{blockHouseName}で {digitText} が入り得るマスがなくなってしまうので、" +
                                $"仮定「{intersectedCellPositionText3}のマスに {digitText} が入らない」の誤り、" +
                                $"つまり{intersectedCellPositionText3}のマスには必ず {digitText} が入るということになります。\n" +
                                $"\n" +
                                $"したがって、" +
                                $"{anotherColumnHouseName}と{anotherRowHouseName}の{intersectedCellPositionText3}以外のマス ({intersectedCellPositionText1}と{intersectedCellPositionText2}) に {digitText} は入り得ないので、" +
                                $"それらのマスの数字の候補から {digitText} を排除します。";
                        };
                }
            }
        }
    }
}
