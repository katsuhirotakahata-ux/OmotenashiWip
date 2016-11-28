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
            context.Reservation.GetReservationList("", "108", "20160927", "名古屋", "333", "ｿ", "7800");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest002()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList(null, "108", "20160927", "名古屋", "333", "ｿ", "7800");
        }

        [TestMethod]
        public void GetReservationListUnitTest003()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("ああ", "108", "20160927", "名古屋", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest004()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("AA", "108", "20160927", "名古屋", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest005()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", "", "20160927", "名古屋", "333", "ｿ", "7800");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest006()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", null, "20160927", "名古屋", "333", "ｿ", "7800");
        }

        [TestMethod]
        public void GetReservationListUnitTest007()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "あああ", "20160927", "名古屋", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest008()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "AAA", "20160927", "名古屋", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest009()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", "108", "", "名古屋", "333", "ｿ", "7800");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetReservationListUnitTest010()
        {
            var context = new L0ServiceContext("AC9L10102");
            context.Reservation.GetReservationList("02", "108", null, "名古屋", "333", "ｿ", "7800");
        }

        [TestMethod]
        public void GetReservationListUnitTest011()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "ああああああああ", "名古屋", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest012()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "AAAAAAAA", "名古屋", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest013()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "2016/10/04", "名古屋", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest014()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "", "333", "ｿ", "7800");
            Assert.AreEqual(16, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest015()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", null, "333", "ｿ", "7800");
            Assert.AreEqual(16, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest016()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "愛知県名古屋市", "333", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest017()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest018()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", null, "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest019()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "あああ", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest020()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "AAA", "ｿ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest021()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "", "7800");
            Assert.AreEqual(16, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest022()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", null, "7800");
            Assert.AreEqual(16, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest023()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ﾝ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest024()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ﾍ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest025()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ｼ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest026()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ｵ", "7800");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest027()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ｿ", "");
            Assert.AreEqual(16, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest028()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ｿ", null);
            Assert.AreEqual(16, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest029()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ｿ", "ああああ");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest030()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋", "333", "ｿ", "AAAA");
            Assert.AreEqual(0, models.Count);
        }

        [TestMethod]
        public void GetReservationListUnitTest031()
        {
            var context = new L0ServiceContext("AC9L10102");
            List<ReservationModel> models = context.Reservation.GetReservationList("02", "108", "20160927", "名古屋  ", "333", "ｿ", "7800");
            Assert.AreEqual(2, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("02", model.CdKaisya);
            Assert.AreEqual("108", model.CdTenpo);
            Assert.AreEqual("20160927", model.DtYoyaku);
            Assert.AreEqual("1000", model.TmYotei);
            Assert.AreEqual("XXXXXXXXXX", model.KnOkyakuse);
            Assert.AreEqual(null, model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸＸＸＸＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("名古屋", model.KjRikusim);
            Assert.AreEqual("333", model.KbNosyasyu);
            Assert.AreEqual("ｿ", model.CdNogyotai);
            Assert.AreEqual("7800", model.NoNoseiri);
            Assert.AreEqual("GS300h VER-L", model.MjSyamei);
            Assert.AreEqual(null, model.KjColor);
            Assert.AreEqual("    ", model.CdColor);
            Assert.AreEqual("車検", model.MjMokua);
            Assert.AreEqual("車検", model.MjMokup);
            Assert.AreEqual("14", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
        }

        [TestMethod]
        public void GetReservationListUnitTest032()
        {
            var context = new L0ServiceContext("AC9L10102"); 
            List<ReservationModel> models = context.Reservation.GetReservationList("01", "77", "20161017", "尾張小牧", "331", "ﾀ", "5335");
            Assert.AreEqual(2, models.Count);
            ReservationModel model = models[0];
            Assert.AreEqual("01", model.CdKaisya);
            Assert.AreEqual("77 ", model.CdTenpo);
            Assert.AreEqual("20161017", model.DtYoyaku);
            Assert.AreEqual("1215", model.TmYotei);
            Assert.AreEqual("XXXX", model.KnOkyakuse);
            Assert.AreEqual("XXX", model.KnOkyakume);
            Assert.AreEqual("ＸＸＸＸＸＸ", model.KjOkyakum1);
            Assert.AreEqual("尾張小牧", model.KjRikusim);
            Assert.AreEqual("331", model.KbNosyasyu);
            Assert.AreEqual("ﾀ", model.CdNogyotai);
            Assert.AreEqual("5335", model.NoNoseiri);
            Assert.AreEqual("HSh", model.MjSyamei);
            Assert.AreEqual("青", model.KjColor);
            Assert.AreEqual("8V3 ", model.CdColor);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("車検", model.MjMokua);
            Assert.AreEqual("車検", model.MjMokup);
            Assert.AreEqual("14", model.CdNyushukko);
            Assert.AreEqual("0", model.KbExtbirth);
            Assert.AreEqual("0", model.KbExtecare);
        }
    }
}
