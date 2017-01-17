using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Interface.Views;
using Lexus.Omotenashi.L3DbAccess.Repository.Views;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        private ISC9L30402Repository _SC9L30402 = null;
        public ISC9L30402Repository SC9L30402
        {
            get { return _SC9L30402 ?? (_SC9L30402 = new SC9L30402Repository(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3DbAccess.Repository.Views
{
    public class SC9L30402Repository : L3BaseRepository, ISC9L30402Repository
    {
        public class AreaInfo_DTO {
            /// <summary>
            /// エリア名称
            /// </summary>
            [Column("MJ_PANAMEP")]
            public string AreaName { get; set; }
            /// <summary>
            /// エリアコード
            /// </summary>
            [Column("CD_PAREA")]
            public string PAreaCd { get; set; }
            /// <summary>
            /// キャパシティ表示区分
            /// </summary>
            [Column("KB_DISPCAPA")]
            public string DispCapa { get; set; }
            /// <summary>
            /// 駐車場キャパシティ
            /// </summary>
            [Column("NU_CAPACITY")]
            public int Capacity { get; set; }
            /// <summary>
            /// 駐車不可台数
            /// </summary>
            [Column("NU_DISABLE")]
            public int DisableAmount { get; set; }
            /// <summary>
            /// 表示順
            /// </summary>
            [Column("NU_PAREAORD")]
            public int DispOrder { get; set; }
        }

        public class VehicleData_DTO
        {
            #region TVWL306T
            /// <summary>
            /// 来店通知ID
            /// </summary>
            [Column("CD_RTT")]
            public decimal CdRtt { get; set; }
            /// <summary>
            /// 車両ID
            /// </summary>
            [Column("CD_VCL")]
            public decimal VehicleId { get; set; }
            /// <summary>
            /// 駐車場エリアID
            /// </summary>
            [Column("CD_PAREA")]
            public string PAreaCd { get; set; }
            /// <summary>
            /// 作業ステータス
            /// </summary>
            [Column("CD_STTSWORK")]
            public string WorkStatus { get; set; }
            /// <summary>
            /// 回送ステータス
            /// </summary>
            [Column("KB_KAISOST")]
            public string KaisoStatus { get; set; }
            /// <summary>
            /// 回送指示日時
            /// </summary>
            [Column("DT_KSIJI")]
            public DateTime KaisoSijiDate { get; set; }
            /// <summary>
            /// 回送社員コード
            /// </summary>
            [Column("CD_KASYAIN")]
            public string KaisoSyain { get; set; }
            #endregion

            #region TVWL225T
            /// <summary>
            /// 車両モデル
            /// </summary>
            [Column("MJ_SYASYU")]
            public string CarModel { get; set; }
            /// <summary>
            /// 車色
            /// </summary>
            [Column("MJ_COLOR")]
            public string CarColor { get; set; }
            /// <summary>
            /// 整理番号
            /// </summary>
            [Column("NO_NOSEIRI")]
            public string CarNumber { get; set; }
            /// <summary>
            /// お客様姓
            /// </summary>
            [Column("KN_OKYAKUSE")]
            public string CustomerSei { get; set; }
            /// <summary>
            /// お客様名
            /// </summary>
            [Column("KN_OKYAKUME")]
            public string CustomerMei { get; set; }
            /// <summary>
            /// 使用者姓
            /// </summary>
            [Column("KN_SIYOSEI")]
            public string UserSei { get; set; }
            /// <summary>
            /// 使用者名
            /// </summary>
            [Column("KN_SIYOMEI")]
            public string UserMei { get; set; }
            /// <summary>
            /// 来店通知来店目的
            /// </summary>
            [Column("MJ_RTMOKUTEKI")]
            public string Rtmokuteki { get; set; }
            /// <summary>
            /// 受付来店目的
            /// </summary>
            [Column("MJ_UMOKUTEKI")]
            public string Umokuteki { get; set; }
            /// <summary>
            /// 戻り予定日
            /// </summary>
            [Column("DD_UMODORI")]
            public string ReturnDate { get; set; }
            /// <summary>
            /// 戻り予定時間
            /// </summary>
            [Column("TM_UMODORI")]
            public string ReturnTime { get; set; }

            #endregion
        }

        public class KaisoData_DTO {
            #region TVWL306T
            /// <summary>
            /// 車両ID
            /// </summary>
            [Column("CD_VCL")]
            public decimal VehicleId { get; set; }
            /// <summary>
            /// 駐車場エリアID
            /// </summary>
            [Column("CD_PAREA")]
            public string PAreaCd { get; set; }
            /// <summary>
            /// 作業ステータス
            /// </summary>
            [Column("CD_STTSWORK")]
            public string WorkStatus { get; set; }
            /// <summary>
            /// 回送ステータス
            /// </summary>
            [Column("KB_KAISOST")]
            public string KaisoStatus { get; set; }

            /// <summary>
            /// 回送指示日時
            /// </summary>
            [Column("DT_KSIJI")]
            public DateTime KaisoSijiDate { get; set; }

            /// <summary>
            /// 回送社員コード
            /// </summary>
            [Column("CD_KASYAIN")]
            public string KaisoSyain { get; set; }
            #endregion

            #region TVWL225T
            /// <summary>
            /// 車両モデル
            /// </summary>
            [Column("MJ_SYASYU")]
            public string CarModel { get; set; }
            /// <summary>
            /// 車色
            /// </summary>
            [Column("MJ_COLOR")]
            public string CarColor { get; set; }
            /// <summary>
            /// 整理番号
            /// </summary>
            [Column("NO_NOSEIRI")]
            public string CarNumber { get; set; }
            /// <summary>
            /// お客様姓
            /// </summary>
            [Column("KN_OKYAKUSE")]
            public string CustomerSei { get; set; }
            /// <summary>
            /// お客様名
            /// </summary>
            [Column("KN_OKYAKUME")]
            public string CustomerMei { get; set; }
            /// <summary>
            /// 使用者姓
            /// </summary>
            [Column("KN_SIYOSEI")]
            public string UserSei { get; set; }
            /// <summary>
            /// 使用者名
            /// </summary>
            [Column("KN_SIYOMEI")]
            public string UserMei { get; set; }
            /// <summary>
            /// 来店目的
            /// </summary>
            [Column("MJ_UMOKUTEKI")]
            public string Purpose { get; set; }
            #endregion
        }

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30402Repository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 駐車場エリアマスタ取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <param name="tenpoCd"></param>
        /// <returns></returns>
        public IEnumerable<AreaInfo_DTO> GetAreaInfo(string kaisyaCd, string tenpoCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 駐車場エリア情報取得
                      SELECT
                        MJ_PANAMEP,
                        CD_PAREA,
                        KB_DISPCAPA,
                        NU_CAPACITY,
                        NU_DISABLE,
                        NU_PAREAORD
                      FROM
                        TVWL306M L306M
                      WHERE
                            L306M.CD_KAISYA = :kaisya
                        AND L306M.CD_TENPO  = :tenpo
                      ORDER BY
                        NU_PAREAORD ASC";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":tenpo", tenpoCd));
                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    foreach (var row in dt.AsEnumerable())
                    {
                        var dto = new AreaInfo_DTO();
                        CommonUtil.SetDTOValueFromDataTable(dto, row);
                        yield return dto;
                    }
                }
            }
        }

        /// <summary>
        /// 駐車車両情報取得
        /// </summary>
        /// <returns></returns>
        public IEnumerable<VehicleData_DTO> GetAreaData(string kaisyaCd, IEnumerable<string> parea)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 駐車場エリア情報取得
                      SELECT
                        L306T.CD_VCL,
                        L306T.CD_RTT,
                        L306T.CD_PAREA,
                        L306T.CD_STTSWORK,
                        L306T.KB_KAISOST,
                        L306T.DT_KSIJI,
                        L306T.CD_KASYAIN,

                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.NO_NOSEIRI,
                        L225T.KN_OKYAKUSE,
                        L225T.KN_OKYAKUME,
                        L225T.KN_SIYOSEI,
                        L225T.KN_SIYOMEI,
                        L225T.DD_UMODORI,
                        L225T.TM_UMODORI,
                        L225T.MJ_UMOKUTEKI,
                        L225T.MJ_RTMOKUTEKI
                      FROM
                        TVWL306T L306T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L306T.CD_RTT = L225T.CD_RTT
                      WHERE
                            L306T.CD_KAISYA = :kaisya
                        AND L306T.CD_PAREA  IN ( " + string.Join(", ", parea.Select(s => "'" + s + "'")) + " )";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    foreach (var row in dt.AsEnumerable())
                    {
                        var dto = new VehicleData_DTO();
                        CommonUtil.SetDTOValueFromDataTable(dto, row);
                        yield return dto;
                    }
                }
            }
        }

        /// <summary>
        /// 回送車リスト取得
        /// </summary>
        /// <param name="kaisyaCd"></param>
        /// <returns></returns>
        public IEnumerable<KaisoData_DTO> GetKaisoList(string kaisyaCd)
        {
            using (var cmd = Connection.CreateCommand())
            {
                cmd.CommandText =
                    @"-- 回送車情報取得
                      SELECT
                        L306T.CD_VCL,
                        L306T.CD_PAREA,
                        L306T.CD_STTSWORK,
                        L306T.KB_KAISOST,
                        L306T.DT_KSIJI,
                        L306T.CD_KASYAIN,

                        L225T.MJ_SYASYU,
                        L225T.MJ_COLOR,
                        L225T.NO_NOSEIRI,
                        L225T.KN_OKYAKUSE,
                        L225T.KN_OKYAKUME,
                        L225T.KN_SIYOSEI,
                        L225T.KN_SIYOMEI,
                        L225T.MJ_UMOKUTEKI
                      FROM
                        TVWL306T L306T
                      LEFT JOIN
                        TVWL225T L225T
                      ON
                        L306T.CD_RTT = L225T.CD_RTT
                      WHERE
                            L306T.CD_KAISYA = :kaisya
                        AND (L306T.KB_KAISOST = :kaisosiji OR L306T.KB_KAISOST = :kaisochu)";
                cmd.Parameters.Add(new OracleParameter(":kaisya", kaisyaCd));
                cmd.Parameters.Add(new OracleParameter(":kaisochu", L3Constant.DB.KB_KAISOST.ANSWER_DOING));
                cmd.Parameters.Add(new OracleParameter(":kaisosiji", L3Constant.DB.KB_KAISOST.SIJI_DOING));

                using (var dt = new DataTable())
                {
                    Fill(dt, cmd);

                    foreach (var row in dt.AsEnumerable())
                    {
                        var dto = new KaisoData_DTO();
                        CommonUtil.SetDTOValueFromDataTable(dto, row);
                        yield return dto;
                    }
                }
            }
        }
    }
}
