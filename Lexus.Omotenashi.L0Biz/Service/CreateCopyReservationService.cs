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

        //予約複製
        public bool CreateCopyReservation(string cdFromKaisya, string cdToKaisya, string cdFromTenpo, string cdToTenpo, string mjMokuPrefix, DateTime dtLastUpdate)
        {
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
                        //複製結果
                        bool result = false;

                        //来店予定リストDBの予約複製
                        List<TVWL101TDTO> origT101list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL101T(tx, cdFromKaisya, cdToKaisya, dtLastUpdate);

                        if (origT101list.Count > 0)
                        {
                            //複製元データの複製先が存在するか確認
                            foreach (var origT101 in origT101list)
                            {
                                int copyT101cnt = this.DbContext.CreateCopyReservationRepository.GetCopyTVWL101T(tx, cdToKaisya, cdToTenpo, origT101);

                                //複製元データの複製先が存在する場合
                                if (copyT101cnt > 0)
                                {
                                    //複製先データを更新
                                    int updCnt = this.DbContext.CreateCopyReservationRepository.UpdateCopyTVWL101T(tx, cdToKaisya, cdToTenpo, origT101, mjMokuPrefix);
                                }
                                else
                                {
                                    //複製先親テーブルの存在確認


                                    //複製先データを作成
                                    //int insCnt = this.DbContext.CreateCopyReservationRepository.CreateCopyTVWL108T(tx, cdToKaisya, cdToTenpo, origT108);
                                }
                            }

                            //コミット
                            //tx.Commit();
                        }

                        //商談_検討車種の複製元取得
                        List<TVWL108TDTO> origT108list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL108T(tx, cdFromKaisya, cdToKaisya, dtLastUpdate);

                        if (origT108list.Count > 0)
                        {
                            //複製元データの複製先が存在するか確認
                            foreach (var origT108 in origT108list)
                            {
                                int copyT108cnt = this.DbContext.CreateCopyReservationRepository.GetCopyTVWL108T(tx, cdToKaisya, cdToTenpo, origT108);

                                //複製元データの複製先が存在する場合
                                if (copyT108cnt > 0)
                                {
                                    //複製先データを更新
                                    int updCnt = this.DbContext.CreateCopyReservationRepository.UpdateCopyTVWL108T(tx, cdToKaisya, cdToTenpo, origT108);
                                }
                                else
                                {
                                    //複製先親テーブルの存在確認


                                    //複製先データを作成
                                    //int insCnt = this.DbContext.CreateCopyReservationRepository.CreateCopyTVWL108T(tx, cdToKaisya, cdToTenpo, origT108);
                                }
                            }

                            //コミット
                            //tx.Commit();
                        }

                        //施設予約の予約複製
                        //int c = this.DbContext.CreateCopyReservationRepository.CreateCopyTVWL111T(cdFromKaisya, cdToKaisya, dtLastUpdate);

                        //おもてなし_留意事項の複製元取得
                        List<TVWL012TDTO> origT012list = this.DbContext.CreateCopyReservationRepository.GetOrigTVWL012T(tx, cdFromKaisya, cdFromTenpo, dtLastUpdate);

                        if (origT012list.Count > 0)
                        {
                            //複製元データの複製先が存在するか確認
                            foreach (var origT012 in origT012list)
                            {
                                int copyT012cnt = this.DbContext.CreateCopyReservationRepository.GetCopyTVWL012T(tx, cdToKaisya, cdToTenpo, origT012);

                                //複製元データの複製先が存在する場合
                                if (copyT012cnt > 0)
                                {
                                    //複製先データを更新
                                    int updCnt = this.DbContext.CreateCopyReservationRepository.UpdateCopyTVWL012T(tx, cdToKaisya, cdToTenpo, origT012);
                                }
                                else
                                {
                                    //複製先データを作成
                                    int insCnt = this.DbContext.CreateCopyReservationRepository.CreateCopyTVWL012T(tx, cdToKaisya, cdToTenpo, origT012);
                                }
                            }

                            //コミット
                            //tx.Commit();
                        }

                        //おもてなし_留意事項の複製先削除
                        int dltCnt = this.DbContext.CreateCopyReservationRepository.DeleteCopyTVWL012T(tx);

                        //申し送りリストの予約複製
                        //int e = this.DbContext.CreateCopyReservationRepository.CreateCopyTVWL022T(cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);

                        //ご用命リストの予約複製
                        //int f = this.DbContext.CreateCopyReservationRepository.CreateCopyTVWL021T(cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);

                        //ご用命リスト_予約時の予約複製
                        //int g = this.DbContext.CreateCopyReservationRepository.CreateCopyTVWL042T(cdFromKaisya, cdToKaisya, cdFromTenpo, cdToTenpo, dtLastUpdate);

                        return result;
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
                DbContext.Connection.Close();
            }

        #endregion
        }
    }
}
