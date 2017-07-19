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
            string colorName = ChangeUtility.ChangeColorName("02", "000");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest002()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest003()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "011");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest004()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "00A");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest005()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "0AA");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest006()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "0001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest007()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "00001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest008()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "000001");
            Assert.AreEqual("白", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest009()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "111");
            Assert.AreEqual("銀", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest010()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "222");
            Assert.AreEqual("黒", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest011()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "333");
            Assert.AreEqual("赤", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest012()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "444");
            Assert.AreEqual("橙", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest013()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "555");
            Assert.AreEqual("黄", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest014()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "666");
            Assert.AreEqual("緑", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest015()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "777");
            Assert.AreEqual("水色", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest016()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "888");
            Assert.AreEqual("青", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest017()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "999");
            Assert.AreEqual("紫", colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest018()
        {
            string colorName = ChangeUtility.ChangeColorName("02", null);
            Assert.AreEqual(string.Empty, colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest019()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "ABC");
            Assert.AreEqual(string.Empty, colorName);
        }

        [TestMethod]
        public void ChangeColorNameUnitTest020()
        {
            string colorName = ChangeUtility.ChangeColorName("02", "あいう");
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
        // ウォッチ用の表示略称変換
        [TestMethod]
        public void RemoveCompanyNameUnitTest001()
        {
            string companyName = ChangeUtility.RemoveCompanyName("株式会社「社名」株式会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest002()
        {
            string companyName = ChangeUtility.RemoveCompanyName("有限会社「社名」有限会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest003()
        {
            string companyName = ChangeUtility.RemoveCompanyName("合資会社「社名」合資会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest004()
        {
            string companyName = ChangeUtility.RemoveCompanyName("合同会社「社名」合同会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest005()
        {
            string companyName = ChangeUtility.RemoveCompanyName("合名会社「社名」合名会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest006()
        {
            string companyName = ChangeUtility.RemoveCompanyName("社会保険労務士法人「社名」社会保険労務士法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest007()
        {
            string companyName = ChangeUtility.RemoveCompanyName("特定非営利活動法人「社名」特定非営利活動法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest008()
        {
            string companyName = ChangeUtility.RemoveCompanyName("司法書士法人「社名」司法書士法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest009()
        {
            string companyName = ChangeUtility.RemoveCompanyName("特許業務法人「社名」特許業務法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest010()
        {
            string companyName = ChangeUtility.RemoveCompanyName("一般社団法人「社名」一般社団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest011()
        {
            string companyName = ChangeUtility.RemoveCompanyName("一般財団法人「社名」一般財団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest012()
        {
            string companyName = ChangeUtility.RemoveCompanyName("公益財団法人「社名」公益財団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest013()
        {
            string companyName = ChangeUtility.RemoveCompanyName("医療財団法人「社名」医療財団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest014()
        {
            string companyName = ChangeUtility.RemoveCompanyName("社会医療法人「社名」社会医療法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest015()
        {
            string companyName = ChangeUtility.RemoveCompanyName("社会福祉法人「社名」社会福祉法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest016()
        {
            string companyName = ChangeUtility.RemoveCompanyName("国立大学法人「社名」国立大学法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest017()
        {
            string companyName = ChangeUtility.RemoveCompanyName("税理士法人「社名」税理士法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest018()
        {
            string companyName = ChangeUtility.RemoveCompanyName("NPO法人「社名」NPO法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest019()
        {
            string companyName = ChangeUtility.RemoveCompanyName("医療法人「社名」医療法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest020()
        {
            string companyName = ChangeUtility.RemoveCompanyName("監査法人「社名」監査法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest021()
        {
            string companyName = ChangeUtility.RemoveCompanyName("社団法人「社名」社団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest022()
        {
            string companyName = ChangeUtility.RemoveCompanyName("財団法人「社名」財団法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest023()
        {
            string companyName = ChangeUtility.RemoveCompanyName("学校法人「社名」学校法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest024()
        {
            string companyName = ChangeUtility.RemoveCompanyName("宗教法人「社名」宗教法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest025()
        {
            string companyName = ChangeUtility.RemoveCompanyName("社会法人「社名」社会法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest026()
        {
            string companyName = ChangeUtility.RemoveCompanyName("福祉法人「社名」福祉法人");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest027()
        {
            string companyName = ChangeUtility.RemoveCompanyName("生活協同組合「社名」生活協同組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest028()
        {
            string companyName = ChangeUtility.RemoveCompanyName("農業協同組合「社名」農業協同組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest029()
        {
            string companyName = ChangeUtility.RemoveCompanyName("企業組合「社名」企業組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest030()
        {
            string companyName = ChangeUtility.RemoveCompanyName("協同組合「社名」協同組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest031()
        {
            string companyName = ChangeUtility.RemoveCompanyName("労働組合「社名」労働組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest032()
        {
            string companyName = ChangeUtility.RemoveCompanyName("農業組合「社名」農業組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest033()
        {
            string companyName = ChangeUtility.RemoveCompanyName("森林組合「社名」森林組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest034()
        {
            string companyName = ChangeUtility.RemoveCompanyName("共同組合「社名」共同組合");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest035()
        {
            string companyName = ChangeUtility.RemoveCompanyName("信用金庫「社名」信用金庫");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest036()
        {
            string companyName = ChangeUtility.RemoveCompanyName("株式会社「社名」");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest037()
        {
            string companyName = ChangeUtility.RemoveCompanyName("「社名」株式会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest038()
        {
            string companyName = ChangeUtility.RemoveCompanyName("「社名」株式会社「社名」");
            Assert.AreEqual("「社名」「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest039()
        {
            string companyName = ChangeUtility.RemoveCompanyName("株式会社「社名」有限会社");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest040()
        {
            string companyName = ChangeUtility.RemoveCompanyName("株　式会社");
            Assert.AreEqual("株　式会社", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest041()
        {
            string companyName = ChangeUtility.RemoveCompanyName("株式会社　「社名」　株式会社");
            Assert.AreEqual("　「社名」　", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest042()
        {
            string companyName = ChangeUtility.RemoveCompanyName("株式会社 「社名」 株式会社");
            Assert.AreEqual(" 「社名」 ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest043()
        {
            string companyName = ChangeUtility.RemoveCompanyName(null);
            Assert.IsNull(companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest044()
        {
            string companyName = ChangeUtility.RemoveCompanyName("");
            Assert.AreEqual("", companyName);
        }

        // ウォッチ用の表示略称変換(ｶﾀｶﾅ)
        [TestMethod]
        public void RemoveCompanyNameUnitTest045()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest046()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾌﾞｼｷｶｲｼｬ「ｼｬﾒｲ」ｶﾌﾞｼｷｶｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest047()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾕｳｹﾞﾝｶﾞｲｼｬ「ｼｬﾒｲ」ﾕｳｹﾞﾝｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest048()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾕｳｹﾞﾝｶｲｼｬ「ｼｬﾒｲ」ﾕｳｹﾞﾝｶｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest049()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺﾞｳｼｶﾞｲｼｬ「ｼｬﾒｲ」ｺﾞｳｼｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest050()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺﾞｳｼｶｲｼｬ「ｼｬﾒｲ」ｺﾞｳｼｶｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest051()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺﾞｳﾄﾞｳｶﾞｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾄﾞｳｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest052()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺﾞｳﾄﾞｳｶｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾄﾞｳｶｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest053()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺﾞｳﾒｲｶﾞｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾒｲｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest054()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺﾞｳﾒｲｶｲｼｬ「ｼｬﾒｲ」ｺﾞｳﾒｲｶｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest055()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼｬｶｲﾎｹﾝﾛｳﾑｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲﾎｹﾝﾛｳﾑｼﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest056()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾄｸﾃｲﾋｴｲﾘｶﾂﾄﾞｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ﾄｸﾃｲﾋｴｲﾘｶﾂﾄﾞｳﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest057()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼﾎｳｼｮｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼﾎｳｼｮｼﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest058()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾄｯｷｮｷﾞｮｳﾑﾎｳｼﾞﾝ「ｼｬﾒｲ」ﾄｯｷｮｷﾞｮｳﾑﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest059()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｲｯﾊﾟﾝｼｬﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲｯﾊﾟﾝｼｬﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest060()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｲｯﾊﾟﾝｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲｯﾊﾟﾝｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest061()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺｳｴｷｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｺｳｴｷｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest062()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｲﾘｮｳｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲﾘｮｳｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest063()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼｬｶｲｲﾘｮｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲｲﾘｮｳﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest064()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼｬｶｲﾌｸｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲﾌｸｼﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest065()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｺｸﾘﾂﾀﾞｲｶﾞｸﾎｳｼﾞﾝ「ｼｬﾒｲ」ｺｸﾘﾂﾀﾞｲｶﾞｸﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest066()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｾﾞｲﾘｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ｾﾞｲﾘｼﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest067()
        {
            string companyName = ChangeUtility.RemoveCompanyName("NPOﾎｳｼﾞﾝ「ｼｬﾒｲ」NPOﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest068()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｲﾘｮｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｲﾘｮｳﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest069()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾝｻﾎｳｼﾞﾝ「ｼｬﾒｲ」ｶﾝｻﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest070()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼｬﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest071()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ「ｼｬﾒｲ」ｻﾞｲﾀﾞﾝﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest072()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾞｯｺｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｶﾞｯｺｳﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest073()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼｭｳｷｮｳﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｭｳｷｮｳﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest074()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼｬｶｲﾎｳｼﾞﾝ「ｼｬﾒｲ」ｼｬｶｲﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest075()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾌｸｼﾎｳｼﾞﾝ「ｼｬﾒｲ」ﾌｸｼﾎｳｼﾞﾝ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest076()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｾｲｶﾂｷｮｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ｾｲｶﾂｷｮｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest077()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾉｳｷﾞｮｳｷｮｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ﾉｳｷﾞｮｳｷｮｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest078()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｷｷﾞｮｳｸﾐｱｲ「ｼｬﾒｲ」ｷｷﾞｮｳｸﾐｱｲ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest079()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｷｮｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ｷｮｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest080()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾛｳﾄﾞｳｸﾐｱｲ「ｼｬﾒｲ」ﾛｳﾄﾞｳｸﾐｱｲ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest081()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾉｳｷﾞｮｳｸﾐｱｲ「ｼｬﾒｲ」ﾉｳｷﾞｮｳｸﾐｱｲ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest082()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼﾝﾘﾝｸﾐｱｲ「ｼｬﾒｲ」ｼﾝﾘﾝｸﾐｱｲ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest084()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼﾝﾖｳｷﾝｺ「ｼｬﾒｲ」ｼﾝﾖｳｷﾝｺ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest085()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest086()
        {
            string companyName = ChangeUtility.RemoveCompanyName("「ｼｬﾒｲ」ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest087()
        {
            string companyName = ChangeUtility.RemoveCompanyName("「ｼｬﾒｲ」ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」");
            Assert.AreEqual("「ｼｬﾒｲ」「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest088()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ「ｼｬﾒｲ」ﾕｳｹﾞﾝｶﾞｲｼｬ");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest089()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾌﾞ ｼｷｶﾞｲｼｬ");
            Assert.AreEqual("ｶﾌﾞ ｼｷｶﾞｲｼｬ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest090()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ　「ｼｬﾒｲ」　ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual("　「ｼｬﾒｲ」　", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest091()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｶﾌﾞｼｷｶﾞｲｼｬ 「ｼｬﾒｲ」 ｶﾌﾞｼｷｶﾞｲｼｬ");
            Assert.AreEqual(" 「ｼｬﾒｲ」 ", companyName);
        }

        // 括弧有りの短縮名のテスト
        [TestMethod]
        public void RemoveCompanyNameUnitTest092()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(株)「社名」(株)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest093()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(有)「社名」(有)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest094()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(合資)「社名」(合資)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest095()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(合同)「社名」(合同)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest096()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(合名)「社名」(合名)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest097()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(社保)「社名」(社保)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest098()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(司)「社名」(司)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest099()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(特)「社名」(特)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest100()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(一社団)「社名」(一社団)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest101()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(一財団)「社名」(一財団)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest102()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(公財)「社名」(公財)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest103()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(医財)「社名」(医財)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest104()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(社医)「社名」(社医)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest105()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(社福)「社名」(社福)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest106()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(国大)「社名」(国大)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest107()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(税)「社名」(税)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest108()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(医)「社名」(医)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest109()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(監)「社名」(監)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest110()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(社団)「社名」(社団)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest111()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(財団)「社名」(財団)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest112()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(学)「社名」(学)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest113()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(宗)「社名」(宗)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest114()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(社)「社名」(社)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest115()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(福)「社名」(福)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest116()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(企)「社名」(企)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest117()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(協)「社名」(協)");
            Assert.AreEqual("「社名」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest118()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｶﾌﾞ)「ｼｬﾒｲ」(ｶﾌﾞ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest119()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ﾕｳ)「ｼｬﾒｲ」(ﾕｳ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest120()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｺﾞｳｼ)「ｼｬﾒｲ」(ｺﾞｳｼ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest121()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｺﾞｳﾄﾞｳ)「ｼｬﾒｲ」(ｺﾞｳﾄﾞｳ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest122()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｺﾞｳﾒｲ)「ｼｬﾒｲ」(ｺﾞｳﾒｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest123()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｼｬﾎ)「ｼｬﾒｲ」(ｼｬﾎ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest124()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｼ)「ｼｬﾒｲ」(ｼ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest125()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ﾄｸ)「ｼｬﾒｲ」(ﾄｸ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest126()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｲﾁｼｬ)「ｼｬﾒｲ」(ｲﾁｼｬ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest127()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｲﾁｻﾞｲ)「ｼｬﾒｲ」(ｲﾁｻﾞｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest128()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｺｳｻﾞｲ)「ｼｬﾒｲ」(ｺｳｻﾞｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest129()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｲｻﾞｲ)「ｼｬﾒｲ」(ｲｻﾞｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest130()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｼｬｲ)「ｼｬﾒｲ」(ｼｬｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest131()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｼｬﾌｸ)「ｼｬﾒｲ」(ｼｬﾌｸ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest132()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｺｸﾀﾞｲ)「ｼｬﾒｲ」(ｺｸﾀﾞｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest133()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｾﾞｲ)「ｼｬﾒｲ」(ｾﾞｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest134()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｲ)「ｼｬﾒｲ」(ｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest135()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｶﾝ)「ｼｬﾒｲ」(ｶﾝ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest136()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｼｬ)「ｼｬﾒｲ」(ｼｬ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest137()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｻﾞｲ)「ｼｬﾒｲ」(ｻﾞｲ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest138()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｶﾞｸ)「ｼｬﾒｲ」(ｶﾞｸ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest139()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｼｭｳ)「ｼｬﾒｲ」(ｼｭｳ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest140()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｼｬｶ)「ｼｬﾒｲ」(ｼｬｶ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest141()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ﾌｸ)「ｼｬﾒｲ」(ﾌｸ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest142()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｷ)「ｼｬﾒｲ」(ｷ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest143()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(ｷｮｳ)「ｼｬﾒｲ」(ｷｮｳ)");
            Assert.AreEqual("「ｼｬﾒｲ」", companyName);
        }

        // 括弧無しの短縮名のテスト
        [TestMethod]
        public void RemoveCompanyNameUnitTest144()
        {
            string companyName = ChangeUtility.RemoveCompanyName("NPO「社名」NPO");
            Assert.AreEqual("NPO「社名」NPO", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest145()
        {
            string companyName = ChangeUtility.RemoveCompanyName("生協「社名」生協");
            Assert.AreEqual("生協「社名」生協", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest146()
        {
            string companyName = ChangeUtility.RemoveCompanyName("農協「社名」農協");
            Assert.AreEqual("農協「社名」農協", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest147()
        {
            string companyName = ChangeUtility.RemoveCompanyName("労組「社名」労組");
            Assert.AreEqual("労組「社名」労組", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest148()
        {
            string companyName = ChangeUtility.RemoveCompanyName("農組「社名」農組");
            Assert.AreEqual("農組「社名」農組", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest149()
        {
            string companyName = ChangeUtility.RemoveCompanyName("森組「社名」森組");
            Assert.AreEqual("森組「社名」森組", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest150()
        {
            string companyName = ChangeUtility.RemoveCompanyName("共組「社名」共組");
            Assert.AreEqual("共組「社名」共組", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest151()
        {
            string companyName = ChangeUtility.RemoveCompanyName("信金「社名」信金");
            Assert.AreEqual("信金「社名」信金", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest152()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｾｲｷｮｳ「ｼｬﾒｲ」ｾｲｷｮｳ");
            Assert.AreEqual("ｾｲｷｮｳ「ｼｬﾒｲ」ｾｲｷｮｳ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest153()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾉｳｷｮｳ「ｼｬﾒｲ」ﾉｳｷｮｳ");
            Assert.AreEqual("ﾉｳｷｮｳ「ｼｬﾒｲ」ﾉｳｷｮｳ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest154()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾛｳｸﾐ「ｼｬﾒｲ」ﾛｳｸﾐ");
            Assert.AreEqual("ﾛｳｸﾐ「ｼｬﾒｲ」ﾛｳｸﾐ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest155()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ﾉｳｸﾐ「ｼｬﾒｲ」ﾉｳｸﾐ");
            Assert.AreEqual("ﾉｳｸﾐ「ｼｬﾒｲ」ﾉｳｸﾐ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest156()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼﾝｸﾐ「ｼｬﾒｲ」ｼﾝｸﾐ");
            Assert.AreEqual("ｼﾝｸﾐ「ｼｬﾒｲ」ｼﾝｸﾐ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest157()
        {
            string companyName = ChangeUtility.RemoveCompanyName("ｼﾝｷﾝ「ｼｬﾒｲ」ｼﾝｷﾝ");
            Assert.AreEqual("ｼﾝｷﾝ「ｼｬﾒｲ」ｼﾝｷﾝ", companyName);
        }

        [TestMethod]
        public void RemoveCompanyNameUnitTest158()
        {
            string companyName = ChangeUtility.RemoveCompanyName("(株)　会社名　(株)");
            Assert.AreEqual("会社名", companyName);
        }
    }
}