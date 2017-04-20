using System;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L0Biz.Util;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Util
{
    [TestClass]
    public class ConvUtilTest
    {
        [TestMethod]
        public void GetWorkStatusTextTest()
        {
            // 正常系
            #region サービス
            Assert.AreEqual("整備待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT));
            Assert.AreEqual("整備中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE, false));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE, true));
            Assert.AreEqual("洗車待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.WASH_WAIT));
            Assert.AreEqual("洗車中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.WASH_IN));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.WASH_COMPLETE));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.WIPE_WAIT));
            Assert.AreEqual("拭上中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.WIPE_IN));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE, L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE));
            #endregion
            #region 洗車
            Assert.AreEqual("洗車待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT));
            Assert.AreEqual("洗車待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.WASH_WAIT));
            Assert.AreEqual("洗車中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.WASH_IN));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.WASH_COMPLETE));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.WIPE_WAIT));
            Assert.AreEqual("拭上中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.WIPE_IN));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.WASH, L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE));
            #endregion
            #region サービス飛び込み
            Assert.AreEqual("待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT, L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT));
            Assert.AreEqual("洗車中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT, L3Constant.DB.CD_STTSWORK.WASH_IN));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT, L3Constant.DB.CD_STTSWORK.WASH_COMPLETE));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT, L3Constant.DB.CD_STTSWORK.WIPE_WAIT));
            Assert.AreEqual("拭上中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT, L3Constant.DB.CD_STTSWORK.WIPE_IN));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.SERVICE_INTERRUPT, L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE));
            #endregion
            #region 洗車(内装清掃)
            Assert.AreEqual("清掃待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT));
            Assert.AreEqual("清掃待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.WASH_WAIT));
            Assert.AreEqual("清掃待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.WASH_IN));
            Assert.AreEqual("清掃待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.WASH_COMPLETE));
            Assert.AreEqual("清掃待ち", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.WIPE_WAIT));
            Assert.AreEqual("清掃中", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.WIPE_IN));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText(L3Constant.DB_L2.CD_MOKUTEKI.CLEANING, L3Constant.DB.CD_STTSWORK.WIPE_COMPLETE));
            #endregion

            // 異常系
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText("00", "00"));
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText(null, null));
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText("00", null));
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText(null, "00"));
        }
    }
}
