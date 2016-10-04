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
        public List<ReservationModel> GetReservationList(string kaisyaCd, string tenpoCd, string yoyakuDt, string rikusiMe, string syasyuKb, string gyotaiCd, string seiriNo)
        {

            // kaisyaCd, tenpoCd, yoteiDdいずれかがNULLあるいは空白の場合、カラの情報を返す
            if (String.IsNullOrEmpty(kaisyaCd) || String.IsNullOrEmpty(tenpoCd) || String.IsNullOrEmpty(yoyakuDt))
            {
                return null;
            }

            // 引数チェック(NULLの場合空白に変換)            
            rikusiMe = rikusiMe ?? "";
            syasyuKb = syasyuKb ?? "";
            gyotaiCd = gyotaiCd ?? "";
            seiriNo = seiriNo ?? "";
            string rikusiMei = rikusiMe.Trim();

            // DBアクセス層の呼び出し
            var reservarionList = this.DbContext.GetReservationList.GetReservationList(kaisyaCd, tenpoCd, yoyakuDt, rikusiMei, syasyuKb, gyotaiCd, seiriNo);

            List<ReservationModel> list = new List<ReservationModel>();

            if (reservarionList != null)
            {
                //レコード件数分モデルに格納する
                foreach (ReservationDTO dto in reservarionList)
                {
                    ReservationModel reservationModel = new ReservationModel
                    {
                        CdKaisya = dto.CdKaisya,
                        CdTenpo = dto.CdTenpo,
                        CdOkyaku = dto.CdOkyaku,
                        DtYoyaku = dto.DtYoyaku,
                        TmYotei = dto.TmYotei,
                        KnOkyakuse = dto.KnOkyakuse,
                        KnOkyakume = dto.KnOkyakume,
                        KjOkyakum1 = dto.KjOkyakum1,
                        KjOkyakum2 = dto.KjOkyakum2,
                        KjNorikusime = dto.KjNorikusime,
                        KbNosyasyu = dto.KbNosyasyu,
                        CdNogyotai = dto.CdNogyotai,
                        NoNoseiri = dto.NoNoseiri,
                        MjSyamei = dto.MjSyamei,
                        KjColor = dto.KjColor,
                        CdColor = dto.CdColor,
                        CdMokuteki = dto.CdMokuteki,
                        KjMokuteki = dto.KjMokuteki,
                        KjKatsudo = dto.KjKatsudo,
                        MjDaisyame = dto.MjDaisyame,
                        KjBunrui = dto.KjBunrui,
                        KjTanto = dto.KjTanto,
                        KjMeka = dto.KjMeka,
                        KbRoyal = dto.KbRoyal,
                        KbFreechk = dto.KbFreechk,
                        DdSyknmanr = dto.DdSyknmanr,
                        DdSyodotor = dto.DdSyodotor,
                        NuSokoukm = dto.NuSokoukm,
                        MjZyuyomem = dto.MjZyuyomem,
                        MjSmbmem = dto.MjSmbmem
                    };

                    list.Add(reservationModel);
                }
            }
            else
            {
                return null;
            }
            return list;
        }
        #endregion
    }
}
