using System;
using System.Text;
using System.Collections.Generic;
using System.Security;
using System.IO;
using System.Xml.Serialization;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L2Biz.Models;
using Lexus.Omotenashi.L3Biz.Models;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// 指示リスト取得関連のUnitTest
    /// </summary>
    [TestClass]
    public class NotificationHistoryServiceUnitTest
    {
        const string REQUEST_IC9L20201 = "<Request>\r\n<Destination>\r\n<KaisyaCD>00</KaisyaCD>\r\n<TenpoCD>001</TenpoCD>\r\n<TutiID>{0}</TutiID>\r\n<TransmissionDate>{1}</TransmissionDate>\r\n</Destination>\r\n<Parameters>\r\n<item>\r\n<key>TUTI</key>\r\n<value>来店通知ID</value>\r\n</item>\r\n<item>\r\n<key>CAMERACODE</key>\r\n<value>カメラコード</value>\r\n</item>\r\n<item>\r\n<key>JIKOKU</key>\r\n<value>来店時間</value>\r\n</item>\r\n<item>\r\n<key>KANAMEI</key>\r\n<value>顧客表示名称(ｶﾅ)</value>\r\n</item>\r\n<item>\r\n<key>KANJIMEI</key>\r\n<value>顧客表示名称(漢字)</value>\r\n</item>\r\n<item>\r\n<key>FGSAMA</key>\r\n<value>様不要フラグ</value>\r\n</item>\r\n<item>\r\n<key>SYASYU</key>\r\n<value>車種</value>\r\n</item>\r\n<item>\r\n<key>IRO</key>\r\n<value>車色</value>\r\n</item>\r\n<item>\r\n<key>SYABAN</key>\r\n<value>車番</value>\r\n</item>\r\n<item>\r\n<key>RYUI</key>\r\n<value>留意事項</value>\r\n</item>\r\n<item>\r\n<key>TOKKI</key>\r\n<value>特記事項</value>\r\n</item>\r\n<item>\r\n<key>MOUSIOKURI</key>\r\n<value>申し送り</value>\r\n</item>\r\n<item>\r\n<key>KONYUTEMPO</key>\r\n<value>購入店舗</value>\r\n</item>\r\n<item>\r\n<key>TANTO</key>\r\n<value>担当</value>\r\n</item>\r\n<item>\r\n<key>TANTOCODE</key>\r\n<value>担当SCコード</value>\r\n</item>\r\n<item>\r\n<key>FGOWN</key>\r\n<value>自店顧客フラグ</value>\r\n</item>\r\n<item>\r\n<key>FGCANCEL</key>\r\n<value>応対キャンセルフラグ</value>\r\n</item>\r\n<item>\r\n<key>FGSAI</key>\r\n<value>再来店フラグ</value>\r\n</item>\r\n<item>\r\n<key>FGMOSI</key>\r\n<value>もしかしてフラグ</value>\r\n</item>\r\n<item>\r\n<key>MOKUTEKI</key>\r\n<value>来店目的</value>\r\n</item>\r\n<item>\r\n<key>MOKUTEKICODE</key>\r\n<value>来店目的コード</value>\r\n</item>\r\n<item>\r\n<key>MIRAIDATE</key>\r\n<value>未来予約日付</value>\r\n</item>\r\n<item>\r\n<key>KATUDO</key>\r\n<value>活動名称</value>\r\n</item>\r\n<item>\r\n<key>YOTEI</key>\r\n<value>予定時間</value>\r\n</item>\r\n<item>\r\n<key>NYUKO</key>\r\n<value>入庫時間</value>\r\n</item>\r\n<item>\r\n<key>KANRYO</key>\r\n<value>作業完了時間</value>\r\n</item>\r\n<item>\r\n<key>HIKYOTEI</key>\r\n<value>引渡時間</value>\r\n</item>\r\n<item>\r\n<key>GOYOMEI</key>\r\n<value>その他ご用命</value>\r\n</item>\r\n<item>\r\n<key>FGDAIRAITEN</key>\r\n<value>代車来店フラグ</value>\r\n</item>\r\n<item>\r\n<key>FGDAIARI</key>\r\n<value>代車ありフラグ</value>\r\n</item>\r\n<item>\r\n<key>DAISYASYU</key>\r\n<value>(代車)車種</value>\r\n</item>\r\n<item>\r\n<key>DAISYABAN</key>\r\n<value>(代車)車番</value>\r\n</item>\r\n<item>\r\n<key>TEAFAV</key>\r\n<value>お好み</value>\r\n</item>\r\n</Parameters>\r\n</Request>";
        const string REQUEST_IC9L30606 = "<Request>\r\n<Destination>\r\n<KaisyaCD>00</KaisyaCD>\r\n<TenpoCD>001</TenpoCD>\r\n<TutiID>{0}</TutiID>\r\n<TransmissionDate>{1}</TransmissionDate>\r\n</Destination>\r\n<Parameters>\r\n<item>\r\n<key>VCLID</key>\r\n<value>車両ID</value>\r\n</item>\r\n<item>\r\n<key>RTTID</key>\r\n<value>来店通知ID</value>\r\n</item>\r\n<item>\r\n<key>JIKOKU</key>\r\n<value>回送指示時間</value>\r\n</item>\r\n<item>\r\n<key>RIKUSI</key>\r\n<value>陸支名称</value>\r\n</item>\r\n<item>\r\n<key>SYASYUKBN</key>\r\n<value>車種区分</value>\r\n</item>\r\n<item>\r\n<key>GYOTAICODE</key>\r\n<value>業態コード</value>\r\n</item>\r\n<item>\r\n<key>SEIRI</key>\r\n<value>整理番号</value>\r\n</item>\r\n<item>\r\n<key>SYAMEI</key>\r\n<value>車名</value>\r\n</item>\r\n<item>\r\n<key>IRO</key>\r\n<value>車色</value>\r\n</item>\r\n<item>\r\n<key>MOTO</key>\r\n<value>車両位置名</value>\r\n</item>\r\n<item>\r\n<key>SAKI</key>\r\n<value>回送先名</value>\r\n</item>\r\n<item>\r\n<key>RYUI</key>\r\n<value>留意事項</value>\r\n</item>\r\n</Parameters>\r\n</Request>";
        const string REQUEST_IC9L30804 = "<Request>\r\n<Destination>\r\n<KaisyaCD>00</KaisyaCD>\r\n<TenpoCD>001</TenpoCD>\r\n<TutiID>{0}</TutiID>\r\n<TransmissionDate>{1}</TransmissionDate>\r\n</Destination>\r\n<Parameters>\r\n<item>\r\n<key>CUSTOMERID</key>\r\n<value>顧客ID</value>\r\n</item>\r\n<item>\r\n<key>IMAGEURL</key>\r\n<value>画像URL</value>\r\n</item>\r\n<item>\r\n<key>KANAMEI</key>\r\n<value>顧客表示名称(ｶﾅ)</value>\r\n</item>\r\n<item>\r\n<key>KANJIMEI</key>\r\n<value>顧客表示名称(漢字)</value>\r\n</item>\r\n<item>\r\n<key>FGSAMA</key>\r\n<value>様不要フラグ</value>\r\n</item>\r\n<item>\r\n<key>JIKOKU</key>\r\n<value>来店時刻</value>\r\n</item>\r\n<item>\r\n<key>MOKUTEKI</key>\r\n<value>来店目的</value>\r\n</item>\r\n<item>\r\n<key>SYASYU</key>\r\n<value>車種</value>\r\n</item>\r\n<item>\r\n<key>IRO</key>\r\n<value>車色</value>\r\n</item>\r\n<item>\r\n<key>SYABAN</key>\r\n<value>車番</value>\r\n</item>\r\n<item>\r\n<key>RYUI</key>\r\n<value>留意事項</value>\r\n</item>\r\n<item>\r\n<key>TOKKI</key>\r\n<value>特記事項</value>\r\n</item>\r\n<item>\r\n<key>MEMO</key>\r\n<value>申し送り</value>\r\n</item>\r\n</Parameters>\r\n</Request>";
        const string REQUEST_IC9L30807 = "<Request>\r\n<Destination>\r\n<KaisyaCD>00</KaisyaCD>\r\n<TenpoCD>001</TenpoCD>\r\n<TutiID>{0}</TutiID>\r\n<TransmissionDate>{1}</TransmissionDate>\r\n</Destination>\r\n<Parameters>\r\n<item>\r\n<key>TUTI</key>\r\n<value>来店通知ID</value>\r\n</item>\r\n<item>\r\n<key>CUSTOMERID</key>\r\n<value>顧客ID</value>\r\n</item>\r\n<item>\r\n<key>CHIPNO</key>\r\n<value>チップ番号</value>\r\n</item>\r\n<item>\r\n<key>KEIKOKUJIKOKU</key>\r\n<value>作業発生日時</value>\r\n</item>\r\n<item>\r\n<key>OTAIKBN</key>\r\n<value>作業警告区分</value>\r\n</item>\r\n<item>\r\n<key>KANAMEI</key>\r\n<value>顧客表示名称(ｶﾅ)</value>\r\n</item>\r\n<item>\r\n<key>KANJIMEI</key>\r\n<value>顧客表示名称(漢字)</value>\r\n</item>\r\n<item>\r\n<key>FGSAMA</key>\r\n<value>様不要フラグ</value>\r\n</item>\r\n<item>\r\n<key>SYASYU</key>\r\n<value>車種</value>\r\n</item>\r\n<item>\r\n<key>IRO</key>\r\n<value>車色</value>\r\n</item>\r\n<item>\r\n<key>SYABAN</key>\r\n<value>車番</value>\r\n</item>\r\n<item>\r\n<key>TANTO</key>\r\n<value>担当</value>\r\n</item>\r\n<item>\r\n<key>TANTOCODE</key>\r\n<value>担当SCコード</value>\r\n</item>\r\n<item>\r\n<key>FGOWN</key>\r\n<value>自店舗客フラグ</value>\r\n</item>\r\n<item>\r\n<key>MOKUTEKI</key>\r\n<value>来店目的</value>\r\n</item>\r\n<item>\r\n<key>KANRYO</key>\r\n<value>作業完了時間</value>\r\n</item>\r\n<item>\r\n<key>AREA</key>\r\n<value>店内エリアコード</value>\r\n</item>\r\n<item>\r\n<key>TABLE</key>\r\n<value>テーブルNo</value>\r\n</item>\r\n</Parameters>\r\n</Request>";
        const string REQUEST_XML = "<Request>\r\n  <Head>\r\n    <TransmissionDate>{0}</TransmissionDate>\r\n  </Head>\r\n  <Detail>\r\n    <CdKaisya>{1}</CdKaisya>\r\n    <CdTenpo>{2}</CdTenpo>\r\n    <AcquisitionDate>{3}</AcquisitionDate>\r\n  </Detail>\r\n</Request>";
        const string RESPONSE_XML = "<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/{0}Response.xsd\">\r\n  <Head>\r\n    <ReceivedDate>{1}</ReceivedDate>\r\n    <TransmissionDate>{2}</TransmissionDate>\r\n  </Head>\r\n  <Detail>\r\n    <Common>\r\n      <ResultCode>{3}</ResultCode>\r\n      <Message>{4}</Message>\r\n    </Common>\r\n    <{5}>\r\n      <Count>{6}</Count>\r\n{7}    </{5}>\r\n  </Detail>\r\n</Response>";
        const string RESPONSE_XML_NO_MESSAGE = "<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n<Response xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns=\"http://tempuri.org/{0}Response.xsd\">\r\n  <Head>\r\n    <ReceivedDate>{1}</ReceivedDate>\r\n    <TransmissionDate>{2}</TransmissionDate>\r\n  </Head>\r\n  <Detail>\r\n    <Common>\r\n      <ResultCode>{3}</ResultCode>\r\n      <Message />\r\n    </Common>\r\n    <{5}>\r\n      <Count>{6}</Count>\r\n{7}    </{5}>\r\n  </Detail>\r\n</Response>";
        const string WELCOME_INFO_XML = "<{1}Info xmlns=\"http://tempuri.org/{0}Response.xsd\">\r\n  <TransmissionDate>{3}</TransmissionDate>\r\n  <TutiID>{2}</TutiID>\r\n  <TUTI>来店通知ID</TUTI>\r\n  <CAMERACODE>カメラコード</CAMERACODE>\r\n  <JIKOKU>来店時間</JIKOKU>\r\n  <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n  <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n  <FGSAMA>様不要フラグ</FGSAMA>\r\n  <SYASYU>車種</SYASYU>\r\n  <IRO>車色</IRO>\r\n  <SYABAN>車番</SYABAN>\r\n  <RYUI>留意事項</RYUI>\r\n  <TOKKI>特記事項</TOKKI>\r\n  <MOUSIOKURI>申し送り</MOUSIOKURI>\r\n  <KONYUTEMPO>購入店舗</KONYUTEMPO>\r\n  <TANTO>担当</TANTO>\r\n  <TANTOCODE>担当SCコード</TANTOCODE>\r\n  <FGOWN>自店顧客フラグ</FGOWN>\r\n  <FGCANCEL>応対キャンセルフラグ</FGCANCEL>\r\n  <FGSAI>再来店フラグ</FGSAI>\r\n  <FGMOSI>もしかしてフラグ</FGMOSI>\r\n  <MOKUTEKI>来店目的</MOKUTEKI>\r\n  <MOKUTEKICODE>来店目的コード</MOKUTEKICODE>\r\n  <MIRAIDATE>未来予約日付</MIRAIDATE>\r\n  <KATUDO>活動名称</KATUDO>\r\n  <YOTEI>予定時間</YOTEI>\r\n  <NYUKO>入庫時間</NYUKO>\r\n  <KANRYO>作業完了時間</KANRYO>\r\n  <HIKYOTEI>引渡時間</HIKYOTEI>\r\n  <GOYOMEI>その他ご用命</GOYOMEI>\r\n  <FGDAIRAITEN>代車来店フラグ</FGDAIRAITEN>\r\n  <FGDAIARI>代車ありフラグ</FGDAIARI>\r\n  <DAISYASYU>(代車)車種</DAISYASYU>\r\n  <DAISYABAN>(代車)車番</DAISYABAN>\r\n  <TEAFAV>お好み</TEAFAV>\r\n</{1}Info>";
        const string FORWARDING_INFO_XML = "<{1}Info xmlns=\"http://tempuri.org/{0}Response.xsd\">\r\n  <TransmissionDate>{3}</TransmissionDate>\r\n  <TutiID>{2}</TutiID>\r\n  <VCLID>車両ID</VCLID>\r\n  <RTTID>来店通知ID</RTTID>\r\n  <JIKOKU>回送指示時間</JIKOKU>\r\n  <RIKUSI>陸支名称</RIKUSI>\r\n  <SYASYUKBN>車種区分</SYASYUKBN>\r\n  <GYOTAICODE>業態コード</GYOTAICODE>\r\n  <SEIRI>整理番号</SEIRI>\r\n  <SYAMEI>車名</SYAMEI>\r\n  <IRO>車色</IRO>\r\n  <MOTO>車両位置名</MOTO>\r\n  <SAKI>回送先名</SAKI>\r\n  <RYUI>留意事項</RYUI>\r\n</{1}Info>";
        const string SENDOFF_INFO_XML = "<{1}Info xmlns=\"http://tempuri.org/{0}Response.xsd\">\r\n  <TransmissionDate>{3}</TransmissionDate>\r\n  <TutiID>{2}</TutiID>\r\n  <CUSTOMERID>顧客ID</CUSTOMERID>\r\n  <IMAGEURL>画像URL</IMAGEURL>\r\n  <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n  <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n  <FGSAMA>様不要フラグ</FGSAMA>\r\n  <JIKOKU>来店時刻</JIKOKU>\r\n  <MOKUTEKI>来店目的</MOKUTEKI>\r\n  <SYASYU>車種</SYASYU>\r\n  <IRO>車色</IRO>\r\n  <SYABAN>車番</SYABAN>\r\n  <RYUI>留意事項</RYUI>\r\n  <TOKKI>特記事項</TOKKI>\r\n  <MEMO>申し送り</MEMO>\r\n</{1}Info>";
        const string WORK_INFO_XML = "<{1}Info xmlns=\"http://tempuri.org/{0}Response.xsd\">\r\n  <TransmissionDate>{3}</TransmissionDate>\r\n  <TutiID>{2}</TutiID>\r\n  <TUTI>来店通知ID</TUTI>\r\n  <CUSTOMERID>顧客ID</CUSTOMERID>\r\n  <CHIPNO>チップ番号</CHIPNO>\r\n  <KEIKOKUJIKOKU>作業発生日時</KEIKOKUJIKOKU>\r\n  <OTAIKBN>作業警告区分</OTAIKBN>\r\n  <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n  <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n  <FGSAMA>様不要フラグ</FGSAMA>\r\n  <SYASYU>車種</SYASYU>\r\n  <IRO>車色</IRO>\r\n  <SYABAN>車番</SYABAN>\r\n  <TANTO>担当</TANTO>\r\n  <TANTOCODE>担当SCコード</TANTOCODE>\r\n  <FGOWN>自店舗客フラグ</FGOWN>\r\n  <MOKUTEKI>来店目的</MOKUTEKI>\r\n  <KANRYO>作業完了時間</KANRYO>\r\n  <AREA>店内エリアコード</AREA>\r\n  <TABLE>テーブルNo</TABLE>\r\n</{1}Info>";

        public NotificationHistoryServiceUnitTest()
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
        /// 通知の保存
        /// </summary>
        [TestMethod]
        public void CreateNotificationHistoryUnitTest001_015()
        {
            // 会社コード
            string kaisyaCd = "00";
            // 店舗コード
            string tenpoCd = "001";
            // 通知IDリスト
            List<string> tutiCdList = new List<string>()
            {
                "2040", "2080", "2090", "2120", "2200",
                "3040", "3060", "3070", "3080", "3090",
                "3200", "3210", "3220", "3230", "3240",
            };
            // 送信日時リスト
            List<DateTime> transDateList = new List<DateTime>()
            {
                DateTime.Parse("2017/02/23 09:34:56.789"),
                DateTime.Parse("2017/02/23 10:34:56.789"),
                DateTime.Parse("2017/02/23 11:34:56.789"),
                DateTime.Parse("2017/02/23 12:34:56.789"),
                DateTime.Parse("2017/02/23 13:34:56.789"),
                DateTime.Parse("2017/02/23 14:34:56.789"),
                DateTime.Parse("2017/02/23 15:34:56.789"),
                DateTime.Parse("2017/02/23 16:34:56.789"),
                DateTime.Parse("2017/02/23 17:34:56.789"),
                DateTime.Parse("2017/02/23 18:34:56.789"),
                DateTime.Parse("2017/02/23 19:34:56.789"),
                DateTime.Parse("2017/02/23 20:34:56.789"),
                DateTime.Parse("2017/02/23 21:34:56.789"),
                DateTime.Parse("2017/02/23 22:34:56.789"),
                DateTime.Parse("2017/02/23 23:34:56.789"),
            };

            // お出迎え通知内容
            Dictionary<string, string> tutiData20201 = new Dictionary<string, string>();
            tutiData20201.Add("TUTI", "来店通知ID");
            tutiData20201.Add("CAMERACODE", "カメラコード");
            tutiData20201.Add("JIKOKU", "来店時間");
            tutiData20201.Add("KANAMEI", "顧客表示名称(ｶﾅ)");
            tutiData20201.Add("KANJIMEI", "顧客表示名称(漢字)");
            tutiData20201.Add("FGSAMA", "様不要フラグ");
            tutiData20201.Add("SYASYU", "車種");
            tutiData20201.Add("IRO", "車色");
            tutiData20201.Add("SYABAN", "車番");
            tutiData20201.Add("RYUI", "留意事項");
            tutiData20201.Add("TOKKI", "特記事項");
            tutiData20201.Add("MOUSIOKURI", "申し送り");
            tutiData20201.Add("KONYUTEMPO", "購入店舗");
            tutiData20201.Add("TANTO", "担当");
            tutiData20201.Add("TANTOCODE", "担当SCコード");
            tutiData20201.Add("FGOWN", "自店顧客フラグ");
            tutiData20201.Add("FGCANCEL", "応対キャンセルフラグ");
            tutiData20201.Add("FGSAI", "再来店フラグ");
            tutiData20201.Add("FGMOSI", "もしかしてフラグ");
            tutiData20201.Add("MOKUTEKI", "来店目的");
            tutiData20201.Add("MOKUTEKICODE", "来店目的コード");
            tutiData20201.Add("MIRAIDATE", "未来予約日付");
            tutiData20201.Add("KATUDO", "活動名称");
            tutiData20201.Add("YOTEI", "予定時間");
            tutiData20201.Add("NYUKO", "入庫時間");
            tutiData20201.Add("KANRYO", "作業完了時間");
            tutiData20201.Add("HIKYOTEI", "引渡時間");
            tutiData20201.Add("GOYOMEI", "その他ご用命");
            tutiData20201.Add("FGDAIRAITEN", "代車来店フラグ");
            tutiData20201.Add("FGDAIARI", "代車ありフラグ");
            tutiData20201.Add("DAISYASYU", "(代車)車種");
            tutiData20201.Add("DAISYABAN", "(代車)車番");
            tutiData20201.Add("TEAFAV", "お好み");

            // 回送通知内容
            Dictionary<string, string> tutiData30606 = new Dictionary<string, string>();
            tutiData30606.Add("VCLID", "車両ID");
            tutiData30606.Add("RTTID", "来店通知ID");
            tutiData30606.Add("JIKOKU", "回送指示時間");
            tutiData30606.Add("RIKUSI", "陸支名称");
            tutiData30606.Add("SYASYUKBN", "車種区分");
            tutiData30606.Add("GYOTAICODE", "業態コード");
            tutiData30606.Add("SEIRI", "整理番号");
            tutiData30606.Add("SYAMEI", "車名");
            tutiData30606.Add("IRO", "車色");
            tutiData30606.Add("MOTO", "車両位置名");
            tutiData30606.Add("SAKI", "回送先名");
            tutiData30606.Add("RYUI", "留意事項");

            // お見送り通知内容
            Dictionary<string, string> tutiData30804 = new Dictionary<string, string>();
            tutiData30804.Add("CUSTOMERID", "顧客ID");
            tutiData30804.Add("IMAGEURL", "画像URL");
            tutiData30804.Add("KANAMEI", "顧客表示名称(ｶﾅ)");
            tutiData30804.Add("KANJIMEI", "顧客表示名称(漢字)");
            tutiData30804.Add("FGSAMA", "様不要フラグ");
            tutiData30804.Add("JIKOKU", "来店時刻");
            tutiData30804.Add("MOKUTEKI", "来店目的");
            tutiData30804.Add("SYASYU", "車種");
            tutiData30804.Add("IRO", "車色");
            tutiData30804.Add("SYABAN", "車番");
            tutiData30804.Add("RYUI", "留意事項");
            tutiData30804.Add("TOKKI", "特記事項");
            tutiData30804.Add("MEMO", "申し送り");

            List<Dictionary<string, string>> items = new List<Dictionary<string, string>>()
            {
                tutiData20201, tutiData20201, tutiData20201, tutiData20201, tutiData20201,
                tutiData30606, tutiData30606, tutiData30606, tutiData30606, tutiData30606,
                tutiData30804, tutiData30804, tutiData30804, tutiData30804, tutiData30804,
            };

            // テスト用の通知を作成
            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            for (int i = 0; i < 15; i++)
            {
                string tutiCd = tutiCdList[i];
                DateTime transDate = transDateList[i];
                Dictionary<string, string> item = items[i];
                StringBuilder tutiData = new StringBuilder();
                tutiData.AppendLine("<Request>");
                tutiData.AppendLine("<Destination>");
                tutiData.AppendFormat("<KaisyaCD>{0}</KaisyaCD>\r\n", kaisyaCd);
                tutiData.AppendFormat("<TenpoCD>{0}</TenpoCD>\r\n", tenpoCd);
                tutiData.AppendFormat("<TutiID>{0}</TutiID>\r\n", tutiCd);
                tutiData.AppendFormat("<TransmissionDate>{0}</TransmissionDate>\r\n", transDate.ToString("yyyy/MM/dd HH:mm:ss.fff"));
                tutiData.AppendLine("</Destination>");
                tutiData.AppendLine("<Parameters>");
                foreach (var key in item.Keys)
                {
                    tutiData.AppendLine("<item>");
                    tutiData.AppendFormat("<key>{0}</key>\r\n", SecurityElement.Escape(key));
                    tutiData.AppendFormat("<value>{0}</value>\r\n", SecurityElement.Escape(item[key]));
                    tutiData.AppendLine("</item>");
                }
                tutiData.AppendLine("</Parameters>");
                tutiData.Append("</Request>");
                context.NotificationHistoryService.CreateNotificationHistory(kaisyaCd, tenpoCd, tutiCd, transDate, tutiData.ToString());
            }
        }

        /// <summary>
        /// 作成していない会社コード
        /// </summary>
        [TestMethod]
        public void GetNotificationHistoryUnitTest016()
        {
            string kaisyaCd = "99";
            string tenpoCd = "001";
            List<string> tutiCdList = new List<string>()
            {
                "2040",
            };
            DateTime acquisitionDate = DateTime.Parse("2017/02/23");

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<string> list = context.NotificationHistoryService.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            Assert.AreEqual(0, list.Count);
        }

        /// <summary>
        /// 作成していない店舗コード
        /// </summary>
        [TestMethod]
        public void GetNotificationHistoryUnitTest017()
        {
            string kaisyaCd = "00";
            string tenpoCd = "999";
            List<string> tutiCdList = new List<string>()
            {
                "2040",
            };
            DateTime acquisitionDate = DateTime.Parse("2017/02/23");

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<string> list = context.NotificationHistoryService.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            Assert.AreEqual(0, list.Count);
        }

        /// <summary>
        /// 通知履歴を1件取得
        /// </summary>
        [TestMethod]
        public void GetNotificationHistoryUnitTest018()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            List<string> tutiCdList = new List<string>()
            {
                "2040",
            };
            DateTime acquisitionDate = DateTime.Parse("2017/02/23");

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<string> list = context.NotificationHistoryService.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            Assert.AreEqual(1, list.Count);
            Assert.AreEqual(string.Format(REQUEST_IC9L20201, "2040", "2017/02/23 09:34:56.789"), list[0]);
        }

        /// <summary>
        /// 通知履歴を2件取得
        /// </summary>
        [TestMethod]
        public void GetNotificationHistoryUnitTest019()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            List<string> tutiCdList = new List<string>()
            {
                "2080",
                "2090",
            };
            DateTime acquisitionDate = DateTime.Parse("2017/02/23");

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<string> list = context.NotificationHistoryService.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            Assert.AreEqual(2, list.Count);
            Assert.AreEqual(string.Format(REQUEST_IC9L20201, "2080", "2017/02/23 10:34:56.789"), list[0]);
            Assert.AreEqual(string.Format(REQUEST_IC9L20201, "2090", "2017/02/23 11:34:56.789"), list[1]);
        }

        /// <summary>
        /// 通知履歴を3件取得
        /// </summary>
        [TestMethod]
        public void GetNotificationHistoryUnitTest020()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            List<string> tutiCdList = new List<string>()
            {
                "2120",
                "2200",
                "3040",
            };
            DateTime acquisitionDate = DateTime.Parse("2017/02/23");

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<string> list = context.NotificationHistoryService.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            Assert.AreEqual(3, list.Count);
            Assert.AreEqual(string.Format(REQUEST_IC9L20201, "2120", "2017/02/23 12:34:56.789"), list[0]);
            Assert.AreEqual(string.Format(REQUEST_IC9L20201, "2200", "2017/02/23 13:34:56.789"), list[1]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30606, "3040", "2017/02/23 14:34:56.789"), list[2]);
        }

        /// <summary>
        /// 通知履歴を4件取得
        /// </summary>
        [TestMethod]
        public void GetNotificationHistoryUnitTest021()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            List<string> tutiCdList = new List<string>()
            {
                "3060",
                "3070",
                "3080",
                "3090",
            };
            DateTime acquisitionDate = DateTime.Parse("2017/02/23");

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<string> list = context.NotificationHistoryService.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            Assert.AreEqual(4, list.Count);
            Assert.AreEqual(string.Format(REQUEST_IC9L30606, "3060", "2017/02/23 15:34:56.789"), list[0]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30606, "3070", "2017/02/23 16:34:56.789"), list[1]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30606, "3080", "2017/02/23 17:34:56.789"), list[2]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30606, "3090", "2017/02/23 18:34:56.789"), list[3]);
        }

        /// <summary>
        /// 通知履歴を5件取得
        /// </summary>
        [TestMethod]
        public void GetNotificationHistoryUnitTest022()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            List<string> tutiCdList = new List<string>()
            {
                "3200",
                "3210",
                "3220",
                "3230",
                "3240",
            };
            DateTime acquisitionDate = DateTime.Parse("2017/02/23");

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<string> list = context.NotificationHistoryService.GetNotificationHistory(kaisyaCd, tenpoCd, tutiCdList, acquisitionDate);
            Assert.AreEqual(5, list.Count);
            Assert.AreEqual(string.Format(REQUEST_IC9L30804, "3200", "2017/02/23 19:34:56.789"), list[0]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30804, "3210", "2017/02/23 20:34:56.789"), list[1]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30804, "3220", "2017/02/23 21:34:56.789"), list[2]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30804, "3230", "2017/02/23 22:34:56.789"), list[3]);
            Assert.AreEqual(string.Format(REQUEST_IC9L30804, "3240", "2017/02/23 23:34:56.789"), list[4]);
        }

        /// <summary>
        /// 引数がnull
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest023()
        {
            string ProgramId = "IC9L20201";
            string ResultCode = "9999";
            string Message = "値を Null にすることはできません。パラメーター名:s";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(null);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数が空文字
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest024()
        {
            string ProgramId = "IC9L20201";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (0,0) でエラーが発生しました。";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201("");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数がXML形式として成り立っていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest025()
        {
            string ProgramId = "IC9L20201";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (1,19) でエラーが発生しました。";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201("<Request></Request");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が空
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest026()
        {
            string TransmissionDate = "";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "1001";
            string Message = "項目必須エラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが空
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest027()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "1002";
            string Message = "項目必須エラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが空
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest028()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "1003";
            string Message = "項目必須エラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が空
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest029()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "";
            string ProgramId = "IC9L20201";
            string ResultCode = "1004";
            string Message = "項目必須エラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest030()
        {
            string TransmissionDate = "AAAA/BB/CC DD:EE:FF";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "2001";
            string Message = "項目型エラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest031()
        {
            string TransmissionDate = "2017/02/23";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "4001";
            string Message = "値チェックエラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が"yyyy/MM/dd"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest032()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "AAAA/BB/CC";
            string ProgramId = "IC9L20201";
            string ResultCode = "2004";
            string Message = "項目型エラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が19文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest033()
        {
            string TransmissionDate = "12345678901234567890";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "3001";
            string Message = "項目サイズエラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが2文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest034()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "123";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "3002";
            string Message = "項目サイズエラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが3文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest035()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "1234";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "3003";
            string Message = "項目サイズエラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が10文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest036()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "12345678901";
            string ProgramId = "IC9L20201";
            string ResultCode = "3004";
            string Message = "項目サイズエラー";
            string ListName = "WelcomeInfoList";
            string Count = "0";
            string List = null;

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 5件のお出迎え指示リストを取得
        /// </summary>
        [TestMethod]
        public void IC9L20201UnitTest037()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L20201";
            string ResultCode = "0";
            string Message = null;
            string ListName = "WelcomeInfoList";
            string Count = "5";
            string List = "      <WelcomeInfo>\r\n        <TransmissionDate>2017/02/23 09:34:56.789</TransmissionDate>\r\n        <TutiID>2040</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CAMERACODE>カメラコード</CAMERACODE>\r\n        <JIKOKU>来店時間</JIKOKU>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MOUSIOKURI>申し送り</MOUSIOKURI>\r\n        <KONYUTEMPO>購入店舗</KONYUTEMPO>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店顧客フラグ</FGOWN>\r\n        <FGCANCEL>応対キャンセルフラグ</FGCANCEL>\r\n        <FGSAI>再来店フラグ</FGSAI>\r\n        <FGMOSI>もしかしてフラグ</FGMOSI>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <MOKUTEKICODE>来店目的コード</MOKUTEKICODE>\r\n        <MIRAIDATE>未来予約日付</MIRAIDATE>\r\n        <KATUDO>活動名称</KATUDO>\r\n        <YOTEI>予定時間</YOTEI>\r\n        <NYUKO>入庫時間</NYUKO>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <HIKYOTEI>引渡時間</HIKYOTEI>\r\n        <GOYOMEI>その他ご用命</GOYOMEI>\r\n        <FGDAIRAITEN>代車来店フラグ</FGDAIRAITEN>\r\n        <FGDAIARI>代車ありフラグ</FGDAIARI>\r\n        <DAISYASYU>(代車)車種</DAISYASYU>\r\n        <DAISYABAN>(代車)車番</DAISYABAN>\r\n        <TEAFAV>お好み</TEAFAV>\r\n      </WelcomeInfo>\r\n"
                        + "      <WelcomeInfo>\r\n        <TransmissionDate>2017/02/23 10:34:56.789</TransmissionDate>\r\n        <TutiID>2080</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CAMERACODE>カメラコード</CAMERACODE>\r\n        <JIKOKU>来店時間</JIKOKU>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MOUSIOKURI>申し送り</MOUSIOKURI>\r\n        <KONYUTEMPO>購入店舗</KONYUTEMPO>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店顧客フラグ</FGOWN>\r\n        <FGCANCEL>応対キャンセルフラグ</FGCANCEL>\r\n        <FGSAI>再来店フラグ</FGSAI>\r\n        <FGMOSI>もしかしてフラグ</FGMOSI>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <MOKUTEKICODE>来店目的コード</MOKUTEKICODE>\r\n        <MIRAIDATE>未来予約日付</MIRAIDATE>\r\n        <KATUDO>活動名称</KATUDO>\r\n        <YOTEI>予定時間</YOTEI>\r\n        <NYUKO>入庫時間</NYUKO>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <HIKYOTEI>引渡時間</HIKYOTEI>\r\n        <GOYOMEI>その他ご用命</GOYOMEI>\r\n        <FGDAIRAITEN>代車来店フラグ</FGDAIRAITEN>\r\n        <FGDAIARI>代車ありフラグ</FGDAIARI>\r\n        <DAISYASYU>(代車)車種</DAISYASYU>\r\n        <DAISYABAN>(代車)車番</DAISYABAN>\r\n        <TEAFAV>お好み</TEAFAV>\r\n      </WelcomeInfo>\r\n"
                        + "      <WelcomeInfo>\r\n        <TransmissionDate>2017/02/23 11:34:56.789</TransmissionDate>\r\n        <TutiID>2090</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CAMERACODE>カメラコード</CAMERACODE>\r\n        <JIKOKU>来店時間</JIKOKU>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MOUSIOKURI>申し送り</MOUSIOKURI>\r\n        <KONYUTEMPO>購入店舗</KONYUTEMPO>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店顧客フラグ</FGOWN>\r\n        <FGCANCEL>応対キャンセルフラグ</FGCANCEL>\r\n        <FGSAI>再来店フラグ</FGSAI>\r\n        <FGMOSI>もしかしてフラグ</FGMOSI>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <MOKUTEKICODE>来店目的コード</MOKUTEKICODE>\r\n        <MIRAIDATE>未来予約日付</MIRAIDATE>\r\n        <KATUDO>活動名称</KATUDO>\r\n        <YOTEI>予定時間</YOTEI>\r\n        <NYUKO>入庫時間</NYUKO>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <HIKYOTEI>引渡時間</HIKYOTEI>\r\n        <GOYOMEI>その他ご用命</GOYOMEI>\r\n        <FGDAIRAITEN>代車来店フラグ</FGDAIRAITEN>\r\n        <FGDAIARI>代車ありフラグ</FGDAIARI>\r\n        <DAISYASYU>(代車)車種</DAISYASYU>\r\n        <DAISYABAN>(代車)車番</DAISYABAN>\r\n        <TEAFAV>お好み</TEAFAV>\r\n      </WelcomeInfo>\r\n"
                        + "      <WelcomeInfo>\r\n        <TransmissionDate>2017/02/23 12:34:56.789</TransmissionDate>\r\n        <TutiID>2120</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CAMERACODE>カメラコード</CAMERACODE>\r\n        <JIKOKU>来店時間</JIKOKU>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MOUSIOKURI>申し送り</MOUSIOKURI>\r\n        <KONYUTEMPO>購入店舗</KONYUTEMPO>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店顧客フラグ</FGOWN>\r\n        <FGCANCEL>応対キャンセルフラグ</FGCANCEL>\r\n        <FGSAI>再来店フラグ</FGSAI>\r\n        <FGMOSI>もしかしてフラグ</FGMOSI>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <MOKUTEKICODE>来店目的コード</MOKUTEKICODE>\r\n        <MIRAIDATE>未来予約日付</MIRAIDATE>\r\n        <KATUDO>活動名称</KATUDO>\r\n        <YOTEI>予定時間</YOTEI>\r\n        <NYUKO>入庫時間</NYUKO>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <HIKYOTEI>引渡時間</HIKYOTEI>\r\n        <GOYOMEI>その他ご用命</GOYOMEI>\r\n        <FGDAIRAITEN>代車来店フラグ</FGDAIRAITEN>\r\n        <FGDAIARI>代車ありフラグ</FGDAIARI>\r\n        <DAISYASYU>(代車)車種</DAISYASYU>\r\n        <DAISYABAN>(代車)車番</DAISYABAN>\r\n        <TEAFAV>お好み</TEAFAV>\r\n      </WelcomeInfo>\r\n"
                        + "      <WelcomeInfo>\r\n        <TransmissionDate>2017/02/23 13:34:56.789</TransmissionDate>\r\n        <TutiID>2200</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CAMERACODE>カメラコード</CAMERACODE>\r\n        <JIKOKU>来店時間</JIKOKU>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MOUSIOKURI>申し送り</MOUSIOKURI>\r\n        <KONYUTEMPO>購入店舗</KONYUTEMPO>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店顧客フラグ</FGOWN>\r\n        <FGCANCEL>応対キャンセルフラグ</FGCANCEL>\r\n        <FGSAI>再来店フラグ</FGSAI>\r\n        <FGMOSI>もしかしてフラグ</FGMOSI>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <MOKUTEKICODE>来店目的コード</MOKUTEKICODE>\r\n        <MIRAIDATE>未来予約日付</MIRAIDATE>\r\n        <KATUDO>活動名称</KATUDO>\r\n        <YOTEI>予定時間</YOTEI>\r\n        <NYUKO>入庫時間</NYUKO>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <HIKYOTEI>引渡時間</HIKYOTEI>\r\n        <GOYOMEI>その他ご用命</GOYOMEI>\r\n        <FGDAIRAITEN>代車来店フラグ</FGDAIRAITEN>\r\n        <FGDAIARI>代車ありフラグ</FGDAIARI>\r\n        <DAISYASYU>(代車)車種</DAISYASYU>\r\n        <DAISYABAN>(代車)車番</DAISYABAN>\r\n        <TEAFAV>お好み</TEAFAV>\r\n      </WelcomeInfo>\r\n";

            L2Web.WebService.WebServices WebService = new L2Web.WebService.WebServices();
            var response = WebService.IC9L20201(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20201ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 1件の通知履歴リストを作成(機能IDがnull)
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest038()
        {
            string programId = null;
            string infoName = "Welcome";
            string TutiID = "2090";
            string TransmissionDate = "2017/07/18 12:00:00.000";
            List<string> list = new List<string>() { string.Format(REQUEST_IC9L20201, TutiID, TransmissionDate) };
            
            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(1, xmlList.Count);
            Assert.AreEqual(string.Format(WELCOME_INFO_XML, programId, infoName, TutiID, TransmissionDate), xmlList[0].ToString());
        }

        /// <summary>
        /// 1件の通知履歴リストを作成(機能IDが空文字)
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest039()
        {
            string programId = "";
            string infoName = "Welcome";
            string TutiID = "2090";
            string TransmissionDate = "2017/07/18 12:00:00.000";
            List<string> list = new List<string>() { string.Format(REQUEST_IC9L20201, TutiID, TransmissionDate) };

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(1, xmlList.Count);
            Assert.AreEqual(string.Format(WELCOME_INFO_XML, programId, infoName, TutiID, TransmissionDate), xmlList[0].ToString());
        }

        /// <summary>
        /// 1件の通知履歴リストを作成(タグ名がnull)
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest040()
        {
            string programId = "IC9L20201";
            string infoName = null;
            string TutiID = "2090";
            string TransmissionDate = "2017/07/18 12:00:00.000";
            List<string> list = new List<string>() { string.Format(REQUEST_IC9L20201, TutiID, TransmissionDate) };

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(1, xmlList.Count);
            Assert.AreEqual(string.Format(WELCOME_INFO_XML, programId, infoName, TutiID, TransmissionDate), xmlList[0].ToString());
        }

        /// <summary>
        /// 1件の通知履歴リストを作成(タグ名が空文字)
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest041()
        {
            string programId = "IC9L20201";
            string infoName = "";
            string TutiID = "2090";
            string TransmissionDate = "2017/07/18 12:00:00.000";
            List<string> list = new List<string>() { string.Format(REQUEST_IC9L20201, TutiID, TransmissionDate) };

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(1, xmlList.Count);
            Assert.AreEqual(string.Format(WELCOME_INFO_XML, programId, infoName, TutiID, TransmissionDate), xmlList[0].ToString());
        }

        /// <summary>
        /// 0件の通知履歴リストを作成(通知履歴リストがnull)
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest042()
        {
            string programId = "IC9L20201";
            string infoName = "Welcome";
            List<string> list = null;

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(0, xmlList.Count);
        }

        /// <summary>
        /// 0件の通知履歴リストを作成(通知履歴リストが0件のリスト)
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest043()
        {
            string programId = "IC9L20201";
            string infoName = "Welcome";
            List<string> list = new List<string>();

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(0, xmlList.Count);
        }

        /// <summary>
        /// 1件の通知履歴リストを作成
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest044()
        {
            string programId = "IC9L20201";
            string infoName = "Welcome";
            string TutiID = "2090";
            string TransmissionDate = "2017/07/18 12:00:00.000";
            List<string> list = new List<string>() { string.Format(REQUEST_IC9L20201, TutiID, TransmissionDate) };

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(1, xmlList.Count);
            Assert.AreEqual(string.Format(WELCOME_INFO_XML, programId, infoName, TutiID, TransmissionDate), xmlList[0].ToString());
        }

        /// <summary>
        /// 4件の通知履歴リストを作成
        /// </summary>
        [TestMethod]
        public void CreateInfoListUnitTest045()
        {
            string programId = "IC9L20201";
            string infoName = "Welcome";
            List<string> TutiID = new List<string>() 
            {
                "2090",
                "3040",
                "3200",
                "4310" 
            };
            List<string> TransmissionDate = new List<string>() 
            {
                "2017/07/18 12:00:00.000",
                "2017/07/18 13:00:00.000",
                "2017/07/18 14:00:00.000",
                "2017/07/18 15:00:00.000"
            };
            List<string> list = new List<string>()
            {
                string.Format(REQUEST_IC9L20201, TutiID[0], TransmissionDate[0]),
                string.Format(REQUEST_IC9L30606, TutiID[1], TransmissionDate[1]),
                string.Format(REQUEST_IC9L30804, TutiID[2], TransmissionDate[2]),
                string.Format(REQUEST_IC9L30807, TutiID[3], TransmissionDate[3])
            };

            L0ServiceContext context = new L0ServiceContext("IC9L20201");
            List<XElement> xmlList = context.NotificationHistoryService.CreateInfoList(programId, infoName, list);
            Assert.AreEqual(4, xmlList.Count);
            Assert.AreEqual(string.Format(WELCOME_INFO_XML, programId, infoName, TutiID[0], TransmissionDate[0]), xmlList[0].ToString());
            Assert.AreEqual(string.Format(FORWARDING_INFO_XML, programId, infoName, TutiID[1], TransmissionDate[1]), xmlList[1].ToString());
            Assert.AreEqual(string.Format(SENDOFF_INFO_XML, programId, infoName, TutiID[2], TransmissionDate[2]), xmlList[2].ToString());
            Assert.AreEqual(string.Format(WORK_INFO_XML, programId, infoName, TutiID[3], TransmissionDate[3]), xmlList[3].ToString());
        }

        /// <summary>
        /// 引数がnull
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest001()
        {
            string ProgramId = "IC9L30606";
            string ResultCode = "9999";
            string Message = "値を Null にすることはできません。パラメーター名:s";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(null);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数が空文字
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest002()
        {
            string ProgramId = "IC9L30606";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (0,0) でエラーが発生しました。";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606("");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数がXML形式として成り立っていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest003()
        {
            string ProgramId = "IC9L30606";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (1,19) でエラーが発生しました。";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606("<Request></Request");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が空
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest004()
        {
            string TransmissionDate = "";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "1001";
            string Message = "項目必須エラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが空
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest005()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "1002";
            string Message = "項目必須エラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが空
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest006()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "1003";
            string Message = "項目必須エラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が空
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest007()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "";
            string ProgramId = "IC9L30606";
            string ResultCode = "1004";
            string Message = "項目必須エラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest008()
        {
            string TransmissionDate = "AAAA/BB/CC DD:EE:FF";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "2001";
            string Message = "項目型エラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest009()
        {
            string TransmissionDate = "2017/02/23";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "4001";
            string Message = "値チェックエラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が"yyyy/MM/dd"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest010()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "AAAA/BB/CC";
            string ProgramId = "IC9L30606";
            string ResultCode = "2004";
            string Message = "項目型エラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が19文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest011()
        {
            string TransmissionDate = "12345678901234567890";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "3001";
            string Message = "項目サイズエラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが2文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest012()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "123";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "3002";
            string Message = "項目サイズエラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが3文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest013()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "1234";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "3003";
            string Message = "項目サイズエラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が10文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest014()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "12345678901";
            string ProgramId = "IC9L30606";
            string ResultCode = "3004";
            string Message = "項目サイズエラー";
            string ListName = "ForwardingList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 5件の回送指示リストを取得
        /// </summary>
        [TestMethod]
        public void IC9L30606UnitTest015()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30606";
            string ResultCode = "0";
            string Message = null;
            string ListName = "ForwardingList";
            string Count = "5";
            string List = "      <ForwardingInfo>\r\n        <TransmissionDate>2017/02/23 14:34:56.789</TransmissionDate>\r\n        <TutiID>3040</TutiID>\r\n        <VCLID>車両ID</VCLID>\r\n        <RTTID>来店通知ID</RTTID>\r\n        <JIKOKU>回送指示時間</JIKOKU>\r\n        <RIKUSI>陸支名称</RIKUSI>\r\n        <SYASYUKBN>車種区分</SYASYUKBN>\r\n        <GYOTAICODE>業態コード</GYOTAICODE>\r\n        <SEIRI>整理番号</SEIRI>\r\n        <SYAMEI>車名</SYAMEI>\r\n        <IRO>車色</IRO>\r\n        <MOTO>車両位置名</MOTO>\r\n        <SAKI>回送先名</SAKI>\r\n        <RYUI>留意事項</RYUI>\r\n      </ForwardingInfo>\r\n      <ForwardingInfo>\r\n        <TransmissionDate>2017/02/23 15:34:56.789</TransmissionDate>\r\n        <TutiID>3060</TutiID>\r\n        <VCLID>車両ID</VCLID>\r\n        <RTTID>来店通知ID</RTTID>\r\n        <JIKOKU>回送指示時間</JIKOKU>\r\n        <RIKUSI>陸支名称</RIKUSI>\r\n        <SYASYUKBN>車種区分</SYASYUKBN>\r\n        <GYOTAICODE>業態コード</GYOTAICODE>\r\n        <SEIRI>整理番号</SEIRI>\r\n        <SYAMEI>車名</SYAMEI>\r\n        <IRO>車色</IRO>\r\n        <MOTO>車両位置名</MOTO>\r\n        <SAKI>回送先名</SAKI>\r\n        <RYUI>留意事項</RYUI>\r\n      </ForwardingInfo>\r\n      <ForwardingInfo>\r\n        <TransmissionDate>2017/02/23 16:34:56.789</TransmissionDate>\r\n        <TutiID>3070</TutiID>\r\n        <VCLID>車両ID</VCLID>\r\n        <RTTID>来店通知ID</RTTID>\r\n        <JIKOKU>回送指示時間</JIKOKU>\r\n        <RIKUSI>陸支名称</RIKUSI>\r\n        <SYASYUKBN>車種区分</SYASYUKBN>\r\n        <GYOTAICODE>業態コード</GYOTAICODE>\r\n        <SEIRI>整理番号</SEIRI>\r\n        <SYAMEI>車名</SYAMEI>\r\n        <IRO>車色</IRO>\r\n        <MOTO>車両位置名</MOTO>\r\n        <SAKI>回送先名</SAKI>\r\n        <RYUI>留意事項</RYUI>\r\n      </ForwardingInfo>\r\n      <ForwardingInfo>\r\n        <TransmissionDate>2017/02/23 17:34:56.789</TransmissionDate>\r\n        <TutiID>3080</TutiID>\r\n        <VCLID>車両ID</VCLID>\r\n        <RTTID>来店通知ID</RTTID>\r\n        <JIKOKU>回送指示時間</JIKOKU>\r\n        <RIKUSI>陸支名称</RIKUSI>\r\n        <SYASYUKBN>車種区分</SYASYUKBN>\r\n        <GYOTAICODE>業態コード</GYOTAICODE>\r\n        <SEIRI>整理番号</SEIRI>\r\n        <SYAMEI>車名</SYAMEI>\r\n        <IRO>車色</IRO>\r\n        <MOTO>車両位置名</MOTO>\r\n        <SAKI>回送先名</SAKI>\r\n        <RYUI>留意事項</RYUI>\r\n      </ForwardingInfo>\r\n      <ForwardingInfo>\r\n        <TransmissionDate>2017/02/23 18:34:56.789</TransmissionDate>\r\n        <TutiID>3090</TutiID>\r\n        <VCLID>車両ID</VCLID>\r\n        <RTTID>来店通知ID</RTTID>\r\n        <JIKOKU>回送指示時間</JIKOKU>\r\n        <RIKUSI>陸支名称</RIKUSI>\r\n        <SYASYUKBN>車種区分</SYASYUKBN>\r\n        <GYOTAICODE>業態コード</GYOTAICODE>\r\n        <SEIRI>整理番号</SEIRI>\r\n        <SYAMEI>車名</SYAMEI>\r\n        <IRO>車色</IRO>\r\n        <MOTO>車両位置名</MOTO>\r\n        <SAKI>回送先名</SAKI>\r\n        <RYUI>留意事項</RYUI>\r\n      </ForwardingInfo>\r\n";

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30606(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30606ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数がnull
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest001()
        {
            string ProgramId = "IC9L30804";
            string ResultCode = "9999";
            string Message = "値を Null にすることはできません。パラメーター名:s";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(null);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数が空文字
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest002()
        {
            string ProgramId = "IC9L30804";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (0,0) でエラーが発生しました。";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804("");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数がXML形式として成り立っていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest003()
        {
            string ProgramId = "IC9L30804";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (1,19) でエラーが発生しました。";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804("<Request></Request");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が空
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest004()
        {
            string TransmissionDate = "";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "1001";
            string Message = "項目必須エラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが空
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest005()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "1002";
            string Message = "項目必須エラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが空
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest006()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "1003";
            string Message = "項目必須エラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が空
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest007()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "";
            string ProgramId = "IC9L30804";
            string ResultCode = "1004";
            string Message = "項目必須エラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest008()
        {
            string TransmissionDate = "AAAA/BB/CC DD:EE:FF";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "2001";
            string Message = "項目型エラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest009()
        {
            string TransmissionDate = "2017/02/23";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "4001";
            string Message = "値チェックエラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が"yyyy/MM/dd"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest010()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "AAAA/BB/CC";
            string ProgramId = "IC9L30804";
            string ResultCode = "2004";
            string Message = "項目型エラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が19文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest011()
        {
            string TransmissionDate = "12345678901234567890";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "3001";
            string Message = "項目サイズエラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが2文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest012()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "123";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "3002";
            string Message = "項目サイズエラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが3文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest013()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "1234";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "3003";
            string Message = "項目サイズエラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が10文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest014()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "12345678901";
            string ProgramId = "IC9L30804";
            string ResultCode = "3004";
            string Message = "項目サイズエラー";
            string ListName = "SendOffList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 5件のお見送り指示リストを取得
        /// </summary>
        [TestMethod]
        public void IC9L30804UnitTest015()
        {
            string TransmissionDate = "2017/02/23 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/02/23";
            string ProgramId = "IC9L30804";
            string ResultCode = "0";
            string Message = null;
            string ListName = "SendOffList";
            string Count = "5";
            string List = "      <SendOffInfo>\r\n        <TransmissionDate>2017/02/23 19:34:56.789</TransmissionDate>\r\n        <TutiID>3200</TutiID>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <IMAGEURL>画像URL</IMAGEURL>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <JIKOKU>来店時刻</JIKOKU>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MEMO>申し送り</MEMO>\r\n      </SendOffInfo>\r\n"
                        + "      <SendOffInfo>\r\n        <TransmissionDate>2017/02/23 20:34:56.789</TransmissionDate>\r\n        <TutiID>3210</TutiID>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <IMAGEURL>画像URL</IMAGEURL>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <JIKOKU>来店時刻</JIKOKU>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MEMO>申し送り</MEMO>\r\n      </SendOffInfo>\r\n"
                        + "      <SendOffInfo>\r\n        <TransmissionDate>2017/02/23 21:34:56.789</TransmissionDate>\r\n        <TutiID>3220</TutiID>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <IMAGEURL>画像URL</IMAGEURL>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <JIKOKU>来店時刻</JIKOKU>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MEMO>申し送り</MEMO>\r\n      </SendOffInfo>\r\n"
                        + "      <SendOffInfo>\r\n        <TransmissionDate>2017/02/23 22:34:56.789</TransmissionDate>\r\n        <TutiID>3230</TutiID>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <IMAGEURL>画像URL</IMAGEURL>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <JIKOKU>来店時刻</JIKOKU>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MEMO>申し送り</MEMO>\r\n      </SendOffInfo>\r\n"
                        + "      <SendOffInfo>\r\n        <TransmissionDate>2017/02/23 23:34:56.789</TransmissionDate>\r\n        <TutiID>3240</TutiID>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <IMAGEURL>画像URL</IMAGEURL>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <JIKOKU>来店時刻</JIKOKU>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <RYUI>留意事項</RYUI>\r\n        <TOKKI>特記事項</TOKKI>\r\n        <MEMO>申し送り</MEMO>\r\n      </SendOffInfo>\r\n";

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30804(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30804ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 作業通知指示リストを作成
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest000()
        {
            string kaisyaCd = "00";
            string tenpoCd = "001";
            List<string> tutiCdList = new List<string>();
            tutiCdList.Add("4310");
            tutiCdList.Add("4330");
            tutiCdList.Add("4309");
            tutiCdList.Add("4311");
            tutiCdList.Add("4329");
            tutiCdList.Add("4331");
            tutiCdList.Add("4310");
            tutiCdList.Add("4330");
            List<string> transDateList = new List<string>();
            transDateList.Add("2017/04/28 11:00:00.000");
            transDateList.Add("2017/04/28 11:10:00.000");
            transDateList.Add("2017/04/28 11:20:00.000");
            transDateList.Add("2017/04/28 11:30:00.000");
            transDateList.Add("2017/04/28 11:40:00.000");
            transDateList.Add("2017/04/28 11:50:00.000");
            transDateList.Add("2000/01/01 00:00:00.000");
            transDateList.Add("2000/01/01 00:00:00.000");

            L0ServiceContext context = new L0ServiceContext("IC9L30807");
            for (int i = 0; i < tutiCdList.Count; i++)
            {
                context.NotificationHistoryService.CreateNotificationHistory(kaisyaCd, tenpoCd, tutiCdList[i], DateTime.Parse(transDateList[i]), string.Format(REQUEST_IC9L30807, tutiCdList[i], transDateList[i]));
            }
        }

        /// <summary>
        /// 引数がnull
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest001()
        {
            string ProgramId = "IC9L30807";
            string ResultCode = "9999";
            string Message = "値を Null にすることはできません。パラメーター名:s";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(null);

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数が空文字
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest002()
        {
            string ProgramId = "IC9L30807";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (0,0) でエラーが発生しました。";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807("");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 引数がXML形式として成り立っていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest003()
        {
            string ProgramId = "IC9L30807";
            string ResultCode = "-1";
            string Message = "XML ドキュメント (1,19) でエラーが発生しました。";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807("<Request></Request");

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が空
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest004()
        {
            string TransmissionDate = "";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "1001";
            string Message = "項目必須エラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest005()
        {
            string TransmissionDate = "AAAA/BB/CC DD:EE:FF";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "2001";
            string Message = "項目型エラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時情報が"yyyy/MM/dd HH:mm:ss"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest006()
        {
            string TransmissionDate = "2017/04/28";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "4001";
            string Message = "値チェックエラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 送信日時が19文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest007()
        {
            string TransmissionDate = "12345678901234567890";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "3001";
            string Message = "項目サイズエラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが空
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest008()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "1002";
            string Message = "項目必須エラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが2文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest009()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "123";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "3002";
            string Message = "項目サイズエラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが空
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest010()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "1003";
            string Message = "項目必須エラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが3文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest011()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "1234";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "3003";
            string Message = "項目サイズエラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が空
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest012()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "";
            string ProgramId = "IC9L30807";
            string ResultCode = "1004";
            string Message = "項目必須エラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が"yyyy/MM/dd"形式になっていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest013()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "AAAA/BB/CC";
            string ProgramId = "IC9L30807";
            string ResultCode = "2004";
            string Message = "項目型エラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が10文字以内に収まっていない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest014()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "12345678901";
            string ProgramId = "IC9L30807";
            string ResultCode = "3004";
            string Message = "項目サイズエラー";
            string ListName = "WorkList";
            string Count = "0";
            string List = null;

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 会社コードが一致しない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest015()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "99";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "0";
            string Message = null;
            string ListName = "WorkList";
            string Count = "0";
            string List = "";

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 店舗コードが一致しない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest016()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "999";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "0";
            string Message = null;
            string ListName = "WorkList";
            string Count = "0";
            string List = "";

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 取得日付が一致しない
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest017()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2099/12/31";
            string ProgramId = "IC9L30807";
            string ResultCode = "0";
            string Message = null;
            string ListName = "WorkList";
            string Count = "0";
            string List = "";

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 2件の作業通知指示リストを取得
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest018()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2017/04/28";
            string ProgramId = "IC9L30807";
            string ResultCode = "0";
            string Message = null;
            string ListName = "WorkList";
            string Count = "2";
            string List = "      <WorkInfo>\r\n        <TransmissionDate>2017/04/28 11:00:00.000</TransmissionDate>\r\n        <TutiID>4310</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <CHIPNO>チップ番号</CHIPNO>\r\n        <KEIKOKUJIKOKU>作業発生日時</KEIKOKUJIKOKU>\r\n        <OTAIKBN>作業警告区分</OTAIKBN>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店舗客フラグ</FGOWN>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <AREA>店内エリアコード</AREA>\r\n        <TABLE>テーブルNo</TABLE>\r\n      </WorkInfo>\r\n      <WorkInfo>\r\n        <TransmissionDate>2017/04/28 11:10:00.000</TransmissionDate>\r\n        <TutiID>4330</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <CHIPNO>チップ番号</CHIPNO>\r\n        <KEIKOKUJIKOKU>作業発生日時</KEIKOKUJIKOKU>\r\n        <OTAIKBN>作業警告区分</OTAIKBN>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店舗客フラグ</FGOWN>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <AREA>店内エリアコード</AREA>\r\n        <TABLE>テーブルNo</TABLE>\r\n      </WorkInfo>\r\n";

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }

        /// <summary>
        /// 2件の作業通知指示リストを取得
        /// </summary>
        [TestMethod]
        public void IC9L30807UnitTest019()
        {
            string TransmissionDate = "2017/04/28 12:00:00";
            string CdKaisya = "00";
            string CdTenpo = "001";
            string AcquisitionDate = "2000/01/01";
            string ProgramId = "IC9L30807";
            string ResultCode = "0";
            string Message = null;
            string ListName = "WorkList";
            string Count = "2";
            string List = "      <WorkInfo>\r\n        <TransmissionDate>2000/01/01 00:00:00.000</TransmissionDate>\r\n        <TutiID>4330</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <CHIPNO>チップ番号</CHIPNO>\r\n        <KEIKOKUJIKOKU>作業発生日時</KEIKOKUJIKOKU>\r\n        <OTAIKBN>作業警告区分</OTAIKBN>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店舗客フラグ</FGOWN>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <AREA>店内エリアコード</AREA>\r\n        <TABLE>テーブルNo</TABLE>\r\n      </WorkInfo>\r\n      <WorkInfo>\r\n        <TransmissionDate>2000/01/01 00:00:00.000</TransmissionDate>\r\n        <TutiID>4310</TutiID>\r\n        <TUTI>来店通知ID</TUTI>\r\n        <CUSTOMERID>顧客ID</CUSTOMERID>\r\n        <CHIPNO>チップ番号</CHIPNO>\r\n        <KEIKOKUJIKOKU>作業発生日時</KEIKOKUJIKOKU>\r\n        <OTAIKBN>作業警告区分</OTAIKBN>\r\n        <KANAMEI>顧客表示名称(ｶﾅ)</KANAMEI>\r\n        <KANJIMEI>顧客表示名称(漢字)</KANJIMEI>\r\n        <FGSAMA>様不要フラグ</FGSAMA>\r\n        <SYASYU>車種</SYASYU>\r\n        <IRO>車色</IRO>\r\n        <SYABAN>車番</SYABAN>\r\n        <TANTO>担当</TANTO>\r\n        <TANTOCODE>担当SCコード</TANTOCODE>\r\n        <FGOWN>自店舗客フラグ</FGOWN>\r\n        <MOKUTEKI>来店目的</MOKUTEKI>\r\n        <KANRYO>作業完了時間</KANRYO>\r\n        <AREA>店内エリアコード</AREA>\r\n        <TABLE>テーブルNo</TABLE>\r\n      </WorkInfo>\r\n";

            L3Web.WebService.WebServices WebService = new L3Web.WebService.WebServices();
            var response = WebService.IC9L30807(string.Format(REQUEST_XML, TransmissionDate, CdKaisya, CdTenpo, AcquisitionDate));

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L30807ResponseXmlData));
                outXml.Serialize(writer, response);
                Assert.AreEqual(string.Format(RESPONSE_XML_NO_MESSAGE, ProgramId, response.Head.ReceivedDate, response.Head.TransmissionDate, ResultCode, Message, ListName, Count, List), writer.ToString());
            }
        }
    }
}