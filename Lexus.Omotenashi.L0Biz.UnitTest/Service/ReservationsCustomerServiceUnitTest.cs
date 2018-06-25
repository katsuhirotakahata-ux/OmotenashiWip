using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 予定客のステータスを更新するAPIの単体テスト
    /// </summary>
    [TestClass]
    public class ReservationsCustomerServiceUnitTest
    {
        public ReservationsCustomerServiceUnitTest()
        {
        }

        private TestContext testContextInstance;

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
        /// 車両IDと顧客IDが一致するデータのステータスを来店予定から来店中に更新するテスト
        /// </summary>
        [TestMethod]
        public void VisitUnitTest001()
        {
            decimal vclCd = 1010501;
            decimal cstmrCd = 1010501;
            decimal rttCd = 1010501;
            string kaisyaCd = "01";
            string tenpoCd = "30";
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.Visit(vclCd, cstmrCd, rttCd, kaisyaCd, tenpoCd);
        }

        /// <summary>
        /// 予約IDが一致するデータのステータスを来店予定から来店中に更新するテスト
        /// </summary>
        [TestMethod]
        public void VisitUnitTest002()
        {
            decimal yoyakuCd = 1010502;
            decimal rttCd = 1010502;
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.Visit(yoyakuCd, rttCd);
        }

        /// <summary>
        /// 予約IDが一致するデータのステータスを来店中から来店予定にし、
        /// 来店通知IDをnullに更新するテスト
        /// </summary>
        [TestMethod]
        public void VisitCancelUnitTest()
        {
            decimal yoyakuCd = 1010502;
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.VisitCancel(yoyakuCd);
        }

        /// <summary>
        /// 来店通知IDが一致するデータのステータスを来店中から退店済に更新するテスト
        /// </summary>
        [TestMethod]
        public void LeaveUnitTest()
        {
            decimal rttCd = 1010501;
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.Leave(rttCd);
        }

        /// <summary>
        /// 来店通知IDが一致するデータのステータスを退店済から来店中に更新するテスト
        /// </summary>
        [TestMethod]
        public void LeaveCancelUnitTest()
        {
            decimal rttCd = 1010501;
            var context = new L0ServiceContext("AC9L10105");
            context.ReservationsCustomer.LeaveCancel(rttCd);
        }
    }
}
