using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 受付共通処理をする単体テスト
    /// </summary>
    [TestClass]
    public class ReceptionServiceUnitTest
    {
        public ReceptionServiceUnitTest()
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
        /// 受付情報の仮登録をするテスト
        /// </summary>
        [TestMethod]
        public void ReceptionTemporarilyRegisterUnitTest()
        {
            // 会社コード
            string kaisyaCd = "01";

            // 店舗コード
            string tenpoCd = "30 ";

            // 来店通知ID
            decimal raitenTutiId = 9999;

            // 来店目的コード
            string raitenMokutekiCd = "20";

            // 来店目的名称
            string raitenMokutekiName = "洗車";

            // 待ち預り区分
            string matiazukariKbn = "1";

            // 引渡し希望日
            string modoriDate = "20170330";

            // 引渡し希望時
            string modoriTime = "1515";

            // 休憩外出フラグ
            string kyukeigaisyutuFlg = "0";

            // 顧客ID
            decimal cdCstmr = 111;

            // 車両ID
            decimal cdVcl = 222;

            var context = new L0ServiceContext("AC9L20147");
            context.ReceptionService.ReceptionTemporarilyRegister(kaisyaCd, tenpoCd, raitenTutiId, raitenMokutekiCd, raitenMokutekiName,
                matiazukariKbn, modoriDate, modoriTime, kyukeigaisyutuFlg, cdCstmr, cdVcl);
        }
    }
}
