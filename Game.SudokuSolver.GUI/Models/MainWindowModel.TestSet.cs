namespace Game.SudokuSolver.GUI.Models
{
    internal partial class MainWindowModel
    {
        private static SudokuGameBoard CreateModelForTest()
            => CreateModelForTest_Coloring8();

        #region Generic Example

        private static SudokuGameBoard CreateModelForTest_Beginner()
            => new(
                CreateBoardDigits(
                    "019062053" +
                    "547038629" +
                    "030975418" +
                    "085390201" +
                    "021084070" +
                    "704206380" +
                    "402859037" +
                    "178043592" +
                    "950021864"));

        private static SudokuGameBoard CreateModelForTest_Hardr()
            => new(
                CreateBoardDigits(
                    "600002004" +
                    "001647800" +
                    "024050076" +
                    "010506040" +
                    "402000701" +
                    "030401090" +
                    "240080010" +
                    "103205407" +
                    "500004009"));

        private static SudokuGameBoard CreateModelForTest_Fail()
            => new(
                CreateBoardDigits(
                    "000000100" +
                    "000000200" +
                    "000000300" +
                    "123456089" +
                    "000000500" +
                    "000000600" +
                    "000000700" +
                    "000000800" +
                    "000000900"));

        // とある数独アプリの広告で「IQ 240 以上でないと解けない」と謳っている問題であるが、
        // 実は 2 種類の解が存在するのでそもそも正しい数独の問題ではない。
        private static SudokuGameBoard CreateModelForTest_SudokuAppAdvertisement1()
            => new(
                CreateBoardDigits(
                    "780260000" +
                    "324009500" +
                    "160035402" +
                    "010428009" +
                    "403507000" +
                    "200603704" +
                    "900001805" +
                    "001980637" +
                    "870056901"));

        private static SudokuGameBoard CreateModelForTest_SudokuAppAdvertisement2()
            => new(
                CreateBoardDigits(
                    "600195300" +
                    "530070010" +
                    "098000067" +
                    "809060003" +
                    "703020006" +
                    "420853001" +
                    "000280079" +
                    "060030280" +
                    "007419005"));

        // BUG+n (n > 1) の実装は本当に必要かどうかの確認用
        private static SudokuGameBoard CreateModelForTest_BugPlus29()
            => new(
                CreateBoardDigits(
                    "090000005" +
                    "025609000" +
                    "610075009" +
                    "870056002" +
                    "069002050" +
                    "152094003" +
                    "537400006" +
                    "241967538" +
                    "986523741"));

        private static SudokuGameBoard CreateModelForTest_Import1() => new("1,3,6,0,0,0,2,8,9,8,7,2,3,6,9,5,1,4,4,5,9,8,1,2,7,3,6,9,4,5,6,2,3,1,7,8,7,6,1,9,8,5,4,2,3,3,2,8,7,4,1,9,6,5,2,8,0,0,0,0,6,0,0,5,0,0,2,0,6,8,0,0,6,0,7,0,0,8,3,0,2:1,3,6,45,57,47,2,8,9,8,7,2,3,6,9,5,1,4,4,5,9,8,1,2,7,3,6,9,4,5,6,2,3,1,7,8,7,6,1,9,8,5,4,2,3,3,2,8,7,4,1,9,6,5,2,8,34,145,579,47,6,59,17,5,19,4,2,37,6,8,49,17,6,19,7,14,59,8,3,459,2");

        #endregion

        #region Full House

        private static SudokuGameBoard CreateModelForTest_Fullhouse()
            => new(
                CreateBoardDigits(
                    "170906500" +
                    "059170060" +
                    "046050179" +
                    "630090715" +
                    "010307986" +
                    "798561000" +
                    "080709640" +
                    "907630851" +
                    "060005097"),
                 SudokuBoardOperationType.FullHouse);

        #endregion

        #region Naked Single

        private static SudokuGameBoard CreateModelForTest_NakedSingle1()
            => new(
                CreateBoardDigits(
                    "080043170" +
                    "160007053" +
                    "070851090" +
                    "936005741" +
                    "400070628" +
                    "027400935" +
                    "000734010" +
                    "300100067" +
                    "001560080"),
                 SudokuBoardOperationType.NakedSingle);

        private static SudokuGameBoard CreateModelForTest_NakedSingle2()
            => new(
                CreateBoardDigits(
                    "987010200" +
                    "102800900" +
                    "504090803" +
                    "678020531" +
                    "351060492" +
                    "429050687" +
                    "700080309" +
                    "005004708" +
                    "000070125"),
                 SudokuBoardOperationType.NakedSingle);

        private static SudokuGameBoard CreateModelForTest_NakedSingle3()
            => new(
                CreateBoardDigits(
                    "300050200" +
                    "009200810" +
                    "008030500" +
                    "000000000" +
                    "200060071" +
                    "074080000" +
                    "000007900" +
                    "900000145" +
                    "005000008"),
                 SudokuBoardOperationType.NakedSingle);

        private static SudokuGameBoard CreateModelForTest_NakedSingle4()
            => new(
                CreateBoardDigits(
                    "200001008" +
                    "001900400" +
                    "060030005" +
                    "430700000" +
                    "000000500" +
                    "007000104" +
                    "000000700" +
                    "900064000" +
                    "000000962"),
                 SudokuBoardOperationType.NakedSingle);

        #endregion

        #region Hidden Single

        private static SudokuGameBoard CreateModelForTest_HiddenSingle1()
            => new(
                CreateBoardDigits(
                    // '6' と '7' を交換済み
                    "207010006" +
                    "586002001" +
                    "103500807" +
                    "358974002" +
                    "629381754" +
                    "714256389" +
                    "401003905" +
                    "802600043" +
                    "935040208"),
                 SudokuBoardOperationType.HiddenSingle);

        private static SudokuGameBoard CreateModelForTest_HiddenSingle2()
            => new(
                CreateBoardDigits(
                    // '1' と '8' を交換済み
                    "007023564" +
                    "001000792" +
                    "065000318" +
                    "603004907" +
                    "798536241" +
                    "104900600" +
                    "576000420" +
                    "809000100" +
                    "012750800"),
                 SudokuBoardOperationType.HiddenSingle);

        private static SudokuGameBoard CreateModelForTest_HiddenSingle3()
            => new(
                CreateBoardDigits(
                    // '3' と '9' を交換済み
                    "206010000" +
                    "580002001" +
                    "109500806" +
                    "058364000" +
                    "723981654" +
                    "000257980" +
                    "401009305" +
                    "800700049" +
                    "000040208"),
                 SudokuBoardOperationType.HiddenSingle);

        private static SudokuGameBoard CreateModelForTest_HiddenSingle4_5()
            => new(
                CreateBoardDigits(
                    "100046098" +
                    "870000004" +
                    "000830007" +
                    "300051000" +
                    "400600000" +
                    "000400050" +
                    "900020076" +
                    "702000010" +
                    "560070040"),
                 SudokuBoardOperationType.HiddenSingle);

        private static SudokuGameBoard CreateModelForTest_HiddenSingle6()
            => new(
                CreateBoardDigits(
                    "123746598" +
                    "870012634" +
                    "600830127" +
                    "387251469" +
                    "400690080" +
                    "206480050" +
                    "900020076" +
                    "702060015" +
                    "560070040"),
                 SudokuBoardOperationType.HiddenSingle);

        #endregion

        #region Pointing

        private static SudokuGameBoard CreateModelForTest_Pointing1()
            => new(
                CreateBoardDigits(
                    "005078069" +
                    "843569712" +
                    "769200005" +
                    "501607200" +
                    "000900507" +
                    "000052601" +
                    "452896173" +
                    "008724956" +
                    "000005020"),
                 SudokuBoardOperationType.Pointing);

        private static SudokuGameBoard CreateModelForTest_Pointing2()
            => new(
                CreateBoardDigits(
                    "005078069" +
                    "843569712" +
                    "769200005" +
                    "501607200" +
                    "000900507" +
                    "000052601" +
                    "452896173" +
                    "008724956" +
                    "000135020"),
                 SudokuBoardOperationType.Pointing);

        #endregion

        #region Box Line Reduction

        private static SudokuGameBoard CreateModelForTest_BoxLineReduction1()
            => new(
                CreateBoardDigits(
                    "305100709" +
                    "980057100" +
                    "176000400" +
                    "003700501" +
                    "500016070" +
                    "701000040" +
                    "610070000" +
                    "057901600" +
                    "239000817"),
                 SudokuBoardOperationType.BoxLineReduction);

        private static SudokuGameBoard CreateModelForTest_BoxLineReduction2()
            => new(
                CreateBoardDigits(
                    "000007009" +
                    "980100047" +
                    "467589132" +
                    "000760090" +
                    "800290073" +
                    "079804001" +
                    "103002700" +
                    "008370910" +
                    "700018320"),
                 SudokuBoardOperationType.BoxLineReduction);

        #endregion

        #region Naked Pair

        private static SudokuGameBoard CreateModelForTest_NakedPair1()
            => new(
                CreateBoardDigits(
                    "000008510" +
                    "180052306" +
                    "000091208" +
                    "000003080" +
                    "348120605" +
                    "090805030" +
                    "800014763" +
                    "064030821" +
                    "000086954"),
                 SudokuBoardOperationType.NakedPair);

        private static SudokuGameBoard CreateModelForTest_NakedPair2_3()
            => new(
                CreateBoardDigits(
                    "189004673" +
                    "752361004" +
                    "436009125" +
                    "397015400" +
                    "210093750" +
                    "560000300" +
                    "641002530" +
                    "803006000" +
                    "905030000"),
                 SudokuBoardOperationType.NakedPair);

        private static SudokuGameBoard CreateModelForTest_NakedPair4()
            => new(
                CreateBoardDigits(
                    "030000200" +
                    "842513697" +
                    "150602300" +
                    "061287930" +
                    "080139026" +
                    "293456700" +
                    "025301879" +
                    "070025103" +
                    "310700002"),
                 SudokuBoardOperationType.NakedPair);

        private static SudokuGameBoard CreateModelForTest_NakedPair5()
            => new(
                CreateBoardDigits(
                    "940710006" +
                    "050000009" +
                    "000905002" +
                    "368109007" +
                    "721068090" +
                    "594070618" +
                    "480020970" +
                    "279800060" +
                    "005097004"),
                 SudokuBoardOperationType.NakedPair);

        #endregion

        #region Naked Triple

        private static SudokuGameBoard CreateModelForTest_NakedTriple1()
            => new(
                CreateBoardDigits(
                    "060000325" +
                    "300001796" +
                    "590030814" +
                    "604093102" +
                    "010002403" +
                    "230000908" +
                    "076300049" +
                    "020004637" +
                    "003000081"),
                 SudokuBoardOperationType.NakedTriple);

        private static SudokuGameBoard CreateModelForTest_NakedTriple2()
            => new(
                CreateBoardDigits(
                    "504920067" +
                    "000040052" +
                    "602750894" +
                    "200300475" +
                    "000072610" +
                    "000014230" +
                    "006235981" +
                    "329187546" +
                    "005400723"),
                 SudokuBoardOperationType.NakedTriple);

        private static SudokuGameBoard CreateModelForTest_NakedTriple3()
            => new(
                CreateBoardDigits(
                    "200000680" +
                    "389260700" +
                    "065080209" +
                    "602090408" +
                    "008604302" +
                    "700802960" +
                    "801040526" +
                    "506008190" +
                    "000006800"),
                 SudokuBoardOperationType.NakedTriple);

        private static SudokuGameBoard CreateModelForTest_NakedTriple4()
            => new(
                CreateBoardDigits(
                    "340258100" +
                    "018349500" +
                    "000716000" +
                    "080027490" +
                    "000405001" +
                    "400003600" +
                    "134902000" +
                    "960001300" +
                    "800034010"),
                 SudokuBoardOperationType.NakedTriple);

        private static SudokuGameBoard CreateModelForTest_NakedTriple5()
            => new(
                CreateBoardDigits(
                    "000809400" +
                    "480716250" +
                    "000405000" +
                    "126950007" +
                    "000273060" +
                    "007601092" +
                    "092307000" +
                    "000500720" +
                    "005102000"),
                 SudokuBoardOperationType.NakedTriple);

        #endregion

        #region Naked Quad

        private static SudokuGameBoard CreateModelForTest_NakedQuad1()
            => new(
                CreateBoardDigits(
                    "200608579" +
                    "809507040" +
                    "057094000" +
                    "005000000" +
                    "000081005" +
                    "908450700" +
                    "782345691" +
                    "403809257" +
                    "590070080"),
                 SudokuBoardOperationType.NakedQuad);

        private static SudokuGameBoard CreateModelForTest_NakedQuad2()
            => new(
                CreateBoardDigits(
                    "050000908" +
                    "930500072" +
                    "068000051" +
                    "000050003" +
                    "000076040" +
                    "516000007" +
                    "000410006" +
                    "005600704" +
                    "640730080"),
                 SudokuBoardOperationType.NakedQuad,
                 // 別の定石により 4行6列 の候補から 1 を排除しておかないと四国同盟は動作しない
                 "461");

        private static SudokuGameBoard CreateModelForTest_NakedQuad3()
            => new(
                CreateBoardDigits(
                    "590007800" +
                    "072050090" +
                    "030690000" +
                    "000760045" +
                    "709005682" +
                    "065080030" +
                    "080900000" +
                    "900076000" +
                    "000021060"),
                 SudokuBoardOperationType.NakedQuad);

        #endregion

        #region Hidden Pair

        private static SudokuGameBoard CreateModelForTest_HiddenPair1()
            => new(
                CreateBoardDigits(
                    "000009021" +
                    "000000038" +
                    "030004056" +
                    "942513687" +
                    "785926314" +
                    "163748295" +
                    "316897542" +
                    "000462173" +
                    "427000869"),
                 SudokuBoardOperationType.HiddenPair);

        private static SudokuGameBoard CreateModelForTest_HiddenPair2()
            => new(
                CreateBoardDigits(
                    "070051089" +
                    "089000013" +
                    "001000207" +
                    "800600901" +
                    "095130800" +
                    "100000300" +
                    "010980736" +
                    "768010090" +
                    "900006108"),
                 SudokuBoardOperationType.HiddenPair);

        private static SudokuGameBoard CreateModelForTest_HiddenPair3()
            => new(
                CreateBoardDigits(
                    "730600045" +
                    "006047230" +
                    "080000671" +
                    "067000000" +
                    "000080006" +
                    "300206090" +
                    "600010007" +
                    "003002060" +
                    "000065080"),
                 SudokuBoardOperationType.HiddenPair);

        #endregion

        #region Hidden Triple

        private static SudokuGameBoard CreateModelForTest_HiddenTriple1()
            => new(
                CreateBoardDigits(
                    "460591820" +
                    "005000410" +
                    "810047065" +
                    "070435198" +
                    "100700530" +
                    "358010074" +
                    "901802700" +
                    "080100000" +
                    "500070081"),
                 SudokuBoardOperationType.HiddenTriple,
                 // 別の定石により 8行1列 と 8行3列 の候補から 2, 3 を排除しておかないと隠れ三国同盟は動作しない
                 "812;813;832;833"
                 );

        private static SudokuGameBoard CreateModelForTest_HiddenTriple2()
            => new(
                CreateBoardDigits(
                    "350000041" +
                    "460000800" +
                    "128940700" +
                    "283400597" +
                    "705300610" +
                    "601700080" +
                    "970100008" +
                    "010070020" +
                    "032600170"),
                 SudokuBoardOperationType.HiddenTriple);

        private static SudokuGameBoard CreateModelForTest_HiddenTriple3()
            => new(
                CreateBoardDigits(
                    "040050029" +
                    "000009604" +
                    "100640800" +
                    "020080001" +
                    "700430080" +
                    "004006000" +
                    "457190000" +
                    "003060070" +
                    "000070000"),
                 SudokuBoardOperationType.HiddenTriple);

        #endregion

        #region Hidden Quad

        private static SudokuGameBoard CreateModelForTest_HiddenQuad1()
            => new(
                CreateBoardDigits(
                    "875136294" +
                    "002805010" +
                    "000020538" +
                    "900501400" +
                    "721000000" +
                    "540203100" +
                    "000000000" +
                    "680019000" +
                    "000600801"),
                 SudokuBoardOperationType.HiddenQuad);

        private static SudokuGameBoard CreateModelForTest_HiddenQuad2()
            => new(
                CreateBoardDigits(
                    "460017800" +
                    "010006040" +
                    "879452300" +
                    "000769500" +
                    "200548000" +
                    "700231400" +
                    "600104200" +
                    "020603180" +
                    "000025630"),
                 SudokuBoardOperationType.HiddenQuad);

        private static SudokuGameBoard CreateModelForTest_HiddenQuad3()
            => new(
                CreateBoardDigits(
                    "064208000" +
                    "039417000" +
                    "081506000" +
                    "156842379" +
                    "372159846" +
                    "498763000" +
                    "843625917" +
                    "905370000" +
                    "607980530"),
                 SudokuBoardOperationType.HiddenQuad);

        #endregion

        #region X-Wing

        private static SudokuGameBoard CreateModelForTest_XWing1()
            => new(
                CreateBoardDigits(
                    "261897534" +
                    "007300060" +
                    "300600700" +
                    "126479385" +
                    "400158627" +
                    "785236149" +
                    "000704006" +
                    "670901453" +
                    "900563270"),
                 SudokuBoardOperationType.XWing);

        private static SudokuGameBoard CreateModelForTest_XWing2()
            => new(
                CreateBoardDigits(
                    "360701090" +
                    "754692813" +
                    "019003070" +
                    "437206109" +
                    "590074030" +
                    "080039407" +
                    "123968745" +
                    "970415320" +
                    "045327901"),
                 SudokuBoardOperationType.XWing);

        #endregion

        #region Swordfish

        private static SudokuGameBoard CreateModelForTest_Swordfish1()
            => new(
                CreateBoardDigits(
                    "208006000" +
                    "060000580" +
                    "001800246" +
                    "580460002" +
                    "027080065" +
                    "610500800" +
                    "105208600" +
                    "072600058" +
                    "806005320"),
                 SudokuBoardOperationType.Swordfish);

        private static SudokuGameBoard CreateModelForTest_Swordfish2()
            => new(
                CreateBoardDigits(
                    "260084009" +
                    "009600280" +
                    "008000146" +
                    "804007960" +
                    "920460008" +
                    "600890400" +
                    "182040657" +
                    "093006824" +
                    "006028391"),
                 SudokuBoardOperationType.Swordfish);

        private static SudokuGameBoard CreateModelForTest_Swordfish3()
            => new(
                CreateBoardDigits(
                    "301769005" +
                    "704000906" +
                    "659400007" +
                    "510947603" +
                    "476382591" +
                    "093516070" +
                    "030600700" +
                    "045073060" +
                    "067194350"),
                 SudokuBoardOperationType.Swordfish,
                 // 別の定石で 1行8列 の数字の候補 2 をあらかじめ消しておかないと Swordfish が適用されない。
                 "182");

        #endregion

        #region Jellyfish

        private static SudokuGameBoard CreateModelForTest_Jellyfish1()
            => new(
                CreateBoardDigits(
                    "004000030" +
                    "003500020" +
                    "070093104" +
                    "081009503" +
                    "009430000" +
                    "030810000" +
                    "002300070" +
                    "367920000" +
                    "000007392"),
                 SudokuBoardOperationType.Jellyfish,
                 // いくつかのセルの数字の候補から 6 を消しておかないとジェリーフィッシュが適用されるのがかなり後の手順になる
                 "146;156;256;586;756");

        private static SudokuGameBoard CreateModelForTest_Jellyfish2()
            => new(
                CreateBoardDigits(
                    "392100006" +
                    "461002009" +
                    "875609120" +
                    "938201067" +
                    "010386092" +
                    "206090381" +
                    "620010905" +
                    "009023618" +
                    "180965270"),
                 SudokuBoardOperationType.Jellyfish);

        private static SudokuGameBoard CreateModelForTest_Jellyfish3()
            => new(
                CreateBoardDigits(
                    "645302809" +
                    "080000002" +
                    "072080006" +
                    "407600298" +
                    "203890607" +
                    "896720500" +
                    "038240960" +
                    "060008020" +
                    "020500780"),
                 SudokuBoardOperationType.Jellyfish);

        #endregion

        #region Finned X-Wing

        private static SudokuGameBoard CreateModelForTest_FinnedXWing1()
            => new(
                CreateBoardDigits(
                    "005200079" +
                    "000037025" +
                    "270590060" +
                    "632459781" +
                    "050702000" +
                    "790010250" +
                    "000975012" +
                    "007020500" +
                    "520006007"),
                 SudokuBoardOperationType.FinnedXWing);

        private static SudokuGameBoard CreateModelForTest_FinnedXWing2()
            => new(
                CreateBoardDigits(
                    "080275040" +
                    "000000000" +
                    "003090000" +
                    "007020030" +
                    "090301000" +
                    "030750086" +
                    "624017090" +
                    "000040020" +
                    "050902704"),
                 SudokuBoardOperationType.FinnedXWing);

        #endregion

        #region Sashimi X-Wing

        private static SudokuGameBoard CreateModelForTest_SashimiXWing1()
            => new(
                CreateBoardDigits(
                    "000302061" +
                    "030160200" +
                    "162007305" +
                    "000031500" +
                    "200000010" +
                    "018529600" +
                    "601003090" +
                    "004006100" +
                    "000210706"),
                 SudokuBoardOperationType.SashimiXWing);

        private static SudokuGameBoard CreateModelForTest_SashimiXWing2()
            => new(
                CreateBoardDigits(
                    "400085009" +
                    "090004050" +
                    "215739648" +
                    "079040080" +
                    "150007490" +
                    "040090007" +
                    "720458901" +
                    "904010875" +
                    "581970204"),
                 SudokuBoardOperationType.SashimiXWing);

        #endregion

        #region Finned Swordfish

        private static SudokuGameBoard CreateModelForTest_FinnedSwordfish1()
            => new(
                CreateBoardDigits(
                    "548090100" +
                    "197034002" +
                    "623081904" +
                    "289015300" +
                    "471020590" +
                    "356009021" +
                    "010000009" +
                    "960108200" +
                    "030900010"),
                 SudokuBoardOperationType.FinnedSwordfish,
                 // 9行1列のセルの数字の候補 1 を消しておかないと別の場所のフィン付きソードフィッシュが適用される
                 "917");

        private static SudokuGameBoard CreateModelForTest_FinnedSwordfish2()
            => new(
                CreateBoardDigits(
                    "548090100" +
                    "197034002" +
                    "623081904" +
                    "289015300" +
                    "471020590" +
                    "356009021" +
                    "010000009" +
                    "960108200" +
                    "030900010"),
                 SudokuBoardOperationType.FinnedSwordfish);

        #endregion

        #region Sashimi Swordfish

        private static SudokuGameBoard CreateModelForTest_SashimiSwordfish1()
            => new(
                CreateBoardDigits(
                    "768003500" +
                    "054709603" +
                    "039650007" +
                    "582007064" +
                    "496500070" +
                    "371006850" +
                    "905872036" +
                    "627005008" +
                    "803960725"),
                 SudokuBoardOperationType.SashimiSwordfish);

        private static SudokuGameBoard CreateModelForTest_SashimiSwordfish2()
            => new(
                CreateBoardDigits(
                    "060000325" +
                    "300001796" +
                    "590030814" +
                    "604093102" +
                    "010002403" +
                    "230000908" +
                    "076300049" +
                    "020004637" +
                    "003000081"),
                 SudokuBoardOperationType.SashimiSwordfish);

        #endregion

        #region Finned JellyFish

        private static SudokuGameBoard CreateModelForTest_FinnedJellyFish1()
            => new(
                CreateBoardDigits(
                    "309057040" +
                    "600032709" +
                    "700001035" +
                    "090300071" +
                    "073105090" +
                    "001789403" +
                    "000073004" +
                    "087010300" +
                    "034508007"),
                 SudokuBoardOperationType.FinnedJellyfish);

        private static SudokuGameBoard CreateModelForTest_FinnedJellyFish2()
            => new(
                CreateBoardDigits(
                    "179526843" +
                    "400397150" +
                    "003418097" +
                    "007104509" +
                    "910700004" +
                    "004069701" +
                    "740901300" +
                    "390070410" +
                    "001043975"),
                 SudokuBoardOperationType.FinnedJellyfish);

        #endregion

        #region Sashimi Jellyfish

        private static SudokuGameBoard CreateModelForTest_SashimiJellyFish1()
            => new(
                CreateBoardDigits(
                    "680150007" +
                    "530870060" +
                    "000600008" +
                    "000028610" +
                    "906001780" +
                    "018067000" +
                    "800016974" +
                    "760095801" +
                    "090780006"),
                 SudokuBoardOperationType.SashimiJellyfish);

        private static SudokuGameBoard CreateModelForTest_SashimiJellyFish2()
            => new(
                CreateBoardDigits(
                    "053029048" +
                    "490085302" +
                    "028304095" +
                    "500948031" +
                    "389201504" +
                    "040053809" +
                    "804590003" +
                    "035410986" +
                    "910830457"),
                 SudokuBoardOperationType.SashimiJellyfish,
                 // 別の定石で 6行3列 の数字の候補 6 をあらかじめ消しておかないとサシミジェリーフィッシュが適用されない。
                 "636");

        #endregion

        #region Skyscraper

        private static SudokuGameBoard CreateModelForTest_Skyscraper1()
            => new(
                CreateBoardDigits(
                    "871932564" +
                    "369005002" +
                    "452860309" +
                    "910328600" +
                    "236050098" +
                    "580609230" +
                    "693200000" +
                    "745183926" +
                    "128596003"),
                 SudokuBoardOperationType.Skyscraper);

        private static SudokuGameBoard CreateModelForTest_Skyscraper2()
            => new(
                CreateBoardDigits(
                    "039608105" +
                    "105309608" +
                    "068512390" +
                    "806195030" +
                    "510837960" +
                    "397426851" +
                    "083951006" +
                    "971264583" +
                    "650783019"),
                 SudokuBoardOperationType.Skyscraper);

        private static SudokuGameBoard CreateModelForTest_Skyscraper3()
            => new(
                CreateBoardDigits(
                    "002359400" +
                    "009468702" +
                    "408000009" +
                    "520843970" +
                    "080090045" +
                    "904506200" +
                    "643125897" +
                    "895637124" +
                    "200984003"),
                 SudokuBoardOperationType.Skyscraper);

        #endregion

        #region 2 String Kite

        private static SudokuGameBoard CreateModelForTest_TwoStringKite1()
            => new(
                CreateBoardDigits(
                    "024307896" +
                    "867429315" +
                    "300860472" +
                    "456782139" +
                    "030604008" +
                    "080930064" +
                    "003046087" +
                    "640078003" +
                    "278593641"),
                 SudokuBoardOperationType.TwoStringKite);

        private static SudokuGameBoard CreateModelForTest_TwoStringKite2()
            => new(
                CreateBoardDigits(
                    "608200100" +
                    "109408006" +
                    "304610080" +
                    "860000000" +
                    "700046800" +
                    "495821637" +
                    "940102568" +
                    "580064002" +
                    "206580400"),
                 SudokuBoardOperationType.TwoStringKite);

        #endregion

        #region Empty Rectangle

        private static SudokuGameBoard CreateModelForTest_EmptyRectangle1()
            => new(
                CreateBoardDigits(
                    "060000325" +
                    "300001796" +
                    "590030814" +
                    "604093102" +
                    "010002403" +
                    "230000908" +
                    "076300049" +
                    "020004637" +
                    "003000081"),
                 SudokuBoardOperationType.EmptyRectangle,
                 // 別の定石で 6行6列 の数字の候補 7 をあらかじめ消しておかないとエンプティ・レクタングルが適用されない。
                 "667");

        private static SudokuGameBoard CreateModelForTest_EmptyRectangle2()
            => new(
                CreateBoardDigits(
                    "070106300" +
                    "604020051" +
                    "001000200" +
                    "700600108" +
                    "000007020" +
                    "040010500" +
                    "403051000" +
                    "000900402" +
                    "000400005"),
                 SudokuBoardOperationType.EmptyRectangle);

        private static SudokuGameBoard CreateModelForTest_EmptyRectangle3()
            => new(
                CreateBoardDigits(
                    "750680009" +
                    "360240800" +
                    "400750061" +
                    "016805000" +
                    "500000090" +
                    "004060500" +
                    "025000000" +
                    "040000703" +
                    "000000980"),
                 SudokuBoardOperationType.EmptyRectangle);

        #endregion

        #region Dual Empty Rectangle

        private static SudokuGameBoard CreateModelForTest_DualEmptyRectangle1()
            => new(
                CreateBoardDigits(
                    "030010000" +
                    "600580003" +
                    "980230007" +
                    "508703912" +
                    "329150000" +
                    "170928305" +
                    "853002001" +
                    "400805230" +
                    "000301580"),
                 SudokuBoardOperationType.DualEmptyRectangle,
                 // 別の定石で 1行9列 の数字の候補 4 をあらかじめ消しておかないと二重エンプティ・レクタングルが適用されない。
                 "194");

        private static SudokuGameBoard CreateModelForTest_DualEmptyRectangle2()
            => new(
                CreateBoardDigits(
                    "400000650" +
                    "019560007" +
                    "765000001" +
                    "501000206" +
                    "040070005" +
                    "006925004" +
                    "034000062" +
                    "000003000" +
                    "050010403"),
                 SudokuBoardOperationType.DualEmptyRectangle);

        #endregion

        #region Unique Rectangle Type 1

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeOne1_Rotated0()
            => new(
                CreateBoardDigits(
                    "010542369" +
                    "639871000" +
                    "245963187" +
                    "080136000" +
                    "090428000" +
                    "060759008" +
                    "070214500" +
                    "020305001" +
                    "351607024",
                    rotationCount: 0),
                 SudokuBoardOperationType.UniqueRectangleTypeOne);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeOne1_Rotated1()
            => new(
                CreateBoardDigits(
                    "010542369" +
                    "639871000" +
                    "245963187" +
                    "080136000" +
                    "090428000" +
                    "060759008" +
                    "070214500" +
                    "020305001" +
                    "351607024",
                    rotationCount: 1),
                 SudokuBoardOperationType.UniqueRectangleTypeOne);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeOne1_Rotated2()
            => new(
                CreateBoardDigits(
                    "010542369" +
                    "639871000" +
                    "245963187" +
                    "080136000" +
                    "090428000" +
                    "060759008" +
                    "070214500" +
                    "020305001" +
                    "351607024",
                    rotationCount: 2),
                 SudokuBoardOperationType.UniqueRectangleTypeOne);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeOne1_Rotated3()
            => new(
                CreateBoardDigits(
                    "010542369" +
                    "639871000" +
                    "245963187" +
                    "080136000" +
                    "090428000" +
                    "060759008" +
                    "070214500" +
                    "020305001" +
                    "351607024",
                    rotationCount: 3),
                 SudokuBoardOperationType.UniqueRectangleTypeOne);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeOne2()
            => new(
                CreateBoardDigits(
                    "702045600" +
                    "548610270" +
                    "609278450" +
                    "051760840" +
                    "007584106" +
                    "486090507" +
                    "863427915" +
                    "105830704" +
                    "074050300"),
                 SudokuBoardOperationType.UniqueRectangleTypeOne);

        #endregion

        #region Unique Rectangle Type 2

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeTwo1()
            => new(
                CreateBoardDigits(
                    "000186207" +
                    "800025000" +
                    "102004080" +
                    "020817000" +
                    "381602070" +
                    "600053812" +
                    "213069708" +
                    "700238090" +
                    "908001623"),
                 SudokuBoardOperationType.UniqueRectangleTypeTwo);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeTwo2()
            => new(
                CreateBoardDigits(
                    "120004853" +
                    "005201746" +
                    "000058921" +
                    "004005312" +
                    "591823467" +
                    "263417589" +
                    "008106205" +
                    "050082104" +
                    "312549678"),
                 SudokuBoardOperationType.UniqueRectangleTypeTwo);

        #endregion

        #region Unique Rectangle Type 3

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeThree1_Rotated0()
            => new(
                CreateBoardDigits(
                    "450003092" +
                    "302059047" +
                    "009402536" +
                    "230004089" +
                    "690300204" +
                    "040920305" +
                    "500241903" +
                    "123090458" +
                    "904030021",
                    rotationCount: 0),
                 SudokuBoardOperationType.UniqueRectangleTypeThree);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeThree1_Rotated1()
            => new(
                CreateBoardDigits(
                    "450003092" +
                    "302059047" +
                    "009402536" +
                    "230004089" +
                    "690300204" +
                    "040920305" +
                    "500241903" +
                    "123090458" +
                    "904030021",
                    rotationCount: 1),
                 SudokuBoardOperationType.UniqueRectangleTypeThree);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeThree1_Rotated2()
            => new(
                CreateBoardDigits(
                    "450003092" +
                    "302059047" +
                    "009402536" +
                    "230004089" +
                    "690300204" +
                    "040920305" +
                    "500241903" +
                    "123090458" +
                    "904030021",
                    rotationCount: 2),
                 SudokuBoardOperationType.UniqueRectangleTypeThree);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeThree1_Rotated3()
            => new(
                CreateBoardDigits(
                    "450003092" +
                    "302059047" +
                    "009402536" +
                    "230004089" +
                    "690300204" +
                    "040920305" +
                    "500241903" +
                    "123090458" +
                    "904030021",
                    rotationCount: 3),
                 SudokuBoardOperationType.UniqueRectangleTypeThree);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeThree2()
            => new(
                CreateBoardDigits(
                    "002048709" +
                    "900200438" +
                    "048039201" +
                    "100082546" +
                    "285364197" +
                    "400005382" +
                    "020890670" +
                    "800000920" +
                    "090020813"),
                 SudokuBoardOperationType.UniqueRectangleTypeThree);

        #endregion

        #region Unique Rectangle Type 4

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeFour1_Rotated0()
            => new(
                CreateBoardDigits(
                    "007150038" +
                    "501002709" +
                    "030007051" +
                    "603701005" +
                    "000503107" +
                    "715020003" +
                    "152008974" +
                    "476915382" +
                    "398274516",
                    rotationCount: 0),
                 SudokuBoardOperationType.UniqueRectangleTypeFour);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeFour1_Rotated1()
            => new(
                CreateBoardDigits(
                    "007150038" +
                    "501002709" +
                    "030007051" +
                    "603701005" +
                    "000503107" +
                    "715020003" +
                    "152008974" +
                    "476915382" +
                    "398274516",
                    rotationCount: 1),
                 SudokuBoardOperationType.UniqueRectangleTypeFour);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeFour1_Rotated2()
            => new(
                CreateBoardDigits(
                    "007150038" +
                    "501002709" +
                    "030007051" +
                    "603701005" +
                    "000503107" +
                    "715020003" +
                    "152008974" +
                    "476915382" +
                    "398274516",
                    rotationCount: 2),
                 SudokuBoardOperationType.UniqueRectangleTypeFour);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeFour1_Rotated3()
            => new(
                CreateBoardDigits(
                    "007150038" +
                    "501002709" +
                    "030007051" +
                    "603701005" +
                    "000503107" +
                    "715020003" +
                    "152008974" +
                    "476915382" +
                    "398274516",
                    rotationCount: 3),
                 SudokuBoardOperationType.UniqueRectangleTypeFour);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeFour2()
            => new(
                CreateBoardDigits(
                    "006587194" +
                    "085009063" +
                    "409063080" +
                    "851932647" +
                    "094078050" +
                    "002005908" +
                    "063821470" +
                    "047356820" +
                    "008794006"),
                 SudokuBoardOperationType.UniqueRectangleTypeFour);

        #endregion

        #region Unique Rectangle Type 5

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeFive1()
            => new(
                CreateBoardDigits(
                    "300740052" +
                    "542030807" +
                    "007250034" +
                    "200005093" +
                    "039402005" +
                    "075300206" +
                    "756814329" +
                    "983527001" +
                    "020003578"),
                 SudokuBoardOperationType.UniqueRectangleTypeFive,
                 // 別の定石で 1行7列 の数字の候補 1 をあらかじめ消しておかないと Unique Rectangle Type 5 が適用されない。
                 "171");

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeFive2()
            => new(
                CreateBoardDigits(
                    "034007860" +
                    "800600437" +
                    "070834120" +
                    "400083716" +
                    "061470583" +
                    "387516942" +
                    "000348271" +
                    "008765394" +
                    "743090658"),
                 SudokuBoardOperationType.UniqueRectangleTypeFive,
                 // 別の定石で 7行3列 の数字の候補 5 をあらかじめ消しておかないと Unique Rectangle Type 5 が適用されない。
                 "735");

        #endregion

        #region Unique Rectangle Type 6

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeSix1()
            => new(
                CreateBoardDigits(
                    "800372106" +
                    "312609078" +
                    "067108239" +
                    "020736980" +
                    "600095020" +
                    "900021000" +
                    "700213800" +
                    "200984010" +
                    "184567392"),
                 SudokuBoardOperationType.UniqueRectangleTypeSix);

        private static SudokuGameBoard CreateModelForTest_UniqueRectangleTypeSix2()
            => new(
                CreateBoardDigits(
                    "314000829" +
                    "589231746" +
                    "276498351" +
                    "037000100" +
                    "092100500" +
                    "051000600" +
                    "145372968" +
                    "923685417" +
                    "768914235"),
                 SudokuBoardOperationType.UniqueRectangleTypeSix);

        #endregion

        #region Hidden Rectangle

        private static SudokuGameBoard CreateModelForTest_HiddenRectangle1()
            => new(
                CreateBoardDigits(
                    "184725009" +
                    "356498001" +
                    "972613854" +
                    "017539408" +
                    "439862517" +
                    "508174093" +
                    "005040082" +
                    "041080005" +
                    "803050046"),
                 SudokuBoardOperationType.HiddenRectangle);

        private static SudokuGameBoard CreateModelForTest_HiddenRectangle2()
            => new(
                CreateBoardDigits(
                    "352748169" +
                    "146529387" +
                    "789316524" +
                    "815463972" +
                    "427895631" +
                    "693172000" +
                    "500080203" +
                    "230051700" +
                    "900230000"),
                 SudokuBoardOperationType.HiddenRectangle);

        #endregion

        #region Avoidable Rectangle Type 1

        private static SudokuGameBoard CreateModelForTest_AvoidableRectangleTypeOne1_Rotated0()
            => new(
                CreateBoardDigits(
                    "123746598" +
                    "870012634" +
                    "600830127" +
                    "387251469" +
                    "400697080" +
                    "296483751" +
                    "900020076" +
                    "702060015" +
                    "560070040",
                    rotationCount: 0),
                 SudokuBoardOperationType.AvoidableRectangleTypeOne,
                 // 別の定石で 5行7列 の数字の候補 3 をあらかじめ消しておかないと Avoidable Rectangle Type 1 が適用されない。
                 "573");

        private static SudokuGameBoard CreateModelForTest_AvoidableRectangleTypeOne1_Rotated1()
            => new(
                CreateBoardDigits(
                    "123746598" +
                    "870012634" +
                    "600830127" +
                    "387251469" +
                    "400697080" +
                    "296483751" +
                    "900020076" +
                    "702060015" +
                    "560070040",
                    rotationCount: 1),
                 SudokuBoardOperationType.AvoidableRectangleTypeOne,
                 // 別の定石で 7行5列 の数字の候補 3 をあらかじめ消しておかないと Avoidable Rectangle Type 1 が適用されない。
                 "753");

        private static SudokuGameBoard CreateModelForTest_AvoidableRectangleTypeOne2()
            => new(
                CreateBoardDigits(
                    "410050009" +
                    "700024500" +
                    "800016007" +
                    "900243700" +
                    "184579326" +
                    "273681954" +
                    "621030095" +
                    "548192673" +
                    "397065102"),
                 SudokuBoardOperationType.AvoidableRectangleTypeOne,
                 // 別の定石で 2行9列 の数字の候補 8 をあらかじめ消しておかないと Avoidable Rectangle Type 1 が適用されない。
                 "298");

        #endregion

        #region Avoidable Rectangle Type 2

        private static SudokuGameBoard CreateModelForTest_AvoidableRectangleTypeTwo1_Rotated0()
            => new(
                CreateBoardDigits(
                    "385791426" +
                    "120000780" +
                    "670800000" +
                    "243007891" +
                    "856149372" +
                    "791283654" +
                    "012078500" +
                    "038400007" +
                    "067900008",
                    rotationCount: 0),
                 SudokuBoardOperationType.AvoidableRectangleTypeTwo,
                 // 別の定石で 4行4列 の数字の候補 6 をあらかじめ消しておかないと Avoidable Rectangle Type 2 が適用されない。
                 "446");

        private static SudokuGameBoard CreateModelForTest_AvoidableRectangleTypeTwo1_Rotated1()
            => new(
                CreateBoardDigits(
                    "385791426" +
                    "120000780" +
                    "670800000" +
                    "243007891" +
                    "856149372" +
                    "791283654" +
                    "012078500" +
                    "038400007" +
                    "067900008",
                    rotationCount: 1),
                 SudokuBoardOperationType.AvoidableRectangleTypeTwo,
                 // 別の定石で 4行6列 の数字の候補 6 をあらかじめ消しておかないと Avoidable Rectangle Type 2 が適用されない。
                 "466");

        private static SudokuGameBoard CreateModelForTest_AvoidableRectangleTypeTwo2()
            => new(
                CreateBoardDigits(
                    "000640010" +
                    "160052300" +
                    "000030206" +
                    "000526701" +
                    "752003860" +
                    "000070020" +
                    "008000600" +
                    "070380492" +
                    "394267100"),
                 SudokuBoardOperationType.AvoidableRectangleTypeTwo,
                 // 別の定石で 5行4列 の数字の候補 1 をあらかじめ消しておかないと Avoidable Rectangle Type 2 が適用されない。
                 "541");

        #endregion

        #region BUG+1

        private static SudokuGameBoard CreateModelForTest_BivalueUniversalGravePlusOne1()
            => new(
                CreateBoardDigits(
                    "130589004" +
                    "905741800" +
                    "874002951" +
                    "658493127" +
                    "490007385" +
                    "307805496" +
                    "789054600" +
                    "243906508" +
                    "500008049"),
                 SudokuBoardOperationType.BivalueUniversalGravePlusOne);

        private static SudokuGameBoard CreateModelForTest_BivalueUniversalGravePlusOne1_Replaced1()
            => new(
                CreateBoardDigits(
                    // 1 と 2 を交換済
                    "230589004" +
                    "905742800" +
                    "874001952" +
                    "658493217" +
                    "490007385" +
                    "307805496" +
                    "789054600" +
                    "143906508" +
                    "500008049"),
                 SudokuBoardOperationType.BivalueUniversalGravePlusOne);

        private static SudokuGameBoard CreateModelForTest_BivalueUniversalGravePlusOne1_Replaced2()
            => new(
                CreateBoardDigits(
                    // 1 と 6 を交換済
                    "630589004" +
                    "905746800" +
                    "874002956" +
                    "158493627" +
                    "490007385" +
                    "307805491" +
                    "789054100" +
                    "243901508" +
                    "500008049"),
                 SudokuBoardOperationType.BivalueUniversalGravePlusOne);

        private static SudokuGameBoard CreateModelForTest_BivalueUniversalGravePlusOne2()
            => new(
                CreateBoardDigits(
                    "352748169" +
                    "146529387" +
                    "789316524" +
                    "815463972" +
                    "427895631" +
                    "693172000" +
                    "500080203" +
                    "230051700" +
                    "900230000"),
                 SudokuBoardOperationType.BivalueUniversalGravePlusOne);

        #endregion

        #region XY-Wing

        private static SudokuGameBoard CreateModelForTest_XYWing1()
            => new(
                CreateBoardDigits(
                    "060000325" +
                    "300001796" +
                    "590030814" +
                    "604093102" +
                    "010002403" +
                    "230000908" +
                    "076300049" +
                    "020004637" +
                    "003000081"),
                 SudokuBoardOperationType.XYWing,
                 // 別の定石で 6行6列 の数字の候補 7 をあらかじめ消しておかないと XY-Wing が適用されない。
                 "667");

        private static SudokuGameBoard CreateModelForTest_XYWing2()
            => new(
                CreateBoardDigits(
                    "012000400" +
                    "456879231" +
                    "830412060" +
                    "023540819" +
                    "045108723" +
                    "180020654" +
                    "274000100" +
                    "591284376" +
                    "368701042"),
                 SudokuBoardOperationType.XYWing);

        private static SudokuGameBoard CreateModelForTest_XYWing3()
            => new(
                CreateBoardDigits(
                    "136000289" +
                    "872369514" +
                    "459812736" +
                    "945623178" +
                    "761985423" +
                    "328741965" +
                    "280000600" +
                    "500206800" +
                    "607008302"),
                 SudokuBoardOperationType.XYWing,
                 // 別の定石で 8行5列 の数字の候補 9 をあらかじめ消しておかないと XY-Wing が適用されない。
                 "859");

        #endregion

        #region XYZ-Wing

        private static SudokuGameBoard CreateModelForTest_XYZWing1()
            => new(
                CreateBoardDigits(
                    "274851369" +
                    "951643782" +
                    "368297000" +
                    "009120000" +
                    "025730000" +
                    "006480200" +
                    "002564973" +
                    "543972618" +
                    "697318524"),
                 SudokuBoardOperationType.XYZWing);

        private static SudokuGameBoard CreateModelForTest_XYZWing2()
            => new(
                CreateBoardDigits(
                    "006078914" +
                    "090400830" +
                    "840039250" +
                    "620094780" +
                    "970005060" +
                    "100067029" +
                    "400900072" +
                    "062740098" +
                    "709002040"),
                 SudokuBoardOperationType.XYZWing);

        #endregion

        #region W-Wing

        private static SudokuGameBoard CreateModelForTest_WWing1()
            => new(
                CreateBoardDigits(
                    "184725009" +
                    "356498001" +
                    "972613854" +
                    "017539408" +
                    "439862517" +
                    "508174093" +
                    "005040082" +
                    "041086005" +
                    "803050046"),
                 SudokuBoardOperationType.WWing);

        // 想定外の箇所でW-Wingが適用される。
        // 複数の箇所でW-Wingが適用できる盤面なので、これは例題が悪い。
        private static SudokuGameBoard CreateModelForTest_WWing2()
            => new(
                CreateBoardDigits(
                    "234168579" +
                    "009237014" +
                    "010459320" +
                    "003512497" +
                    "471093052" +
                    "925700130" +
                    "002300981" +
                    "148925763" +
                    "390001245"),
                 SudokuBoardOperationType.WWing);

        // 想定外の箇所でW-Wingが適用される。
        // 複数の箇所でW-Wingが適用できる盤面なので、これは例題が悪い。
        private static SudokuGameBoard CreateModelForTest_WWing3()
            => new(
                CreateBoardDigits(
                    "965124378" +
                    "317500249" +
                    "248937561" +
                    "106200904" +
                    "504309800" +
                    "890400000" +
                    "400691785" +
                    "681753492" +
                    "759842000"),
                 SudokuBoardOperationType.WWing,
                 // 別の定石で 5行5列 の数字の候補 7 と6行9列 の数字の候補 6 をあらかじめ消しておかないと XY-Wing が適用されない。
                 "557;696");

        #endregion

        #region Sue de Coq

        private static SudokuGameBoard CreateModelForTest_SueDeCoq1()
            => new(
                CreateBoardDigits(
                    "352748169" +
                    "146529387" +
                    "789316524" +
                    "815463972" +
                    "427895631" +
                    "693172000" +
                    "500080203" +
                    "230051700" +
                    "900230000"),
                 SudokuBoardOperationType.SueDeCoq);

        private static SudokuGameBoard CreateModelForTest_SueDeCoq2()
            => new(
                CreateBoardDigits(
                    "008001703" +
                    "741935682" +
                    "230867000" +
                    "010504230" +
                    "007306004" +
                    "403000000" +
                    "302600500" +
                    "100700028" +
                    "070000069"),
                 SudokuBoardOperationType.SueDeCoq);

        private static SudokuGameBoard CreateModelForTest_SueDeCoq3()
            => new(
                CreateBoardDigits(
                    "203075009" +
                    "065030047" +
                    "700006053" +
                    "600053900" +
                    "394018070" +
                    "500700000" +
                    "800002090" +
                    "006000700" +
                    "030007006"),
                 SudokuBoardOperationType.SueDeCoq);

        private static SudokuGameBoard CreateModelForTest_SueDeCoq4()
            => new(
                CreateBoardDigits(
                    "136000289" +
                    "872369514" +
                    "459812736" +
                    "945623178" +
                    "761985423" +
                    "328741965" +
                    "280000600" +
                    "500206800" +
                    "607008302"),
                 SudokuBoardOperationType.SueDeCoq);

        private static SudokuGameBoard CreateModelForTest_SueDeCoq5()
            => new(
                CreateBoardDigits(
                    "002630749" +
                    "070240831" +
                    "300710652" +
                    "090357128" +
                    "728164395" +
                    "000982476" +
                    "261573984" +
                    "007891263" +
                    "000426517"),
                 SudokuBoardOperationType.SueDeCoq);

        private static SudokuGameBoard CreateModelForTest_SueDeCoq6()
            => new(
                CreateBoardDigits(
                    "238641759" +
                    "154729863" +
                    "679000412" +
                    "461000238" +
                    "825463971" +
                    "793182546" +
                    "506000107" +
                    "907006304" +
                    "302000605"),
                 SudokuBoardOperationType.SueDeCoq);

        private static SudokuGameBoard CreateModelForTest_SueDeCoq7()
            => new(
                CreateBoardDigits(
                    "001000000" +
                    "000140580" +
                    "050000070" +
                    "038700025" +
                    "006000897" +
                    "090000403" +
                    "004005000" +
                    "000920050" +
                    "060003000"),
                 SudokuBoardOperationType.SueDeCoq,
                 // 別の定石で 1行9列 の数字の候補 4 をあらかじめ消しておかないと Su de Coq が適用されない。
                 "194");

        #endregion

        #region Coloring

        private static SudokuGameBoard CreateModelForTest_Coloring1()
            => new(
                CreateBoardDigits(
                    "273861495" +
                    "498507106" +
                    "156900087" +
                    "801705064" +
                    "769410850" +
                    "504680071" +
                    "615208700" +
                    "942376518" +
                    "387150600"),
                 SudokuBoardOperationType.ColorTrap);

        private static SudokuGameBoard CreateModelForTest_Coloring2()
            => new(
                CreateBoardDigits(
                    "510802400" +
                    "000034051" +
                    "040510020" +
                    "000450007" +
                    "450306200" +
                    "080201543" +
                    "200140005" +
                    "104905002" +
                    "805023194"),
                 SudokuBoardOperationType.ColorTrap);

        private static SudokuGameBoard CreateModelForTest_Coloring3()
            => new(
                CreateBoardDigits(
                    "064200108" +
                    "082140609" +
                    "109687024" +
                    "076401080" +
                    "801060497" +
                    "045078261" +
                    "607804910" +
                    "093716840" +
                    "418000706"),
                 SudokuBoardOperationType.ColorWrap);

        private static SudokuGameBoard CreateModelForTest_Coloring4()
            => new(
                CreateBoardDigits(
                    "360701090" +
                    "754692813" +
                    "019003070" +
                    "437206109" +
                    "590074030" +
                    "080039407" +
                    "123968745" +
                    "970415320" +
                    "045327901"),
                 SudokuBoardOperationType.ColorWrap);

        private static SudokuGameBoard CreateModelForTest_Coloring5()
            => new(
                CreateBoardDigits(
                    "000000439" +
                    "400009006" +
                    "908040027" +
                    "000210094" +
                    "290400300" +
                    "040090672" +
                    "014952703" +
                    "309004205" +
                    "725000940"),
                 SudokuBoardOperationType.ColorWing);

        private static SudokuGameBoard CreateModelForTest_Coloring6()
            => new(
                CreateBoardDigits(
                    "010508040" +
                    "509001008" +
                    "008079105" +
                    "005100090" +
                    "860090510" +
                    "921705000" +
                    "050010060" +
                    "190050200" +
                    "780930451"),
                 SudokuBoardOperationType.ColorWing);

        private static SudokuGameBoard CreateModelForTest_Coloring7()
            => new(
                CreateBoardDigits(
                    "801600050" +
                    "050080016" +
                    "640152807" +
                    "185000629" +
                    "000925080" +
                    "400816375" +
                    "004208500" +
                    "508374060" +
                    "000501748"),
                 SudokuBoardOperationType.ColorContradiction);

        private static SudokuGameBoard CreateModelForTest_Coloring8()
            => new(
                CreateBoardDigits(
                    "804620759" +
                    "000704020" +
                    "072508014" +
                    "023409070" +
                    "080270493" +
                    "497800062" +
                    "300982047" +
                    "248107930" +
                    "709340281"),
                 SudokuBoardOperationType.ColorContradiction);

        #endregion

        private static string CreateBoardDigits(string s, uint rotationCount = 0)
            => s.RotateSudokuBoardLayout(rotationCount);
    }
}
