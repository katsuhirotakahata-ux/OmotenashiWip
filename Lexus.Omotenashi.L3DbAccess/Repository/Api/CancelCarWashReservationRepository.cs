using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.Interface.Api;
using Lexus.Omotenashi.L3DbAccess.Repository.Api;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ICancelCarWashReservationRepository _CancelCarWashReservation = null;
        public ICancelCarWashReservationRepository CancelCarWashReservation
        {
            get { return _CancelCarWashReservation ?? (_CancelCarWashReservation = new CancelCarWashReservationRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Api
{
    public class CancelCarWashReservationRepository : L3BaseRepository, ICancelCarWashReservationRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public CancelCarWashReservationRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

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
    }
}
