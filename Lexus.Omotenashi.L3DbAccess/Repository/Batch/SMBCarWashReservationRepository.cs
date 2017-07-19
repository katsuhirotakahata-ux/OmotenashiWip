using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISMBCarWashReservationRepository _SMBCarWashReservation = null;
        public ISMBCarWashReservationRepository SMBCarWashReservation
        {
            get { return _SMBCarWashReservation ?? (_SMBCarWashReservation = new SMBCarWashReservationRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    public class SMBCarWashReservationRepository : L3BaseRepository, ISMBCarWashReservationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public SMBCarWashReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// SMB予約削除処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public List<MC9L30901DTO> SelectRemoveReserv(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SMB予約削除処理
                        select
                            t315.cd_kaisya,
                            t315.cd_tenpo,
                            t315.DD_WASHPLAN,
                            t315.NO_WASH,
                            t315.cd_VCL,
                            t315.cd_yoyaku,
                            t315.cd_RTT,
                            t315.DT_WORKCOMP
                        From 
                            tvwl315T t315
                        left join 
                            tvwl101T t101 
                        on 
                            t101.CD_YOYAKU = t315.CD_YOYAKU
                        and t101.CD_kaisya = :CD_KAISYA
                        and t101.cd_tenpo = :CD_TENPO
                        and length(trim(t101.CD_SMBYOYAKU)) > 0
                        and (t101.KB_LYOYAKU = '0' OR t101.KB_LYOYAKU IS NULL)
                        and (t101.KB_DELETE = '0' OR t101.KB_DELETE IS NULL)
                        and t101.DD_HKYOTEI >= to_char(sysdate, 'YYYYMMDD')
                        where t315.CD_kaisya = :CD_KAISYA
                        and t315.cd_tenpo = :CD_TENPO
                        and t315.kb_delete = '0'
                        and t315.kb_link = '01'
                        and t315.kb_reserv = '02'
                        and t315.DD_WASHPLAN >= to_char(sysdate, 'YYYYMMDD')
                        AND t101.CD_YOYAKU IS NULL
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30901DTO> carWashResevList = new List<MC9L30901DTO>();
                CommonUtil.SetDTOListValueFromDataTable(carWashResevList, dt);

                return carWashResevList;
            }
        }

        /// <summary>
        /// おもてなし洗車予約追加/更新対象
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public List<MC9L30901DTO> SelectCarWashResev(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =

                    @"-- おもてなし洗車予約追加/更新対象
                    -- 追加分
                     SELECT
                        T101.CD_KAISYA,
                        T101.CD_TENPO,
                        T101.CD_VCL,
                        T101.CD_YOYAKU,
                        T101.CD_RTT,
                        T101.DD_SGYOED,
                        T101.TM_SGYOED,
                        T101.DT_YOYAKU,
                        T101.TM_YOTEI,
                        T101.CD_NYUSYUKKO,
                        T101.DD_HKYOTEI,
                        T101.TM_HKYOTEI,
                        T101.CD_JISEKIST
                      FROM TVWL101T T101
                      LEFT JOIN TVWL315T T315 
                         ON T101.CD_YOYAKU    = T315.CD_YOYAKU
                        AND T315.CD_KAISYA    = :CD_KAISYA
                        AND T315.CD_TENPO     = :CD_TENPO
                        AND T315.KB_DELETE    = :NO_DELETE
                      WHERE T101.CD_KAISYA    = :CD_KAISYA
                        AND T101.CD_TENPO     = :CD_TENPO
                        AND LENGTH(TRIM(T101.CD_SMBYOYAKU)) > 0
                        AND T101.KB_LYOYAKU   IS NULL
                        AND T101.DD_HKYOTEI   >= :TODAY
                        AND T101.CD_NYUSYUKKO IN (:NYUKO_MACHI, :HIKITORI_NOSYA, :NYUKO, :HIKITORI, :NYUKO_AZUKARI)
                        AND T101.KB_DELETE    = :NO_DELETE
                        AND T315.CD_YOYAKU    IS NULL
                    UNION
                    -- 更新分
                     SELECT
                        T101.CD_KAISYA,
                        T101.CD_TENPO,
                        T101.CD_VCL,
                        T101.CD_YOYAKU,
                        T101.CD_RTT,
                        T101.DD_SGYOED,
                        T101.TM_SGYOED,
                        T101.DT_YOYAKU,
                        T101.TM_YOTEI,
                        T101.CD_NYUSYUKKO,
                        T101.DD_HKYOTEI,
                        T101.TM_HKYOTEI,
                        T101.CD_JISEKIST
                      FROM TVWL101T T101
                      INNER JOIN TVWL315T T315 
                         ON T101.CD_YOYAKU       = T315.CD_YOYAKU
                        AND T315.CD_KAISYA       = :CD_KAISYA
                        AND T315.CD_TENPO        = :CD_TENPO
                      WHERE T101.CD_NYUSYUKKO    IN (:NYUKO_MACHI, :HIKITORI_NOSYA, :NYUKO, :HIKITORI, :NYUKO_AZUKARI)
                        AND LENGTH(TRIM(T101.CD_SMBYOYAKU)) > 0
                        AND T101.KB_DELETE       = :NO_DELETE
                        AND T315.KB_DELETE       = :NO_DELETE
                        AND ((T315.DD_SGYOED     <> T101.DD_SGYOED  OR T315.TM_SGYOED  <> T101.TM_SGYOED ) OR 
                             (T315.DD_HKYOTEI    <> T101.DD_HKYOTEI OR T315.TM_HKYOTEI <> T101.TM_HKYOTEI))
                        AND T101.KB_LYOYAKU      IS NULL
                        AND T101.DD_HKYOTEI      >= :TODAY
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                cmd.Add(":NO_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                cmd.Add(":NYUKO_MACHI", L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_MACHI);
                cmd.Add(":HIKITORI_NOSYA", L3Constant.DB_L1.CD_NYUSYUKKO.HIKITORI_NOSYA);
                cmd.Add(":NYUKO", L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO);
                cmd.Add(":HIKITORI", L3Constant.DB_L1.CD_NYUSYUKKO.HIKITORI);
                cmd.Add(":NYUKO_AZUKARI", L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_AZUKARI);

                cmd.Add(":TODAY", DateTime.Now.ToString("yyyyMMdd"));
                

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30901DTO> carWashResevList = new List<MC9L30901DTO>();
                CommonUtil.SetDTOListValueFromDataTable(carWashResevList, dt);

                return carWashResevList;

            }
        }

        /// <summary>
        /// おもてなし洗車予約追加/更新対象
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public List<MC9L30901DTOJiseki> SelectChangeJisekiSt(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =

                    @"-- おもてなし洗車予約 実績ステータス更新対象　
                     SELECT
                        T101.CD_KAISYA,
                        T101.CD_TENPO,
                        T315.DD_WASHPLAN,
                        T315.NO_WASH,
                        T101.CD_JISEKIST,
                        T315.DD_SGYOED W_DD_SGYOED,
                        T101.DD_SGYOED Y_DD_SGYOED,
                        T315.TM_SGYOED W_TM_SGYOED,
                        T101.TM_SGYOED Y_TM_SGYOED,
                        T315.DD_HKYOTEI W_DD_HKYOTEI,
                        T101.DD_HKYOTEI Y_DD_HKYOTEI,
                        T315.TM_HKYOTEI W_TM_HKYOTEI,
                        T101.TM_HKYOTEI Y_TM_HKYOTEI,
                        NVL(M026_1.FL_VEWASH,'0') FL_VEWASH,
                        T101.CD_JISEKIST_PREV,
                        NVL(M026_2.FL_VEWASH,'0') FL_VEWASH_PREV
                      FROM TVWL101T T101
                      INNER JOIN TVWL315T T315 
                         ON T101.CD_YOYAKU       = T315.CD_YOYAKU
                        AND T315.CD_KAISYA       = :CD_KAISYA
                        AND T315.CD_TENPO        = :CD_TENPO
                      LEFT JOIN TVWL026M M026_1
                         ON T101.CD_KAISYA    = M026_1.CD_KAISYA
                        AND T101.CD_TENPO     = M026_1.CD_TENPO
                        AND T101.CD_JISEKIST  = M026_1.CD_JISEKIST
                      LEFT JOIN TVWL026M M026_2
                         ON T101.CD_KAISYA    = M026_2.CD_KAISYA
                        AND T101.CD_TENPO     = M026_2.CD_TENPO
                        AND T101.CD_JISEKIST_PREV  = M026_2.CD_JISEKIST
                      WHERE T101.CD_NYUSYUKKO    IN (:NYUKO_MACHI, :HIKITORI_NOSYA, :NYUKO, :HIKITORI, :NYUKO_AZUKARI)
                        AND LENGTH(TRIM(T101.CD_SMBYOYAKU)) > 0
                        AND T101.KB_DELETE      = :NO_DELETE
                        AND T315.KB_DELETE      = :NO_DELETE
                        AND T315.CD_JISEKIST    IS NOT NULL
                        AND T101.CD_JISEKIST    <> T315.CD_JISEKIST
                        AND T101.KB_LYOYAKU     IS NULL
                        AND T101.DD_HKYOTEI     >= :TODAY
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                cmd.Add(":NO_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);

                cmd.Add(":NYUKO_MACHI", L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_MACHI);
                cmd.Add(":HIKITORI_NOSYA", L3Constant.DB_L1.CD_NYUSYUKKO.HIKITORI_NOSYA);
                cmd.Add(":NYUKO", L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO);
                cmd.Add(":HIKITORI", L3Constant.DB_L1.CD_NYUSYUKKO.HIKITORI);
                cmd.Add(":NYUKO_AZUKARI", L3Constant.DB_L1.CD_NYUSYUKKO.NYUKO_AZUKARI);

                cmd.Add(":TODAY", DateTime.Now.ToString("yyyyMMdd"));
                

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);

                if (dt.Rows.Count == 0)
                {
                    return null;
                }

                // データの領域確保
                List<MC9L30901DTOJiseki> carWashResevList = new List<MC9L30901DTOJiseki>();
                CommonUtil.SetDTOListValueFromDataTable(carWashResevList, dt);

                return carWashResevList;

            }
        }

        /// <summary>
        /// 実績ステータス更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public int UpdateJisekiSt(string kaisyaCd, string tenpoCd, string ddWashPlan, int noWash, string cdJisekiSt) 
        {
            var sb = new StringBuilder();
            sb.AppendLine(" -- 実績ステータスを更新する(AC9L30914)   ");
            sb.AppendLine(" UPDATE TVWL315T                      ");
            sb.AppendLine("    SET CD_JISEKIST = :CD_JISEKIST  ");
            sb.AppendLine("      , DT_KOSIN    = SYSTIMESTAMP  ");
            sb.AppendLine("      , CD_KSNSYA   = :CD_KSNSYA    ");
            sb.AppendLine("      , CD_KSNKINO  = :CD_KSNKINO   ");

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                sb.AppendLine("  WHERE CD_KAISYA    = :CD_KAISYA   ");
                sb.AppendLine("    AND CD_TENPO     = :CD_TENPO    ");
                sb.AppendLine("    AND DD_WASHPLAN  = :DD_WASHPLAN ");
                sb.AppendLine("    AND NO_WASH      = :NO_WASH     ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":DD_WASHPLAN", ddWashPlan);
                cmd.Add(":NO_WASH", noWash);
                cmd.Add(":CD_JISEKIST", cdJisekiSt);
                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }        
        }
    }
}
