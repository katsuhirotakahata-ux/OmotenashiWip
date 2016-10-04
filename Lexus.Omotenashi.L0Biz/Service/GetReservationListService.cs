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
    public class GetReservationListService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetReservationListService
    {
        #region コンストラクタ
        public GetReservationListService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// 来店予定一覧より情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuDt">予約年月日</param>
        /// <param name="rikusiCd">登録ＮＯ陸支コード</param>
        /// <param name="syasyuKb">登録ＮＯ車種区分</param>
        /// <param name="gyotaiCd">登録ＮＯ業態コード</param>
        /// <param name="seiriNo">登録ＮＯ整理番号</param>
        /// </sammary>
        public  List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiCd, string syasyuKb, string gyotaiCd, string seiriNo)
        {
            List<ReservationModel> list = new List<ReservationModel>();

            return list;
        }
        #endregion
    }
}
