using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;
using Newtonsoft.Json;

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
        private const int CHUNK = 1000;

        /// <summary>
        /// ふりわけくんAPI正常終了：200
        /// </summary>
        const int FURIWAKE_RESPONSE_SUCCESS = 200;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public VehicleWorkStatusRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region 作業完了日時更新
        /// <summary>
        /// 作業完了予定日時取得(SMB)
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<ChangedWorkEndDateDTO> GetWorkEndDateTime(string kaisyaCd, string tenpoCd, List<string> cdSMBYoyakuList)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine("-- 車両ステータス（車両：店内/来店目的：サービス）");
                sb.AppendLine("    SELECT TBSA001G.NO_YOYAKUID,");
                sb.AppendLine("           NVL(TO_CHAR(TBSA005G.DT_SIYOED, 'YYYYMMDD'), NULL) DD_WORK_END,");
                sb.AppendLine("           NVL(TO_CHAR(TBSA005G.DT_SIYOED, 'HH24MI')  , NULL) TM_WORK_END,");
                sb.AppendLine("           TBSA005G.DT_KOSIN, ");
                sb.AppendLine("           TBSA001G.KB_NOUSYA, ");
                sb.AppendLine("           CASE TBSA001G.KB_NOUSYA ");
                sb.AppendLine("              WHEN '3' THEN TO_CHAR(TBSA001G.DT_SYUKOYT, 'YYYYMMDD') ");
                sb.AppendLine("              WHEN '0' THEN TO_CHAR(TBSA005G.DT_SIYOST, 'YYYYMMDD') ");
                sb.AppendLine("              ELSE          TO_CHAR(TBSA001G.DT_NYUUKOYT, 'YYYYMMDD') ");
                sb.AppendLine("           END DT_RAITEN_YOTEI,");
                sb.AppendLine("           TBSA005G.KB_KOUTEI");
                sb.AppendLine("      FROM TBSA001G TBSA001G");
                sb.AppendLine("     INNER JOIN TBSA005G TBSA005G");
                sb.AppendLine("        ON TBSA001G.CD_HANBAITEN = TBSA005G.CD_HANBAITEN");
                sb.AppendLine("       AND TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID");
                sb.AppendLine("       AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA");
                sb.AppendLine("       AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO");
                sb.AppendLine("       AND TBSA005G.MJ_SAKUJYO = :NOT_DELETE");
                sb.AppendLine("       AND TBSA005G.KB_KOUTEI IN(:LAST_SAGYO,:NORMAL_SAGYO)	");
                sb.AppendLine("     WHERE (");
                var list = new List<string>(cdSMBYoyakuList);
                var lines = new List<string>();
                while (list.Any())
                {
                    var chunk = list.Take(CHUNK);
                    string cdYoyakuId = String.Join(",", chunk);
                    lines.Add(" TBSA001G.NO_YOYAKUID IN ( " + cdYoyakuId + " ) ");
                    list = list.Skip(CHUNK).ToList();
                }
                sb.AppendLine(String.Join(" OR ", lines));
                sb.AppendLine("           )");
                sb.AppendLine("       AND TBSA001G.CD_HANBAITEN  = :CD_HANBAITEN");
                sb.AppendLine("       AND TBSA001G.CD_KAISYA  = :CD_KAISYA");
                sb.AppendLine("       AND TBSA001G.CD_TENPO   = :CD_TENPO");
                sb.AppendLine("       AND TBSA001G.MJ_SAKUJYO = :NOT_DELETE");
                cmd.CommandText = sb.ToString();

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":LAST_SAGYO", L3Constant.DB_SMB.KBN_KOTEI.LAST_SAGYO);
                cmd.Add(":NORMAL_SAGYO", L3Constant.DB_SMB.KBN_KOTEI.NORMAL_SAGYO);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<ChangedWorkEndDateDTO> changedDateList = new List<ChangedWorkEndDateDTO>();
                CommonUtil.SetDTOListValueFromDataTable(changedDateList, dt);

                return changedDateList;
            }
        }
        #endregion 作業完了日時更新


        #region 在店車両情報取得
        /// <summary>
        /// 在店車両取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="fromDate"></param>
        /// <returns></returns>
        public List<InStoreVehicleDTO> GetInStoreVehicleList(string kaisyaCd, string tenpoCd, string fromDate)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("/* 車両ステータス（車両：店内/来店目的：サービス） */");
                sb.AppendLine("SELECT");
                sb.AppendLine("      L101T.CD_KAISYA");
                sb.AppendLine("    , L101T.CD_TENPO");
                sb.AppendLine("    , TO_NUMBER(SUBSTR(L101T.CD_SMBYOYAKU,2)) CD_SMBYOYAKU");
                sb.AppendLine("    , L101T.DT_YOYAKU");
                sb.AppendLine("    , L225T.CD_RTT");
                sb.AppendLine("    , L101T.CD_VCL");
                sb.AppendLine("    , L313T.CD_STTSWORK");
                sb.AppendLine("    , L313T.DT_MAINTST");
                sb.AppendLine("    , L313T.DT_MAINTED");
                sb.AppendLine("    , L313T.CD_MAINTSTAT");
                sb.AppendLine("    , L225T.DD_SGYOED");
                sb.AppendLine("    , L225T.TM_SGYOED");
                sb.AppendLine("    , L225T.DT_UKETSIKE");
                sb.AppendLine("FROM");
                sb.AppendLine("    TVWL101T L101T");
                sb.AppendLine("INNER JOIN");
                sb.AppendLine("    TVWL225T L225T");
                sb.AppendLine("  ON L225T.CD_HANBAITEN = L101T.CD_HANBAITEN");
                sb.AppendLine(" AND L225T.CD_RTT = L101T.CD_RTT");
                sb.AppendLine(" AND L225T.CD_YOYAKU = L101T.CD_YOYAKU");
                sb.AppendLine("INNER JOIN");
                sb.AppendLine("    TVWL306T L306T");
                sb.AppendLine("  ON L306T.CD_HANBAITEN = L225T.CD_HANBAITEN");
                sb.AppendLine(" AND L306T.CD_KAISYA = L225T.CD_KAISYA");
                sb.AppendLine(" AND L306T.CD_TENPO = L225T.CD_TENPO");
                sb.AppendLine(" AND L306T.CD_RTT = L225T.CD_RTT");
                sb.AppendLine(" AND L306T.DT_DELIVERY IS NULL");
                sb.AppendLine("INNER JOIN");
                sb.AppendLine("    TVWL313T L313T");
                sb.AppendLine("  ON L313T.CD_HANBAITEN = L225T.CD_HANBAITEN");
                sb.AppendLine(" AND L313T.CD_KAISYA = L225T.CD_KAISYA");
                sb.AppendLine(" AND L313T.CD_TENPO = L225T.CD_TENPO");
                sb.AppendLine(" AND L313T.CD_RTT = L225T.CD_RTT");
                sb.AppendLine("WHERE");
                sb.AppendLine("     L101T.CD_HANBAITEN = :CD_HANBAITEN");
                sb.AppendLine(" AND L101T.CD_KAISYA = :CD_KAISYA");
                sb.AppendLine(" AND L101T.CD_TENPO = :CD_TENPO");
                sb.AppendLine(" AND L101T.CD_SMBYOYAKU > 0");
                sb.AppendLine(" AND L101T.DT_YOYAKU >= :FROM_DATE");
                sb.AppendLine(" AND L101T.CD_MOKUTEKI = :SERVICE");
                sb.AppendLine(" AND L101T.KB_DELETE = :NOT_DELETE");
                sb.AppendLine(" AND L225T.CD_UKEST <> :CD_UKEST_TAITEN");

                cmd.CommandText = sb.ToString();

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":SERVICE", L3Constant.DB_L2.CD_MOKUTEKI.SERVICE);
                cmd.Add(":NOT_DELETE", L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE);
                cmd.Add(":FROM_DATE", fromDate);
                cmd.Add(":CD_UKEST_TAITEN", L3Constant.DB_L2.CD_UKEST.CD_TAITEN);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<InStoreVehicleDTO> workStatusList = new List<InStoreVehicleDTO>();
                CommonUtil.SetDTOListValueFromDataTable(workStatusList, dt);

                return workStatusList;
            }
        }
        #endregion 在店車両情報取得


        #region 作業状況登録
        /// <summary>
        /// 作業実績取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<WorkStatusSMBDTO> GetWorkStatusSMBList(string kaisyaCd, string tenpoCd, List<string> cdSMBYoyakuList)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine("-- 車両ステータス（車両：店内/来店目的：サービス）");
                sb.AppendLine("  SELECT TBSA001G.NO_YOYAKUID,");
                sb.AppendLine("         TBSA005G.CD_YOYKMSAI,");
                sb.AppendLine("         TBSA005G.CD_JISEKIST,");
                sb.AppendLine("         TBSA005G.DT_KOSIN,");
                sb.AppendLine("         TBSA009G.NO_JISEKI, ");
                sb.AppendLine("         TBSA009G.DT_JISEKIST, ");
                sb.AppendLine("         TBSA009G.DT_JISEKIEN, ");
                sb.AppendLine("         CASE TBSA001G.KB_NOUSYA ");
                sb.AppendLine("            WHEN '3' THEN TO_CHAR(TBSA001G.DT_SYUKOYT, 'YYYYMMDD') ");
                sb.AppendLine("            WHEN '0' THEN TO_CHAR(TBSA005G.DT_SIYOST, 'YYYYMMDD') ");
                sb.AppendLine("            ELSE          TO_CHAR(TBSA001G.DT_NYUUKOYT, 'YYYYMMDD') ");
                sb.AppendLine("         END DT_RAITEN_YOTEI, ");
                sb.AppendLine("         TBSA010G.DT_SAKUSEI as DT_CHUDAN ");
                sb.AppendLine("    FROM TBSA001G TBSA001G");
                sb.AppendLine("   INNER JOIN TBSA005G TBSA005G");
                sb.AppendLine("      ON TBSA001G.NO_YOYAKUID = TBSA005G.NO_YOYAKUID");
                sb.AppendLine("     AND TBSA001G.CD_KAISYA = TBSA005G.CD_KAISYA");
                sb.AppendLine("     AND TBSA001G.CD_TENPO = TBSA005G.CD_TENPO");
                sb.AppendLine("     AND TBSA005G.MJ_SAKUJYO = " + "'" + L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE + "'");
                sb.AppendLine("     AND TBSA005G.KB_KOUTEI IN (" + "'" + L3Constant.DB_SMB.KBN_KOTEI.NORMAL_SAGYO + "'" + ", " + "'" + L3Constant.DB_SMB.KBN_KOTEI.LAST_SAGYO + "'" + ")");
                sb.AppendLine("     AND TBSA005G.DT_KOSIN < SYSDATE");
                sb.AppendLine("   LEFT JOIN TBSA009G TBSA009G ");
                sb.AppendLine("      ON TBSA005G.CD_KAISYA = TBSA009G.CD_KAISYA ");
                sb.AppendLine("     AND TBSA005G.CD_TENPO = TBSA009G.CD_TENPO ");
                sb.AppendLine("     AND TBSA005G.NO_YOYAKUID = TBSA009G.NO_YOYAKUID ");
                sb.AppendLine("     AND TBSA005G.CD_YOYKMSAI = TBSA009G.CD_YOYKMSAI ");
                sb.AppendLine("     AND TBSA009G.MJ_SAKUJYO = " + "'" + L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE + "'");
                sb.AppendLine("     AND TBSA009G.KB_JISEKI = " + "'" + L3Constant.DB_SMB.KBN_JISEKI.SAGYO + "'");
                sb.AppendLine("   LEFT JOIN TBSA010G TBSA010G ");
                sb.AppendLine("      ON TBSA009G.CD_KAISYA = TBSA010G.CD_KAISYA ");
                sb.AppendLine("     AND TBSA009G.CD_TENPO = TBSA010G.CD_TENPO ");
                sb.AppendLine("     AND TBSA009G.NO_YOYAKUID = TBSA010G.NO_YOYAKUID ");
                sb.AppendLine("     AND TBSA009G.CD_YOYKMSAI = TBSA010G.CD_YOYKMSAI ");
                sb.AppendLine("     AND TBSA009G.NO_JISEKI = TBSA010G.NO_JISEKI ");
                sb.AppendLine("     AND TBSA010G.MJ_SAKUJYO = " + "'" + L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE + "'");
                sb.AppendLine("   WHERE (");
                var list = new List<string>(cdSMBYoyakuList);
                var lines = new List<string>();
                while (list.Any())
                {
                    var chunk = list.Take(CHUNK);
                    string cdYoyakuId = String.Join(",", chunk);
                    lines.Add(" TBSA001G.NO_YOYAKUID IN ( " + cdYoyakuId + " ) ");
                    list = list.Skip(CHUNK).ToList();
                }
                sb.AppendLine(String.Join(" OR ", lines));
                sb.AppendLine("         )");
                sb.AppendLine("     AND TBSA001G.CD_KAISYA  = " + "'" + kaisyaCd + "'");
                sb.AppendLine("     AND TBSA001G.CD_TENPO   = " + "'" + tenpoCd + "'");
                sb.AppendLine("     AND TBSA001G.MJ_SAKUJYO = " + "'" + L3Constant.DB_SMB.DELETE_FLG.NOT_DELETE + "'");
                sb.AppendLine("   ORDER BY TBSA005G.DT_KOSIN");

                // コマンド実行
                var dt = new DataTable();

                dt = GetFuriwakeData(sb.ToString()).GetAwaiter().GetResult();

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<WorkStatusSMBDTO> workStatusList = new List<WorkStatusSMBDTO>();
                CommonUtil.SetDTOListValueFromDataTable(workStatusList, dt);

                return workStatusList;
            }
        }

        /// <summary>
        /// 作業実績更新
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="vclCd"></param>
        /// <param name="maintStDt"></param>
        /// <param name="maintEndDt"></param>
        /// <param name="maintStatCd"></param>
        /// <param name="sttsWorkCd"></param>
        /// <returns></returns>maintEndDt
        public void UpdeteWorkJiSeki(string kaisyaCd, string vclCd, DateTime? maintStDt, DateTime? maintEndDt, string maintStatCd, string sttsWorkCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        UPDATE 
                        (
                            SELECT 
                                  L313T.CD_HANBAITEN M_CD_HANBAITEN,
                                  L313T.CD_KAISYA M_CD_KAISYA,
                                  L313T.CD_VCL M_CD_VCL,
                                  L313T.DT_MAINTST M_DT_MAINTST,
                                  L313T.DT_MAINTED M_DT_MAINTED,
                                  L313T.CD_MAINTSTAT M_CD_MAINTSTAT,
                                  L313T.CD_STTSWORK M_CD_STTSWORK,
                                  L313T.DT_KOSIN M_DT_KOSIN,
                                  L313T.CD_KSNSYA M_CD_KSNSYA,
                                  L313T.CD_KSNKINO M_CD_KSNKINO

                            FROM TVWL313T L313T
                           INNER JOIN TVWL306T L306T
                              ON L313T.CD_HANBAITEN = L306T.CD_HANBAITEN
                             AND L313T.CD_KAISYA = L306T.CD_KAISYA
                             AND L313T.CD_VCL = L306T.CD_VCL
                             AND L313T.NO_WORKACT = L306T.NO_WORKACT
                             AND L313T.CD_KAISYA = :CD_KAISYA
                             AND L313T.CD_VCL = :CD_VCL
                        )
                           SET M_DT_MAINTST = :DT_MAINTST,
                               M_DT_MAINTED = :DT_MAINTED,
                               M_CD_MAINTSTAT = :CD_MAINTSTAT,
                               M_CD_STTSWORK = :CD_STTSWORK,
                               M_DT_KOSIN = SYSDATE,
                               M_CD_KSNSYA = :CD_KSNSYA,
                               M_CD_KSNKINO = :CD_KSNKINO

                          WHERE M_CD_HANBAITEN = :CD_HANBAITEN
                            AND M_CD_KAISYA = :CD_KAISYA
                            AND M_CD_VCL = :CD_VCL
                       ";

                // パラメータ設定
				cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_VCL", vclCd);
                cmd.Add(":DT_MAINTST", maintStDt == null ? DBNull.Value : (object)maintStDt);
                cmd.Add(":DT_MAINTED", maintEndDt == null ? DBNull.Value : (object)maintEndDt);
                cmd.Add(":CD_MAINTSTAT", maintStatCd);
                cmd.Add(":CD_STTSWORK", sttsWorkCd);
                cmd.Add(":CD_KSNSYA", this.UserId);
                cmd.Add(":CD_KSNKINO", this.ProgramId);

                // コマンド実行
                var dt = new DataTable();
                int cnt = this.Fill(dt, cmd);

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
        public RenkeiDTO GetLastestUpdate(string kaisyaCd, string tenpoCd, int CdSrcSys)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        SELECT DT_LASTUPDATE
                          FROM TVWL316T 
                         WHERE CD_HANBAITEN=:CD_HANBAITEN
                           AND CD_KAISYA=:CD_KAISYA
                           AND CD_TENPO=:CD_TENPO
                           AND CD_SRCSYS = :CD_SRCSYS
                    ";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
                RenkeiDTO renkeiDTO = new RenkeiDTO();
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
                         WHERE CD_HANBAITEN = :CD_HANBAITEN
                           AND CD_KAISYA = :CD_KAISYA
                           AND CD_TENPO  = :CD_TENPO
                           AND CD_SRCSYS = :CD_SRCSYS
                    ";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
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
        #endregion

        #region 洗車中車両情報リスト取得
        /// <summary>
        /// 洗車中車両情報リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public List<WashingCarInfoDTO> GetWashingCarInfoList(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("-- 車両作業実績テーブルから作業状況取得");
                sb.AppendLine(" SELECT");
                sb.AppendLine("          L313T.CD_KAISYA");
                sb.AppendLine(" ,        L313T.CD_VCL");
                sb.AppendLine(" ,        L313T.CD_TENPO");
                sb.AppendLine(" ,        L313T.CD_RTT");
                sb.AppendLine(" ,        L313T.DD_WASHPLAN");
                sb.AppendLine(" ,        L313T.NO_WASH");
                sb.AppendLine(" ,        L313T.DT_WASHST");
                sb.AppendLine(" ,        TRUNC(EXTRACT(DAY FROM (SYSTIMESTAMP - L313T.DT_WASHST)) * (24*60)");
                sb.AppendLine("          + EXTRACT(HOUR   FROM (SYSTIMESTAMP - L313T.DT_WASHST)) * 60");
                sb.AppendLine("          + EXTRACT(MINUTE FROM (SYSTIMESTAMP - L313T.DT_WASHST))) AS TOTAL_LAPSETIME");
                sb.AppendLine(" FROM     TVWL313T L313T");
                sb.AppendLine(" WHERE    L313T.CD_HANBAITEN  = :CD_HANBAITEN");
                sb.AppendLine(" AND      L313T.CD_KAISYA  = :CD_KAISYA");
                sb.AppendLine(" AND      L313T.CD_TENPO   = :CD_TENPO");
                sb.AppendLine(" AND      L313T.DT_WASHST IS NOT NULL");
                sb.AppendLine(" AND      L313T.DT_WASHED IS NULL");
                sb.AppendLine(" ORDER BY L313T.DT_WASHST");
                cmd.CommandText = sb.ToString();

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                // コマンド実行
                var data = new DataTable();
                this.Fill(data, cmd);

                if (data.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<WashingCarInfoDTO> WashingCarInfoList = new List<WashingCarInfoDTO>();
                CommonUtil.SetDTOListValueFromDataTable(WashingCarInfoList, data);

                return WashingCarInfoList;
            }
        }


        /// <summary>
        /// 洗車時間枠マスタから1台当たりかかる分数の取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <param name="washminute">洗車時間（分）</param>
        /// <returns></returns>
        public int GetOneCarWashMinute(string kaisyaCd, string tenpoCd, int washminute)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("-- 車両作業実績テーブルから作業状況取得");
                sb.AppendLine(" SELECT");
                sb.AppendLine("          L314M.NO_HOURSPEC");
                sb.AppendLine(" ,        CEIL(60 / L314M.NO_HOURSPEC) AS WASHMINUTE");
                sb.AppendLine(" FROM     TVWL314M L314M");
                sb.AppendLine(" WHERE    L314M.CD_HANBAITEN  = :CD_HANBAITEN");
                sb.AppendLine(" AND      L314M.CD_KAISYA  = :CD_KAISYA");
                sb.AppendLine(" AND      L314M.CD_TENPO   = :CD_TENPO");
                sb.AppendLine(" AND      '*' = TRIM(L314M.DD_WASHPLAN)");
                sb.AppendLine(" AND      L314M.TM_WASHHOUR = :TM_WASHHOUR");
                cmd.CommandText = sb.ToString();

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":TM_WASHHOUR", washminute);

                // コマンド実行
                DataTable data = new DataTable();
                this.Fill(data, cmd);

                if (data.Rows.Count == 0)
                {
                    return 0;
                }

                return int.Parse(data.Rows[0]["WASHMINUTE"].ToString());
            }
        }
        #endregion


        /// <summary>
        /// ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <returns>データテーブル</returns>
        private async Task<DataTable> GetFuriwakeData(string sqlText)
        {
            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == FURIWAKE_RESPONSE_SUCCESS))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }
            // 配列の準備
            DataTable list = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
            // テーブルを返却
            return list;
        }
    }
}
