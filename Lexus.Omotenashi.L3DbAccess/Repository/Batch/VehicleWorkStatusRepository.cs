using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IVehicleWorkStatusRepository _vehicleWorkStatus = null;
        public IVehicleWorkStatusRepository VehicleWorkStatus
        {
            get { return _vehicleWorkStatus ?? (_vehicleWorkStatus = new VehicleWorkStatusRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    /// <summary>
    /// 来店者ステータステーブルリポジトリ
    /// </summary>
    public class VehicleWorkStatusRepository : L3BaseRepository, IVehicleWorkStatusRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VehicleWorkStatusRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 作業状況登録

        /// <summary>
        /// 引渡予定日時変更取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<MC9L30501ChangedHikiwatashiDateDTO> GetChangedHikiwatashi(string kaisyaCd, string tenpoCd, DateTime? DtLastUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        SELECT L306T.CD_RTT,
                               TO_CHAR(TBSA001G.DT_SYUKOYT, 'YYYYMMDD') DD_HIKIWATASHI,
                               TO_CHAR(TBSA001G.DT_SYUKOYT, 'HH24MI') TM_HIKIWATASHI
                          FROM TVWL306T L306T 
                         INNER JOIN TVWL225T L225T
                            ON L306T.CD_KAISYA = L225T.CD_KAISYA
                           AND L306T.CD_TENPO = L225T.CD_TENPO
                           AND L306T.CD_RTT = L225T.CD_RTT
                           AND L306T.CD_KAISYA = :CD_KAISYA
                           AND L306T.CD_TENPO  = :CD_TENPO
                           AND L306T.DT_DELIVERY IS NULL
                           AND L225T.CD_UMOKUTEKI = :SERVICE
                         INNER JOIN TVWL101T L101T
                            ON L225T.CD_YOYAKU = L101T.CD_YOYAKU
                           AND L225T.CD_KAISYA = L101T.CD_KAISYA
                           AND L225T.CD_TENPO = L101T.CD_TENPO
                         INNER JOIN TBSA001G@ai21j TBSA001G
                            ON L101T.CD_SMBYOYAKU = TBSA001G.NO_YOYAKUID
                           AND L101T.CD_KAISYA = TBSA001G.CD_KAISYA
                           AND L101T.CD_TENPO = TBSA001G.CD_TENPO
                           AND TBSA001G.MJ_SAKUJYO = :NOT_DELETE
                         INNER JOIN TBSA005G@ai21j TBSA005G
                            ON TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID
                           AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA
                           AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO
                           AND TBSA005G.MJ_SAKUJYO = :NOT_DELETE
                           AND TBSA005G.DT_KOSIN > TO_DATE(:DT_LASTUPDATE, :FORMAT)
                         WHERE TO_CHAR(TBSA001G.DT_SYUKOYT, 'YYYYMMDD') <> L225T.DD_UMODORI
                            OR TO_CHAR(TBSA001G.DT_SYUKOYT, 'HH24MI') <> L225T.TM_UMODORI
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":DT_LASTUPDATE", DtLastUpdate.ToString());
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);
                

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30501ChangedHikiwatashiDateDTO> changedDateList = new List<MC9L30501ChangedHikiwatashiDateDTO>();
                CommonUtil.SetDTOListValueFromDataTable(changedDateList, dt);

                return changedDateList;
            }
        }

        /// <summary>
        /// 作業完了予定日時変更取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<MC9L30501ChangedWorkEndDateDTO> GetChangedWorkEnd(string kaisyaCd, string tenpoCd, DateTime? DtLastUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        SELECT L306T.CD_RTT,
                               --L225T.DD_SGYOED,
                               --L225T.TM_SGYOED,
                               TO_CHAR(TBSA005G.DT_SIYOED, 'YYYYMMDD') DD_WORK_END,
                               TO_CHAR(TBSA005G.DT_SIYOED, 'HH24MI') TM_WORK_END
                          FROM TVWL306T L306T 
                         INNER JOIN TVWL225T L225T
                            ON L306T.CD_KAISYA = L225T.CD_KAISYA
                           AND L306T.CD_TENPO = L225T.CD_TENPO
                           AND L306T.CD_RTT = L225T.CD_RTT
                           AND L306T.CD_KAISYA = :CD_KAISYA
                           AND L306T.CD_TENPO  = :CD_TENPO
                           AND L306T.DT_DELIVERY IS NULL
                           AND L225T.CD_UMOKUTEKI = :SERVICE
                         INNER JOIN TVWL101T L101T
                            ON L225T.CD_YOYAKU = L101T.CD_YOYAKU
                           AND L225T.CD_KAISYA = L101T.CD_KAISYA
                           AND L225T.CD_TENPO = L101T.CD_TENPO
                         INNER JOIN TBSA001G@ai21j TBSA001G
                            ON L101T.CD_SMBYOYAKU = TBSA001G.NO_YOYAKUID
                           AND L101T.CD_KAISYA = TBSA001G.CD_KAISYA
                           AND L101T.CD_TENPO = TBSA001G.CD_TENPO
                           AND TBSA001G.MJ_SAKUJYO = :NOT_DELETE
                         INNER JOIN TBSA005G@ai21j TBSA005G
                            ON TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID
                           AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA
                           AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO
                           AND TBSA005G.MJ_SAKUJYO = :NOT_DELETE
                           AND TBSA005G.KB_KOUTEI = :LAST_SAGYO
                           AND TBSA005G.DT_KOSIN > TO_DATE(:DT_LASTUPDATE, :FORMAT)
                         WHERE TO_CHAR(TBSA005G.DT_SIYOED, 'YYYYMMDD') <> L225T.DD_SGYOED
                            OR TO_CHAR(TBSA005G.DT_SIYOED, 'HH24MI') <> L225T.TM_SGYOED
                            OR L225T.DD_SGYOED IS NULL
                            OR L225T.DD_SGYOED IS NULL
                            OR TBSA005G.DT_SIYOED IS NULL
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":LAST_SAGYO", L3Constant.DB_SMB.KBN_KOTEI.LAST_SAGYO);
                cmd.Add(":DT_LASTUPDATE", DtLastUpdate.ToString());
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30501ChangedWorkEndDateDTO> changedDateList = new List<MC9L30501ChangedWorkEndDateDTO>();
                CommonUtil.SetDTOListValueFromDataTable(changedDateList, dt);

                return changedDateList;
            }
        }

        /// <summary>
        /// 作業実績取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<MC9L30501WorkStatusDTO> GetWorkStatusList(string kaisyaCd, string tenpoCd, DateTime? DtLastUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                      SELECT L306T.CD_RTT,
                             L306T.CD_VCL,
                             L313T.CD_STTSWORK,
                             TBSA005G.KB_KOUTEI,
                             TBSA005G.CD_JISEKIST,
                             TBSA005G.DT_KOSIN,
                             TO_CHAR(MAX(TBSA010G.DT_SAKUSEI), 'YYYY/MM/DD HH24:MI:SS') DT_CHUDAN
                        FROM TVWL306T L306T 
                       INNER JOIN TVWL225T L225T
                          ON L306T.CD_KAISYA = L225T.CD_KAISYA
                         AND L306T.CD_TENPO = L225T.CD_TENPO
                         AND L306T.CD_RTT = L225T.CD_RTT
                         AND L306T.CD_KAISYA = :CD_KAISYA
                         AND L306T.CD_TENPO  = :CD_TENPO
                         AND L306T.DT_DELIVERY IS NULL
                         AND L225T.CD_UMOKUTEKI = :SERVICE
                       INNER JOIN TVWL101T L101T
                          ON L225T.CD_YOYAKU = L101T.CD_YOYAKU
                         AND L225T.CD_KAISYA = L101T.CD_KAISYA
                         AND L225T.CD_TENPO = L101T.CD_TENPO
                       INNER JOIN TVWL240V L240V
                          ON L306T.CD_RTT = L240V.CD_RTT
                       INNER JOIN TVWL313T L313T
                          ON L240V.CD_RTT = L313T.CD_RTT
                       INNER JOIN TBSA001G@ai21j TBSA001G
                          ON L101T.CD_SMBYOYAKU = TBSA001G.NO_YOYAKUID
                         AND L101T.CD_KAISYA = TBSA001G.CD_KAISYA
                         AND L101T.CD_TENPO = TBSA001G.CD_TENPO
                         AND TBSA001G.MJ_SAKUJYO = :NOT_DELETE
                       INNER JOIN TBSA005G@ai21j TBSA005G
                          ON TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID
                         AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA
                         AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO
                         AND TBSA005G.MJ_SAKUJYO = :NOT_DELETE
                         AND TBSA005G.KB_KOUTEI IN (:NORMAL_SAGYO, :LAST_SAGYO)
                         AND TBSA005G.DT_KOSIN > TO_DATE(:DT_LASTUPDATE, :FORMAT)
                        LEFT JOIN TBSA010G@ai21j TBSA010G
                          ON TBSA005G.CD_KAISYA = TBSA010G.CD_KAISYA
                         AND TBSA005G.CD_TENPO = TBSA010G.CD_TENPO
                         AND TBSA005G.NO_YOYAKUID = TBSA010G.NO_YOYAKUID
                         AND TBSA005G.CD_YOYKMSAI = TBSA010G.CD_YOYKMSAI
                         AND TBSA010G.MJ_SAKUJYO = :NOT_DELETE
                       GROUP BY L306T.CD_RTT, L306T.CD_VCL, L313T.CD_STTSWORK, TBSA005G.KB_KOUTEI, TBSA005G.CD_JISEKIST, TBSA005G.DT_KOSIN
                    ";  

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":NORMAL_SAGYO", L3Constant.DB_SMB.KBN_KOTEI.NORMAL_SAGYO);
                cmd.Add(":LAST_SAGYO", L3Constant.DB_SMB.KBN_KOTEI.LAST_SAGYO);
                cmd.Add(":DT_LASTUPDATE", DtLastUpdate.ToString());
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30501WorkStatusDTO> workStatusList = new List<MC9L30501WorkStatusDTO>();
                CommonUtil.SetDTOListValueFromDataTable(workStatusList, dt);

                return workStatusList;
            }
        }

