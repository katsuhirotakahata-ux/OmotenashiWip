using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// GetReservationListServiceUnitTest の概要の説明
    /// </summary>
    [TestClass]
    public class GetReservationListServiceUnitTest
    {
        public GetReservationListServiceUnitTest()
        {
        }

        private TestContext testContextInstance;

        /// <summary>
        ///現在のテストの実行についての情報および機能を
        ///提供するテスト コンテキストを取得または設定します。
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region 追加のテスト属性
        //
        // テストを作成する際には、次の追加属性を使用できます:
        //
        // クラス内で最初のテストを実行する前に、ClassInitialize を使用してコードを実行してください
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // クラス内のテストをすべて実行したら、ClassCleanup を使用してコードを実行してください
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // 各テストを実行する前に、TestInitialize を使用してコードを実行してください
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // 各テストを実行した後に、TestCleanup を使用してコードを実行してください
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest001()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("", "108", "20161204", "名古屋", "339", "ﾛ", "0324");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest002()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList(null, "108", "20161204", "名古屋", "339", "ﾛ", "0324");
        }

        [TestMethod]
        public void GetReservationListUnitTest003()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("ああ", "108", "20161204", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest004()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("AA", "108", "20161204", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest005()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", "", "20161204", "名古屋", "339", "ﾛ", "0324");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest006()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", null, "20161204", "名古屋", "339", "ﾛ", "0324");
        }

        [TestMethod]
        public void GetReservationListUnitTest007()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "あああ", "20161204", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest008()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "AAA", "20161204", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest009()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", "108", "", "名古屋", "339", "ﾛ", "0324");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest010()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", "108", null, "名古屋", "339", "ﾛ", "0324");
        }

        [TestMethod]
        public void GetReservationListUnitTest011()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "ああああああああ", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest012()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "AAAAAAAA", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest013()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "2016/12/04", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest014()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "", "339", "ﾛ", "0324");
            Assert.AreEqual(8, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest015()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", null, "339", "ﾛ", "0324");
            Assert.AreEqual(8, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest016()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "愛知県名古屋市", "339", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest017()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest018()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", null, "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest019()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "あああ", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest020()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "AAA", "ﾛ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest021()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "", "0324");
            Assert.AreEqual(8, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest022()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", null, "0324");
            Assert.AreEqual(8, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest023()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾝ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest024()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾍ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest025()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ｼ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest026()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ｵ", "0324");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest027()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾛ", "");
            Assert.AreEqual(8, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest028()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾛ", null);
            Assert.AreEqual(8, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest029()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾛ", "ああああ");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest030()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋  ", "339", "ﾛ", "AAAA");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest031()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾛ", "0324");
            Assert.AreEqual(1, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20161204", model.DtYoyaku);
            Assert.AreEqual("0000", model.TmYotei);
            Assert.AreEqual("XXX", model.KnOkyakuse);
            Assert.AreEqual("XXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("339", model.KbNosyasyu);
            Assert.AreEqual("ﾛ  ", model.CdNogyotai);
            Assert.AreEqual("0324", model.NoNoseiri);
            Assert.AreEqual("ISHV", model.MjSyamei);
            Assert.AreEqual("銀", model.KjColor);
            Assert.AreEqual("1J7 ", model.CdColor);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokua);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokup);
            Assert.AreEqual("10", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
        }

        [TestMethod]
        public void GetReservationListUnitTest032()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("01", "77", "20161205", "名古屋", "352", "ﾋ", "0810");
            Assert.AreEqual(1, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("01", model.CdKaisya);
            Assert.AreEqual("77 ", model.CdTenpo);
            Assert.AreEqual("20161205", model.DtYoyaku);
            Assert.AreEqual("0000", model.TmYotei);
            Assert.AreEqual("XXXX", model.KnOkyakuse);
            Assert.AreEqual("XXXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("352", model.KbNosyasyu);
            Assert.AreEqual("ﾋ", model.CdNogyotai);
            Assert.AreEqual("0810", model.NoNoseiri);
            Assert.AreEqual("NXHV", model.MjSyamei);
            Assert.AreEqual("銀", model.KjColor);
            Assert.AreEqual("1J7 ", model.CdColor);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("１２点", model.MjMokua);
            Assert.AreEqual("１２点", model.MjMokup);
            Assert.AreEqual("10", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
        }

        [TestMethod]
        public void GetReservationListUnitTest033()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20161221";
            decimal vclCd = 978;
            decimal cstmrCd = 1198;

            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, vclCd, cstmrCd);
            Assert.AreEqual(1, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20161221", model.DtYoyaku);
            Assert.AreEqual("0000", model.TmYotei);
            Assert.AreEqual("XXX", model.KnOkyakuse);
            Assert.AreEqual("XXXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("350", model.KbNosyasyu);
            Assert.AreEqual("ｻ  ", model.CdNogyotai);
            Assert.AreEqual("0326", model.NoNoseiri);
            Assert.AreEqual("NXHV", model.MjSyamei);
            Assert.AreEqual("銀", model.KjColor);
            Assert.AreEqual("1J7 ", model.CdColor);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokua);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokup);
            Assert.AreEqual("10", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
            Assert.AreEqual("0", model.KbExtvip);
        }

        [TestMethod]
        public void GetReservationListUnitTest034()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾛ", "0324", 0);
            Assert.AreEqual(1, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20161204", model.DtYoyaku);
            Assert.AreEqual("0000", model.TmYotei);
            Assert.AreEqual("XXX", model.KnOkyakuse);
            Assert.AreEqual("XXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("339", model.KbNosyasyu);
            Assert.AreEqual("ﾛ  ", model.CdNogyotai);
            Assert.AreEqual("0324", model.NoNoseiri);
            Assert.AreEqual("ISHV", model.MjSyamei);
            Assert.AreEqual("銀", model.KjColor);
            Assert.AreEqual("1J7 ", model.CdColor);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokua);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokup);
            Assert.AreEqual("10", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
        }

        [TestMethod]
        public void GetReservationListUnitTest035()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20161204", "名古屋", "339", "ﾛ", "0324", 1);
            Assert.AreEqual(1, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20161204", model.DtYoyaku);
            Assert.AreEqual("0000", model.TmYotei);
            Assert.AreEqual("XXX", model.KnOkyakuse);
            Assert.AreEqual("XXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("339", model.KbNosyasyu);
            Assert.AreEqual("ﾛ  ", model.CdNogyotai);
            Assert.AreEqual("0324", model.NoNoseiri);
            Assert.AreEqual("ISHV", model.MjSyamei);
            Assert.AreEqual("銀", model.KjColor);
            Assert.AreEqual("1J7 ", model.CdColor);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokua);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokup);
            Assert.AreEqual("10", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
        }

        [TestMethod]
        public void GetReservationListUnitTest036()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20161221";
            decimal vclCd = 978;
            decimal cstmrCd = 1198;
            int mode = 0;
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, vclCd, cstmrCd, mode);
            Assert.AreEqual(1, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20161221", model.DtYoyaku);
            Assert.AreEqual("0000", model.TmYotei);
            Assert.AreEqual("XXX", model.KnOkyakuse);
            Assert.AreEqual("XXXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("350", model.KbNosyasyu);
            Assert.AreEqual("ｻ  ", model.CdNogyotai);
            Assert.AreEqual("0326", model.NoNoseiri);
            Assert.AreEqual("NXHV", model.MjSyamei);
            Assert.AreEqual("銀", model.KjColor);
            Assert.AreEqual("1J7 ", model.CdColor);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokua);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokup);
            Assert.AreEqual("10", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
            Assert.AreEqual("0", model.KbExtvip);
        }

        [TestMethod]
        public void GetReservationListUnitTest037()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20161221";
            decimal vclCd = 978;
            decimal cstmrCd = 1198;
            int mode = 1;
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, vclCd, cstmrCd, mode);
            Assert.AreEqual(1, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20161221", model.DtYoyaku);
            Assert.AreEqual("0000", model.TmYotei);
            Assert.AreEqual("XXX", model.KnOkyakuse);
            Assert.AreEqual("XXXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("350", model.KbNosyasyu);
            Assert.AreEqual("ｻ  ", model.CdNogyotai);
            Assert.AreEqual("0326", model.NoNoseiri);
            Assert.AreEqual("NXHV", model.MjSyamei);
            Assert.AreEqual("銀", model.KjColor);
            Assert.AreEqual("1J7 ", model.CdColor);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokua);
            Assert.AreEqual("預ｼｽﾃﾑ", model.MjMokup);
            Assert.AreEqual("10", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
            Assert.AreEqual("0", model.KbExtvip);
        }

        [TestMethod]
        public void GetReservationListUnitTest038()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20220203";
            string rikusiMe = "";
            string syasyuKb = "359";
            string gyotaiCd = "ｱ  ";
            string seiriNo = "1111";
            int mode = 0;
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationListForUke(kaisyaCd, tenpoCd, yoyakuDt, rikusiMe, syasyuKb, gyotaiCd, seiriNo, mode);
            ReservationModel model = models[0];
            //Assert.AreEqual("02", model.CdKaisya);
            //Assert.AreEqual("108", model.CdTenpo);
            //Assert.AreEqual("20220202", model.DtYoyaku);
            //Assert.AreEqual("名古屋  ", model.KjRikusim);
            //Assert.AreEqual("359", model.KbNosyasyu);
            //Assert.AreEqual("ｱ  ", model.CdNogyotai);
            //Assert.AreEqual("1111", model.NoNoseiri);

        }

        [TestMethod]
        public void GetReservationListDaisya01()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170512";
            string rikusiMe = "岡崎";
            string syasyuKb = "301";
            string gyotaiCd = "ﾑ";
            string seiriNo = "1400";

            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationListDaisya(kaisyaCd, tenpoCd, yoyakuDt, rikusiMe, syasyuKb, gyotaiCd, seiriNo);

            Assert.AreEqual(2, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20170512", model.DtYoyaku);
            Assert.AreEqual("0930", model.TmYotei);
            Assert.AreEqual("ﾔﾏｼﾀ", model.KnOkyakuse);
            Assert.AreEqual("ﾀﾞｲｷｭｳ", model.KnOkyakume);
            Assert.AreEqual("山下　第九", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("300", model.KbNosyasyu);
            Assert.AreEqual("ﾔ  ", model.CdNogyotai);
            Assert.AreEqual("や    ", model.CdNogyotaid);
            Assert.AreEqual("1239", model.NoNoseiri);
            Assert.AreEqual("SL", model.MjSyamei);
            Assert.AreEqual("灰", model.KjColor);
            Assert.AreEqual("018 ", model.CdColor);
            Assert.AreEqual("車検", model.MjMokua);
            Assert.AreEqual("車検", model.MjMokup);
            Assert.AreEqual("24", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);

            ReservationModel model1 = models[1];
            Assert.AreEqual("02", model1.CdKaisya);
            Assert.AreEqual("108", model1.CdTenpo);
            Assert.AreEqual("20170512", model1.DtYoyaku);
            Assert.AreEqual("0930", model1.TmYotei);
            Assert.AreEqual("ﾔﾏｼﾀ", model1.KnOkyakuse);
            Assert.AreEqual("ﾀﾞｲｷｭｳ", model1.KnOkyakume);
            Assert.AreEqual("山下　第九", model1.KjOkyakum1);
            Assert.AreEqual("名古屋", model1.KjRikusim);
            Assert.AreEqual("300", model1.KbNosyasyu);
            Assert.AreEqual("ﾔ  ", model1.CdNogyotai);
            Assert.AreEqual("や    ", model.CdNogyotaid);
            Assert.AreEqual("1239", model1.NoNoseiri);
            Assert.AreEqual("SL", model1.MjSyamei);
            Assert.AreEqual("灰", model1.KjColor);
            Assert.AreEqual("018 ", model1.CdColor);
            Assert.AreEqual("試乗車", model1.MjMokua);
            Assert.AreEqual("試乗車", model1.MjMokup);
            Assert.AreEqual("0", model1.KbExtbirth);
            Assert.AreEqual("0", model1.KbExtecare);
        }
    }
}
