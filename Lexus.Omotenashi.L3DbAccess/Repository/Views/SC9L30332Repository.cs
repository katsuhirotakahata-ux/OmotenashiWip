using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30332Repository _SC9L30332 = null;
        public ISC9L30332Repository SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = new SC9L30332Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(統合管理タブ)
    /// </summary>
    public class SC9L30332Repository : L3BaseRepository, ISC9L30332Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region Initial
        /// <summary>
        /// レイアウト設定を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="LayoutId"></param>
        /// <returns></returns>
        public List<LAYOUT_DTO> GetLayout(string cdKaisya, string cdTenpo, string LayoutId)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア設定画面取得(SC9L30332-GetLayout) 
                SELECT NO_TFSETING AS SETNO
                     , CD_TFLOOR   AS CD_TFLOOR
                  FROM TVWL317M L317M
                 WHERE CD_KAISYA  = :CD_KAISYA
                   AND CD_TENPO   = :CD_TENPO
                   AND CD_VLAYOUT = :CD_VLAYOUT
              ORDER BY 
                       NO_TFSETING ASC";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":CD_VLAYOUT", LayoutId);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<LAYOUT_DTO> list = new List<LAYOUT_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// フロア情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<TFLOOR_DTO> GetTFloorInfo(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア情報取得(SC9L30332-GetLayout) 
                SELECT CD_TFLOOR  AS CD_TFLOOR 
                     , KB_TFLOOR  AS KB_TFLOOR 
                     , MJ_TFLOORP AS MJ_TFLOORP 
                     , KB_MGRTFLR AS KB_MGRTFLR 
                     , CD_TAREA   AS CD_TAREA 
                  FROM TVWL316M L316M
                 WHERE CD_KAISYA = :CD_KAISYA
                   AND CD_TENPO  = :CD_TENPO
              ORDER BY CD_TFLOOR";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<TFLOOR_DTO> list = new List<TFLOOR_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// エリア情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<TAREA_DTO> GetTAreaInfo(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア情報取得(SC9L30332-GetLayout) 
                  SELECT CD_TFLOOR AS CD_TFLOOR
                       , CD_TAREA  AS CD_TAREA
                    FROM TVWL301M L301M
                   WHERE CD_KAISYA = :CD_KAISYA 
                     AND CD_TENPO  = :CD_TENPO
                   ORDER BY CD_TAREA";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<TAREA_DTO> list = new List<TAREA_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
        #endregion

        #region "SC処理"
        /// <summary>
        /// スタッフ情報取得
        /// </summary>
        /// <returns></returns>
        public IEnumerable<STAFF_DTO> GetStaffData(string kaisyaCd, string tenpoCd, string scCode)
        {
            DateTime today = DateTime.Now.Date;

            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                    SELECT
                      L224V.CD_KAISYA,
                      L224V.CD_TENPO,
                      L224V.CD_SYAIN,
                      L224V.KJ_SYAINMEI,
                      T2.DT_SCHEDULE,
                      T2.DT_SCHESTAT,
                      T2.DT_SCHEEND,
                      T2.KB_SCHEDULE,
                      T2.MJ_SCHEDULE
                    FROM
                      TVWL224V L224V
                    LEFT JOIN
                      (SELECT
                        TVWL224V.CD_KAISYA,
                        TVWL224V.CD_TENPO,
                        TVWL224V.CD_SYAIN,
                        TVWL224V.KJ_SYAINMEI,
                        L311T.DT_SCHEDULE,
                        L311T.DT_SCHESTAT,
                        L311T.DT_SCHEEND,
                        L311T.KB_SCHEDULE,
                        L311T.MJ_SCHEDULE,
                        T1.MAX_SEQ_NO
                      FROM
                        TVWL224V
                      LEFT JOIN
                        TVWL311T L311T
                      ON
                        TVWL224V.CD_SYAIN  = L311T.CD_SYAIN
                      LEFT JOIN
                        (SELECT
                           TVWL311T.CD_SYAIN,
                           MAX(TVWL311T.NO_SEQ) as MAX_SEQ_NO
                         FROM
                           TVWL311T
                         WHERE
                               TVWL311T.CD_KAISYA                = :kaisyaCd
                           AND TVWL311T.CD_TENPO                 = :tenpoCd
                           AND TRUNC(TVWL311T.DT_SCHEDULE, 'DD') >= TRUNC(:today, 'DD')
                           AND TRUNC(TVWL311T.DT_SCHEDULE, 'DD') < TRUNC(:today +1, 'DD')
                         GROUP BY
                           TVWL311T.CD_SYAIN) T1
                      ON
                        TVWL224V.CD_SYAIN = T1.CD_SYAIN
                      WHERE
                            TVWL224V.CD_KAISYA             = :kaisyaCd
                        AND TVWL224V.CD_TENPO              = :tenpoCd
                        AND TVWL224V.CD_YAKUSYOKU          = :scCode
                        AND L311T.NO_SEQ                   = T1.MAX_SEQ_NO
                        AND TRUNC(L311T.DT_SCHEDULE, 'DD') >= TRUNC(:today, 'DD')
                        AND TRUNC(L311T.DT_SCHEDULE, 'DD') < TRUNC(:today +1, 'DD')) T2
                    ON
                      L224V.CD_SYAIN  = T2.CD_SYAIN
                    WHERE
                          L224V.CD_KAISYA    = :kaisyaCd
                      AND L224V.CD_TENPO     = :tenpoCd
                      AND L224V.CD_YAKUSYOKU = :scCode";

                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":today", today);
                cmd.Add(":scCode", scCode);

                Fill(dt, cmd);
                var dto = new List<STAFF_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(dto, dt);

                return dto;
            }
        }

        /// <summary>
        /// 応対しているお客様の件数を取得する
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="syainCd"></param>
        /// <returns></returns>
        public int CntOutaiVisitor(string kaisyaCd, string tenpoCd, string syainCd)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- SC9L30332 応対中客数をカウント
                      SELECT
                        COUNT(1) as CNT
                      FROM
                        TVWL310T L310T
                      LEFT JOIN
                        TVWL240V L240V
                      ON
                        L310T.CD_RTT = L240V.CD_RTT
                      WHERE
                            L310T.CD_KAISYA  = :kaisyaCd
                        AND L310T.CD_TENPO   = :tenpoCd
                        AND L310T.DD_TAITEN  IS NULL
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.DT_SAKUSEI <  TO_DATE(TO_CHAR(SYSDATE +1,'YYYY-MM-DD'), 'YYYY-MM-DD')
                        AND L310T.KB_DELETE  = :notDel
                        AND L240V.CD_OUTAISC = :syainCd";

                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":syainCd", syainCd);
                cmd.Add(":notDel", L3Constant.DB.KB_DELETE.NO_DELETE);

                Fill(dt, cmd);
                if (dt.Rows.Count > 0)
                    return Decimal.ToInt32((decimal)dt.Rows[0][0]);
                else
                    return 0;
            }
        }

        /// <summary>
        /// 来店に紐づけられた応対社員コードを取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="rttId"></param>
        /// <returns></returns>
        public string GetOutaiSyainCode(string kaisyaCd, string tenpoCd, decimal rttId)
        {
            using (DbCommand cmd = Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- SC9L30332 応対SCの社員コードを取得
                      SELECT
                        L240V.CD_OUTAISC
                      FROM
                        TVWL240V L240V
                      WHERE
                            L240V.CD_KAISYA = :kaisyaCd
                        AND L240V.CD_TENPO  = :tenpoCd
                        AND L240V.CD_RTT    = :rttId";

                cmd.Add(":kaisyaCd", kaisyaCd);
                cmd.Add(":tenpoCd", tenpoCd);
                cmd.Add(":rttId", rttId);
                Fill(dt, cmd);

                string ret = null;
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][0] != DBNull.Value)
                    {
                        return (string)dt.Rows[0][0];
                    }
                }
                return ret;
            }
        }
        #endregion

    }
}