#if false
        /// <summary>
        /// 作業実績更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <memo >来店通知TBL.予約IDと来店予定リストTBL.予約IDを結合し、来店予定リストTBL.SMB予約ID取得を行う</memo>
        /// <memo >現在、来店通知TBL.予約IDにUniqueKeyの設定が無い為、一意にならない</memo>
        /// <memo >その為、下記の様なSQLにて実行している</memo>
        /// <returns></returns>
        public void UpdeteWorkStatus(string kaisyaCd, string tenpoCd, List<string> updateList)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                    UPDATE TVWL306T TVWL306T_MASTER
                       SET DT_KOSIN   = SYSDATE,
                           CD_STTSWORK = (
                                            SELECT WORK_STATUS
                                              FROM
                                                   (
                                                    SELECT L306T.CD_KAISYA CD_KAISYA,
                                                           L306T.CD_VCL CD_VCL,
                                                           CASE
                                                            WHEN TBSA005G.CD_JISEKIST = '01' THEN '10'
                                                            WHEN TBSA005G.CD_JISEKIST = '02' THEN '10'
                                                            WHEN TBSA005G.CD_JISEKIST = '03' THEN '10'
                                                            WHEN TBSA005G.CD_JISEKIST = '04' THEN '10'
                                                            WHEN TBSA005G.CD_JISEKIST = '05' THEN '10'
                                                            WHEN TBSA005G.CD_JISEKIST = '06'  AND  MAX(TBSA010G.DT_SAKUSEI) IS NULL THEN '10'
                                                            WHEN TBSA005G.CD_JISEKIST = '06'  AND  MAX(TBSA010G.DT_SAKUSEI) IS NOT NULL THEN '11'
                                                            WHEN TBSA005G.CD_JISEKIST = '07' THEN '11'
                                                            WHEN TBSA005G.CD_JISEKIST = '09' THEN '12'
                                                            WHEN TBSA005G.CD_JISEKIST = '10' THEN '12'
                                                            WHEN TBSA005G.CD_JISEKIST = '11' THEN '12'
                                                            WHEN TBSA005G.CD_JISEKIST = '12' THEN '12'
                                                            WHEN TBSA005G.CD_JISEKIST = '13' THEN '12'
                                                            WHEN TBSA005G.CD_JISEKIST = '14' THEN '12'
                                                            ELSE L306T.CD_STTSWORK
                                                           END WORK_STATUS
                                                      FROM TVWL306T L306T
                                                     INNER JOIN TVWL225T L225T
                                                        ON  L306T.CD_KAISYA = L225T.CD_KAISYA
                                                       AND L306T.CD_TENPO = L225T.CD_TENPO
                                                       AND L306T.CD_RTT = L225T.CD_RTT
                                                       AND L306T.CD_KAISYA = :CD_KAISYA
                                                       AND L306T.CD_TENPO = :CD_TENPO
                                                       AND L306T.DT_DELIVERY IS NULL
                                                       AND L306T.CD_RTT = (:UPDATE_TARGET)
                                                       AND L225T.CD_UMOKUTEKI = :SERVICE
                                                     INNER JOIN TVWL101T L101T
                                                        ON  L225T.CD_YOYAKU = L101T.CD_YOYAKU
                                                       AND L225T.CD_KAISYA = L101T.CD_KAISYA
                                                       AND L225T.CD_TENPO = L101T.CD_TENPO
                                                     INNER JOIN TBSA001G@ai21j TBSA001G
                                                        ON  L101T.CD_SMBYOYAKU = TBSA001G.NO_YOYAKUID
                                                       AND L101T.CD_KAISYA = TBSA001G.CD_KAISYA
                                                       AND L101T.CD_TENPO = TBSA001G.CD_TENPO
                                                     INNER JOIN TBSA005G@ai21j TBSA005G
                                                        ON  TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID
                                                       AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA
                                                       AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO
                                                     --AND TBSA005G.DT_KOSIN > TO_DATE('2016/12/25 12:42:29', 'YYYY-MM-DD HH24:MI:SS')
                                                       AND KB_KOUTEI = :SAGYO
                                                      LEFT JOIN TBSA010G@ai21j TBSA010G
                                                        ON TBSA005G.CD_KAISYA = TBSA010G.CD_KAISYA
                                                       AND TBSA005G.CD_TENPO = TBSA010G.CD_TENPO
                                                       AND TBSA005G.NO_YOYAKUID = TBSA010G.NO_YOYAKUID
                                                       AND TBSA005G.CD_YOYKMSAI = TBSA010G.CD_YOYKMSAI
                                                       AND TBSA010G.MJ_SAKUJYO = :NOT_DELETE
                                                     --AND TBSA010G.DT_KOSIN > TO_DATE('2016/12/25 12:42:29', 'YYYY-MM-DD HH24:MI:SS')
                                                     GROUP BY L306T.CD_KAISYA, L306T.CD_VCL, L306T.CD_RTT, L306T.CD_STTSWORK, TBSA005G.CD_JISEKIST
                                                   )
                                             WHERE CD_KAISYA = TVWL306T_MASTER.CD_KAISYA
                                               AND CD_VCL = TVWL306T_MASTER.CD_VCL
                                         )
                        WHERE TVWL306T_MASTER.CD_RTT = (:UPDATE_TARGET)    
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":SAGYO", L3Constant.DB_SMB.KBN_JISSEKI.SAGYO);
                cmd.Add(":UPDATE_TARGET", string.Join(",", updateList.ToArray()));

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                return;
            }
        }
