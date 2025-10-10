using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    class TenpoFloorRepository : BaseRepository, ITenpoFloorRepository
    {
        #region コンストラクタ
        public TenpoFloorRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #endregion

        #region メソッド

        #region 店内フロア一覧取得
        /// <summary>
        /// 受付画面で利用する行先エリア情報を取得して返却する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>取得情報</returns>
        public List<TenpoFloorDTO> GetTFloorInfo(string kaisyaCd, string tenpoCd)
        {
            DbCommand cmd = this.Connection.CreateCommand();

            StringBuilder sb = new StringBuilder();

            // SQL生成
            sb.AppendLine("-- 店内フロア一覧取得(AC9L30335-1) --");
            sb.AppendLine("SELECT");
            sb.AppendLine("  CD_TFLOOR,");
            sb.AppendLine("  CD_TAREA,");
            sb.AppendLine("  MJ_TANAME");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL301M");
            sb.AppendLine("WHERE");
            sb.AppendLine("  CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("  AND CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine("  AND CD_TENPO    = :CD_TENPO");
            sb.AppendLine("  AND FL_RECPDEST    = :FL_RECPDEST"); 
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  NO_RECPDEST ASC");

            cmd.CommandText = sb.ToString();
            cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":FL_RECPDEST", "1");//1:表示

            var list = new List<TenpoFloorDTO>();
            DataTable dt = new DataTable();
            this.Fill(dt, cmd);
            CommonUtil.SetDTOListValueFromDataTable<TenpoFloorDTO>(list, dt);
            return list;
        }
        #endregion


        #endregion
    }
}
