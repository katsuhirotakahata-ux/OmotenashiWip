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
        /// 作業完了応対登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="noChip">お客様チップNO</param>
        /// <param name="cdOtai">応対区分</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns></returns>
        public int UpdateWorkCompOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string otaiCd, string syainCd)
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

                if(otaiCd == "11")      // 完了報告応対
                {
                    sql.AppendLine("      , CD_WCOMPSC = :CD_WCOMPSC ");
                }
                if (otaiCd == "12")     // 完了報告完了
                {
                    sql.AppendLine("      , KB_KANRYO = :COMP_HOUKOKU ");
                }
                if (otaiCd == "13")     // 完了報告応対キャンセル
                {
                    sql.AppendLine("      , CD_WCOMPSC = NULL ");
                }

                sql.AppendLine("  WHERE CD_KAISYA = :CD_KAISYA           ");
                sql.AppendLine("    AND CD_TENPO = :CD_TENPO             ");
                sql.AppendLine("    AND CD_RTT = :CD_RTT                 ");

                if (otaiCd == "11") // 完了報告応対
                {
                    sql.AppendLine("    AND CD_WCOMPSC = NULL         ");
                }

                if (otaiCd == "12" || otaiCd == "13")   // 完了報告完了
                {
                    sql.AppendLine("    AND CD_WCOMPSC = :CD_WCOMPSC         ");
                }


                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_KAISYA", kaisyaCd);
                command.Add(":CD_TENPO", tenpoCd);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_KSNKINO", this.ProgramId);
                command.Add(":CD_RTT", notifyVisitCd);
                if (otaiCd == "12")     // 完了報告完了
                {
                    command.Add(":CD_WCOMPSC", syainCd);
                    command.Add(":COMP_HOUKOKU", L3Constant.DB.KB_HOKOKU.COMP_HOUKOKU);
                }
                if (otaiCd == "13")     // 完了報告キャンセル
                {
                    command.Add(":CD_WCOMPSC", syainCd);
                }

                //cmd.Add(":CD_YOYAKU", carWashDTO.cdYoyaku ?? DBNull.Value.ToString());


                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// 作業遅延応対登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="statusCd">ステータスコード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        public int UpdateWorkDelayOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string otaiCd, string syainCd)
        {
            int result = 0;
            return result;
        }


        /// <summary>
        /// 再呈茶応対登録
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="vehicleCd">車両ID</param>
        /// <param name="notifyVisitCd">来店通知ID</param>
        /// <param name="statusCd">ステータスコード</param>
        /// <param name="syainCd">社員コード</param>
        /// <returns>エリア情報</returns>
        public int UpdateTeityaOtai(string kaisyaCd, string tenpoCd, string notifyVisitCd, string noChip, string otaiCd, string syainCd)
        {
            int result = 0;
            return result;
        }

        #endregion
    }
}
