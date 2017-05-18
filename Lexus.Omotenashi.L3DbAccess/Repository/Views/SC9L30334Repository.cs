using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30334;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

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
                cmd.CommandText =
                  @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,                       -- 来店通知ID
                    L310T.NO_RCHIP,                     -- チップNO
                    L310T.CD_CSTMR,                     -- 顧客ID
                    L240V.DT_UKETSIKE,                  -- 受付日時
                    L240V.KJ_SIYOM,                     -- お名前（使用者名漢字)
                    L240V.KJ_TANSCMEI,                  -- 担当SC名
                    TRIM(L240V.MJ_SYASYU) MJ_SYASYU,    -- 車種
                    L240V.MJ_COLOR,                     -- カラー名称
                    L240V.KJ_RIKUSIM,                   -- 登録NO（陸支名称）
                    L240V.KB_NOSYASYU,                  -- 登録NO（車種区分）
                    L240V.CD_NOGYOTAI,                  -- 登録NO（業態コード）
                    L240V.NO_NOSEIRI,                   -- 登録NO（整理番号）
                    L240V.MJ_UMOKUTEKI,                 -- 受付時来店目的名称
                    L240V.CD_UMOKUTEKI,                 -- 来店目的コード            
                    L310T.DD_TAITEN                     -- 退店時間
                  FROM
                    TVWL310T L310T
                  INNER JOIN TVWL240V L240V
                         ON L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                  WHERE
                        L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                  ORDER BY L310T.DD_TAITEN DESC, L240V.DT_UKETSIKE DESC, L310T.CD_RTT DESC";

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

        /// <summary>
        /// 検索退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="target"></param>
        /// <param name="word"></param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetSearchClosedCustomer(string kaisyaCd, string tenpoCd, int target, string word)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                string condition = "";

                switch (target)
                {
                    case 1:
                        //名前検索の場合
                        condition = "   AND L240V.KJ_SIYOM   LIKE :WORD                         ";
                        break;
                    case 2:
                        //車番検索の場合
                        condition = "   AND L240V.NO_NOSEIRI    LIKE :WORD                         ";
                        break;
                    default:
                        break;
                }

                cmd.CommandText =
                  @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,                       -- 来店通知ID
                    L310T.NO_RCHIP,                     -- チップNO
                    L310T.CD_CSTMR,                     -- 顧客ID
                    L240V.DT_UKETSIKE,                  -- 受付日時
                    L240V.KJ_SIYOM,                     -- お名前（使用者名漢字)
                    L240V.KJ_TANSCMEI,                  -- 担当SC名
                    TRIM(L240V.MJ_SYASYU) MJ_SYASYU,    -- 車種
                    L240V.MJ_COLOR,                     -- カラー名称
                    L240V.KJ_RIKUSIM,                   -- 登録NO（陸支名称）
                    L240V.KB_NOSYASYU,                  -- 登録NO（車種区分）
                    L240V.CD_NOGYOTAI,                  -- 登録NO（業態コード）
                    L240V.NO_NOSEIRI,                   -- 登録NO（整理番号）
                    L240V.MJ_UMOKUTEKI,                 -- 受付時来店目的名称
                    L240V.CD_UMOKUTEKI,                 -- 来店目的コード            
                    L310T.DD_TAITEN                     -- 退店時間
                  FROM
                    TVWL310T L310T
                  INNER JOIN TVWL240V L240V
                         ON L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                  WHERE
                        L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                    " + condition + @"
                  ORDER BY L310T.DD_TAITEN DESC, L240V.DT_UKETSIKE DESC, L310T.CD_RTT DESC";

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":WORD", word);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);

                this.Fill(dt, cmd);

                var list = new List<SC9L30334_Visitor_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30334_Visitor_DTO>(list, dt);

                return list;
            }
        }

        /// <summary>
        /// 退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetSortClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                string orderStr = "";

                switch (sortTarget)
                {
                    case "visit":
                        orderStr = "ORDER BY L240V.DT_UKETSIKE " + order + ", L310T.DD_TAITEN " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "leave":
                        orderStr = "ORDER BY L310T.DD_TAITEN " + order + ", L240V.DT_UKETSIKE " + order + ", L310T.CD_RTT " + order;
                        break;
                    default:
                        break;
                }



                cmd.CommandText =
                  @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,                       -- 来店通知ID
                    L310T.NO_RCHIP,                     -- チップNO
                    L310T.CD_CSTMR,                     -- 顧客ID
                    L240V.DT_UKETSIKE,                  -- 受付日時
                    L240V.KJ_SIYOM,                     -- お名前（使用者名漢字)
                    L240V.KJ_TANSCMEI,                  -- 担当SC名
                    TRIM(L240V.MJ_SYASYU) MJ_SYASYU,    -- 車種
                    L240V.MJ_COLOR,                     -- カラー名称
                    L240V.KJ_RIKUSIM,                   -- 登録NO（陸支名称）
                    L240V.KB_NOSYASYU,                  -- 登録NO（車種区分）
                    L240V.CD_NOGYOTAI,                  -- 登録NO（業態コード）
                    L240V.NO_NOSEIRI,                   -- 登録NO（整理番号）
                    L240V.MJ_UMOKUTEKI,                 -- 受付時来店目的名称
                    L240V.CD_UMOKUTEKI,                 -- 来店目的コード            
                    L310T.DD_TAITEN                     -- 退店時間
                  FROM
                    TVWL310T L310T
                  INNER JOIN TVWL240V L240V
                         ON L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                  WHERE
                        L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                  " + orderStr;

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

        /// <summary>
        /// 退店客リスト情報の取得(検索状態)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetSortClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int searchTarget, string word)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                //並び順設定
                string orderStr = "";
                switch (sortTarget)
                {
                    case "visit":
                        orderStr = "ORDER BY L240V.DT_UKETSIKE " + order + ", L310T.DD_TAITEN " + order + ", L310T.CD_RTT " + order;
                        break;
                    case "leave":
                        orderStr = "ORDER BY L310T.DD_TAITEN " + order + ", L240V.DT_UKETSIKE " + order + ", L310T.CD_RTT " + order;
                        break;
                    default:
                        break;
                }

                //検索設定
                string condition = "";
                switch (searchTarget)
                {
                    case 1:
                        //名前検索の場合
                        condition = "   AND L240V.KJ_SIYOM    LIKE :WORD                         ";
                        break;
                    case 2:
                        //車番検索の場合
                        condition = "   AND L240V.NO_NOSEIRI    LIKE :WORD                         ";
                        break;
                    default:
                        break;
                }

                cmd.CommandText =
                  @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,                       -- 来店通知ID
                    L310T.NO_RCHIP,                     -- チップNO
                    L310T.CD_CSTMR,                     -- 顧客ID
                    L240V.DT_UKETSIKE,                  -- 受付日時
                    L240V.KJ_SIYOM,                     -- お名前（使用者名漢字)
                    L240V.KJ_TANSCMEI,                  -- 担当SC名
                    TRIM(L240V.MJ_SYASYU) MJ_SYASYU,    -- 車種
                    L240V.MJ_COLOR,                     -- カラー名称
                    L240V.KJ_RIKUSIM,                   -- 登録NO（陸支名称）
                    L240V.KB_NOSYASYU,                  -- 登録NO（車種区分）
                    L240V.CD_NOGYOTAI,                  -- 登録NO（業態コード）
                    L240V.NO_NOSEIRI,                   -- 登録NO（整理番号）
                    L240V.MJ_UMOKUTEKI,                 -- 受付時来店目的名称
                    L240V.CD_UMOKUTEKI,                 -- 来店目的コード            
                    L310T.DD_TAITEN                     -- 退店時間
                  FROM
                    TVWL310T L310T
                  INNER JOIN TVWL240V L240V
                         ON L310T.CD_KAISYA = L240V.CD_KAISYA
                        AND L310T.CD_TENPO  = L240V.CD_TENPO
                        AND L310T.CD_RTT    = L240V.CD_RTT
                  WHERE
                        L310T.CD_KAISYA = :CD_KAISYA
                    AND L310T.CD_TENPO  = :CD_TENPO
                    AND L310T.KB_DELETE = :KB_DELETE
                    AND L310T.KB_RCHIP  = :KB_PARENT_CHIP
                    AND L310T.DD_TAITEN >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                    AND L310T.DD_TAITEN <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                  " + condition + @"
                  " + orderStr;

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":WORD", word);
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
