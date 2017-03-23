using System.Collections.Generic;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30333Repository _SC9L30333 = null;
        public ISC9L30333Repository SC9L30333
        {
            get { return _SC9L30333 ?? (_SC9L30333 = new SC9L30333Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    /// <summary>
    /// お客様行先管理画面(フロア管理タブ)
    /// </summary>
    public class SC9L30333Repository : L3BaseRepository, ISC9L30333Repository
    {

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30333Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        /// <summary>
        /// フロアマスタ取得
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="cdFloor"></param>
        /// <returns></returns>
        public FloorM_DTO GetFloorMaster(string cdKaisya, string cdTenpo, string cdFloor)
        {
            using (var cmd = this.Connection.CreateCommand())
            using (var dt = new DataTable())
            {
                cmd.CommandText =
                    @"-- エリアマスタ取得
                      SELECT
                        L301M.CD_TAREA,
                        L301M.MJ_TANAME,
                        L301M.MJ_TANAMEA,
                        L301M.KB_TAREA,
                        L301M.CD_TFLOOR,
                        L301M.KB_DISPCAPA,
                        L301M.KB_MANSEKI,
                        L301M.NU_DISPORDR,
                        L301M.NU_BEACOMA
                      FROM
                        TVWL301M L301M
                      WHERE
                            L301M.CD_KAISYA = :kaisya
                        AND L301M.CD_TENPO  = :tenpo
                        AND L301M.CD_TFLOOR = :floor";
                cmd.Add(":kaisya", cdKaisya);
                cmd.Add(":tenpo", cdTenpo);
                cmd.Add(":floor", cdFloor);
                Fill(dt, cmd);

                var result = new FloorM_DTO();

                CommonUtil.SetDTOValueFromDataTable(result, dt);

                return result;
            }
        }
    }
}
