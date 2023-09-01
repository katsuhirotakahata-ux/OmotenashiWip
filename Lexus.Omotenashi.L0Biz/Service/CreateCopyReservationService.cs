using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System.Data.Common;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class CreateCopyReservationService : BaseService<L0ServiceContext, L0DbAccessContext>, ICreateCopyReservationService
    {
        #region コンストラクタ
        public CreateCopyReservationService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region 公開関数

        /// <summary>
        /// 予約情報の複製
        /// </summary>
        /// <param name="cdFromKaisya">複製元会社コード</param>
        /// <param name="cdToKaisya">複製先店舗コード</param>
        /// <param name="cdFromTenpo">複製元店舗コード</param>
        /// <param name="cdToTenpo">複製先店舗コード</param>
        /// <param name="mjMokuPrefix">来店目的プレフィックス</param>
        /// <param name="dtLastUpdate">最終更新日</param>
        /// <param name="newDtLastUpdate">今回バッチ起動時刻</param>
        /// <returns></returns>
        public bool CreateCopyReservation(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, string mjMokuPrefix, DateTime dtLastUpdate, DateTime newDtLastUpdate)
        {
            //複製結果
            bool ResultCopyReservation = false;

            try
            {
                // もしコネクションが閉じている場合はオープンする
                if (DbContext.Connection.State != System.Data.ConnectionState.Open)
                {
                    this.DbContext.Connection.Open();
                }

                // トランザクション開始
                using (DbTransaction tx = this.DbContext.Connection.BeginTransaction())
                {
                    try
                    {
                        //来店予定リストDB(TVWL101T)の複製元データを取得
                        List<TVWL101TDTO> origT101list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL101T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT101list.Count > 0)
                        {
                            //来店予定リストDB(TVWL101T)のマージ
                            int mergeTvwl101tcnt = this.DbContext.CreateCopyReservationRepository.ReservationMergeTVWL101T(tx,cdFromKaisya,cdToKaisya,cdFromTenpo,cdToTenpo,mjMokuPrefix,dtLastUpdate);
                        }

                        //商談_検討車種(TVWL108T)の複製元データを取得
                        List<TVWL108TDTO> origT108list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL108T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT108list.Count > 0)
                        {
                            //商談_検討車種(TVWL108T)のマージ
                            int mergeTvwl108tcnt = this.DbContext.CreateCopyReservationRepository.ReservationMergeTVWL108T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);
                        }

                        //施設予約(TVWL111T)の複製元データを取得
                        List<TVWL111TDTO> origT111list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL111T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT111list.Count > 0)
                        {
                            //施設予約(TVWL111T)のマージ
                            int mergeTvwl111tcnt = this.DbContext.CreateCopyReservationRepository.ReservationMergeTVWL111T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);
                        }

                        //申し送りリスト(TVWL022T)の複製元データを取得
                        List<TVWL022TDTO> origT022list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL022T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT022list.Count > 0)
                        {
                            //申し送りリスト(TVWL022T)のマージ
                            int mergeTvwl022tcnt = this.DbContext.CreateCopyReservationRepository.ReservationMergeTVWL022T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);
                        }

                        //おもてなし_留意事項(TVWL012T)の複製元取得
                        List<TVWL012TDTO> origT012list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL012T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT012list.Count > 0)
                        {
                            //おもてなし_留意事項(TVWL012T)のマージ
                            int mergeTvwl012tcnt = this.DbContext.CreateCopyReservationRepository.ReservationMergeTVWL012T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);
                        }

                        //ご用命リスト(TVWL021T)の複製元取得
                        List<TVWL021TDTO> origT021list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL021T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT021list.Count > 0)
                        {
                            //ご用命リスト(TVWL021T)のマージ
                            int mergeTvwl021tcnt = this.DbContext.CreateCopyReservationRepository.ReservationMergeTVWL021T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);
                        }

                        //ご用命リスト_予約時(TVWL042T)の複製元取得
                        List<TVWL042TDTO> origT042list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL042T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT042list.Count > 0)
                        {
                            //ご用命リスト_予約時(TVWL042T)のマージ
                            int mergeTvwl042tcnt = this.DbContext.CreateCopyReservationRepository.ReservationMergeTVWL042T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);
                        }

                        //商談_検討車種DB(TVWL108T)物理削除処理
                        int deleteCountTVWL108T = this.DbContext.CreateCopyReservationRepository.DeleteCopyTVWL108T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo);

                        //施設予約DB(TVWL111T)物理削除処理
                        int deleteCountTVWL111T = this.DbContext.CreateCopyReservationRepository.DeleteCopyTVWL111T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo);

                        //申し送りリストDB(TVWL022T)の複製元が削除された複製レコードを物理削除
                        int deleteCountTVWL022T = this.DbContext.CreateCopyReservationRepository.DeleteCopyTVWL022T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo);

                        //おもてなし_留意事項DB(TVWL012T)の複製元が削除された複製レコードを物理削除
                        int deleteCountTVWL012T = this.DbContext.CreateCopyReservationRepository.DeleteCopyTVWL012T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo);

                        //ご用命リスト_予約時DB(TVWL042T)物理削除処理
                        int deleteCountTVWL042T = this.DbContext.CreateCopyReservationRepository.DeleteCopyTVWL042T(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo);

                        //来店予約複製対象マスタの最終動作時刻をUPDATE
                        int updateCountTVWL120M = this.DbContext.CreateCopyReservationRepository.UpdateDtLastUpdateTVWL120M(tx, cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, newDtLastUpdate);

                        //コミット
                        tx.Commit();

                        ResultCopyReservation = true;

                        return ResultCopyReservation;
                    }
                    catch (Exception ex)
                    {
                        // 例外発生時はRollback
                        tx.Rollback();
                        // 例外処理のメッセージをログ出力
                        Log.Error(string.Format("CreateCopyReservationOracleErr. message{0}", ex.Message));
                        throw;
                    }
                }
            }
            finally
            {
                //DBとのコネクションの切断
                DbContext.Connection.Close();
            }

        #endregion
        }
    }
}
