using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class SC9L09803Repository : CommonRepository, ISC9L09803Repository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="con"></param>
        public SC9L09803Repository(BaseDbAccessContext context)
            : base(context)
        {
        }
        
        /// <summary>
        /// スタッフ行動マスタを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        public List<SC9L09803DTO> GetActionMaster(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"
                        -- スタッフ行動マスタ取得(SC9L09803-GetActionMaster)
                        SELECT
                            KB_ACTION,
                            MJ_ACTION,
                            KB_COLOR,
                            NO_ORDER,
                            KB_DETAIL2
                        FROM
                            TVWL313M
                        WHERE
                                CD_KAISYA = :CD_KAISYA
                            AND CD_TENPO  = :CD_TENPO
                        ORDER BY
                            NO_ORDER
                    ";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                DataTable dt = new DataTable();
                this.Fill(dt, cmd);

                List<SC9L09803DTO> list = new List<SC9L09803DTO>();
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
                return list;
            }
        }

        /// <summary>
        /// スタッフ設定マスタ削除
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <returns></returns>
        public int DeleteActionMaster(string cdKaisya, string cdTenpo)
        {
            using (DbCommand cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"--スタッフ設定設定(SC9L09803-DeleteActionMaster) 
                DELETE
                FROM
                  TVWL313M
                WHERE
                      CD_KAISYA = :CD_KAISYA
                  AND CD_TENPO  = :CD_TENPO";

                // パラメータ設定
                cmd.Add(":CD_KAISYA", cdKaisya);
                cmd.Add(":CD_TENPO", cdTenpo);

                return ExecuteNonQuery(cmd);
            }
        }


    }
}
