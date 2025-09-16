using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L3DbAccess.DTO.SC9L30313;
using Lexus.Omotenashi.L3DbAccess.Interface;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace Lexus.Omotenashi.L3DbAccess.Repository
{
    /// <summary>
    /// 呈茶マスタ設定リポジトリ
    /// </summary>
    class SC9L30313Repository : L3BaseRepository, ISC9L30313Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public SC9L30313Repository(L3DbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 呈茶マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public List<SC9L30313_DTO> GetTeicyaMaster(string cdKaisya, string cdTenpo, bool scopeAll)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--呈茶マスタ設定(SC9L30313-GetTeicyaMaster) 
                SELECT
                  CD_DRINK,
                  MJ_DNAME,
                  MJ_DNAMEA,
                  NU_DISPORDR,
                  CASE WHEN KB_DISP = 1 THEN 'checked'
                  ELSE '' END KB_DISP ,
                  KB_DELETE
                FROM
                  TVWL303M
                WHERE
                      CD_HANBAITEN = :CD_HANBAITEN
                  AND CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO";

                // 削除済みを絞り込むか
                if (!scopeAll)
                {
                    cmd.CommandText = cmd.CommandText +
                        @" AND KB_DELETE  = :NONE_DELETE ";
                    cmd.Add(":NONE_DELETE", L3Constant.DB.KB_DELETE.NO_DELETE);
                }

                cmd.CommandText = cmd.CommandText + @"
                ORDER BY 
                  NU_DISPORDR ASC";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                List<SC9L30313_DTO> list = new List<SC9L30313_DTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// 呈茶マスタ削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public int DeleteTeicyaMaster(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--呈茶マスタ設定(SC9L30313-GetTeicyaMaster) 
                DELETE
                FROM
                  TVWL303M
                WHERE
                      CD_HANBAITEN = :CD_HANBAITEN
                  AND CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO";

                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                return ExecuteNonQuery(cmd);
            }
        }

        /// <summary>
        /// 呈茶マスタのドリンクIDの最大値を取得
        /// </summary>
        public int GetMaxTeicyaMasterSeqNo(string funcId, string cdKaisya, string cdTenpo)
        {
            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    "-- 呈茶マスタのドリンクIDの最大値を取得(" + funcId + @")
                SELECT
                  NVL(MAX(CD_DRINK), '0')
                FROM
                  TVWL303M L303M
                WHERE
                      L303M.CD_HANBAITEN = :CD_HANBAITEN
                  AND L303M.CD_KAISYA = :CD_KAISYA
                  AND L303M.CD_TENPO  = :CD_TENPO
                ";
                // パラメータ設定
                cmd.Add(":CD_HANBAITEN", this.HanbaitenCd);
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                // ドリンクIDの最大値を返す
                int maxNo = 0;
                if (dt != null && dt.Rows.Count > 0)
                {
                    int.TryParse(dt.Rows[0][0].ToString(), out maxNo);
                }

                return maxNo;
            }
        }
    }
}
