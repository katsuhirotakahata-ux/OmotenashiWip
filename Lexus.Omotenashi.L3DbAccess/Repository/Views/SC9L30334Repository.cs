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
                    L310T.CD_RTT,       -- 来店通知ID
                    L310T.NO_RCHIP,     -- チップNO
                    L310T.CD_CSTMR,     -- 顧客ID
                    L240V.DT_UKETSIKE,  -- 受付日時
                    L240V.KB_ONAJI,     -- お名前（同じフラグ）
                    L240V.KN_OKYAKUSE,  -- お名前（お客様姓)
                    L240V.KN_OKYAKUME,  -- お名前（お客様名)
                    L240V.KJ_OKYAKUM,   -- お名前（お客様名漢字)
                    L240V.KN_SIYOSEI,   -- お名前（使用者姓)
                    L240V.KN_SIYOMEI,   -- お名前（使用者名)
                    L240V.KJ_SIYOM,     -- お名前（使用者名漢字)
                    L240V.FG_NEW,       -- お名前（新規フラグ）
                    L240V.KJ_TANSCMEI,  -- 担当SC名
                    L240V.MJ_SYASYU,    -- 車名
                    L240V.MJ_COLOR,     -- カラー名称
                    L240V.KJ_RIKUSIM,   -- 登録NO（陸支名称）
                    L240V.KB_NOSYASYU,  -- 登録NO（車種区分）
                    L240V.CD_NOGYOTAI,  -- 登録NO（業態コード）
                    L240V.NO_NOSEIRI,   -- 登録NO（整理番号）
                    L240V.MJ_UMOKUTEKI, -- 受付時来店目的名称
                    L310T.DD_TAITEN     -- 退店時間
                  FROM
                    TVWL310T L310T
                  LEFT JOIN TVWL240V L240V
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
                      L225T.KJ_OKYAKUM,
                      L225T.KN_SIYOSEI,
                      L225T.KN_SIYOMEI,
                      L225T.KJ_SIYOM,     -- お名前（使用者名漢字)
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
