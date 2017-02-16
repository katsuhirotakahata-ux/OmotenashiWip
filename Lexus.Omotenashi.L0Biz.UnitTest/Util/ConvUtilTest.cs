using System;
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
            Assert.AreEqual("待ち", ConvUtil.GetWorkStatusText("10", "10"));
            Assert.AreEqual("整備中", ConvUtil.GetWorkStatusText("10", "11"));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText("10", "12"));

            Assert.AreEqual("洗車待ち", ConvUtil.GetWorkStatusText("20", "20"));
            Assert.AreEqual("洗車待ち", ConvUtil.GetWorkStatusText("20", "21"));
            Assert.AreEqual("洗車中", ConvUtil.GetWorkStatusText("20", "22"));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText("20", "23"));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText("20", "30"));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText("20", "31"));
            Assert.AreEqual("拭上中", ConvUtil.GetWorkStatusText("20", "32"));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText("20", "33"));

            Assert.AreEqual("待ち", ConvUtil.GetWorkStatusText("40", "10"));
            Assert.AreEqual("洗車中", ConvUtil.GetWorkStatusText("40", "22"));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText("40", "23"));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText("40", "30"));
            Assert.AreEqual("拭上待ち", ConvUtil.GetWorkStatusText("40", "31"));
            Assert.AreEqual("拭上中", ConvUtil.GetWorkStatusText("40", "32"));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText("40", "33"));

            Assert.AreEqual("内装清掃待ち", ConvUtil.GetWorkStatusText("21", "20"));
            Assert.AreEqual("内装清掃待ち", ConvUtil.GetWorkStatusText("21", "21"));
            Assert.AreEqual("内装清掃待ち", ConvUtil.GetWorkStatusText("21", "22"));
            Assert.AreEqual("内装清掃待ち", ConvUtil.GetWorkStatusText("21", "23"));
            Assert.AreEqual("内装清掃待ち", ConvUtil.GetWorkStatusText("21", "30"));
            Assert.AreEqual("内装清掃待ち", ConvUtil.GetWorkStatusText("21", "31"));
            Assert.AreEqual("内装清掃中", ConvUtil.GetWorkStatusText("21", "32"));
            Assert.AreEqual("完了", ConvUtil.GetWorkStatusText("21", "33"));

            // 異常系
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText("00", "00"));
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText(null, null));
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText("00", null));
            Assert.AreEqual(string.Empty, ConvUtil.GetWorkStatusText(null, "00"));
        }
    }
}
