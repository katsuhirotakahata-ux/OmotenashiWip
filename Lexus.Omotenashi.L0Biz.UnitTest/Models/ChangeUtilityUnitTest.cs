using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Models;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Models
{
    /// <summary>
    /// ChangeUtilityUnitTest の概要の説明
    /// </summary>
    [TestClass]
    public class ChangeUtilityUnitTest
    {
        public ChangeUtilityUnitTest()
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

        //カラーコード文字列変換
        [TestMethod]
        public void ChangeColorNameUnitTest001()
        {
            string colorName = ChangeUtility.ChangeColorName("000");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest002()
        {
            string colorName = ChangeUtility.ChangeColorName("001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest003()
        {
            string colorName = ChangeUtility.ChangeColorName("011");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest004()
        {
            string colorName = ChangeUtility.ChangeColorName("00A");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest005()
        {
            string colorName = ChangeUtility.ChangeColorName("0AA");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest006()
        {
            string colorName = ChangeUtility.ChangeColorName("0001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest007()
        {
            string colorName = ChangeUtility.ChangeColorName("00001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest008()
        {
            string colorName = ChangeUtility.ChangeColorName("000001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest009()
        {
            string colorName = ChangeUtility.ChangeColorName("111");
            Assert.AreEqual("銀", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest010()
        {
            string colorName = ChangeUtility.ChangeColorName("222");
            Assert.AreEqual("黒", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest011()
        {
            string colorName = ChangeUtility.ChangeColorName("333");
            Assert.AreEqual("赤", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest012()
        {
            string colorName = ChangeUtility.ChangeColorName("444");
            Assert.AreEqual("橙", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest013()
        {
            string colorName = ChangeUtility.ChangeColorName("555");
            Assert.AreEqual("黄", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest014()
        {
            string colorName = ChangeUtility.ChangeColorName("666");
            Assert.AreEqual("緑", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest015()
        {
            string colorName = ChangeUtility.ChangeColorName("777");
            Assert.AreEqual("水色", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest016()
        {
            string colorName = ChangeUtility.ChangeColorName("888");
            Assert.AreEqual("青", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest017()
        {
            string colorName = ChangeUtility.ChangeColorName("999");
            Assert.AreEqual("紫", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest018()
        {
            string colorName = ChangeUtility.ChangeColorName(null);
            Assert.AreEqual(string.Empty, colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest019()
        {
            string colorName = ChangeUtility.ChangeColorName("ABC");
            Assert.AreEqual(string.Empty, colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest020()
        {
            string colorName = ChangeUtility.ChangeColorName("あいう");
            Assert.AreEqual(string.Empty, colorName);
        }

        //
        [TestMethod]
        public void ChangeCompanyNameUnitTest001()
        {
            string companyName = ChangeUtility.ChangecompanyName("　株式会社「社名」　株式会社");
            Assert.AreEqual("(株)「社名」(株)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest002()
        {
            string companyName = ChangeUtility.ChangecompanyName(" 株式会社「社名」 株式会社");
            Assert.AreEqual("(株)「社名」(株)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest003()
        {
            string companyName = ChangeUtility.ChangecompanyName("株式会社「社名」株式会社");
            Assert.AreEqual("(株)「社名」(株)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest004()
        {
            string companyName = ChangeUtility.ChangecompanyName("　有限会社「社名」　有限会社");
            Assert.AreEqual("(有)「社名」(有)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest005()
        {
            string companyName = ChangeUtility.ChangecompanyName(" 有限会社「社名」 有限会社");
            Assert.AreEqual("(有)「社名」(有)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest006()
        {
            string companyName = ChangeUtility.ChangecompanyName("有限会社「社名」有限会社");
            Assert.AreEqual("(有)「社名」(有)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest007()
        {
            string companyName = ChangeUtility.ChangecompanyName("合資会社「社名」合資会社");
            Assert.AreEqual("(合)「社名」(合)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest008()
        {
            string companyName = ChangeUtility.ChangecompanyName("合同会社「社名」合同会社");
            Assert.AreEqual("合同会社「社名」合同会社", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest009()
        {
            string companyName = ChangeUtility.ChangecompanyName("合名会社「社名」合名会社");
            Assert.AreEqual("合名会社「社名」合名会社", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest010()
        {
            string companyName = ChangeUtility.ChangecompanyName("相互会社「社名」相互会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest011()
        {
            string companyName = ChangeUtility.ChangecompanyName("社会保険労務士法人「社名」社会保険労務士法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest012()
        {
            string companyName = ChangeUtility.ChangecompanyName("特定非営利活動法人「社名」特定非営利活動法人");
            Assert.AreEqual("NPO「社名」NPO", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest013()
        {
            string companyName = ChangeUtility.ChangecompanyName("司法書士法人「社名」司法書士法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest014()
        {
            string companyName = ChangeUtility.ChangecompanyName("行政書士法人「社名」行政書士法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest015()
        {
            string companyName = ChangeUtility.ChangecompanyName("特許業務法人「社名」特許業務法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest016()
        {
            string companyName = ChangeUtility.ChangecompanyName("一般社団法人「社名」一般社団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest017()
        {
            string companyName = ChangeUtility.ChangecompanyName("一般財団法人「社名」一般財団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest018()
        {
            string companyName = ChangeUtility.ChangecompanyName("公益財団法人「社名」公益財団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest019()
        {
            string companyName = ChangeUtility.ChangecompanyName("社会医療法人「社名」社会医療法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest020()
        {
            string companyName = ChangeUtility.ChangecompanyName("社旗福祉法人「社名」社旗福祉法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest021()
        {
            string companyName = ChangeUtility.ChangecompanyName("社会福祉法人「社名」社会福祉法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest022()
        {
            string companyName = ChangeUtility.ChangecompanyName("国立大学法人「社名」国立大学法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest023()
        {
            string companyName = ChangeUtility.ChangecompanyName("税理士法人「社名」税理士法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest024()
        {
            string companyName = ChangeUtility.ChangecompanyName("NPO法人「社名」NPO法人");
            Assert.AreEqual("NPO「社名」NPO", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest025()
        {
            string companyName = ChangeUtility.ChangecompanyName("監査法人「社名」監査法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest026()
        {
            string companyName = ChangeUtility.ChangecompanyName("社団法人「社名」社団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest027()
        {
            string companyName = ChangeUtility.ChangecompanyName("財団法人「社名」財団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest028()
        {
            string companyName = ChangeUtility.ChangecompanyName("学校法人「社名」学校法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest029()
        {
            string companyName = ChangeUtility.ChangecompanyName("宗教法人「社名」宗教法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest030()
        {
            string companyName = ChangeUtility.ChangecompanyName("医療法人「社名」医療法人");
            Assert.AreEqual("(医)「社名」(医)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest031()
        {
            string companyName = ChangeUtility.ChangecompanyName("厚生農業協同組合「社名」厚生農業協同組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest032()
        {
            string companyName = ChangeUtility.ChangecompanyName("生活協同組合「社名」生活協同組合");
            Assert.AreEqual("生協「社名」生協", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest033()
        {
            string companyName = ChangeUtility.ChangecompanyName("農業協同組合「社名」農業協同組合");
            Assert.AreEqual("農協「社名」農協", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest034()
        {
            string companyName = ChangeUtility.ChangecompanyName("協同組合「社名」協同組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest035()
        {
            string companyName = ChangeUtility.ChangecompanyName("企業組合「社名」企業組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest036()
        {
            string companyName = ChangeUtility.ChangecompanyName("労働組合「社名」労働組合");
            Assert.AreEqual("労組「社名」労組", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest037()
        {
            string companyName = ChangeUtility.ChangecompanyName("信用金庫「社名」信用金庫");
            Assert.AreEqual("信金「社名」信金", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest038()
        {
            string companyName = ChangeUtility.ChangecompanyName("　株式会社「社名」");
            Assert.AreEqual("(株)「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest039()
        {
            string companyName = ChangeUtility.ChangecompanyName("「社名」　株式会社");
            Assert.AreEqual("「社名」(株)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest040()
        {
            string companyName = ChangeUtility.ChangecompanyName("「社名」　株式会社「社名」");
            Assert.AreEqual("「社名」(株)「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest041()
        {
            string companyName = ChangeUtility.ChangecompanyName("　株式会社「社名」　有限会社");
            Assert.AreEqual("(株)「社名」(有)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest042()
        {
            string companyName = ChangeUtility.ChangecompanyName("カブ　式会社");
            Assert.AreEqual("カブ　式会社", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest043()
        {
            string companyName = ChangeUtility.ChangecompanyName(null);
            Assert.IsNull(companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest044()
        {
            string companyName = ChangeUtility.ChangecompanyName("");
            Assert.AreEqual("", companyName);
        }
    }
}