using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.Interface;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.Common.Constant;


namespace Lexus.Omotenashi.L0DbAccess
{
   /// <summary>
   /// システムURLマスタ取得APIクラス
   /// </summary>
    class GetSystemUrlMasterRepository : BaseRepository, IGetSystemUrlMasterRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GetSystemUrlMasterRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// システムURLマスタからURL区分単位の設定値情報を取得する。
        /// </sammary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="kbUrl">URL区分</param>
        /// <returns>listデータ</returns>
        public List<SystemUrlMasterDTO> GetSystemUrlMaster(string kaisyaCd, string tenpoCd, string kbUrl)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" KB_URL, MJ_URL");
            sb.AppendLine(" FROM TVWL037M");
            sb.AppendLine(" WHERE");
            sb.AppendLine(" CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO IN(:CD_TENPO, :CD_TENPO_COMMON) ");
            sb.AppendLine(" AND KB_URL = :KB_URL");
            sb.AppendLine(" ORDER BY CD_TENPO desc");

            //取得条件
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd.PadRight(3, ' '));
            command.Add(":CD_TENPO_COMMON", L0Constant.TVWL037MConst.CommonTenpoCode);
            command.Add(":KB_URL", kbUrl);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            List<SystemUrlMasterDTO> list = new List<SystemUrlMasterDTO>();
            CommonUtil.SetDTOListValueFromDataTable<SystemUrlMasterDTO>(list, dt);

            return list;
        }
        #endregion
    }
}
