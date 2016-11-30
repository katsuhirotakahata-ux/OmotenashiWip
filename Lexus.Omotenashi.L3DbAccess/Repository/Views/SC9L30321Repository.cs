using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Common;
using Lexus.Omotenashi.L3DbAccess.DTO;
using Lexus.Omotenashi.L3DbAccess.DTO.Matser;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30321Repository _SC9L30321 = null;
        public ISC9L30321Repository SC9L30321
        {
            get { return _SC9L30321 ?? (_SC9L30321 = new SC9L30321Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30321Repository : L3BaseRepository, ISC9L30321Repository
    {
        public class StaffSchedule {
            public string Destination { get; set; }
            public string ReturnTime { get; set; }
            public string Status { get; set; }

            public StaffSchedule()
            {
                Destination = string.Empty;
                ReturnTime = string.Empty;
                Status = string.Empty;
            }
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SC9L30321Repository(L3DbAccessContext context)
            : base(context)
        {
        }

        public int RegistStaffSchedule(string cdKaisya, string cdTenpo, string cdSyain, string dst, string category, DateTime startDate, DateTime endDate)
        {
            return 0;
        }

        public StaffSchedule GetStaffSchedule(string cdKaisya, string cdTenpo, string cdSyain, int seqNo)
        {
            StaffSchedule result = new StaffSchedule();

            DataTable dt = new DataTable();
            DateTime today = DateTime.Now.Date;

            using (var cmd = this.Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- お客様行先管理画面
                      SELECT
                        L224V.CD_KAISYA,
                        L224V.CD_TENPO,
                        L224V.CD_SYAIN,
                        L224V.KJ_SYAINMEI,
                        L311T.CD_KAISYA,
                        L311T.CD_TENPO,
                        L311T.DT_SCHEDULE,
                        L311T.DT_SCHESTAT,
                        L311T.DT_SCHEEND,
                        L311T.KB_SCHEDULE,
                        L311T.MJ_SCHEDULE
                      FROM
                        TVWL224V L224V
                      LEFT JOIN
                        TVWL311T L311T
                      ON
                            L224V.CD_SYAIN  = L311T.CD_SYAIN
                        AND L224V.CD_KAISYA = L311T.CD_KAISYA
                        AND L224V.CD_TENPO  = L311T.CD_TENPO
                      WHERE
                            L311T.CD_KAISYA = :kaisyaCd
                        AND L311T.CD_TENPO  = :tenpoCd
                        AND L311T.CD_SYAIN  = :syainCd
                        AND L311T.NO_SEQ    = :seqNo
                        AND TRUNC(L311T.DT_SCHEDULE, 'DD') = TRUNC(SYSDATE, 'DD')";

                cmd.Parameters.Add(new OracleParameter(":kaisyaCd", cdKaisya));
                cmd.Parameters.Add(new OracleParameter(":tenpoCd", cdTenpo));
                cmd.Parameters.Add(new OracleParameter(":syainCd", cdSyain));
                cmd.Parameters.Add(new OracleParameter(":seqNo", seqNo));

                Fill(dt, cmd);
            }

            if (dt.Rows.Count > 0)
            {
                var wrapper = new Func<DataRow, string, object, object>((row, colName, def) =>
                {
                    if (row[colName] == DBNull.Value)
                    {
                        return def;
                    }
                    else
                    {
                        return row[colName];
                    }
                });
                DateTime? returnTime = (DateTime?)wrapper(dt.Rows[0], StaffScheduleT_DTO.DT_SCHEDULE_END, null);
                if (returnTime.HasValue)
                {
                    result.ReturnTime = returnTime.Value.ToString("HH:mm");
                }
                else
                {
                    result.ReturnTime = string.Empty;
                }
                result.Destination = wrapper(dt.Rows[0], StaffScheduleT_DTO.MJ_SCHEDULE, string.Empty).ToString();
                result.Status = wrapper(dt.Rows[0], StaffScheduleT_DTO.KB_SCHEDULE, string.Empty).ToString();
            }

            return result;
        }
    }
}
