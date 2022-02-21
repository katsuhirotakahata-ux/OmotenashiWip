using System;
using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 来店通知情報操作APIのUnitTest
    /// </summary>
    [TestClass]
    public class NotifyVisitInfomationServiceUnitTest
    {
        #region Leave関数

        [TestMethod, TestCategory("Leave"), TestCategory("疎通確認用")]
        public void Leave_Test001()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 345;
            string FgCancel = "0";
            string result = context.NotifyVisitInfomationService.Leave(cdRtt, DateTime.Now, FgCancel);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("Leave"), TestCategory("疎通確認用")]
        public void Leave_Test002()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 345;
            string FgCancel = "1";
            string result = context.NotifyVisitInfomationService.Leave(cdRtt, DateTime.Now, FgCancel);

            Assert.AreEqual(result, "0");
        }

        #endregion

        #region UpdateWorkEndDateTime関数

        [TestMethod, TestCategory("UpdateWorkEndDateTime"), TestCategory("疎通確認用")]
        public void UpdateWorkEndDateTime_Test001()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 3630;
            string result = context.NotifyVisitInfomationService.UpdateWorkEndDateTime(cdRtt, null, null, null, null);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateWorkEndDateTime"), TestCategory("疎通確認用")]
        public void UpdateWorkEndDateTime_Test002()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 3630;
            string result = context.NotifyVisitInfomationService.UpdateWorkEndDateTime(cdRtt, string.Empty, string.Empty, string.Empty, string.Empty);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateWorkEndDateTime"), TestCategory("疎通確認用")]
        public void UpdateWorkEndDateTime_Test003()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 3630;
            string result = context.NotifyVisitInfomationService.UpdateWorkEndDateTime(cdRtt, "20170619", "1500", "20170620", "1600");

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateWorkEndDateTime"), TestCategory("疎通確認用")]
        public void UpdateWorkEndDateTime_Test004()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 3630;
            string result = context.NotifyVisitInfomationService.UpdateWorkEndDateTime(cdRtt, "20170628", "2100", string.Empty, string.Empty);

            Assert.AreEqual(result, "0");
        }

        [TestMethod, TestCategory("UpdateWorkEndDateTime"), TestCategory("疎通確認用")]
        public void UpdateWorkEndDateTime_Test005()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 3630;
            string result = context.NotifyVisitInfomationService.UpdateWorkEndDateTime(cdRtt, string.Empty, string.Empty, "20170629", "2200");

            Assert.AreEqual(result, "0");
        }

        #endregion


        [TestMethod]
        public void GetRepresentYoyakuCdFromRttCd_Test001()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            decimal cdRtt = 23656;
            var result = context.NotifyVisitInfomationService.GetRepresentYoyakuCdFromRttCd(cdRtt);

            //Assert.AreEqual(result, "0");
        }
    }
}
