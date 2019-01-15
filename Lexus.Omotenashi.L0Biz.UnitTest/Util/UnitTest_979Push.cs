using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.Common.Util;
using System;
using System.Collections.Generic;
namespace Lexus.Omotenashi.L0Biz.UnitTest.Util
{
    [TestClass]
    public class UnitTest_979Push
    {
        L0ServiceContext context;
        Dictionary<string, string> parameters;
        string cd_kaisya = "02";
        string cd_tenpo = "108" ;
        string cd_tuti = "" ;

        [TestMethod]
        public void TestMethod1()
        {
            //作業通知テスト
            pushTest1();

            //お出迎え通知テスト　　            
            pushTest2();

            //お見送り通知テスト
            pushTest3();

            //SNS通知 テスト
            pushTest4();

            //ネットリクエスト通知 テスト
            pushTest5();

            //ワーニング通知 テスト
            pushTest6();

            //******** 実行Notes ************//
            //作業通知テストの場合、
            //通知テスト成功のためは、DB[通知マスタ]に以下のデータを作成すること
            //会社コード、店舗コード、通知IDを呼び出しパラーと合わせる上、
            //[通知マスタ]のサブ区分=パラメータリスト[作業警告区分]にすること
            //[通知マスタ]の通知区分 = 1にすること
            
            //他の通知テストの場合、
            //通知テスト成功のためは、DB[通知マスタ]に以下のデータを作成すること
            //会社コード、店舗コード、通知IDを呼び出しパラーと合わせる上、
            //[通知マスタ]のサブ区分=0にすること
            //[通知マスタ]の通知区分 = 1にすること

            //通知処理が成功するとメッセージデータは履歴登録されます。

            //通知マスタ ="OMOTENASHIDEV"."TVWL002M" 
            //通知履歴登録 = "OMOTENASHIDEV"."TVWL020T" 

        }

        //作業通知(通知ID=4310)
        private void pushTest1()
        {
            cd_tuti = "4310";
            context = new L0ServiceContext("");
            parameters = new Dictionary<string, string>();

            //来店通知ID
            parameters.Add("TUTI", "");
            //顧客ID
            parameters.Add("CUSTOMERID", "");
            //チップ番号
            parameters.Add("CHIPNO", "");
            //作業指示時間
            parameters.Add("KEIKOKUJIKOKU", "");
            //作業警告区分
            parameters.Add("OTAIKBN", "3");
            //顧客表示名称(カナ)
            parameters.Add("KANAMEI", "");
            //顧客表示名称(漢字)
            parameters.Add("KANJIMEI", "");
            //様不要フラグ
            parameters.Add("FGSAMA", "");
            //車種
            parameters.Add("SYASU", "");
            //車色
            parameters.Add("IRO", "");
            //車番
            parameters.Add("SYABAN", "");
            //担当
            parameters.Add("TANTO", "");
            //担当SCコード
            parameters.Add("TANTOCODE", "");
            //担当TS名
            parameters.Add("TANTOTS", "");
            //自店舗客フラグ
            parameters.Add("FGOWN", "");
            //来店目的
            parameters.Add("MOKUTEKI", "");
            //来店目的コード
            parameters.Add("MOKUTEKICODE", "");
            //作業完了時間
            parameters.Add("KANRYO", "");
            //店内エリアコード
            parameters.Add("AREA", "");
            //テーブルNo
            parameters.Add("TABLE", "");
            //テーブル名称
            parameters.Add("TABLENAME", "");
            //顔画像URL
            parameters.Add("IMAGEURL", "");
            //先回呈茶内容
            parameters.Add("TEANAME", "");
            //先回呈茶時間
            parameters.Add("TEADATE", "");
            //お好み
            parameters.Add("TEAFAV", "");
            //メモ
            parameters.Add("MEMO", "");
            //誕生日
            parameters.Add("BIRTHDAY", "");

            context.GeneralPurposeNotification.Notify(cd_kaisya, cd_tenpo, cd_tuti, parameters);
        }

        //お出迎え通知(通知ID=2090)        
        private void pushTest2()
        {
            cd_tuti = "2090";
            context = new L0ServiceContext("");
            parameters = new Dictionary<string, string>();
            //来店通知
            parameters.Add("TUTI", "");
            //カメラコード
            parameters.Add("CAMERACODE", "");
            //来店時間
            parameters.Add("JIKOKU", "");
            //顧客表示名称(ｶﾅ)
            parameters.Add("KANAMEI", "");
            //顧客表示名称(漢字)
            parameters.Add("KANJIMEI", "");
            //様不要フラグ
            parameters.Add("FGSAMA", "");
            //車種
            parameters.Add("SYASYU", "");
            //車色
            parameters.Add("IRO", "");
            //車番
            parameters.Add("SYABAN", "");
            //留意事項
            parameters.Add("RYUI", "");
            //特記事項
            parameters.Add("TOKKI", "");
            //担当
            parameters.Add("TANTO", "");
            //担当SCコード
            parameters.Add("TANTOCODE", "");
            //担当TS名
            parameters.Add("TANTOTS", "");
            //自店舗客フラグ
            parameters.Add("FGOWN", "");
            //応対キャンセルフラグ
            parameters.Add("FGCANCEL", "");
            //再来店フラグ
            parameters.Add("FGSAI", "");
            //もしかしてフラグ
            parameters.Add("FGMOSI", "");
            //来店目的
            parameters.Add("MOKUTEKI", "");
            //来店目的コード
            parameters.Add("MOKUTEKICODE", "");
            //未来予約日付
            parameters.Add("MIRAIDATE", "");
            //活動目的
            parameters.Add("KATUDO", "");
            //予定時間
            parameters.Add("YOTEI", "");
            //入庫時間
            parameters.Add("NYUKO", "");
            //作業完了時間
            parameters.Add("KANRYO", "");
            //引渡時間
            parameters.Add("HIKYOTEI", "");
            //メモ（申し送り)
            parameters.Add("MOUSIOKURI", "");
            //その他ご用命
            parameters.Add("GOYOMEI", "");
            //代車来店フラグ
            parameters.Add("KATUDO", "");
            //代車有りフラグ
            parameters.Add("FGDAIRAITEN", "");
            //(代車)車種
            parameters.Add("DAISYASYU", "");
            //(代車)車番
            parameters.Add("DAISYABAN", "");
            //お好み
            parameters.Add("TEAFAV", "");
            //コネクティッド車両フラグ
            parameters.Add("FGCONNECTED", "");
            //eケアワーニングフラグ
            parameters.Add("FGWARNING", "");
            //eケアワーニング内容
            parameters.Add("WARNING", "");
            //誕生日
            parameters.Add("BIRTHDAY", "");
            //リコール情報
            parameters.Add("RECALL", "");

            //パラメータから応対区分取得なし

            //通知処理実行
            context.GeneralPurposeNotification.Notify(cd_kaisya, cd_tenpo, cd_tuti, parameters);
        }

