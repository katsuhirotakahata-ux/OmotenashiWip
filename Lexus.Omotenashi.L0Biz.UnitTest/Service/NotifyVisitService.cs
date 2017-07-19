using Lexus.Omotenashi.L0Biz.Service;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 来店通知サービスのUnitTest
    /// </summary>
    [TestClass]
    public class NotifyVisitService
    {
        /// <summary>
        /// 留意事項取得関数
        /// </summary>
        /// <param name="kaisyaCd">会社ID</param>
        /// <param name="tenpoCd">店舗ID</param>
        /// <param name="CdVcl">車両ID</param>
        /// <param name="CdCstmr">顧客ID</param>
        /// <param name="CdKotei">工程コード</param>
        /// <returns>留意事項</returns>
        /// <exception cref="ArgumentException">引数エラーの場合に送出する</exception>
        [TestMethod]
        public void GetFgRyuui()
        {
            L0ServiceContext context = new L0ServiceContext("AC9L20102");
            string kaisyaCd = "02";
            string tenpoCd = "108";
            decimal cdVcl = 345;
            decimal cdCstmr = 454;
            string[] cdKotei = new string[] { "5" };
            string result = context.NotifyVisitService.GetFgRyuui(kaisyaCd, tenpoCd, cdVcl, cdCstmr, cdKotei);

            Assert.AreEqual(result, "ドア開け禁止");
        }
    }
}
