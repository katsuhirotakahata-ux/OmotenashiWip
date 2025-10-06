using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0DbAccess
{
    /// <summary>
    /// ai21時間外判定共通-データアクセス
    /// </summary>
    public class OC9L09910Repository : BaseRepository, IOC9L09910Repository
    {
        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context">データアクセスコンテキスト</param>
        public OC9L09910Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #endregion

        #region 公開関数

        #region 取得

        /// <summary>
        /// ai21運用情報を取得
        /// </summary>
        /// <returns>ai21運用情報</returns>
        public Ai21OperationInfoDto GetAi21OperationInfo()
        {
            // SQL構築
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(" SELECT ");
            sql.AppendLine("     FL_ONLN_FAIL ");
            sql.AppendLine("     ,DT_KEKKA_KOSIN ");
            sql.AppendLine(" FROM ");
            sql.AppendLine("     TVWL041T ");
            sql.AppendLine(" WHERE ");
            sql.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine(" AND KB_SYSTEM = :KB_SYSTEM ");

            var data = new Ai21OperationInfoDto();

            // コネクション生成
            using (DbCommand command = this.Connection.CreateCommand())
            {
                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":KB_SYSTEM", L0Constant.TVWL041TConst.KB_SYSTEM.Ai21);

                // 実行
                using (DataTable dt = new DataTable())
                {
                    Fill(dt, command);
                    CommonUtil.SetDTOValueFromDataTable(data, dt);
                }
            }

            return data;
        }

        #endregion

        #endregion
    }
}
