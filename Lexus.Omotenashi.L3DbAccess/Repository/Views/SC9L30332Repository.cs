using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30332;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30332Repository _SC9L30332 = null;
        public ISC9L30332Repository SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = new SC9L30332Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(統合管理タブ)
    /// </summary>
    public class SC9L30332Repository : L3BaseRepository, ISC9L30332Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30332Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region Initial
        /// <summary>
        /// レイアウト設定を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="LayoutId"></param>
        /// <returns></returns>
        public List<LAYOUT_DTO> GetLayout(string cdKaisya, string cdTenpo, string LayoutId)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア設定画面取得(SC9L30332-GetLayout) 
                SELECT NO_TFSETING AS SETNO
                     , CD_TFLOOR   AS CD_TFLOOR
                  FROM TVWL317M L317M
                 WHERE CD_KAISYA  = :CD_KAISYA
                   AND CD_TENPO   = :CD_TENPO
                   AND CD_VLAYOUT = :CD_VLAYOUT
              ORDER BY 
                       NO_TFSETING ASC";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);
            cmd.Add(":CD_VLAYOUT", LayoutId);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<LAYOUT_DTO> list = new List<LAYOUT_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// フロア情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<TFLOOR_DTO> GetTFloorInfo(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア情報取得(SC9L30332-GetLayout) 
                SELECT CD_TFLOOR  AS CD_TFLOOR 
                     , KB_TFLOOR  AS KB_TFLOOR 
                     , MJ_TFLOORP AS MJ_TFLOORP 
                     , KB_MGRTFLR AS KB_MGRTFLR 
                     , CD_TAREA   AS CD_TAREA 
                  FROM TVWL316M L316M
                 WHERE CD_KAISYA = :CD_KAISYA
                   AND CD_TENPO  = :CD_TENPO
              ORDER BY CD_TFLOOR";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<TFLOOR_DTO> list = new List<TFLOOR_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// エリア情報を取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public List<TAREA_DTO> GetTAreaInfo(string cdKaisya, string cdTenpo)
        {
            DbCommand cmd = this.Connection.CreateCommand();
            cmd.CommandText =
                @"-- フロア情報取得(SC9L30332-GetLayout) 
                  SELECT CD_TFLOOR AS CD_TFLOOR
                       , CD_TAREA  AS CD_TAREA
                    FROM TVWL301M L301M
                   WHERE CD_KAISYA = :CD_KAISYA 
                     AND CD_TENPO  = :CD_TENPO
                   ORDER BY CD_TAREA";

            cmd.Add(":CD_KAISYA", cdKaisya);
            cmd.Add(":CD_TENPO", cdTenpo);

            DataTable dt = new DataTable();
            this.Fill(dt, cmd);

            List<TAREA_DTO> list = new List<TAREA_DTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }
        #endregion

    }
}
