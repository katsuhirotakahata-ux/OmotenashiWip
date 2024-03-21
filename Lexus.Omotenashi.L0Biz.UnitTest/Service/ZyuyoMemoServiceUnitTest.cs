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
    public class ZyuyoMemoServiceUnitTest
    {

        /// <summary>
        /// スタッフ名表示変更
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        [TestMethod]
        public  void UpdateStaffInformation(string cdKaisya, string cdTenpo)
        {
            L0ServiceContext context = new L0ServiceContext("8888");
            string kaisyaCd = "02";
            string tenpoCd = "108";
            string settingValue = "1";
            context.SC9L09804.UpdateStaffInformation(kaisyaCd, tenpoCd, settingValue);
        }
    }
}
