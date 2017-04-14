using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;
using Lexus.Omotenashi.L3DbAccess.DTO.IC9L30326;

namespace Lexus.Omotenashi.L3DbAccess
{

    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private IC9L30505Repository _IC9L30505 = null;
        public IC9L30505Repository IC9L30505
        {
            get { return _IC9L30505 ?? (_IC9L30505 = new IC9L30505Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.WebService
{
    /// <summary>
    /// IC9L30505_作業応対登録IFのデータアクセスクラス
    /// </summary>
    public class IC9L30505Repository : BaseRepository, IIC9L30505Repository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="programId">プログラムID</param>
        /// <param name="connection">DbConnection</param>
        public IC9L30505Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// 作業応対登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="cdOtai">応対区分</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public int UpdateWorkOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string otaiCd, string syainCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL307T                 ");
                sql.AppendLine("    SET DT_KOSIN = SYSDATE       ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA   ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");

                if (otaiCd == "11")
                {
                    sql.AppendLine("      , CD_WCOMPSC = :CD_OTAISC ");
                    command.Add(":CD_OTAISC", syainCd);
                }
                else if (otaiCd == "21")
                {
                    sql.AppendLine("      , CD_WDELAYSC = :CD_OTAISC ");
                    command.Add(":CD_OTAISC", syainCd);
                }
                if (otaiCd == "12")     // 完了報告完了
                {
                    sql.AppendLine("      , KB_KANRYO = :COMP_HOUKOKU ");
                    command.Add(":COMP_HOUKOKU", L3Constant.DB.KB_HOKOKU.COMP_HOUKOKU);
                }
                if (otaiCd == "22")     // 遅延報告完了
                {
                    sql.AppendLine("      , KB_YOTEI = :COMP_HOUKOKU ");
                    command.Add(":COMP_HOUKOKU", L3Constant.DB.KB_HOKOKU.COMP_HOUKOKU);
                }
                else if (otaiCd == "13")
                {
                    sql.AppendLine("      , CD_WCOMPSC = NULL ");
                }
                else if (otaiCd == "23") 
                {
                    sql.AppendLine("      , CD_WDELAYSC = NULL ");
                }

                sql.AppendLine("  WHERE CD_KAISYA  = :CD_KAISYA          ");
                sql.AppendLine("    AND CD_TENPO   = :CD_TENPO           ");
                sql.AppendLine("    AND CD_RTT     = :CD_RTT             ");

                if (otaiCd == "11")
                {
                    sql.AppendLine("    AND CD_WCOMPSC IS NULL         ");
                }
                else if (otaiCd == "12" || otaiCd == "13")
                {
                    sql.AppendLine("    AND CD_WCOMPSC = :CD_OTAISC         ");
                    command.Add(":CD_OTAISC", syainCd);
                }
                else if (otaiCd == "21")
                {
                    sql.AppendLine("    AND CD_WDELAYSC IS NULL         ");
                }
                else if (otaiCd == "22" || otaiCd == "23")
                {
                    sql.AppendLine("    AND CD_WDELAYSC = :CD_OTAISC         ");
                    command.Add(":CD_OTAISC", syainCd);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", notifyVisitCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);

            }
            return ret;
        }

        /// <summary>
        /// 再呈茶応対登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="noChip">お客様チップNO</param>
        /// <param name="cdOtai">応対区分</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public int UpdateTeityaOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string otaiCd, string syainCd)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine(" UPDATE TVWL310T                 ");
                sql.AppendLine("    SET DT_KOSIN = SYSDATE       ");
                sql.AppendLine("      , CD_KSNSYA = :CD_KSNSYA   ");
                sql.AppendLine("      , CD_KSNKINO = :CD_KSNKINO ");

                if (otaiCd == "31")
                {
                    sql.AppendLine("      , CD_TSIJISC = :CD_OTAISC ");
                    command.Add(":CD_OTAISC", syainCd);
                }
                if (otaiCd == "32")
                {
                    sql.AppendLine("      , KB_TSIJI = :CHECKED ");
                    command.Add(":CHECKED", L3Constant.DB.KB_TSIJI.CHECKED);
                }
                else if (otaiCd == "33")
                {
                    sql.AppendLine("      , CD_TSIJISC = NULL ");
                }

                sql.AppendLine("  WHERE CD_KAISYA  = :CD_KAISYA          ");
                sql.AppendLine("    AND CD_TENPO   = :CD_TENPO           ");
                sql.AppendLine("    AND CD_RTT     = :CD_RTT             ");

                if (otaiCd == "31")
                {
                    sql.AppendLine("    AND CD_TSIJISC IS NULL         ");
                }
                else if (otaiCd == "32" || otaiCd == "33")
                {
                    sql.AppendLine("    AND CD_TSIJISC = :CD_OTAISC         ");
                    command.Add(":CD_OTAISC", syainCd);
                }

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_RTT", notifyVisitCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        #endregion
    }
}
