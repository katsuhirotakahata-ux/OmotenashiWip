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

namespace Lexus.Omotenashi.L0DbAccess
{
    class GetSettingMasterRepository : BaseRepository, IGetSettingMasterRepository
    {
        #region コンストラクタ
        public GetSettingMasterRepository(string programId,string userId, DbConnection connection)
            : base(programId,userId,connection)
        {
        }
        #endregion

        #region メソッド
        /// <sammary>
        /// 設定値マスタから業務ブロック単位の設定値情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// </sammary>
        public List<SettingMasterDTO> GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" CD_SETTING, MJ_SETTING, MJ_SETVALUE");
            sb.AppendLine(" FROM TVWL003M");
            sb.AppendLine(" WHERE");
            sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND CD_GMBLOCK = :CD_GMBLOCK");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_GMBLOCK", gmblockCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            List<SettingMasterDTO> list = new List<SettingMasterDTO>();
            CommonUtil.SetDTOListValueFromDataTable<SettingMasterDTO>(list, dt);

            return list;
        }
        /// <sammary>
        /// 設定値マスタから一意の設定値情報を取得する。
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// <param name="settingCd">設定値コード</param>
        /// </sammary>
        public SettingMasterDTO GetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" CD_SETTING, MJ_SETTING, MJ_SETVALUE");
            sb.AppendLine(" FROM TVWL003M");
            sb.AppendLine(" WHERE");
            sb.AppendLine(" CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND CD_TENPO = :CD_TENPO");
            sb.AppendLine(" AND CD_GMBLOCK = :CD_GMBLOCK");
            sb.AppendLine(" AND CD_SETTING = :CD_SETTING");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_KAISYA", kaisyaCd);
            command.Add(":CD_TENPO", tenpoCd);
            command.Add(":CD_GMBLOCK", gmblockCd);
            command.Add(":CD_SETTING", settingCd);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            
            // 検索結果が0件の場合は、nullを返す
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            SettingMasterDTO settingmaster = new SettingMasterDTO();
            CommonUtil.SetDTOValueFromDataTable(settingmaster, dt);

            return settingmaster;
        }
        #endregion
    }
}
