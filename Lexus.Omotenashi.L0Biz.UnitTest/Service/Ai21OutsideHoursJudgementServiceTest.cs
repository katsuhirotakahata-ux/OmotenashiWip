using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Reflection;

namespace Lexus.Omotenashi.L0Biz.UnitTest.Service
{
    /// <summary>
    /// ai21時間外判定共通 テストクラス
    /// </summary>
    [TestClass]
    public class Ai21OutsideHoursJudgementServiceTest
    {
        // 結果更新時間日付フォーマット
        private readonly string DateFormat = "yyyy/MM/dd HH:mm:ss";

        [TestMethod]
        public void GetInstanceTest01()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);

            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            Assert.IsNotNull(ai21Service);

        }

        [TestMethod]
        public void GetInstanceTest02()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);

            IAi21OutsideHoursJudgementService ai21Service1 = Ai21OutsideHoursJudgementService.GetInstance(l0Context);
            IAi21OutsideHoursJudgementService ai21Service2 = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            Assert.ReferenceEquals(ai21Service1, ai21Service2);

        }

        [TestMethod]
        public void GetInstanceTest03_04()
        {
            // 事前にAi21OutsideHoursJudgementService L96 でブレイクポイントを張ること
            // こちらの希望通りにできてない

            // コンストラクタ作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);

            const int maxCnt = 5000;
            List<IAi21OutsideHoursJudgementService> hoge = new List<IAi21OutsideHoursJudgementService>();
            Parallel.For(0, maxCnt, i =>
            {
                System.Diagnostics.Debug.WriteLine(string.Format("task{0}処理開始", i));
                IAi21OutsideHoursJudgementService ai21Service1 = Ai21OutsideHoursJudgementService.GetInstance(l0Context);
                hoge.Add(ai21Service1);
                System.Diagnostics.Debug.WriteLine(string.Format("task{0}処理完了", i));
            });

            Assert.AreEqual(2, hoge.Count);

        }

        [TestMethod]
        public void UpdateAi21OperationInfoTest01()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            string connectionStatus = string.Empty;
            string updateDatetime = "2021/02/10 10:10:10";

            try
            {
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            }
            catch (ArgumentException e)
            {
                Assert.AreEqual("必須エラー：引数:connectionStatusが空です", e.Message);
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                return;
            }
            catch (Exception)
            {
                // ArgumentException以外であれば失敗
                Assert.Fail();
            }
            // 例外が起きなくても失敗
            Assert.Fail();
        }

        [TestMethod]
        public void UpdateAi21OperationInfoTest02()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            string connectionStatus = "2";
            string updateDatetime = "2021/02/10 10:10:10";

            try
            {
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            }
            catch (ArgumentException e)
            {
                Assert.AreEqual("エラー：引数:connectionStatusの値が不正です 2", e.Message);
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                return;
            }
            catch (Exception)
            {
                // ArgumentException以外であれば失敗
                Assert.Fail();
            }
            // 例外が起きなくても失敗
            Assert.Fail();
        }

        [TestMethod]
        public void UpdateAi21OperationInfoTest03()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            string connectionStatus = "0";
            string updateDatetime = string.Empty;

            try
            {
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            }
            catch (ArgumentException e)
            {
                Assert.AreEqual("必須エラー：引数:updateDatetimeが空です", e.Message);
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                return;
            }
            catch (Exception)
            {
                // ArgumentException以外であれば失敗
                Assert.Fail();
            }
            // 例外が起きなくても失敗
            Assert.Fail();
        }

        [TestMethod]
        public void UpdateAi21OperationInfoTest04()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            string connectionStatus = "0";
            string updateDatetime = "2021/2/1 9:05:12";

            try
            {
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            }
            catch (ArgumentException e)
            {
                Assert.AreEqual("フォーマットエラー：引数:updateDatetimeのフォーマットが誤っています 2021/2/1 9:05:12", e.Message);
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                return;
            }
            catch (Exception)
            {
                // ArgumentException以外であれば失敗
                Assert.Fail();
            }
            // 例外が起きなくても失敗
            Assert.Fail();
        }

        [TestMethod]
        public void UpdateAi21OperationInfoTest05_06()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            string connectionStatus = "0";
            string updateDatetime = "2021/02/10 10:10:10";

            try
            {
                System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
                // 新規追加
                ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            }
            catch (Exception)
            {
                // 例外発生したらエラー
                Assert.Fail();
            }
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            connectionStatus = "1";
            updateDatetime = "9999/12/31 23:59:59";

            try
            {
                //更新
                ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            }
            catch (Exception)
            {
                // 例外発生したらエラー
                Assert.Fail();
            }
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");
        }

        [TestMethod]
        public void IsAi21Usable01()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "0";
            string updateDatetime = "2021/02/10 10:10:10";
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable02()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "0";
            string updateDatetime = "5555/05/05 05:05:05";
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable03()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-100).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsFalse(ret);
        }

        [TestMethod]
        public void IsAi21Usable04()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-550).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable05()
        {
            // 設定値マスタの値を10に変更

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-550).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsFalse(ret);
        }

        [TestMethod]
        public void IsAi21Usable06()
        {
            // 設定値マスタのレコードを削除

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-100).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable07()
        {
            // 設定値マスタの設定値をNULLに

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-100).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable08()
        {
            // 設定値マスタの設定値を'A'に

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-100).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable09()
        {
            // 設定値マスタの設定値をNULLに

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = "5555/05/05 05:05:05";
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsFalse(ret);
        }

        [TestMethod]
        public void IsAi21Usable10()
        {
            // ai21運用情報を更新

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            bool ret = ai21Service.IsAi21Usable();

            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable11()
        {
            // ai21運用情報を更新

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            bool ret = ai21Service.IsAi21Usable();

            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            Assert.IsFalse(ret);
        }

        [TestMethod]
        public void IsAi21Usable12()
        {
            // ai21運用情報のレコードを削除

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            bool ret = ai21Service.IsAi21Usable();

            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable13()
        {
            // ai21運用情報を更新

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            bool ret = ai21Service.IsAi21Usable();

            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable14()
        {
            // ai21運用情報を更新

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            bool ret = ai21Service.IsAi21Usable();

            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable15()
        {
            // ai21運用情報を更新

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            bool ret = ai21Service.IsAi21Usable();

            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            Assert.IsFalse(ret);
        }


        [TestMethod]
        public void IsAi21Usable001()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-1).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsFalse(ret);
        }

        [TestMethod]
        public void IsAi21Usable002()
        {
            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-120).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

        [TestMethod]
        public void IsAi21Usable003()
        {
            // 設定値マスタの値を10に変更

            // サービスコンテキスト作成
            L0ServiceContext l0Context = new L0ServiceContext(MethodBase.GetCurrentMethod().Name);
            IAi21OutsideHoursJudgementService ai21Service = Ai21OutsideHoursJudgementService.GetInstance(l0Context);

            // キャッシュ設定
            string connectionStatus = "1";
            string updateDatetime = DateTime.Now.AddSeconds(-3660).ToString(DateFormat);
            ai21Service.UpdateAi21OperationInfo(connectionStatus, updateDatetime);
            System.Diagnostics.Debug.WriteLine("Cacheデータ確認用ブレイクポイント");

            bool ret = ai21Service.IsAi21Usable();

            Assert.IsTrue(ret);
        }

    }
}
