using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 来店予定作成のUnitTest
    /// </summary>
    [TestClass]
    public class CreateReservationServiceUnitTest
    {
        public CreateReservationServiceUnitTest()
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

        /// <summary>
        /// 会社コードがnull
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest001()
        {
            string kaisyaCd = null;
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1001, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 会社コードが空文字
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest002()
        {
            string kaisyaCd = "";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1001, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 会社コードがサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest003()
        {
            string kaisyaCd = "123";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3001, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 店舗コードがnull
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest004()
        {
            string kaisyaCd = "02";
            string tenpoCd = null;
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1002, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 店舗コードが空文字
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest005()
        {
            string kaisyaCd = "02";
            string tenpoCd = "";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1002, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 店舗コードがサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest006()
        {
            string kaisyaCd = "02";
            string tenpoCd = "1234";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3002, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約年月日がnull
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest007()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = null;
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1003, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約年月日が空文字
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest008()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1003, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約年月日が値チェックエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest009()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "yyyyMMdd";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(4003, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約年月日が型エラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest010()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170232";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(2003, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約年月日がサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest011()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "123456789";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3003, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約時間がnull
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest012()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = null;
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1004, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約時間が空文字
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest013()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1004, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約時間が値チェックエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest014()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "HHmm";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(4004, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 予約時間がサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest015()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "12345";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3004, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 来店目的コードがnull
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest016()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = null;
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1005, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 来店目的コードが空文字
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest017()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1005, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 来店目的コードがサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest018()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "123";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3005, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 入出庫区分がnull
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest019()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = null;
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(0, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 入出庫区分が空文字
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest020()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(9100, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 入出庫区分がサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest021()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "123";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3006, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 車両IDがサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest022()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 12345678901;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3007, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 車両情報がない来店予定作成
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest023()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 0;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(0, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 顧客IDがサイズエラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest024()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 12345678901;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(3008, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 顧客情報が存在しない
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest025()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 0;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(1108, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// 車両情報のある来店予定作成
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest026()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(0, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }

        /// <summary>
        /// データ重複エラー
        /// </summary>
        [TestMethod]
        public void CreateReservationUnitTest027()
        {
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string yoyakuDt = "20170211";
            string yoteiTm = "1200";
            string mokutekiCd = "20";
            string nyusyukkoCd = "10";
            decimal vclCd = 20170211;
            decimal cstmrCd = 20170211;
            L0ServiceContext context = new L0ServiceContext("AC9L10107");
            Assert.AreEqual(9100, context.CreateReservationService.CreateReservation(kaisyaCd, tenpoCd, yoyakuDt, yoteiTm, mokutekiCd, nyusyukkoCd, vclCd, cstmrCd));
        }
    }
}
