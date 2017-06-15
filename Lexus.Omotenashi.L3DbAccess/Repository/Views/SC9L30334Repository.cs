using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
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
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetAllClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order)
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
                    L240V.DT_KENTI,                     -- 来店時間（検知日時）
                    L240V.KJ_OKYAKUM,                   -- お名前（お客様名漢字)
                    L240V.MJ_WTANTO,                    -- 担当SC名
                    L240V.MJ_SYASYU MJ_SYASYU,          -- 車種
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
                    AND L310T.DD_TAITEN >= :DD_TAITEN_DAY

                  " + orderStr;

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":DD_TAITEN_DAY", DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd")));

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
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetSearchClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int searchTarget, string word)
        {
            return ExcuteClosedCustomer(kaisyaCd, tenpoCd, sortTarget, order, searchTarget, word, null, null);
        }

        /// <summary>
        /// 検索退店客リスト情報の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <returns></returns>
        public List<SC9L30334_Visitor_DTO> GetSearchClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int searchTarget, string word, decimal rttId, decimal chipNo)
        {
            return ExcuteClosedCustomer(kaisyaCd, tenpoCd, sortTarget, order, searchTarget, word, rttId, chipNo);
        }
        
        /// <summary>
        /// 検索退店客リスト情報の取得実行
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="sortTarget">並び替え対象(visitingtime: 来店時間, leavingtime: 退店時間)</param>
        /// <param name="order">並び順(ASC, DESC)</param>
        /// <param name="target">検索対象項目(名前、車番)</param>
        /// <param name="word">検索条件</param>
        /// <param name="rttId">来店通知ID</param>
        /// <param name="chipNo">チップ番号</param>
        /// <returns></returns>
        private List<SC9L30334_Visitor_DTO> ExcuteClosedCustomer(string kaisyaCd, string tenpoCd, string sortTarget, string order, int? searchTarget, string word, decimal? rttId, decimal? chipNo)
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
                        condition = "   AND L240V.KJ_OKYAKUM    LIKE :WORD                         ";
                        break;
                    case 2:
                        //車番検索の場合
                        condition = "   AND L240V.NO_NOSEIRI    LIKE :WORD                         ";
                        break;
                    default:
                        break;
                }

                if (rttId != null)
                {
                    //来店通知IDが指定されている場合
                    condition += " AND L240V.CD_RTT = :CD_RTT ";
                }
                if (chipNo != null)
                {
                    //チップ番号が指定されている場合
                    condition += " AND L310T.NO_RCHIP = :NO_RCHIP ";
                }
                

                cmd.CommandText =
                  @"-- 退店客リスト画面(SC9L30334)
                  SELECT
                    L310T.CD_RTT,                       -- 来店通知ID
                    L310T.NO_RCHIP,                     -- チップNO
                    L310T.CD_CSTMR,                     -- 顧客ID
                    L240V.DT_KENTI,                     -- 来店時間（検知日時）
                    L240V.KJ_OKYAKUM,                   -- お名前（お客様名漢字)
                    L240V.MJ_WTANTO,                    -- 担当SC名
                    L240V.MJ_SYASYU MJ_SYASYU,          -- 車種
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
                    AND L310T.DD_TAITEN >= :DD_TAITEN_DAY
                  " + condition + @"
                  " + orderStr;

                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":KB_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":KB_PARENT_CHIP", L3Constant.DB.KB_RCHIP.PARENT);
                if (!string.IsNullOrEmpty(word))
                {
                    //検索条件を持っている場合
                    cmd.Add(":WORD", word);
                }
                if (rttId != null)
                {
                    //来店通知IDを持っている場合
                    cmd.Add(":CD_RTT", rttId);
                }
                if (chipNo != null)
                {
                    //チップ番号を持っている場合
                    cmd.Add(":NO_RCHIP", chipNo);
                }
                cmd.Add(":DD_TAITEN_DAY", DateTime.Parse(DateTime.Now.ToString("yyyy/MM/dd")));

                this.Fill(dt, cmd);

                var list = new List<SC9L30334_Visitor_DTO>();
                CommonUtil.SetDTOListValueFromDataTable<SC9L30334_Visitor_DTO>(list, dt);

                return list;
            }
        }

        #endregion
    }
}
