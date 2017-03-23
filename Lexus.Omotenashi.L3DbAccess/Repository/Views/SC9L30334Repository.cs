using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;
using Lexus.Omotenashi.Common.Constant;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30334Repository _SC9L30334 = null;
        public ISC9L30334Repository SC9L30334
        {
            get { return _SC9L30334 ?? (_SC9L30334 = new SC9L30334Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(退店客リストタブ)
    /// </summary>
    public class SC9L30334Repository : L3BaseRepository, ISC9L30334Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30334Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion


        #region メソッド

        /// <summary>
        /// 退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetAllClosedCustomer(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
#if false
                cmd.CommandText =
                    @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,
                    L310T.NO_RCHIP,
                    L310T.KB_RCHIP,
                    L310T.CD_CSTMR,
                    L310T.CD_TABLENO,
                    L310T.DD_TAITEN,
                    L240V.DT_UKETSIKE,
                    L240V.MJ_COLOR,
                    L240V.KB_ONAJI,
                    L240V.KN_OKYAKUSE,
                    L240V.KN_OKYAKUME,
                    L240V.KN_SIYOSEI,
                    L240V.KN_SIYOMEI,
                    L240V.FG_NEW,
                    L240V.DT_UKETSIKE,
                    L240V.DD_UMODORI,
                    L240V.TM_UMODORI,
                    L240V.MJ_SYASYU,
                    L240V.KJ_RIKUSIM,
                    L240V.KB_NOSYASYU,
                    L240V.CD_NOGYOTAI,
                    L240V.NO_NOSEIRI,
                    L240V.CD_UKEST AS UKETUKE_ST,         -- 受付ステータス
                    L240V.MJ_RTMOKUTEKI,
                    L240V.CD_UMOKUTEKI,
                    L240V.MJ_UMOKUTEKI,
                    L240V.KJ_TANSCMEI,
                    L240V.FG_TOKUBETU,
                    L240V.FG_RYUUI,
                    L240V.CD_TODOID,
                    L240V.FG_TANJYOBI,
                    L101T.DD_HKYOTEI,
                    L101T.TM_HKYOTEI,
                    L306T.CD_STTSWORK
                  FROM
                    TVWL310T L310T
                  LEFT JOIN TVW240V L240V
                         ON L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                  LEFT JOIN TVWL101T L101T
                         ON L101T.CD_YOYAKU = L240V.CD_YOYAKU
                  LEFT JOIN TVWL306T L306T
                         ON L306T.CD_KAISYA = L310T.CD_KAISYA
                        AND L306T.CD_VCL    = L240V.CD_VCL
                  WHERE
                        L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                  ORDER BY L310T.DD_TAITEN DESC";
#endif
                cmd.CommandText =
                    @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,
                    L310T.NO_RCHIP,
                    L310T.KB_RCHIP,
                    L310T.CD_CSTMR,
                    L310T.CD_TABLENO,
                    L310T.DD_TAITEN,
                    L225T.DT_UKETSIKE,
                    L225T.MJ_COLOR,
                    L225T.KB_ONAJI,
                    L225T.KN_OKYAKUSE,
                    L225T.KN_OKYAKUME,
                    L225T.KN_SIYOSEI,
                    L225T.KN_SIYOMEI,
                    L225T.FG_NEW,
                    L225T.DT_UKETSIKE,
                    L225T.DD_UMODORI,
                    L225T.TM_UMODORI,
                    L225T.MJ_SYASYU,
                    L225T.KJ_RIKUSIM,
                    L225T.KB_NOSYASYU,
                    L225T.CD_NOGYOTAI,
                    L225T.NO_NOSEIRI,
                    L225T.CD_UKEST AS UKETUKE_ST,         -- 受付ステータス
                    L225T.MJ_RTMOKUTEKI,
                    L225T.CD_UMOKUTEKI,
                    L225T.MJ_UMOKUTEKI,
                    L225T.KJ_TANSCMEI,
                    L225T.FG_TOKUBETU,
                    L225T.FG_RYUUI,
                    L225T.CD_TODOID,
                    L225T.FG_TANJYOBI,
                    L101T.DD_HKYOTEI,
                    L101T.TM_HKYOTEI,
                    L306T.CD_STTSWORK
                  FROM
                    TVWL310T L310T
                  LEFT JOIN TVWL225T L225T
                         ON L310T.CD_KAISYA = L225T.CD_KAISYA
                        AND L310T.CD_TENPO  = L225T.CD_TENPO
                        AND L310T.CD_RTT    = L225T.CD_RTT
                  LEFT JOIN TVWL101T L101T
                         ON L101T.CD_YOYAKU = L225T.CD_YOYAKU
                  LEFT JOIN TVWL306T L306T
                         ON L306T.CD_KAISYA = L310T.CD_KAISYA
                        AND L306T.CD_VCL    = L225T.CD_VCL
                  WHERE
                        L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                  ORDER BY L310T.DD_TAITEN DESC";

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);

                this.Fill(dt, cmd);

                var list = new List<SC9L30334_Visitor_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30334_Visitor_DTO>(list, dt);

                return list;
            }
        }

        #endregion
    }
}
