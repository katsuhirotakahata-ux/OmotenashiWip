using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using Lexus.Omotenashi.L0Biz;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    /// <summary>
    /// 来店予定取得API
    /// </summary>
    public class GetReservationListService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetReservationListService
    {
        /// <summary>
        /// 店舗コードの項目長定義
        /// </summary>
        const int tenpoItemLength = 3;

        /// <summary>
        /// 車種区分項目長定義
        /// </summary>
        const int syasyuItemLength = 3;

        /// <summary>
        /// ステータスコード：来店予定
        /// </summary>
        private const string STATUS_RAITENYOTEI = "01";

        /// <summary>
        /// 入出庫区分：入庫：引取納車
        /// </summary>
        private const string NYUSYUKKO_I_HIKITORINOUSYA = "11";

        /// <summary>
        /// 入出庫区分：入庫：引取
        /// </summary>
        private const string NYUSYUKKO_I_HIKITORI = "13";

        /// <summary>
        /// 入出庫区分：入庫：商品車整備
        /// </summary>
        private const string NYUSYUKKO_I_SYOUHINSYASEIBI = "15";

        /// <summary>
        /// 入出庫区分：引渡：引取納車
        /// </summary>
        private const string NYUSYUKKO_O_HIKITORINOUSYA = "21";

        /// <summary>
        /// 入出庫区分：引渡：納車
        /// </summary>
        private const string NYUSYUKKO_O_NOUSYA = "22";

        #region コンストラクタ
        public GetReservationListService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// 来店予定リストより情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiCd">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// </sammary>
        public List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            // kaisyaCd, tenpoCd, yoteiDdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (String.IsNullOrEmpty(yoyakuDt))
            {
                throw new ArgumentException("yoyakuDt");
            }
            // 引数チェック(NULLの場合空白に変換)            
            rikusiMe = rikusiMe ?? string.Empty;
            syasyuKb = syasyuKb ?? string.Empty;
            gyotaiCd = gyotaiCd ?? string.Empty;
            seiriNo = seiriNo ?? string.Empty;

            //CHAR型桁合わせ
            string tenpoCode = tenpoCd.PadRight(tenpoItemLength);
            string rikusiMei = rikusiMe.Trim();
            string syasyuKubun = syasyuKb.PadRight(syasyuItemLength);

            // DBアクセス層の呼び出し
            var reservarionList = this.DbContext.GetReservationList.GetReservationList(kaisyaCd, tenpoCode, yoyakuDt, rikusiMei, syasyuKubun, gyotaiCd, seiriNo);
            List<ReservationModel> list = new List<ReservationModel>();

            //レコード件数分モデルに格納する
            foreach (ReservationDTO dto in reservarionList)
            {
                ReservationModel reservationModel = new ReservationModel(dto);
                list.Add(reservationModel);
            }
            return list;
        }

        /// <sammary>
        /// 来店予定リストより情報を取得する。（来店通知用）
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiCd">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// </sammary>
        public List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, bool kohoFlg = false)
        {
            // kaisyaCd, tenpoCd, yoteiDdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (String.IsNullOrEmpty(yoyakuDt))
            {
                throw new ArgumentException("yoyakuDt");
            }
            // 引数チェック(NULLの場合空白に変換)            
            rikusiMe = rikusiMe ?? string.Empty;
            syasyuKb = syasyuKb ?? string.Empty;
            gyotaiCd = gyotaiCd ?? string.Empty;
            seiriNo = seiriNo ?? string.Empty;

            //CHAR型桁合わせ
            string tenpoCode = tenpoCd.PadRight(tenpoItemLength);
            string rikusiMei = rikusiMe.Trim();
            string syasyuKubun = syasyuKb.PadRight(syasyuItemLength);

            // DBアクセス層の呼び出し
            var reservarionList = this.DbContext.GetReservationList.GetReservationListForUke(kaisyaCd, tenpoCode, yoyakuDt, rikusiMei, syasyuKubun, gyotaiCd, seiriNo, kohoFlg);
            List<ReservationModel> list = new List<ReservationModel>();

            //レコード件数分モデルに格納する
            foreach (ReservationDTO dto in reservarionList)
            {
                ReservationModel reservationModel = new ReservationModel(dto);
                list.Add(reservationModel);
            }
            return list;
        }

        /// <sammary>
        /// 来店予定リストより情報を取得する。（来店通知用）
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiCd">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// </sammary>
        public List<ReservationModel> GetOptionReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string seiriNo)
        {
            // kaisyaCd, tenpoCd, yoteiDdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (String.IsNullOrEmpty(yoyakuDt))
            {
                throw new ArgumentException("yoyakuDt");
            }
            // 引数チェック(NULLの場合空白に変換)            
            seiriNo = seiriNo ?? string.Empty;

            //CHAR型桁合わせ
            string tenpoCode = tenpoCd.PadRight(tenpoItemLength);

            // DBアクセス層の呼び出し
            var reservarionList = this.DbContext.GetReservationList.GetOptionReservationListForUke(kaisyaCd, tenpoCode, yoyakuDt, seiriNo);
            List<ReservationModel> list = new List<ReservationModel>();

            //レコード件数分モデルに格納する
            foreach (ReservationDTO dto in reservarionList)
            {
                ReservationModel reservationModel = new ReservationModel(dto);
                list.Add(reservationModel);
            }
            return list;
        }


        /// <summary>
        /// 来店予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiMe">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        public List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, int mode)
        {
            List<ReservationModel> list = GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, rikusiMe, syasyuKb, gyotaiCd, seiriNo);

            return RemoveList(list, mode);
        }

        /// <summary>
        /// 来店予定リストを取得（来店通知作成時用）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiMe">登録ＮＯ陸支名称</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        public List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo, int mode, bool kohoFlg = false)
        {
            List<ReservationModel> list = GetReservationListForUke(kaisyaCd, tenpoCd, yoyakuDt, rikusiMe, syasyuKb, gyotaiCd, seiriNo, kohoFlg);

            return RemoveList(list, mode);
        }

        /// <summary>
        /// 来店予定リストを取得（来店通知作成時用）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        public List<ReservationModel> GetOptionReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, string seiriNo, int mode)
        {
            List<ReservationModel> list = GetOptionReservationListForUke(kaisyaCd, tenpoCd, yoyakuDt, seiriNo);

            return RemoveList(list, mode);
        }


        /// <sammary>
        /// 来店予定リストより情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// </sammary>
        public List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd)
        {
            // kaisyaCd, tenpoCd, yoteiDdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (String.IsNullOrEmpty(yoyakuDt))
            {
                throw new ArgumentException("yoyakuDt");
            }

            //CHAR型桁合わせ
            string tenpoCode = tenpoCd.PadRight(tenpoItemLength);

            // DBアクセス層の呼び出し
            var reservarionList = this.DbContext.GetReservationList.GetReservationList(kaisyaCd, tenpoCode, yoyakuDt, vclCd, cstmrCd);
            List<ReservationModel> list = new List<ReservationModel>();

            //レコード件数分モデルに格納する
            foreach (ReservationDTO dto in reservarionList)
            {
                ReservationModel reservationModel = new ReservationModel(dto);
                list.Add(reservationModel);
            }
            return list;
        }

        /// <sammary>
        /// 来店予定リストより情報を取得する。(来店受付用）
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// </sammary>
        public List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd)
        {
            // kaisyaCd, tenpoCd, yoteiDdいずれかがNULLあるいは空白の場合、例外処理
            if (String.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("kaisyaCd");
            }
            if (String.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("tenpoCd");
            }
            if (String.IsNullOrEmpty(yoyakuDt))
            {
                throw new ArgumentException("yoyakuDt");
            }

            //CHAR型桁合わせ
            string tenpoCode = tenpoCd.PadRight(tenpoItemLength);

            // DBアクセス層の呼び出し
            var reservarionList = this.DbContext.GetReservationList.GetReservationListForUke(kaisyaCd, tenpoCode, yoyakuDt, vclCd, cstmrCd);
            List<ReservationModel> list = new List<ReservationModel>();

            //レコード件数分モデルに格納する
            foreach (ReservationDTO dto in reservarionList)
            {
                ReservationModel reservationModel = new ReservationModel(dto);
                list.Add(reservationModel);
            }
            return list;
        }

        /// <summary>
        /// 来店予定リストを取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        public List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd, int mode)
        {
            List<ReservationModel> list = GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, vclCd, cstmrCd);

            return RemoveList(list, mode);
        }

        /// <summary>
        /// 来店予定リストを取得(来店通知用）
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        public List<ReservationModel> GetReservationListForUke(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd, int mode)
        {
            List<ReservationModel> list = GetReservationListForUke(kaisyaCd, tenpoCd, yoyakuDt, vclCd, cstmrCd);

            return RemoveList(list, mode);
        }

        /// <summary>
        /// 予定リストから不要な分を削除します
        /// </summary>
        /// <param name="list">予定リスト</param>
        /// <param name="mode">PC：0, Watch：1</param>
        /// <returns>来店予定リスト</returns>
        private List<ReservationModel> RemoveList(List<ReservationModel> list, decimal mode)
        {
            List<ReservationModel> returnList = new List<ReservationModel>(list);
            foreach (ReservationModel model in list)
            {
                // 来店予定以外を削除
                if (model.CdStatus != STATUS_RAITENYOTEI)
                {
                    returnList.Remove(model);
                    continue;
                }
                // Watchの削除処理
                if (mode == 1)
                {
                    if (model.CdNyushukko == NYUSYUKKO_I_HIKITORINOUSYA ||
                        model.CdNyushukko == NYUSYUKKO_I_HIKITORI)
                    {
                        returnList.Remove(model);
                        continue;
                    }
                }
                // 共通の削除処理
                if (model.CdNyushukko == NYUSYUKKO_I_SYOUHINSYASEIBI ||
                    model.CdNyushukko == NYUSYUKKO_O_HIKITORINOUSYA ||
                    model.CdNyushukko == NYUSYUKKO_O_NOUSYA)
                {
                    returnList.Remove(model);
                    continue;
                }
            }
            return returnList;
        }

        /// <summary>
        /// 予定リストを取得(店内管理用)
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="vclCd">車両ID</param>
        /// <param name="cstmrCd">顧客ID</param>
        /// <returns>予定リスト(店内管理用)</returns>
        public List<ReservationModel> GetReservationListForInsideManagement(string kaisyaCd, string tenpoCd, string yoyakuDt, decimal vclCd, decimal cstmrCd)
        {
            List<ReservationModel> list = GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, vclCd, cstmrCd);
            List<ReservationModel> returnList = new List<ReservationModel>();
            List<ReservationModel> rearList = new List<ReservationModel>();
            foreach (ReservationModel model in list)
            {
                // 不要な入出庫区分の予定を省く
                if (model.CdNyushukko == NYUSYUKKO_I_HIKITORINOUSYA ||
                    model.CdNyushukko == NYUSYUKKO_I_HIKITORI ||
                    model.CdNyushukko == NYUSYUKKO_I_SYOUHINSYASEIBI ||
                    model.CdNyushukko == NYUSYUKKO_O_HIKITORINOUSYA ||
                    model.CdNyushukko == NYUSYUKKO_O_NOUSYA)
                {
                    continue;
                }
                // 来店予定とそれ以外を分ける
                if (model.CdStatus == STATUS_RAITENYOTEI)
                {
                    returnList.Add(model);
                    continue;
                }
                else
                {
                    rearList.Add(model);
                    continue;
                }
            }
            returnList.AddRange(rearList);
            return returnList;
        }

        /// <summary>
        /// 引数で取得した項目で来店予定リストDBを検索し、抽出した来店予定リスト及び件数を返す。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">抽出したい年月日（YYYYMMDD）</param>
        /// <param name="rikusiMe">陸支名称</param>
        /// <param name="syasyuKb">登録NO車種区分</param>
        /// <param name="gyotaiCd">登録NO業態コード</param>
        /// <param name="seiriNo">登録NO整理番号</param>
        /// <returns>抽出した来店予定リスト</returns>
        public List<ReservationModel> GetReservationListDaisya(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            // 入力チェック用のディクショナリ
            // キー: パラメータ名
            // 値  : パラメータ値
            Dictionary<string, string> inputDic = new Dictionary<string, string>()
            {
                { "kaisyaCd", kaisyaCd },
                { "tenpoCd", tenpoCd },
                { "yoyakuDt", yoyakuDt },
                { "rikusiMe", rikusiMe },
                { "syasyuKb", syasyuKb },
                { "gyotaiCd", gyotaiCd },
                { "seiriNo", seiriNo },
            };

            foreach (string name in inputDic.Keys)
            {
                if (string.IsNullOrEmpty(inputDic[name]))
                {
                    throw new ArgumentException(name);
                }
            }

            // DBアクセス層の呼び出し
            var reservarionList = this.DbContext.GetReservationList.GetReservationListDaisya(kaisyaCd, tenpoCd, yoyakuDt, rikusiMe, syasyuKb, gyotaiCd, seiriNo);
            List<ReservationModel> list = new List<ReservationModel>();

            //レコード件数分モデルに格納する
            foreach (ReservationDTO dto in reservarionList)
            {
                ReservationModel reservationModel = new ReservationModel(dto);
                list.Add(reservationModel);
            }
            return list;
        }
        #endregion
    }
}