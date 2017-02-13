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
        public void DeleteRemoveReserv(string kaisyaCd, string tenpoCd)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 車両ステータス（車両：店内/来店目的：サービス）
                        SELECT L306T.CD_RTT
                          FROM TVWL306T L306T 
                         WHERE L306T.CD_KAISYA = :CD_KAISYA
                           AND L306T.CD_TENPO = :CD_TENPO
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
                         SELECT L101T.CD_KAISYA,                      
                                L101T.CD_TENPO,                          
                                L101T.CD_VCL,                           
                                L101T.CD_YOYAKU,                        
                                L101T.CD_RTT,                           
                                L101T.DD_SGYOED
                           FROM TVWL101T L101T
                          WHERE L101T.CD_KAISYA = :CD_KAISYA
                            AND L101T.CD_TENPO = :CD_TENPO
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
