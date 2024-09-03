using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;
using System.Text;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private INoticeWorkWarningRepository _NoticeWorkWarning = null;
        public INoticeWorkWarningRepository NoticeWorkWarning
        {
            get { return _NoticeWorkWarning ?? (_NoticeWorkWarning = new NoticeWorkWarningRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class NoticeWorkWarningRepository : L3BaseRepository, INoticeWorkWarningRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public NoticeWorkWarningRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 作業警告通知

        /// <summary>
        /// 警告通知取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<MC9L30340DTO> SelectWarning(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 作業警告通知取得
                     SELECT L240V.CD_KAISYA,
                            L240V.CD_TENPO,
                            L240V.CD_RTT,
                            L310T.CD_CSTMR,
                            L310T.NO_RCHIP,
                            L240V.KN_SIYOSEI,
                            L240V.KN_SIYOMEI,
                            L240V.KJ_SIYOM,
                            L240V.FG_NEW,
                            L240V.MJ_SYASYU,
                            L240V.MJ_COLOR,
                            L240V.NO_NOSEIRI,
                            L240V.MJ_WTANTO,
                            L240V.KJ_MEKA,
                            L240V.CD_STAFF,
                            L240V.CD_STAFFTEN,
                            L240V.CD_UMOKUTEKI,
                            L240V.MJ_UMOKUTEKI,
                            L240V.DD_SGYOED,
                            L240V.TM_SGYOED,
                            L310T.CD_TAREA,
                            L310T.DT_NTEICYA,
                            L310T.FL_TSIJI,
                            L301M.KB_TAREA,
                            L301M.MJ_TANAMEA,
                            L310T.CD_TABLENO,
                            L302M.MJ_TABLENO,
                            L313T.CD_MAINTSTAT,
                            L313T.CD_WASHSTAT,
                            L313T.CD_WIPESTAT,
                            CASE WHEN COMPANION.HISSU_SUM IS NULL OR COMPANION.HISSU_SUM > 0 THEN 1          
                                 ELSE 0 END TEICYA_HUYO,
                            NVL(L307T.KB_YOTEI,    '0') TIEN_HOKOKU,
                            NVL(L307T.FL_WDELAYPH, '0') FL_WDELAYPH,
                            NVL(L307T.KB_KANRYO,   '0') KANRYO_HOKOKU,
                            NVL(L307T.FL_WCOMPPH,  '0') FL_WCOMPPH，
                            NVL(L307T.FL_WCOMPBFRPH, '0') FL_WCOMPBFRPH，
                            L301T.DT_TJISSEKI,
                            L301T.CD_DRINK,
                            L303M.MJ_DNAMEA,
                            L301T.CD_DRINK2,
                            L303M2.MJ_DNAMEA MJ_DNAMEA2,
                            L241V.MJ_SSKAOIMG AS MJ_SKAOIMG,
                            L240V.MJ_RTMEMO   AS MJ_RTMEMO,
                            L240V.CD_UMOKUTEKI_ALL AS CD_UMOKUTEKI_ALL,
                            L240V.FG_TUTIKINSI AS FG_TUTIKINSI,
                            L315V.DT_DISABLED,
                            L310T.FL_NTEICYA,
                            L310T.FL_FTEICYA,
                            L101T.DD_SGYOST,
                            L101T.TM_SGYOST,
                            L101T.CD_NYUSYUKKO,
                            L101T.CD_SMBYOYAKU,
                            L240V.DD_HKYOTEI,
                            L240V.TM_HKYOTEI
                       FROM TVWL310T L310T
                 INNER JOIN TVWL240V L240V   -- 来店通知View
                         ON L240V.CD_RTT     = L310T.CD_RTT
                        AND L240V.CD_KAISYA  = L310T.CD_KAISYA
                        AND L240V.CD_TENPO   = L310T.CD_TENPO
                 INNER JOIN TVWL301T L301T   -- 来店者/同伴者ステータス
                         ON L310T.CD_KAISYA  = L301T.CD_KAISYA
                        AND L310T.CD_TENPO   = L301T.CD_TENPO
                        AND L310T.CD_CSTMR   = L301T.CD_CSTMR
                        AND L301T.DD_RAITEN  = :NOW_DATE
                  LEFT JOIN TVWL303M L303M   -- 呈茶マスタ
                         ON L301T.CD_KAISYA  = L303M.CD_KAISYA
                        AND L301T.CD_TENPO   = L303M.CD_TENPO
                        AND L301T.CD_DRINK   = L303M.CD_DRINK
                  LEFT JOIN TVWL303M L303M2  -- 呈茶マスタ
                         ON L301T.CD_KAISYA  = L303M2.CD_KAISYA
                        AND L301T.CD_TENPO   = L303M2.CD_TENPO
                        AND L301T.CD_DRINK2  = L303M2.CD_DRINK
                  LEFT JOIN TVWL313T L313T   -- 作業実績
                         ON  L240V.CD_KAISYA  = L313T.CD_KAISYA
                        AND L240V.CD_VCL = L313T.CD_VCL
                        AND L240V.CD_TENPO   = L313T.CD_TENPO
                        AND L240V.CD_RTT     = L313T.CD_RTT
                  LEFT JOIN TVWL241V L241V   -- 顔リストView
                         ON L241V.CD_RTT     = L310T.CD_RTT
                        AND L241V.CD_CSTMR   = L310T.CD_CSTMR
                  LEFT JOIN TVWL301M L301M   -- 店内エリアマスタ
                         ON L310T.CD_KAISYA  = L301M.CD_KAISYA
                        AND L310T.CD_TENPO   = L301M.CD_TENPO
                        AND L310T.CD_TAREA   = L301M.CD_TAREA
                  LEFT JOIN TVWL302M L302M   -- 店内テーブルマスタ
                         ON L310T.CD_KAISYA  = L302M.CD_KAISYA      
                        AND L310T.CD_TENPO   = L302M.CD_TENPO       
                        AND L310T.CD_TAREA   = L302M.CD_TAREA       
                        AND L310T.CD_TABLENO = L302M.CD_TABLENO   
                  LEFT JOIN TVWL307T L307T   -- 作業報告実績
                         ON L240V.CD_KAISYA  = L307T.CD_KAISYA
                        AND L240V.CD_TENPO   = L307T.CD_TENPO
                        AND L240V.CD_RTT     = L307T.CD_RTT
                  LEFT JOIN TVWL315V L315V   -- 洗車計画
                         ON L315V.CD_KAISYA   = L313T.CD_KAISYA
                        AND L315V.CD_TENPO    = L313T.CD_TENPO
                        AND L315V.DD_WASHPLAN = L313T.DD_WASHPLAN
                        AND L315V.NO_WASH     = L313T.NO_WASH
                  LEFT JOIN ( SELECT L241V.CD_RTT
                                   , SUM( CASE WHEN L301T.KB_THUYO = '0' THEN 1 --呈茶必要者の総数
                                               ELSE 0 END) AS HISSU_SUM 
                                FROM TVWL241V L241V
                                LEFT JOIN TVWL301T L301T
                                 ON L241V.CD_KAISYA                     = L301T.CD_KAISYA
                                 AND L241V.CD_TENPO                     = L301T.CD_TENPO
                                  AND L241V.CD_CSTMR                     = L301T.CD_CSTMR
                                 AND TO_CHAR(L241V.DT_SAKUSEI, :FORMAT) = DD_RAITEN
                                 AND TO_CHAR(SYSTIMESTAMP,     :FORMAT) = DD_RAITEN
                               GROUP BY L241V.CD_RTT ) COMPANION
                         ON L240V.CD_RTT     = COMPANION.CD_RTT

                  LEFT JOIN TVWL101T L101T   -- 来店予定リスト
                         ON L310T.CD_KAISYA  = L101T.CD_KAISYA
                        AND L310T.CD_TENPO   = L101T.CD_TENPO
                        AND L240V.CD_YOYAKU  = L101T.CD_YOYAKU
                        AND L101T.KB_DELETE  = :NOT_DELETE

                      WHERE L310T.CD_KAISYA  = :CD_KAISYA
                        AND L310T.CD_TENPO   = :CD_TENPO
                        AND L310T.NO_RCHIP   = :PARENT
                        AND L310T.KB_DELETE  = :NOT_DELETE
                        AND L310T.DD_TAITEN  IS NULL
                        AND L310T.DT_SAKUSEI >= TO_DATE(TO_CHAR(SYSDATE,   :FORMAT), :FORMAT)
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":PARENT", L3Constant.DB.KB_RCHIP.PARENT);
                cmd.Add(":NOT_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                cmd.Add(":FORMAT", L3Constant.Format.DD_RAITEN_SQL);
                cmd.Add(":NOW_DATE", DateTime.Now.ToString(L3Constant.Format.DD_RAITEN));

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30340DTO> teicyaWarningList = new List<MC9L30340DTO>();
                CommonUtil.SetDTOListValueFromDataTable(teicyaWarningList, dt);

                return teicyaWarningList;
            }
        }

        /// <summary>
        /// 再呈茶遅延通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public int UpdateNoticedTeicyaFlg(MC9L30340DTO updateData, DateTime now)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 
                        UPDATE TVWL310T
                           SET FL_TSIJI  = :COMP_NOTICE,
                               DT_KOSIN  = :DT_KOSIN, 
                               CD_KSNSYA = :CD_KSNSYA,
                               CD_KSNKINO= :CD_KSNKINO
                         WHERE CD_KAISYA = :CD_KAISYA 
                           AND CD_TENPO  = :CD_TENPO  
                           AND CD_RTT    = :CD_RTT    
                           AND NO_RCHIP  = :NO_RCHIP  
                    ";

                // パラメータ設定
                cmd.Add(":COMP_NOTICE", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_KAISYA", updateData.CdKaisya);
                cmd.Add(":CD_TENPO", updateData.CdTenpo);
                cmd.Add(":CD_RTT", updateData.CdRtt);
                cmd.Add(":NO_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 初回呈茶通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public int UpdateNoticedFirstTeicyaFlg(MC9L30340DTO updateData, DateTime now)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 
                        UPDATE TVWL310T
                           SET FL_TSIJI   = :COMP_NOTICE,
                               KB_TSIJI   = :KB_TSIJI,
                               DT_KOSIN   = :DT_KOSIN, 
                               CD_KSNSYA  = :CD_KSNSYA,
                               CD_KSNKINO = :CD_KSNKINO
                         WHERE CD_KAISYA  = :CD_KAISYA 
                           AND CD_TENPO   = :CD_TENPO  
                           AND CD_RTT     = :CD_RTT    
                           AND NO_RCHIP   = :NO_RCHIP  
                    ";

                // パラメータ設定
                cmd.Add(":COMP_NOTICE", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                cmd.Add(":KB_TSIJI", L3Constant.DB.KB_TSIJI.DOING);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_KAISYA", updateData.CdKaisya);
                cmd.Add(":CD_TENPO", updateData.CdTenpo);
                cmd.Add(":CD_RTT", updateData.CdRtt);
                cmd.Add(":NO_RCHIP", L3Constant.DB.KB_RCHIP.PARENT);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }

        /// <summary>
        /// 作業完了応対登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="noChip">お客様チップNO</param>
        /// <param name="cdOtai">応対区分</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public bool ExistsWorkHoukokuOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd)
        {
            bool ret = false;
            DataTable dt = new DataTable();

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 
                     SELECT COUNT(1) COUNT            
                       FROM TVWL307T                  
                      WHERE CD_KAISYA  = :CD_KAISYA   
                        AND CD_TENPO   = :CD_TENPO    
                        AND CD_RTT     = :CD_RTT      
                    ";

                // パラメータ構築
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_RTT", notifyVisitCd);

                // 実行
                this.Fill(dt, cmd);

                if (0 < (decimal)dt.Rows[0][0])
                {
                    ret = true;
                }
            }
            return ret;
        }

        /// <summary>
        /// 作業応対登録
        /// </summary>
        /// <param name="insertData">送信データ</param>
        /// <param name="kbnInsert">挿入区分 1:作業完了通知 2:作業遅延通知 3:作業完了前通知</param>
        /// <returns></returns>
        public int InsertWorkHoukoku(MC9L30340DTO insertData, string kbnInsert)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" INSERT INTO TVWL307T     ");
                sql.AppendLine(" (                        ");
                sql.AppendLine(" 	CD_KAISYA,            ");
                sql.AppendLine(" 	CD_TENPO,             ");
                sql.AppendLine(" 	CD_RTT,               ");
                sql.AppendLine(" 	KB_YOTEI,             ");
                sql.AppendLine(" 	KB_KANRYO,            ");
                sql.AppendLine(" 	FL_WDELAYPH,          ");
                sql.AppendLine(" 	FL_WCOMPPH,           ");
                sql.AppendLine(" 	FL_WCOMPBFRPH,        ");
                sql.AppendLine(" 	CD_WDELAYSC,          ");
                sql.AppendLine(" 	CD_WCOMPSC,           ");
                sql.AppendLine(" 	CD_WCOMPBFRSC,        ");
                sql.AppendLine(" 	DT_SAKUSEI,           ");
                sql.AppendLine(" 	DT_KOSIN,             ");
                sql.AppendLine(" 	CD_SKSISYA,           ");
                sql.AppendLine(" 	CD_KSNSYA,            ");
                sql.AppendLine(" 	CD_SKSIKINO,          ");
                sql.AppendLine(" 	CD_KSNKINO            ");
                sql.AppendLine(" )                        ");
                sql.AppendLine(" VALUES                   ");
                sql.AppendLine(" (                        ");
                sql.AppendLine(" 	:CD_KAISYA,           ");
                sql.AppendLine(" 	:CD_TENPO,            ");
                sql.AppendLine(" 	:CD_RTT,              ");
                sql.AppendLine(" 	'0',                  ");
                sql.AppendLine(" 	'0',                  ");
                sql.AppendLine(" 	:FL_WDELAYPH,         ");
                sql.AppendLine(" 	:FL_WCOMPPH,          ");
                sql.AppendLine(" 	:FL_WCOMPBFRPH,       ");
                sql.AppendLine(" 	NULL,                 ");
                sql.AppendLine(" 	NULL,                 ");
                sql.AppendLine(" 	NULL,                 ");
                sql.AppendLine(" 	SYSDATE,              ");
                sql.AppendLine(" 	SYSDATE,              ");
                sql.AppendLine(" 	:CD_KSNKINO,          ");
                sql.AppendLine(" 	:CD_KSNSYA,           ");
                sql.AppendLine(" 	:CD_KSNKINO,          ");
                sql.AppendLine(" 	:CD_KSNSYA            ");
                sql.AppendLine(" )                        ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", insertData.CdKaisya);
                command.Add(":CD_TENPO", insertData.CdTenpo);
                command.Add(":CD_RTT", insertData.CdRtt);

                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                if (kbnInsert == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY)
                {
                    command.Add(":FL_WDELAYPH", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                }
                else
                {
                    command.Add(":FL_WDELAYPH", L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE);
                }

                if (kbnInsert == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP)
                {
                    command.Add(":FL_WCOMPPH", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                }
                else
                {
                    command.Add(":FL_WCOMPPH", L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE);
                }

                if (kbnInsert == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMPBFR)
                {
                    command.Add(":FL_WCOMPBFRPH", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                }
                else
                {
                    command.Add(":FL_WCOMPBFRPH", L3Constant.DB.FLG_HOKOKU_NOTICE.NOT_NOTICE);
                }

                ret = this.ExecuteNonQuery(command);

            }
            return ret;
        }

        /// <summary>
        /// 作業状況通知フラグ更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public int UpdateNoticedWorkFlg(MC9L30340DTO updateData, DateTime now, string kbnUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                if (kbnUpdate == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMP) 
                {
                    cmd.CommandText =
                        @"-- 
                        UPDATE TVWL307T
                           SET FL_WCOMPPH  = :COMP_NOTICE, 
                               DT_KOSIN    = :DT_KOSIN, 
                               CD_KSNSYA   = :CD_KSNSYA,
                               CD_KSNKINO  = :CD_KSNKINO
                         WHERE CD_KAISYA   = :CD_KAISYA 
                           AND CD_TENPO    = :CD_TENPO  
                           AND CD_RTT      = :CD_RTT    
                        ";
                }
                else if (kbnUpdate == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_DELAY)
                {
                    cmd.CommandText =
                        @"-- 
                        UPDATE TVWL307T
                           SET FL_WDELAYPH = :COMP_NOTICE, 
                               DT_KOSIN    = :DT_KOSIN, 
                               CD_KSNSYA   = :CD_KSNSYA,
                               CD_KSNKINO  = :CD_KSNKINO
                         WHERE CD_KAISYA   = :CD_KAISYA 
                           AND CD_TENPO    = :CD_TENPO  
                           AND CD_RTT      = :CD_RTT    
                        ";
                }
                else if (kbnUpdate == L3Constant.API_CONST.KB_NOTICE_FLG.WORK_COMPBFR)
                {
                    cmd.CommandText =
                        @"-- 
                        UPDATE TVWL307T
                           SET FL_WCOMPBFRPH = :COMP_NOTICE,
                               DT_KOSIN    = :DT_KOSIN,
                               CD_KSNSYA   = :CD_KSNSYA,
                               CD_KSNKINO  = :CD_KSNKINO
                         WHERE CD_KAISYA   = :CD_KAISYA
                           AND CD_TENPO    = :CD_TENPO
                           AND CD_RTT      = :CD_RTT
                        ";
                }

                // パラメータ設定
                cmd.Add(":COMP_NOTICE", L3Constant.DB.FLG_HOKOKU_NOTICE.COMP_NOTICE);
                cmd.Add(":DT_KOSIN", now);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);
                cmd.Add(":CD_KAISYA", updateData.CdKaisya);
                cmd.Add(":CD_TENPO", updateData.CdTenpo);
                cmd.Add(":CD_RTT", updateData.CdRtt);

                int count = this.ExecuteNonQuery(cmd);
                return count;
            }
        }
        #endregion
    }
}
