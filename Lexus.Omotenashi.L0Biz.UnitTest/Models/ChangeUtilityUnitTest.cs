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

        // カラーコード文字列変換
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

        // 表示略称変換
        [TestMethod]
        public void ChangeCompanyNameUnitTest001()
        {
            string companyName = ChangeUtility.ChangecompanyName("株式会社「社名」株式会社");
            Assert.AreEqual("(株)「社名」(株)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest002()
        {
            string companyName = ChangeUtility.ChangecompanyName("有限会社「社名」有限会社");
            Assert.AreEqual("(有)「社名」(有)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest003()
        {
            string companyName = ChangeUtility.ChangecompanyName("合資会社「社名」合資会社");
            Assert.AreEqual("(合資)「社名」(合資)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest004()
        {
            string companyName = ChangeUtility.ChangecompanyName("合同会社「社名」合同会社");
            Assert.AreEqual("(合同)「社名」(合同)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest005()
        {
            string companyName = ChangeUtility.ChangecompanyName("合名会社「社名」合名会社");
            Assert.AreEqual("(合名)「社名」(合名)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest006()
        {
            string companyName = ChangeUtility.ChangecompanyName("社会保険労務士法人「社名」社会保険労務士法人");
            Assert.AreEqual("(社保)「社名」(社保)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest007()
        {
            string companyName = ChangeUtility.ChangecompanyName("特定非営利活動法人「社名」特定非営利活動法人");
            Assert.AreEqual("NPO「社名」NPO", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest008()
        {
            string companyName = ChangeUtility.ChangecompanyName("司法書士法人「社名」司法書士法人");
            Assert.AreEqual("(司)「社名」(司)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest009()
        {
            string companyName = ChangeUtility.ChangecompanyName("特許業務法人「社名」特許業務法人");
            Assert.AreEqual("(特)「社名」(特)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest010()
        {
            string companyName = ChangeUtility.ChangecompanyName("一般社団法人「社名」一般社団法人");
            Assert.AreEqual("(一社団)「社名」(一社団)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest011()
        {
            string companyName = ChangeUtility.ChangecompanyName("一般財団法人「社名」一般財団法人");
            Assert.AreEqual("(一財団)「社名」(一財団)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest012()
        {
            string companyName = ChangeUtility.ChangecompanyName("公益財団法人「社名」公益財団法人");
            Assert.AreEqual("(公財)「社名」(公財)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest013()
        {
            string companyName = ChangeUtility.ChangecompanyName("医療財団法人「社名」医療財団法人");
            Assert.AreEqual("(医財)「社名」(医財)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest014()
        {
            string companyName = ChangeUtility.ChangecompanyName("社会医療法人「社名」社会医療法人");
            Assert.AreEqual("(社医)「社名」(社医)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest015()
        {
            string companyName = ChangeUtility.ChangecompanyName("社会福祉法人「社名」社会福祉法人");
            Assert.AreEqual("(社福)「社名」(社福)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest016()
        {
            string companyName = ChangeUtility.ChangecompanyName("国立大学法人「社名」国立大学法人");
            Assert.AreEqual("(国大)「社名」(国大)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest017()
        {
            string companyName = ChangeUtility.ChangecompanyName("税理士法人「社名」税理士法人");
            Assert.AreEqual("(税)「社名」(税)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest018()
        {
            string companyName = ChangeUtility.ChangecompanyName("NPO法人「社名」NPO法人");
            Assert.AreEqual("NPO「社名」NPO", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest019()
        {
            string companyName = ChangeUtility.ChangecompanyName("医療法人「社名」医療法人");
            Assert.AreEqual("(医)「社名」(医)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest020()
        {
            string companyName = ChangeUtility.ChangecompanyName("監査法人「社名」監査法人");
            Assert.AreEqual("(監)「社名」(監)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest021()
        {
            string companyName = ChangeUtility.ChangecompanyName("社団法人「社名」社団法人");
            Assert.AreEqual("(社団)「社名」(社団)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest022()
        {
            string companyName = ChangeUtility.ChangecompanyName("財団法人「社名」財団法人");
            Assert.AreEqual("(財団)「社名」(財団)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest023()
        {
            string companyName = ChangeUtility.ChangecompanyName("学校法人「社名」学校法人");
            Assert.AreEqual("(学)「社名」(学)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest024()
        {
            string companyName = ChangeUtility.ChangecompanyName("宗教法人「社名」宗教法人");
            Assert.AreEqual("(宗)「社名」(宗)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest025()
        {
            string companyName = ChangeUtility.ChangecompanyName("社会法人「社名」社会法人");
            Assert.AreEqual("(社)「社名」(社)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest026()
        {
            string companyName = ChangeUtility.ChangecompanyName("福祉法人「社名」福祉法人");
            Assert.AreEqual("(福)「社名」(福)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest027()
        {
            string companyName = ChangeUtility.ChangecompanyName("生活協同組合「社名」生活協同組合");
            Assert.AreEqual("生協「社名」生協", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest028()
        {
            string companyName = ChangeUtility.ChangecompanyName("農業協同組合「社名」農業協同組合");
            Assert.AreEqual("農協「社名」農協", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest029()
        {
            string companyName = ChangeUtility.ChangecompanyName("企業組合「社名」企業組合");
            Assert.AreEqual("(企)「社名」(企)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest030()
        {
            string companyName = ChangeUtility.ChangecompanyName("協同組合「社名」協同組合");
            Assert.AreEqual("(協)「社名」(協)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest031()
        {
            string companyName = ChangeUtility.ChangecompanyName("労働組合「社名」労働組合");
            Assert.AreEqual("労組「社名」労組", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest032()
        {
            string companyName = ChangeUtility.ChangecompanyName("農業組合「社名」農業組合");
            Assert.AreEqual("農組「社名」農組", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest033()
        {
            string companyName = ChangeUtility.ChangecompanyName("森林組合「社名」森林組合");
            Assert.AreEqual("森組「社名」森組", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest034()
        {
            string companyName = ChangeUtility.ChangecompanyName("共同組合「社名」共同組合");
            Assert.AreEqual("共組「社名」共組", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest035()
        {
            string companyName = ChangeUtility.ChangecompanyName("信用金庫「社名」信用金庫");
            Assert.AreEqual("信金「社名」信金", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest036()
        {
            string companyName = ChangeUtility.ChangecompanyName("株式会社「社名」");
            Assert.AreEqual("(株)「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest037()
        {
            string companyName = ChangeUtility.ChangecompanyName("「社名」株式会社");
            Assert.AreEqual("「社名」(株)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest038()
        {
            string companyName = ChangeUtility.ChangecompanyName("「社名」株式会社「社名」");
            Assert.AreEqual("「社名」(株)「社名」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest039()
        {
            string companyName = ChangeUtility.ChangecompanyName("株式会社「社名」有限会社");
            Assert.AreEqual("(株)「社名」(有)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest040()
        {
            string companyName = ChangeUtility.ChangecompanyName("株　式会社");
            Assert.AreEqual("株　式会社", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest041()
        {
            string companyName = ChangeUtility.ChangecompanyName("株式会社　「社名」　株式会社");
            Assert.AreEqual("(株)　「社名」　(株)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest042()
        {
            string companyName = ChangeUtility.ChangecompanyName("株式会社 「社名」 株式会社");
            Assert.AreEqual("(株) 「社名」 (株)", companyName);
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

        // 表示略称変換(ｶﾀｶﾅ)
        [TestMethod]
        public void ChangeCompanyNameUnitTest045()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual("(ｶﾌﾞ)「ｼｬﾒｲ」(ｶﾌﾞ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest046()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾌﾞｼｷｶｲｼｬ「ｼｬﾒｲ」ｶﾌﾞｼｷｶｲｼｬ");
            Assert.AreEqual("(ｶﾌﾞ)「ｼｬﾒｲ」(ｶﾌﾞ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest047()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾕｳｹﾞﾝｶﾞｲｼｬ「ｼｬﾒｲ」ﾕｳｹﾞﾝｶﾞｲｼｬ");
            Assert.AreEqual("(ﾕｳ)「ｼｬﾒｲ」(ﾕｳ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest048()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾕｳｹﾞﾝｶｲｼｬ「ｼｬﾒｲ」ﾕｳｹﾞﾝｶｲｼｬ");
            Assert.AreEqual("(ﾕｳ)「ｼｬﾒｲ」(ﾕｳ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest049()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺﾞｳｼｶﾞｲｼｬ「ｼｬﾒｲ」ｺﾞｳｼｶﾞｲｼｬ");
            Assert.AreEqual("(ｺﾞｳｼ)「ｼｬﾒｲ」(ｺﾞｳｼ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest050()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺﾞｳｼｶｲｼｬ「ｼｬﾒｲ」ｺﾞｳｼｶｲｼｬ");
            Assert.AreEqual("(ｺﾞｳｼ)「ｼｬﾒｲ」(ｺﾞｳｼ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest051()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺﾞｳﾄﾞｳｶﾞｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾄﾞｳｶﾞｲｼｬ");
            Assert.AreEqual("(ｺﾞｳﾄﾞｳ)「ｼｬﾒｲ」(ｺﾞｳﾄﾞｳ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest052()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺﾞｳﾄﾞｳｶｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾄﾞｳｶｲｼｬ");
            Assert.AreEqual("(ｺﾞｳﾄﾞｳ)「ｼｬﾒｲ」(ｺﾞｳﾄﾞｳ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest053()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺﾞｳﾒｲｶﾞｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾒｲｶﾞｲｼｬ");
            Assert.AreEqual("(ｺﾞｳﾒｲ)「ｼｬﾒｲ」(ｺﾞｳﾒｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest054()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺﾞｳﾒｲｶｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾒｲｶｲｼｬ");
            Assert.AreEqual("(ｺﾞｳﾒｲ)「ｼｬﾒｲ」(ｺﾞｳﾒｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest055()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼｬｶｲﾎｹﾝﾛｳﾑｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲﾎｹﾝﾛｳﾑｼﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｼｬﾎ)「ｼｬﾒｲ」(ｼｬﾎ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest056()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾄｸﾃｲﾋｴｲﾘｶﾂﾄﾞｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ﾄｸﾃｲﾋｴｲﾘｶﾂﾄﾞｳﾎｳｼﾞﾝ");
            Assert.AreEqual("NPO「ｼｬﾒｲ」NPO", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest057()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼﾎｳｼｮｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼﾎｳｼｮｼﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｼ)「ｼｬﾒｲ」(ｼ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest058()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾄｯｷｮｷﾞｮｳﾑﾎｳｼﾞﾝ「ｼｬﾒｲ」ﾄｯｷｮｷﾞｮｳﾑﾎｳｼﾞﾝ");
            Assert.AreEqual("(ﾄｸ)「ｼｬﾒｲ」(ﾄｸ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest059()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｲｯﾊﾟﾝｼｬﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲｯﾊﾟﾝｼｬﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｲﾁｼｬ)「ｼｬﾒｲ」(ｲﾁｼｬ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest060()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｲｯﾊﾟﾝｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲｯﾊﾟﾝｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｲﾁｻﾞｲ)「ｼｬﾒｲ」(ｲﾁｻﾞｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest061()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺｳｴｷｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｺｳｴｷｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｺｳｻﾞｲ)「ｼｬﾒｲ」(ｺｳｻﾞｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest062()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｲﾘｮｳｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲﾘｮｳｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｲｻﾞｲ)「ｼｬﾒｲ」(ｲｻﾞｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest063()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼｬｶｲｲﾘｮｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲｲﾘｮｳﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｼｬｲ)「ｼｬﾒｲ」(ｼｬｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest064()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼｬｶｲﾌｸｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲﾌｸｼﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｼｬﾌｸ)「ｼｬﾒｲ」(ｼｬﾌｸ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest065()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｺｸﾘﾂﾀﾞｲｶﾞｸﾎｳｼﾞﾝ「ｼｬﾒｲ」ｺｸﾘﾂﾀﾞｲｶﾞｸﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｺｸﾀﾞｲ)「ｼｬﾒｲ」(ｺｸﾀﾞｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest066()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｾﾞｲﾘｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｾﾞｲﾘｼﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｾﾞｲ)「ｼｬﾒｲ」(ｾﾞｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest067()
        {
            string companyName = ChangeUtility.ChangecompanyName("NPOﾎｳｼﾞﾝ「ｼｬﾒｲ」NPOﾎｳｼﾞﾝ");
            Assert.AreEqual("NPO「ｼｬﾒｲ」NPO", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest068()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｲﾘｮｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲﾘｮｳﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｲ)「ｼｬﾒｲ」(ｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest069()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾝｻﾎｳｼﾞﾝ「ｼｬﾒｲ」ｶﾝｻﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｶﾝ)「ｼｬﾒｲ」(ｶﾝ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest070()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼｬﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｼｬ)「ｼｬﾒｲ」(ｼｬ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest071()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｻﾞｲ)「ｼｬﾒｲ」(ｻﾞｲ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest072()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾞｯｺｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｶﾞｯｺｳﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｶﾞｸ)「ｼｬﾒｲ」(ｶﾞｸ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest073()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼｭｳｷｮｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｭｳｷｮｳﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｼｭｳ)「ｼｬﾒｲ」(ｼｭｳ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest074()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼｬｶｲﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲﾎｳｼﾞﾝ");
            Assert.AreEqual("(ｼｬｶ)「ｼｬﾒｲ」(ｼｬｶ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest075()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾌｸｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ﾌｸｼﾎｳｼﾞﾝ");
            Assert.AreEqual("(ﾌｸ)「ｼｬﾒｲ」(ﾌｸ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest076()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｾｲｶﾂｷｮｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ｾｲｶﾂｷｮｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("ｾｲｷｮｳ「ｼｬﾒｲ」ｾｲｷｮｳ", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest077()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾉｳｷﾞｮｳｷｮｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ﾉｳｷﾞｮｳｷｮｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("ﾉｳｷｮｳ「ｼｬﾒｲ」ﾉｳｷｮｳ", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest078()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｷｷﾞｮｳｸﾐｱｲ「ｼｬﾒｲ」ｷｷﾞｮｳｸﾐｱｲ");
            Assert.AreEqual("(ｷ)「ｼｬﾒｲ」(ｷ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest079()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｷｮｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ｷｮｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("(ｷｮｳ)「ｼｬﾒｲ」(ｷｮｳ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest080()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾛｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ﾛｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("ﾛｳｸﾐ「ｼｬﾒｲ」ﾛｳｸﾐ", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest081()
        {
            string companyName = ChangeUtility.ChangecompanyName("ﾉｳｷﾞｮｳｸﾐｱｲ「ｼｬﾒｲ」ﾉｳｷﾞｮｳｸﾐｱｲ");
            Assert.AreEqual("ﾉｳｸﾐ「ｼｬﾒｲ」ﾉｳｸﾐ", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest082()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼﾝﾘﾝｸﾐｱｲ「ｼｬﾒｲ」ｼﾝﾘﾝｸﾐｱｲ");
            Assert.AreEqual("ｼﾝｸﾐ「ｼｬﾒｲ」ｼﾝｸﾐ", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest084()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｼﾝﾖｳｷﾝｺ「ｼｬﾒｲ」ｼﾝﾖｳｷﾝｺ");
            Assert.AreEqual("ｼﾝｷﾝ「ｼｬﾒｲ」ｼﾝｷﾝ", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest085()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」");
            Assert.AreEqual("(ｶﾌﾞ)「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest086()
        {
            string companyName = ChangeUtility.ChangecompanyName("「ｼｬﾒｲ」ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」(ｶﾌﾞ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest087()
        {
            string companyName = ChangeUtility.ChangecompanyName("「ｼｬﾒｲ」ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」");
            Assert.AreEqual("「ｼｬﾒｲ」(ｶﾌﾞ)「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest088()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」ﾕｳｹﾞﾝｶﾞｲｼｬ");
            Assert.AreEqual("(ｶﾌﾞ)「ｼｬﾒｲ」(ﾕｳ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest089()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾌﾞ ｼｷｶﾞｲｼｬ");
            Assert.AreEqual("ｶﾌﾞ ｼｷｶﾞｲｼｬ", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest090()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ　「ｼｬﾒｲ」　ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual("(ｶﾌﾞ)　「ｼｬﾒｲ」　(ｶﾌﾞ)", companyName);
        }

        [TestMethod]
        public void ChangeCompanyNameUnitTest091()
        {
            string companyName = ChangeUtility.ChangecompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ 「ｼｬﾒｲ」 ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual("(ｶﾌﾞ) 「ｼｬﾒｲ」 (ｶﾌﾞ)", companyName);
        }
    }
}