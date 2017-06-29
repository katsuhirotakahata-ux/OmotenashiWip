using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30304;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30304Repository _SC9L30304 = null;
        public ISC9L30304Repository SC9L30304
        {
            get { return _SC9L30304 ?? (_SC9L30304 = DbProxy<ISC9L30304Repository>.Create(new SC9L30304Repository(this))); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    class SC9L30304Repository : L3BaseRepository, ISC9L30304Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public SC9L30304Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        #region メソッド
        /// <summary>
        /// 呈茶マスタ取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <returns>選択可能な飲物リスト</returns>
        public List<SC9L30304_Drink_DTO> GetTeicyaMaster(string kaisyaCd, string tenpoCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(SC9L30304)");
            sb.AppendLine("SELECT");
            sb.AppendLine("	CD_DRINK,");
            sb.AppendLine("	MJ_DNAME");
            sb.AppendLine("FROM");
            sb.AppendLine("	TVWL303M");
            sb.AppendLine("WHERE");
            sb.AppendLine("      CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND CD_TENPO  = :CD_TENPO");
            sb.AppendLine("  AND KB_DISP   = :KB_DISP");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("    NU_DISPORDR");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":KB_DISP", L3Constant.DB.KB_DISP.DISP);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var list = new List<SC9L30304_Drink_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<SC9L30304_Drink_DTO>(list, dt);
            return list;
        }

        /// <summary>
        /// お客様情報の取得
        /// </summary>
        /// <param name="rttCd">来店通知ID</param>
        /// <returns>お顧客情報DTO</returns>
        public List<SC9L30304_Visitor_DTO> GetCustomerData(string kaisyaCd, string tenpoCd, int rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(SC9L30304)");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L227T.CD_CSTMR,");
            sb.AppendLine("  L226T.MJ_SKAOIMG,");
            sb.AppendLine("  L227T.KB_ZOKUGARA,");
            sb.AppendLine("  L301T.CD_DRINK,");
            sb.AppendLine("  L310T.CD_TABLENO,");
            sb.AppendLine("  L301M.MJ_TANAME");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL226T L226T,");
            sb.AppendLine("  TVWL227T L227T,");
            sb.AppendLine("  TVWL310T L310T,");
            sb.AppendLine("  TVWL301T L301T,");
            sb.AppendLine("  TVWL301M L301M");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L226T.CD_KAOTUTI = L227T.CD_KAOTUTI");
            sb.AppendLine("  AND L227T.CD_RTT     = L310T.CD_RTT");
            sb.AppendLine("  AND L301T.CD_CSTMR   = L227T.CD_CSTMR");
            sb.AppendLine("  AND L301M.CD_KAISYA  = L310T.CD_KAISYA");
            sb.AppendLine("  AND L301M.CD_TAREA   = L310T.CD_TAREA");
            sb.AppendLine("  AND L301M.CD_TENPO   = L310T.CD_TENPO");
            sb.AppendLine("  AND L310T.CD_KAISYA  = :CD_KAISYA");
            sb.AppendLine("  AND L310T.CD_TENPO   = :CD_TENPO");
            sb.AppendLine("  AND L310T.CD_RTT     = :CD_RTT");
            sb.AppendLine("ORDER BY");
            sb.AppendLine("  L227T.KB_ZOKUGARA");

            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var list = new List<SC9L30304_Visitor_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<SC9L30304_Visitor_DTO>(list, dt);
            return list;
        }

        /// <summary>
        /// 店内エリア内のテーブルNoの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tAreaCd">店内エリアコード</param>
        /// <returns>テーブルNo</returns>
        public List<SC9L30304_TableNo_DTO> GetTableNo(string kaisyaCd, string tenpoCd, int rttCd)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("-- 呈茶実績登録画面(SC9L30304)");
            sb.AppendLine("SELECT");
            sb.AppendLine("  L302M.CD_TABLENO");
            sb.AppendLine("FROM");
            sb.AppendLine("  TVWL302M L302M, TVWL310T L310T");
            sb.AppendLine("WHERE");
            sb.AppendLine("      L302M.CD_KAISYA = L310T.CD_KAISYA");
            sb.AppendLine("  AND L302M.CD_TENPO  = L310T.CD_TENPO");
            sb.AppendLine("  AND L302M.CD_TAREA  = L310T.CD_TAREA");
            sb.AppendLine("  AND L310T.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("  AND L310T.CD_TENPO  = :CD_TENPO");
            sb.AppendLine("  AND L310T.CD_RTT    = :CD_RTT");
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();

            cmd.Add(":CD_KAISYA", kaisyaCd);
            cmd.Add(":CD_TENPO", tenpoCd);
            cmd.Add(":CD_RTT", rttCd);

            var dt = new DataTable();
            this.Fill(dt, cmd);
            var list = new List<SC9L30304_TableNo_DTO>();
            CommonUtil.SetDTOListValueFromDataTable<SC9L30304_TableNo_DTO>(list, dt);
            return list;
        }
        #endregion
    }
}
