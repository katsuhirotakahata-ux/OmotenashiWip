using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L1Biz.Service;
using Lexus.Omotenashi.L1Biz.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.LogMonitoring;

namespace Lexus.Omotenashi.L1Batch.BC9L10112
{
    class CopyReservationBatch
    {
        #region 非公開定数

        /// <summary>
        /// 機能ID
        /// </summary>
        private const string FUNC_ID = "BC9L10112";

        /// <summary>
        /// 処理結果 正常終了
        /// </summary>
        private const string RESULT_SUCCESS = "0";
        /// <summary>
        /// 処理結果 異常終了
        /// </summary>
        private const string RESULT_ERROR = "1";

        #endregion

        #region 公開関数

        /// <summary>
        /// メイン関数
        /// </summary>
        /// <param name="args">引数</param>
        static void Main(string[] args)
        {
            // バッチ開始メッセージ、コンソール出力
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Start batch BC9L10112", DateTime.Now);
            
            // バッチ処理開始時間をログ出力
            Log.Info(string.Format("CopyReservationBatchStart. "));

            try
            {
                // サービスコンテキスト生成
                L0ServiceContext l0ServiceContext = new L0ServiceContext(FUNC_ID);

                //今回バッチ起動日時として、SYSDATEを取得
                DateTime newDtLastUpdate = l0ServiceContext.GetCopyBatchTargetTenpoService.GetSysDate();

                // 販売店コード存在チェック
                var hanbaitenCd = l0ServiceContext.HanbaitenCheckerService.CheckHanbaitenCode(args);

                // コンテキストに販売店コードを設定
                l0ServiceContext.SetCdHanbaitenFunc(() => hanbaitenCd);

                //処理対象の会社コード、店舗コードのリストを取得
                List<CopyBatchTargetTenpoModel> copyTargetList = l0ServiceContext.GetCopyBatchTargetTenpoService.GetCopyBatchTargetTenpo(FUNC_ID);

                if (copyTargetList == null || !copyTargetList.Any())
                {
                    // 処理対象が存在しない場合は処理終了
                    Log.Info(string.Format("CopyReservationBatchEnd. No Processing Target"));
                    Environment.Exit(0);
                    return;
                }

                foreach (var target in copyTargetList)
                {
                    //予約の複製データを作成
                    l0ServiceContext.CreateCopyReservationService.CreateCopyReservation(target.CdFromKaisya, target.CdToKaisya, target.CdFromTenpo, target.CdToTenpo, target.MjMokuPrefix, target.DtLastUpdate, newDtLastUpdate);

                    // ReservationBoardへのPush
                    l0ServiceContext.SendNotifyUpdateReservationInfo.Update(target.CdToKaisya, target.CdToTenpo);
                }

                //バッチ処理で発生したSQLログを同期書き込み
                LogManager.GetInstance().LogsWriteSync();

                // バッチ処理終了メッセージ、コンソール出力
                Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:End batch BC9L10112", DateTime.Now);
                // バッチ処理終了時間をログ出力
                Log.Info(string.Format("CopyReservationBatchEnd. "));

                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                Log.Error(ex);
                Environment.Exit(ex.HResult);
            }


        }
    }
        #endregion
}