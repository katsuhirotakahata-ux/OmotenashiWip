using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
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
        /// SMB予約削除処理
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public void DeleteRemoveReserv(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- SMB予約削除処理
                       UPDATE tvwl315T tvwl315T_MASTER
                          SET KB_DELETE   = (
                                               SELECT '1'
                                                 FROM
                                                      (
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
                                                      )
                                                WHERE CD_KAISYA   = tvwl315T_MASTER.CD_KAISYA
                                                   AND CD_TENPO    = tvwl315T_MASTER.CD_TENPO
                                                  AND DD_WASHPLAN = tvwl315T_MASTER.DD_WASHPLAN
                                                  AND NO_WASH     = tvwl315T_MASTER.NO_WASH
                                            )
                           WHERE tvwl315T_MASTER.CD_kaisya = :CD_KAISYA
                              and tvwl315T_MASTER.cd_tenpo = :CD_TENPO
                              and tvwl315T_MASTER.kb_delete = '0'
                              and tvwl315T_MASTER.kb_link = '01'
                              and tvwl315T_MASTER.kb_reserv = '02'
                              and tvwl315T_MASTER.DD_WASHPLAN >= to_char(sysdate, 'YYYYMMDD')
                              and exists
                                  (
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
                                      AND t315.CD_KAISYA   = tvwl315T_MASTER.CD_KAISYA
                                      AND t315.CD_TENPO    = tvwl315T_MASTER.CD_TENPO
                                      AND t315.DD_WASHPLAN = tvwl315T_MASTER.DD_WASHPLAN
                                      AND t315.NO_WASH     = tvwl315T_MASTER.NO_WASH
                                      )
          
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);

                // コマンド実行
                var dt = new DataTable();
                this.Fill(dt, cmd);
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
                        TO_DATE(CONCAT(DD_HKYOTEI, TM_HKYOTEI), 'YYYYMMDDHH24MISS') DT_WORKCOMP,
                        T101.DD_SGYOED,
                        T101.TM_SGYOED,
                        T101.DT_YOYAKU,
                        T101.TM_YOTEI,
                        T101.CD_NYUSYUKKO,
                        T101.DD_HKYOTEI,
                        T101.TM_HKYOTEI
                      FROM TVWL101T T101
                      LEFT JOIN TVWL315T T315 
                         ON T101.CD_YOYAKU = T315.CD_YOYAKU
                        AND T315.CD_KAISYA = :CD_KAISYA
                        AND T315.CD_TENPO = :CD_TENPO
                        AND T315.KB_DELETE = '0'
                        --AND T315.KB_LINK = '01'
                        --AND T315.KB_RESERV = '02'
                      WHERE T101.CD_KAISYA    = :CD_KAISYA
                        AND T101.CD_TENPO = :CD_TENPO
                        AND LENGTH(TRIM(T101.CD_SMBYOYAKU)) > 0
                        AND T101.KB_LYOYAKU IS NULL
                        AND T101.DD_HKYOTEI >= TO_CHAR(SYSDATE, 'YYYYMMDD')
                        AND T101.CD_NYUSYUKKO IN (10, 11, 12, 13, 14, 15)
                        AND T101.KB_DELETE = '0'
                        AND T315.CD_YOYAKU IS NULL
                    UNION
                    -- 更新分
                     SELECT
                        T101.CD_KAISYA,
                        T101.CD_TENPO,
                        T101.CD_VCL,
                        T101.CD_YOYAKU,
                        T101.CD_RTT,
                        TO_DATE(CONCAT(DD_HKYOTEI, TM_HKYOTEI), 'YYYYMMDDHH24MISS') DT_WORKCOMP,
                        T101.DD_SGYOED,
                        T101.TM_SGYOED,
                        T101.DT_YOYAKU,
                        T101.TM_YOTEI,
                        T101.CD_NYUSYUKKO,
                        T101.DD_HKYOTEI,
                        T101.TM_HKYOTEI
                      FROM TVWL101T T101
                      INNER JOIN TVWL315T T315 
                         ON T101.CD_YOYAKU = T315.CD_YOYAKU
                        AND T315.CD_KAISYA = :CD_KAISYA
                        AND T315.CD_TENPO = :CD_TENPO
                        AND T101.CD_NYUSYUKKO IN (10, 11, 12, 13, 14, 15)
                        AND LENGTH(TRIM(T101.CD_SMBYOYAKU)) > 0
                        AND T101.KB_DELETE = '0'
                        AND T315.KB_DELETE = '0'
                        --AND T315.KB_LINK = '01'
                        --AND T315.KB_RESERV = '02'
                        AND (T315.DD_SGYOED <> T101.DD_SGYOED OR T315.TM_SGYOED <> T101.TM_SGYOED)
                        AND T101.KB_LYOYAKU IS NULL
                        AND T101.DD_HKYOTEI >= TO_CHAR(SYSDATE, 'YYYYMMDD')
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
#if false
        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="washPlanDd">洗車計画日</param>
        /// <param name="washNo">洗車No</param>
        /// <returns>更新件数</returns>
        public int CancelCarWashReservation(string kaisyaCd, string tenpoCd, string washPlanDd, string washNo)
        {
            int count = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql = "UPDATE TVWL315T "
                           + "   SET KB_DELETE = '1' "
                           + "     , DT_KOSIN = SYSDATE "
                           + "     , CD_KSNSYA = :CD_KSNSYA "
                           + "     , CD_KSNKINO = :CD_KSNKINO "
                           + " WHERE CD_KAISYA = :CD_KAISYA "
                           + "   AND CD_TENPO = :CD_TENPO "
                           + "   AND DD_WASHPLAN = :DD_WASHPLAN "
                           + "   AND NO_WASH = :NO_WASH ";

                command.CommandText = sql;

                // パラメータ構築
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":DD_WASHPLAN", washPlanDd);
                command.Add(":NO_WASH", washNo);

                // 実行
                count = this.ExecuteNonQuery(command);
            }
            return count;
        }

        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="yoyakuCd">予約ID</param>
        /// <returns>更新件数</returns>
        public int CancelCarWashReservationByYoyaku(string kaisyaCd, string tenpoCd, string yoyakuCd)
        {
            int count = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql = "UPDATE TVWL315T "
                           + "   SET KB_DELETE = '1' "
                           + "     , DT_KOSIN = SYSDATE "
                           + "     , CD_KSNSYA = :CD_KSNSYA "
                           + "     , CD_KSNKINO = :CD_KSNKINO "
                           + " WHERE CD_KAISYA = :CD_KAISYA "
                           + "   AND CD_TENPO = :CD_TENPO "
                           + "   AND CD_YOYAKU = :CD_YOYAKU ";

                command.CommandText = sql;

                // パラメータ構築
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_YOYAKU", yoyakuCd);

                // 実行
                count = this.ExecuteNonQuery(command);
            }
            return count;
        }

        /// <summary>
        /// 洗車予約キャンセル
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>更新件数</returns>
        public int CancelCarWashReservationByRaiten(string kaisyaCd, string tenpoCd, string rttCd)
        {
            int count = 0;
            using (DbCommand command = this.Connection.CreateCommand())
            {
                string sql = "UPDATE TVWL315T "
                           + "   SET KB_DELETE = '1' "
                           + "     , DT_KOSIN = SYSDATE "
                           + "     , CD_KSNSYA = :CD_KSNSYA "
                           + "     , CD_KSNKINO = :CD_KSNKINO "
                           + " WHERE CD_KAISYA = :CD_KAISYA "
                           + "   AND CD_TENPO = :CD_TENPO "
                           + "   AND CD_RTT = :CD_RTT ";

                command.CommandText = sql;

                // パラメータ構築
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", rttCd);

                // 実行
                count = this.ExecuteNonQuery(command);
            }
            return count;
        }
#endif
    }
}