#endif

//        /// <summary>
//        /// 作業実績更新
//        /// </summary>
//        /// <param name="kaisyaCd"></param>
//        /// <param name="tenpoCd"></param>
//        /// <param name="workStatus"></param>
//        /// <returns></returns>
//        public void UpdeteWorkStatus(string kaisyaCd, string tenpoCd, string vclCd, string workStatus)
//        {
//            using (DbCommand cmd = this.Connection.CreateCommand())
//            {
//                cmd.CommandText =
//                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
//                        UPDATE TVWL306T L306T
//                           SET L306T.CD_STTSWORK = :WORK_STATUS,
//                               L306T.DT_KOSIN = SYSDATE,
//                               L306T.CD_KSNSYA = :CD_KSNSYA,
//                               L306T.CD_KSNKINO = :CD_KSNKINO
//                         WHERE CD_KAISYA = :CD_KAISYA
//                           AND CD_VCL = :CD_VCL
//                    ";

//                // パラメータ設定
//                cmd.Add(":CD_KAISYA", kaisyaCd);
//                cmd.Add(":CD_VCL", vclCd);
//                cmd.Add(":WORK_STATUS", workStatus);
//                cmd.Add(":CD_KSNSYA", this.UserId);
//                cmd.Add(":CD_KSNKINO", this.ProgramId);

