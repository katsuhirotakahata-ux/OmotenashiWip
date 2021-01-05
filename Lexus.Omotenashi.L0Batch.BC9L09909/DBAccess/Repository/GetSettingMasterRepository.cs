using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.BC9L09909Common.DbUtil;
using Lexus.Omotenashi.BC9L09909Common.MVCUtil;
using Lexus.Omotenashi.BC9L09909DBAccess.Repository;
using Lexus.Omotenashi.BC9L09909DBAccess.Interface;
using Lexus.Omotenashi.BC9L09909DBAccess.DTO;

namespace Lexus.Omotenashi.BC9L09909DBAccess
{
    public partial class BC9L09909DbAccessContext : BaseDbAccessContext
    {
        private IGetSettingMasterRepository _SettingMaster = null;
        public IGetSettingMasterRepository SettingMaster
        {
          //get { return _SettingMaster ?? (_SettingMaster = DbProxy<IGetSettingMasterRepository>.Create(new GetSettingMasterRepository(this))); }
            get { return _SettingMaster ?? (_SettingMaster = new GetSettingMasterRepository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.BC9L09909DBAccess.Repository
{
    public class GetSettingMasterRepository : BC9L09909BaseRepository, IGetSettingMasterRepository
    {
        #region コンストラクタ
        public GetSettingMasterRepository(BaseDbAccessContext context)
            : base(context)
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


        /// <sammary>
        /// 設定値マスタの値を更新する
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="gmblockCd">業務ブロックコード</param>
        /// <param name="settingCd">設定値コード</param>
        /// <param name="settingValue">設定値</param>
        /// </sammary>
        public int SetSettingMaster(string kaisyaCd, string tenpoCd, string gmblockCd, string settingCd, string settingValue)
        {

            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                var sb = new StringBuilder();
                sb.AppendLine(" -- 設定値マスタ変更 ");
                sb.AppendLine(" UPDATE TVWL003M     ");
                sb.AppendLine("    SET MJ_SETVALUE  = :MJ_SETVALUE ");
                sb.AppendLine("      , DT_KOSIN     = SYSTIMESTAMP ");
                sb.AppendLine("      , CD_KSNSYA    = :CD_KSNSYA   ");
                sb.AppendLine("      , CD_KSNKINO   = :CD_KSNKINO  ");
                sb.AppendLine("  WHERE CD_KAISYA    = :CD_KAISYA   ");
                sb.AppendLine("    AND CD_TENPO     = :CD_TENPO    ");
                sb.AppendLine("    AND CD_GMBLOCK   = :CD_GMBLOCK  ");
                sb.AppendLine("    AND CD_SETTING   = :CD_SETTING  ");

                cmd.CommandText = sb.ToString();
                cmd.Add(":CD_KAISYA", kaisyaCd);
                cmd.Add(":CD_TENPO", tenpoCd);
                cmd.Add(":CD_GMBLOCK", gmblockCd);
                cmd.Add(":CD_SETTING", settingCd);
                cmd.Add(":MJ_SETVALUE", settingValue);

                cmd.Add(":CD_KSNSYA", UserId);
                cmd.Add(":CD_KSNKINO", ProgramId);

                int count = ExecuteNonQuery(cmd);
                return count;
            }

        }

        #endregion
    }
}