        //お見送り通知(通知ID=3200)
        private void pushTest3() 
        {
            cd_tuti = "3200";
            context = new L0ServiceContext("");
            parameters = new Dictionary<string, string>();
            //顧客ID
            parameters.Add("CUSTOMERID", "");
            //退店時間
            parameters.Add("JIKOKU", "");
            //画像URL
            parameters.Add("IMAGEURL", "");
            //顧客表示名称(ｶﾅ)
            parameters.Add("KANAMEI", "");
            //顧客表示名称(漢字)
            parameters.Add("KANJIMEI", "");
            //様不要フラグ
            parameters.Add("FGSAMA", "");
            //車種
            parameters.Add("SYASYU", "");
            //車色
            parameters.Add("IRO", "");
            //車番
            parameters.Add("SYABAN", "");
            //留意事項
            parameters.Add("RYU1", "");
            //特記事項
            parameters.Add("TOKKI", "");
            //メモ（申し送り）
            parameters.Add("MOUSIOKURI", "");
            //来店目的
            parameters.Add("MOKUTEKI", "");
            //担当
            parameters.Add("TANTO", "");
            //担当SCコード
            parameters.Add("TANTOCODE", "");
            //担当TS名
            parameters.Add("TANTOTS", "");
            //来店時刻
            parameters.Add("RAITENJIKOKU", "");
            //作業完了時間
            parameters.Add("KANRYO", "");
            //入庫時刻
            parameters.Add("NYUKO", "");
            //引渡時刻
            parameters.Add("HIKYOTEI", "");
            //先回呈茶内容
            parameters.Add("TEANAME", "");
            //先回呈茶時間
            parameters.Add("TEADATE", "");
            //お好み
            parameters.Add("TEAFAV", "");
            //ご用命
            parameters.Add("GOYOMEI", "");
            //コネクティッド車両フラグ
            parameters.Add("FGCONNECTED", "");
            //eケアワーニングフラグ
            parameters.Add("FGWARNING", "");
            //eケアワーニング内容
            parameters.Add("WARNING", "");
            //誕生日
            parameters.Add("BIRTHDAY", "");
            //自店舗客フラグ
            parameters.Add("FGOWN", "");
            
            context.GeneralPurposeNotification.Notify(cd_kaisya, cd_tenpo, cd_tuti, parameters);
        }

        //SNS通知(通知ID=1002)
        private void pushTest4()
        {
            cd_tuti = "1002";
            context = new L0ServiceContext("");
            context.GeneralPurposeNotification.Notify(cd_kaisya, cd_tenpo, cd_tuti, parameters);
        }

        //ネットリクエスト通知(通知ID=1001)
        private void pushTest5()
        {
            cd_tuti = "1001";
            context = new L0ServiceContext("");
            context.GeneralPurposeNotification.Notify(cd_kaisya, cd_tenpo, cd_tuti, parameters);
        }

        //ワーニング通知(通知ID=9020)
        private void pushTest6()
        {
            cd_tuti = "9020";
            context = new L0ServiceContext("");
            parameters = new Dictionary<string, string>();
            //要求No
            parameters.Add("REQNO", "");
            //顧客表示名称(カナ)
            parameters.Add("KANAMEI", "");
            //顧客表示名称(漢字)
            parameters.Add("KANJIMEI", "");
            //車種
            parameters.Add("SYASYU", "");
            //車番
            parameters.Add("SYABAN", "");
            //営業担当CD
            parameters.Add("TANTOCODE", "");
            //営業担当名
            parameters.Add("TANTOMEI", "");
            //ワーニング総数
            parameters.Add("WNGTOTALCOUNT", "");
            //判定
            parameters.Add("HANTEI1", "");
            //判定ランク
            parameters.Add("LANK1", "");
            //ワーニング内容1
            parameters.Add("WNG1", "");
            //判定2
            parameters.Add("HANTEI2", "");
            //判定ランク2
            parameters.Add("LANK2", "");
            //ワーニング内容2
            parameters.Add("WNG2", "");
            //判定3
            parameters.Add("HANTEI3", "");
            //判定ランク3
            parameters.Add("LANK3", "");
            //ワーニング内容3
            parameters.Add("WNG3", "");           

            context.GeneralPurposeNotification.Notify(cd_kaisya, cd_tenpo, cd_tuti, parameters);
        }
    
    }
}