//                // コマンド実行
//                var dt = new DataTable();
//                this.Fill(dt, cmd);

//                return;
//            }
//        }

        /// <summary>
        /// 作業実績更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="workStatus"></param>
        /// <returns></returns>
        public void UpdeteWorkJiSeki(string kaisyaCd, string tenpoCd, string vclCd, string workJiseki)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        UPDATE 
                        (
                            SELECT 
                                  L313T.CD_KAISYA M_CD_KAISYA,
                                  L313T.CD_VCL M_CD_VCL,
                                  L313T.DT_MAINTST M_DT_MAINTST,
                                  L313T.DT_MAINTED M_DT_MAINTED,
                                  L313T.CD_MAINTSTAT M_CD_MAINTSTAT,
                                   CASE :WORK_JISEKI
                                      WHEN :JISEKI_MAINTENANCE_WAIT     THEN NULL
                                      WHEN :JISEKI_MAINTENANCE_IN       THEN SYSDATE
                                      WHEN :JISEKI_MAINTENANCE_COMPLETE THEN L313T.DT_MAINTST 
                                      END  N_DT_MAINTST,
                                   CASE :WORK_JISEKI 
                                      WHEN :JISEKI_MAINTENANCE_WAIT     THEN NULL
                                      WHEN :JISEKI_MAINTENANCE_IN       THEN NULL
                                      WHEN :JISEKI_MAINTENANCE_COMPLETE THEN SYSDATE
                                      END N_DT_MAINTED ,
                                   CASE :WORK_JISEKI
                                      WHEN :JISEKI_MAINTENANCE_WAIT     THEN :MAINTENANCE_WAIT
                                      WHEN :JISEKI_MAINTENANCE_IN       THEN :MAINTENANCE_WORKING
                                      WHEN :JISEKI_MAINTENANCE_COMPLETE THEN :MAINTENANCE_COMPLETE
                                      END N_CD_MAINTSTAT ,
                                  L313T.CD_STTSWORK M_CD_STTSWORK,
                                  L313T.DT_KOSIN M_DT_KOSIN,
                                  L313T.CD_KSNSYA M_CD_KSNSYA,
                                  L313T.CD_KSNKINO M_CD_KSNKINO

                            FROM TVWL313T L313T
                           INNER JOIN TVWL306T L306T
                              ON L313T.CD_KAISYA = L306T.CD_KAISYA
                             AND L313T.CD_VCL = L306T.CD_VCL
                             AND L313T.NO_WORKACT = L306T.NO_WORKACT
                             AND L313T.CD_KAISYA = :CD_KAISYA
                             AND L313T.CD_VCL = :CD_VCL
                        )
                           SET M_DT_MAINTST = N_DT_MAINTST,
                               M_DT_MAINTED = N_DT_MAINTED,
                               M_CD_MAINTSTAT = N_CD_MAINTSTAT,
                               M_CD_STTSWORK = :WORK_JISEKI,
                               M_DT_KOSIN = SYSDATE,
                               M_CD_KSNSYA = :CD_KSNSYA,
                               M_CD_KSNKINO = :CD_KSNKINO

                          WHERE M_CD_KAISYA = :CD_KAISYA
                            AND M_CD_VCL = :CD_VCL
                       ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":WORK_JISEKI", workJiseki);
                cmd.Add(":CD_KSNSYA", this.UserId);
                cmd.Add(":CD_KSNKINO", this.ProgramId);

                cmd.Add(":JISEKI_MAINTENANCE_WAIT", L3Constant.DB.CD_STTSWORK.MAINTENANCE_WAIT);
                cmd.Add(":JISEKI_MAINTENANCE_IN", L3Constant.DB.CD_STTSWORK.MAINTENANCE_IN);
                cmd.Add(":JISEKI_MAINTENANCE_COMPLETE", L3Constant.DB.CD_STTSWORK.MAINTENANCE_COMPLETE);

                cmd.Add(":MAINTENANCE_WAIT", L3Constant.DB.CD_MNTSTAT.WAIT);
                cmd.Add(":MAINTENANCE_WORKING", L3Constant.DB.CD_MNTSTAT.WORKING);
                cmd.Add(":MAINTENANCE_COMPLETE", L3Constant.DB.CD_MNTSTAT.COMPLETE);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                return;
            }
        }

        /// <summary>
        /// 他シス連携最新更新日時取得（おもてなし）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdSrcSys"></param>
        /// <returns></returns>
        public MC9L30501RenkeiDTO GetLastestUpdate(string kaisyaCd, string tenpoCd, int CdSrcSys)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        SELECT DT_LASTUPDATE
                          FROM TVWL316T 
                         WHERE CD_KAISYA=:CD_KAISYA
                           AND CD_TENPO=:CD_TENPO
                           AND CD_SRCSYS = :CD_SRCSYS
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SRCSYS", CdSrcSys);
                
                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                MC9L30501RenkeiDTO renkeiDTO = new MC9L30501RenkeiDTO();
                CommonUtil.SetDTOValueFromDataTable(renkeiDTO, dt);

                return renkeiDTO;
            }
        }

        /// <summary>
        /// 他シス連携最新更新日時取得（おもてなし）
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdSrcSys"></param>
        /// <returns></returns>
        public void UpdateLastUpdate(string kaisyaCd, string tenpoCd, int CdSrcSys, DateTime? DtLastUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        UPDATE TVWL316T 
                             SET DT_LASTUPDATE = TO_DATE(:DT_LASTUPDATE, :FORMAT),
                                 DT_KOSIN = SYSDATE,
                                 CD_KSNSYA = :CD_KSNSYA,
                                 CD_KSNKINO = :CD_KSNKINO
                         WHERE CD_KAISYA = :CD_KAISYA
                           AND CD_TENPO  = :CD_TENPO
                           AND CD_SRCSYS = :CD_SRCSYS
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_SRCSYS", CdSrcSys);
                cmd.Add(":DT_LASTUPDATE", DtLastUpdate.ToString());
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);
                cmd.Add(":CD_KSNSYA", this.UserId);
                cmd.Add(":CD_KSNKINO", this.ProgramId);


                DtLastUpdate.ToString();

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                return;
            }
        }

        /// <summary>
        /// SMBの最新更新日時を取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="CdSrcSys"></param>
        /// <returns></returns>
        public MC9L30501SMBRenkeiDTO GetLastestUpdateSMB(string kaisyaCd, string tenpoCd, DateTime? DtLastUpdate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        SELECT MAX(TBSA005G.DT_KOSIN) DT_KOSIN
                          FROM TVWL306T L306T 
                         INNER JOIN TVWL225T L225T
                            ON L306T.CD_KAISYA = L225T.CD_KAISYA
                           AND L306T.CD_TENPO = L225T.CD_TENPO
                           AND L306T.CD_RTT = L225T.CD_RTT
                           AND L306T.CD_KAISYA = :CD_KAISYA
                           AND L306T.CD_TENPO  = :CD_TENPO
                           AND L306T.DT_DELIVERY IS NULL
                           AND L225T.CD_UMOKUTEKI = :SERVICE
                         INNER JOIN TVWL101T L101T
                            ON L225T.CD_YOYAKU = L101T.CD_YOYAKU
                           AND L225T.CD_KAISYA = L101T.CD_KAISYA
                           AND L225T.CD_TENPO = L101T.CD_TENPO
                         INNER JOIN TBSA001G@ai21j TBSA001G
                            ON L101T.CD_SMBYOYAKU = TBSA001G.NO_YOYAKUID
                           AND L101T.CD_KAISYA = TBSA001G.CD_KAISYA
                           AND L101T.CD_TENPO = TBSA001G.CD_TENPO
                           AND TBSA001G.MJ_SAKUJYO = :NOT_DELETE
                         INNER JOIN TBSA005G@ai21j TBSA005G
                            ON TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID
                           AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA
                           AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO
                           AND TBSA005G.MJ_SAKUJYO = :NOT_DELETE
                           AND TBSA005G.DT_KOSIN > TO_DATE(:DT_LASTUPDATE, :FORMAT)
                           GROUP BY TBSA005G.DT_KOSIN
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":DT_LASTUPDATE", DtLastUpdate.ToString());
                cmd.Add(":FORMAT", L3Constant.Format.DD_KOSIN);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                MC9L30501SMBRenkeiDTO renkeiDTO = new MC9L30501SMBRenkeiDTO();
                CommonUtil.SetDTOValueFromDataTable(renkeiDTO, dt);

                return renkeiDTO;
            }
        }

        #endregion
    }
}
