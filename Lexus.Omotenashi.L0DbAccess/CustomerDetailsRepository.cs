using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.Util;

namespace Lexus.Omotenashi.L0DbAccess
{
    public class CustomerDetailsRepository : BaseRepository, ICustomerDetailsRepository
    {
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public CustomerDetailsRepository(BaseDbAccessContext context)
            : base(context)
        {
        }

        /// <summary>
        /// 続柄コード：本人
        /// </summary>
        private const string ZOKUGARA_HONNIN = "10";

        /// <summary>
        /// おもてなし_顧客基本を取得します。
        /// ※ 更新時に全データをAPIに渡す必要があるため、お客様情報画面に関係無いデータも全て取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public TVWL010TDTO GetCustomer(decimal cdCstmr)
        {
            string sql =
                "SELECT CD_CSTMR, CD_DCSTMR, CD_KAISYA, "
              + "KN_OKYAKUSE, KN_OKYAKUME, KJ_OKYAKUM, "
              + "CD_STAFFTEN, CD_STAFF, NO_TEL, NO_KEITAI, KB_SEX, "
              + "KJ_KYYOBIT1, KJ_KYAYOBI1, KJ_KYYOBIT2, KJ_KYAYOBI2, "
              + "CD_KAOTOROKU, MJ_SKAOIMG, MJ_LKAOIMG, MJ_SSKAOIMG, "
              + "MJ_RTMEMO, KB_TEMP "
              + "FROM TVWL010T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new TVWL010TDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 顧客付加DBまたはJ顧客付加DBから本人の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>本人の誕生日</returns>
        public FamilyBirthdayDTO GetCustomerBirthday(string cdKaisya, string cdOkyaku)
        {
            // 顧客付加DBの誕生日を取得します
            FamilyBirthdayDTO dto = GetCustomerBirthdayFromAi(cdKaisya, cdOkyaku);
            // 顧客付加DBの誕生日を取得なかった場合、J顧客付加DBの誕生日を取得します
            if (dto != null) 
            {
                return dto;
            }

            //　J顧客付加DBの誕生日を取得します
            dto = GetCustomerBirthdayFromICropJ(cdKaisya, cdOkyaku);

            // J顧客付加DBの誕生日を戻す、またはNULLを戻す
            return dto;
        }

        /// <summary>
        /// 顧客付加DBから本人の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdOkyaku"></param>
        /// <returns></returns>
        public FamilyBirthdayDTO GetCustomerBirthdayFromAi(string cdKaisya, string cdOkyaku) 
        {
            string sql =
                    "SELECT DD_SEINEN "
                  + "FROM TBAZ001M "
                  + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                  + "  AND CD_KAISYA = :CD_KAISYA "
                  + "  AND CD_OKYAKU = :CD_OKYAKU "
                  + "  AND TRIM(DD_SEINEN) IS NOT NULL "
                  + "  AND DD_SEINEN != '00000000' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new FamilyBirthdayDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// J顧客付加DBから本人の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdOkyaku"></param>
        /// <returns></returns>
        public FamilyBirthdayDTO GetCustomerBirthdayFromICropJ(string cdKaisya, string cdOkyaku)
        {
            string sql =
                    "SELECT DD_SEINEN "
                  + "FROM TBTEC08G "
                  + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                  + "  AND CD_KAISYA = :CD_KAISYA "
                  + "  AND CD_OKYAKU = :CD_OKYAKU "
                  + "  AND TRIM(DD_SEINEN) IS NOT NULL "
                  + "  AND DD_SEINEN != '00000000' ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new FamilyBirthdayDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 家族DBから家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <param name="includeCustomer">顧客本人を含めるか否か</param>
        /// <returns>家族の誕生日</returns>
        public List<FamilyBirthdayDTO> GetCustomerFamilyBirthday(string cdKaisya, string cdOkyaku, bool includeCustomer)
        {
            // ai21 から取得
            var list = GetCustomerFamilyBirthdayFromAi(cdKaisya, cdOkyaku, includeCustomer);
            if (list.Count > 0)
            {
                return list;
            }

            // i-Crop-J から取得
            list = GetCustomerFamilyBirthdayFromICropJ(cdKaisya, cdOkyaku, includeCustomer);
            if (list.Count > 0)
            {
                return list;
            }

            // NOA から取得予定

            return list;
        }

        /// <summary>
        /// 家族DBから家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <param name="includeCustomer">顧客本人を含めるか否か</param>
        /// <returns>家族の誕生日</returns>
        private List<FamilyBirthdayDTO> GetCustomerFamilyBirthdayFromAi(string cdKaisya, string cdOkyaku, bool includeCustomer)
        {
            string sql =
                "SELECT t1.KJ_SEIMEI KJ_SEIMEI, t1.DD_SEINEN DD_SEINEN, t2.MJ_KUBUNNAI MJ_ZOKUGARA "
              + "FROM TBAZ016M t1 "
              + "LEFT JOIN TBV0231M t2 "
              + "  ON  t2.CD_HANBAITEN = t1.CD_HANBAITEN "
              + "  AND t2.CD_KAISYA = t1.CD_KAISYA "
              + "  AND t2.MJ_BLOCKID = '02' "
              + "  AND t2.MJ_KUBUNID = '0031' "
              + "  AND t2.CD_KUBUN = t1.CD_ZOKUGARA "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";
            if (!includeCustomer)
            {
                sql = sql + "  AND t1.CD_ZOKUGARA <> '" + ZOKUGARA_HONNIN + "' ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<FamilyBirthdayDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// J家族DBから家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <param name="includeCustomer">顧客本人を含めるか否か</param>
        /// <returns>家族の誕生日</returns>
        private List<FamilyBirthdayDTO> GetCustomerFamilyBirthdayFromICropJ(string cdKaisya, string cdOkyaku, bool includeCustomer)
        {
            string sql =
                "SELECT t1.KJ_SEIMEI KJ_SEIMEI, t1.DD_SEINEN DD_SEINEN, t2.MJ_KUBUNNAI MJ_ZOKUGARA "
              + "FROM TBTEC10G t1 "
              + "LEFT JOIN TBV0231M t2 "
              + "  ON  t2.CD_HANBAITEN = t1.CD_HANBAITEN "
              + "  AND t2.CD_KAISYA = t1.CD_KAISYA "
              + "  AND t2.MJ_BLOCKID = '02' "
              + "  AND t2.MJ_KUBUNID = '0031' "
              + "  AND t2.CD_KUBUN = t1.CD_ZOKUGARA "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";
            if (!includeCustomer)
            {
                sql = sql + "  AND t1.CD_ZOKUGARA <> '" + ZOKUGARA_HONNIN + "' ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<FamilyBirthdayDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 名義人と異なる利用者がいる場合、その利用者の顧客IDを取得します。
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>利用者の顧客ID。利用者と名義人が同じ場合は 0。</returns>
        public decimal GetUserCstmrCd(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT CD_KANRENCSTMR "
              + "FROM TVWL013T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_VCL = :CD_VCL "
              + "  AND CD_CSTMR = :CD_CSTMR "
              + "  AND CD_CSTMR <> CD_KANRENCSTMR "
              + "  AND KB_ZOKUGARA = 0 ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1)
            {
                return Convert.ToDecimal(dt.Rows[0][0]);
            }

            return 0;
        }

        /// <summary>
        /// 販売店舗短縮名称を取得します。
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>販売店舗短縮名称</returns>
        public string GetHanbaiTenpoName(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT t3.KJ_TENTANMS "
              + "FROM TVWL011T t1 "
              + " JOIN TBV0200M t2 "
              + "   ON t2.CD_HANBAITEN = t1.CD_HANKAISY "
              + " JOIN TBV0201M t3 "
              + "   ON t3.CD_HANBAITEN = t2.CD_HANBAITEN "
              + "  AND t3.CD_KAISYA = t2.CD_KAISYA "
              + "  AND t3.CD_TENPO = t1.CD_HANTENPO "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_VCL = :CD_VCL "
              + "  AND t1.CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count == 1)
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
        }

        /// <summary>
        /// 担当サービスの名前を取得します。
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="date">対象日</param>
        /// <returns>担当サービスの名前</returns>
        public string GetServiceName(decimal cdVcl, decimal cdCstmr, DateTime date)
        {
            string sql =
                "SELECT KJ_MEKA "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND DT_YOYAKU = :DT_YOYAKU "
              + "  AND CD_VCL = :CD_VCL "
              + "  AND CD_CSTMR = :CD_CSTMR "
              + "  AND KJ_MEKA IS NOT NULL ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_YOYAKU", date.ToString("yyyyMMdd"));
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
        }

        /// <summary>
        /// 指定された会社コード、店舗コードの担当者リストを取得します。
        /// 店舗コードが未指定の場合は、全店舗の担当者リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>担当者リスト</returns>
        public List<StaffDTO> GetStaffPairList(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT t1.CD_KAISYA CD_KAISYA, t1.CD_TENPO CD_SYOZOTEN, "
              + " t1.CD_SYAIN CD_SYAIN, t1.KJ_SYAINMEI KJ_SYAINMEI, "
              + " t2.CD_SYAIN CD_PEASYAIN, t2.KJ_SYAINMEI KJ_PEASYAINMEI "
              + "FROM TVWL224V t1 "
              + "LEFT JOIN TVWL224V t2 "
              + "   ON t2.CD_HANBAITEN = t1.CD_HANBAITEN "
              + "  AND t2.CD_KAISYA = t1.CD_KAISYA "
              + "  AND t2.CD_SYAIN = t1.CD_PEASYAIN "
              + "JOIN TVWL003M t3 "
              + "   ON t3.CD_HANBAITEN = t1.CD_HANBAITEN "
              + "  AND t3.CD_KAISYA = t1.CD_KAISYA "
              + "  AND t3.CD_TENPO = t1.CD_TENPO "
              + "  AND t3.MJ_SETVALUE = t1.CD_YAKUSYOKU "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND (t1.DD_TAISYOKU IS NULL OR t1.DD_TAISYOKU > SYSDATE) "
              + "  AND t3.CD_GMBLOCK = :CD_GMBLOCK "
              + "  AND t3.CD_SETTING = :CD_SETTING ";
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                sql = sql
                  + "AND t1.CD_TENPO = :CD_TENPO ";
            }
            sql = sql + "ORDER BY t1.NO_DISPODR, t1.CD_SYAIN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_GMBLOCK", "L00");
            command.Add(":CD_SETTING", "0007");
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                command.Add(":CD_TENPO", cdTenpo.PadRight(3));
            }

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<StaffDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 指定された会社コード、社員コードの担当者情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdSyain">社員コード</param>
        /// <returns>担当者情報</returns>
        public StaffDTO GetStaffPair(string cdKaisya, string cdSyain)
        {
            string sql =
                "SELECT DISTINCT t1.CD_KAISYA CD_KAISYA, t1.CD_TENPO CD_SYOZOTEN, "
              + " t1.CD_SYAIN CD_SYAIN, t1.KJ_SYAINMEI KJ_SYAINMEI, "
              + " t2.CD_SYAIN CD_PEASYAIN, t2.KJ_SYAINMEI KJ_PEASYAINMEI "
              + "FROM TVWL224V t1 "
              + "LEFT JOIN TVWL224V t2 "
              + "   ON t2.CD_HANBAITEN = t1.CD_HANBAITEN "
              + "  AND t2.CD_KAISYA = t1.CD_KAISYA "
              + "  AND t2.CD_SYAIN = t1.CD_PEASYAIN "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_SYAIN = :CD_SYAIN "
              + "  AND (t1.DD_TAISYOKU IS NULL OR t1.DD_TAISYOKU > SYSDATE) ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_SYAIN", cdSyain.PadRight(6));

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new StaffDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 指定された会社コード、店舗コードの担当者リストを取得します。
        /// 店舗コードが未指定の場合は、全店舗の担当者リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>担当者リスト</returns>
        public List<StaffDTO> GetStaffList(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT CD_KAISYA, CD_SYAIN, KJ_SYAINMEI, CD_SYOZOTEN "
              + "FROM TBV0214M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND (DD_TAISYOKU IS NULL OR DD_TAISYOKU > SYSDATE) ";
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                sql = sql
                  + "AND ((CD_SYOZOTEN = :CD_TENPO1 AND (DD_IDO IS NULL OR DD_IDO <= SYSDATE))"
                  + "  OR (MJ_KYSYZTNP = :CD_TENPO2 AND DD_IDO > SYSDATE)) ";
            }
            sql = sql + "ORDER BY CD_SYAIN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                command.Add(":CD_TENPO1", cdTenpo.PadRight(3));
                command.Add(":CD_TENPO2", cdTenpo.PadRight(3));
            }

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<StaffDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 最新入庫日を取得します。
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>最新入庫日</returns>
        public DateTime GetLastEnterTheShedDate(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT m18.DD_SAISINNK "
              + "FROM TVWL011T t11 "
              + "JOIN TVWL010T t10 "
              + "  ON t10.CD_HANBAITEN = t11.CD_HANBAITEN "
              + " AND t10.CD_CSTMR = t11.CD_CSTMR "
              + "JOIN TBAZ018M m18 "
              + "  ON m18.CD_HANBAITEN = t11.CD_HANBAITEN "
              + " AND m18.CD_KAISYA = t11.CD_KAISYA "
              + " AND m18.CD_OKYAKU = t10.CD_DCSTMR "
              + " AND m18.CD_NORIKUSI = t11.CD_NORIKUSI "
              + " AND m18.KB_NOSYASYU = t11.KB_NOSYASYU "
              + " AND m18.CD_NOGYOTAI = t11.CD_NOGYOTAI "
              + " AND m18.NO_NOSEIRI = t11.NO_NOSEIRI "
              + "WHERE t11.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t11.CD_VCL = :CD_VCL "
              + "  AND t11.CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            DateTime date = DateTime.MinValue;
            if (dt.Rows.Count == 1 && !dt.Rows[0].IsNull(0))
            {
                DateTime.TryParse(dt.Rows[0][0].ToString(), out date);
            }
            return date;
        }

        /// <summary>
        /// eケア情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="date">取得基準の日付</param>
        /// <returns>eケア情報</returns>
        public List<ECareDTO> GetECareList(string cdKaisya, decimal cdVcl, decimal cdCstmr, DateTime date)
        {
            string sql =
                "SELECT TVWL901T.DT_WNGHASEI "
              + "     , TVWL901T.MJ_WNGNAIYO "
              + "     , TVWL901T.MJ_SYSURL "
              + "     , TVWL901T.MJ_ITRURL "
              + "  FROM TVWL901T "
              + "  LEFT JOIN TVWL011T "
              + "    ON TVWL011T.CD_KAISYA = TVWL901T.CD_KAISYA "
              + "   AND TVWL011T.MJ_FRAMEKAT = TVWL901T.MJ_FRAMEKAT "
              + "   AND TVWL011T.NO_FRAME = TVWL901T.NO_FRAME "
              + " WHERE TVWL011T.CD_KAISYA = :CD_KAISYA "
              + "   AND TVWL011T.CD_VCL = :CD_VCL "
              + "   AND TVWL011T.CD_CSTMR = :CD_CSTMR "
              + "   AND TVWL901T.DT_WNGHASEI >= :DT_WNGHASEI "
              + " ORDER BY TVWL901T.DT_WNGHASEI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":DT_WNGHASEI", date.ToString("yyyyMMdd"));

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<ECareDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 来店目的リストを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public List<MokutekiDTO> GetMokutekiList(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT CD_MOKUTEKI, KB_MOKUTEKI, MJ_MOKUTEKI "
              + "FROM TVWL221M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND CD_TENPO = :CD_TENPO "
              + "  AND MJ_SRSIYO = '1' "
              + "  AND MJ_SIYO = '1' "
              + "ORDER BY TO_NUMBER(CD_MOKUTEKI) ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<MokutekiDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 入出庫区分マスタを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns></returns>
        public Dictionary<string, string> GetNyusyukkoMaster(string cdKaisya, string cdTenpo)
        {
            string sql =
                "SELECT CD_NYUSYUKKO, MJ_NYUSYUKKO "
              + "FROM TVWL105M "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND CD_TENPO = :CD_TENPO ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));

            var dt = new DataTable();
            this.Fill(dt, command);

            Dictionary<string, string> dict = new Dictionary<string, string>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (!dt.Rows[i].IsNull(1))
                {
                    var cd = dt.Rows[i][0].ToString();
                    var name = dt.Rows[i][1].ToString().Trim().Trim('　');
                    dict[cd] = name;
                }
            }
            return dict;
        }

        /// <summary>
        /// 予約IDを指定して予約情報を取得します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <returns></returns>
        public ReservationDTO GetReservation(decimal cdYoyaku)
        {
            string sql =
                "SELECT t101.CD_YOYAKU, t101.CD_SMBYOYAKU, "
              + "  t101.CD_KAISYA, t101.CD_TENPO, "
              + "  t101.CD_MOKUTEKI, t101.MJ_MOKUP, t101.CD_NYUSYUKKO, "
              + "  t101.MJ_DAISYAME, t101.MJ_MEM, CD_STATUS, "
              + "  t101.CD_VCL, t101.CD_CSTMR, "
              + "  t101.DT_YOYAKU, t101.TM_YOTEI, "
              + "  t101.DD_HKYOTEI, t101.TM_HKYOTEI, "
              + "  t101.DD_SGYOED, t101.TM_SGYOED, "
              + "  t101.KB_LYOYAKU "
              + "FROM TVWL101T t101 "
              + "WHERE t101.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t101.CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new ReservationDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 来店通知IDを指定して予約情報を取得します。
        /// </summary>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        public List<ReservationDTO> GetReservationList(decimal cdRtt)
        {
            string sql =
                "SELECT t101.CD_YOYAKU, t101.CD_SMBYOYAKU, "
              + "  t101.CD_KAISYA, t101.CD_TENPO, "
              + "  t101.CD_MOKUTEKI, t101.MJ_MOKUP, t101.CD_NYUSYUKKO, "
              + "  t101.MJ_DAISYAME, t101.MJ_MEM, CD_STATUS, "
              + "  t101.CD_VCL, t101.CD_CSTMR, "
              + "  t101.CD_RTT, t101.CD_TODOID, "
              + "  t101.DT_YOYAKU, t101.TM_YOTEI, "
              + "  t101.DD_HKYOTEI, t101.TM_HKYOTEI, "
              + "  t101.DD_SGYOED, t101.TM_SGYOED, "
              + "  t101.KB_LYOYAKU "
              + "FROM TVWL225T t225 "
              + "JOIN TVWL101T t101 "
              + "  ON t101.CD_HANBAITEN = t225.CD_HANBAITEN "
              + " AND t101.CD_VCL = t225.CD_VCL "
              + " AND t101.CD_CSTMR = t225.CD_CSTMR "
              + " AND (t101.CD_RTT IS NULL OR t101.CD_RTT = t225.CD_RTT) "
              + " AND t101.DT_YOYAKU = :DT_YOYAKU "
              + " AND (t101.KB_DELETE IS NULL OR t101.KB_DELETE = '0') "
              + "WHERE t225.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t225.CD_RTT = :CD_RTT "
              + "ORDER BY t101.TM_YOTEI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_YOYAKU", DateTime.Now.ToString("yyyyMMdd"));
            command.Add(":CD_RTT", cdRtt);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<ReservationDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 来店通知IDを指定して受付ステータスを取得します
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>受付ステータス</returns>
        public string GetRaitenUkestCd(decimal cdRtt)
        {
            string sql =
                "SELECT CD_UKEST "
              + "FROM TVWL225T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            return dt.Rows[0].Field<string>(0);
        }

        /// <summary>
        /// 来店通知IDを指定して来店目的を取得します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <returns>来店目的を設定した予約情報</returns>
        public ReservationDTO GetRaitenMokuteki(decimal cdRtt)
        {
            string sql =
                "SELECT CD_UMOKUTEKI CD_MOKUTEKI, MJ_UMOKUTEKI MJ_MOKUP, MJ_MEM "
              + "FROM TVWL225T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new ReservationDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 予約IDを採番して取得します。
        /// </summary>
        /// <returns>予約ID</returns>
        public decimal GetYoyakuId()
        {
            string sql = "SELECT TVWL101S.NEXTVAL AS CD_YOYAKU FROM DUAL ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;

            var dt = new DataTable();
            this.Fill(dt, command);

            return Convert.ToDecimal(dt.Rows[0][0]);
        }

        /// <summary>
        /// 予約情報を作成します。
        /// </summary>
        /// <param name="reserve"></param>
        /// <param name="cdUserCstmr"></param>
        public void CreateReservation(ReservationDTO reserve, decimal cdUserCstmr)
        {
            string sql =
                "INSERT INTO TVWL101T ( "
              + "CD_HANBAITEN, "
              + "CD_YOYAKU, "
              + "CD_KAISYA, "
              + "CD_TENPO, "
              + "CD_OKYAKU, "
              + "DT_YOYAKU, "
              + "TM_YOTEI, "
              + "KN_OKYAKUSE, "
              + "KN_OKYAKUME, "
              + "KJ_OKYAKUM1, "
              + "CD_NORIKUSI, "
              + "KJ_RIKUSIM, "
              + "KB_NOSYASYU, "
              + "CD_NOGYOTAI, "
              + "CD_NOGYOTAID, "
              + "NO_NOSEIRI, "
              + "MJ_SYAMEI, "
              + "KJ_COLOR, "
              + "CD_MOKUTEKI, "
              + "MJ_MOKUA, "
              + "MJ_MOKUP, "
              + "CD_NYUSYUKKO, "
              + "KJ_HANTENPO, "
              + "KJ_TANTO, "
              + "MJ_MEM, "
              + "MJ_SIYOSYA, "
              + "CD_STATUS, "
              + "CD_VCL, "
              + "CD_CSTMR, "
              + "CD_TNTSC, "
              + "NO_TEL, "
              + "KB_EXTBIRTH, "
              + "KB_EXTECARE, "
              + "KB_EXTVIP, "
              + "KB_LYOYAKU, "
              + "DT_SAKUSEI, "
              + "DT_KOSIN, "
              + "CD_SKSISYA, "
              + "CD_KSNSYA, "
              + "CD_SKSIKINO, "
              + "CD_KSNKINO "
              + ") "
              + "SELECT "
              + "t101.CD_HANBAITEN, "
              + "t101.CD_YOYAKU, "
              + "t101.CD_KAISYA, "
              + "t101.CD_TENPO, "
              + "t010.CD_DCSTMR, "
              + "t101.DT_YOYAKU, "
              + "t101.TM_YOTEI, "
              + "t010.KN_OKYAKUSE, "
              + "t010.KN_OKYAKUME, "
              + "t010.KJ_OKYAKUM, "
              + "t011.CD_NORIKUSI, "
              + "t011.KJ_RIKUSIM, "
              + "t011.KB_NOSYASYU, "
              + "t011.CD_NOGYOTAI, "
              + "t011.CD_NOGYOTAID, "
              + "t011.NO_NOSEIRI, "
              + "t011.MJ_SYAMEI, "
              + "t011.MJ_COLOR, "
              + "t101.CD_MOKUTEKI, "
              + "t101.MJ_MOKUP, "
              + "t101.MJ_MOKUP, "
              + "t101.CD_NYUSYUKKO, "
              + "RTRIM(TRIM(m201.KJ_TENTANMS), '　'), "
              + "SUBSTR(v224.KJ_SYAINMEI,0 ,INSTR(TO_MULTI_BYTE(v224.KJ_SYAINMEI), '　')), "
              + "t101.MJ_MEM, "
              + "SUBSTRB(u010.KJ_OKYAKUM, 1, 60), "
              + "t101.CD_STATUS, "
              + "t101.CD_VCL, "
              + "t101.CD_CSTMR, "
              + "t010.CD_STAFF, "
              + "t010.NO_TEL, "
              + "t101.KB_EXTBIRTH, "
              + "t101.KB_EXTECARE, "
              + "t101.KB_EXTVIP, "
              + "t101.KB_LYOYAKU, "
              + "t101.DT_SAKUSEI, "
              + "t101.DT_SAKUSEI, "
              + "t101.CD_SKSISYA, "
              + "t101.CD_SKSISYA, "
              + "t101.CD_SKSIKINO, "
              + "t101.CD_SKSIKINO "
              + "FROM  "
              + "(SELECT DISTINCT "
              + ":CD_HANBAITEN CD_HANBAITEN, "
              + ":CD_YOYAKU CD_YOYAKU, "
              + ":CD_KAISYA CD_KAISYA, "
              + ":CD_TENPO CD_TENPO, "
              + ":DT_YOYAKU DT_YOYAKU, "
              + ":TM_YOTEI TM_YOTEI, "
              + ":CD_MOKUTEKI CD_MOKUTEKI, "
              + ":MJ_MOKUP MJ_MOKUP, "
              + ":CD_NYUSYUKKO CD_NYUSYUKKO, "
              + ":MJ_MEM MJ_MEM, "
              + ":CD_STATUS CD_STATUS, "
              + ":CD_VCL CD_VCL, "
              + ":CD_CSTMR CD_CSTMR, "
              + ":CD_USER_CSTMR CD_USER_CSTMR, "
              + ":KB_EXTBIRTH KB_EXTBIRTH, "
              + ":KB_EXTECARE KB_EXTECARE, "
              + ":KB_EXTVIP KB_EXTVIP, "
              + "'1' KB_LYOYAKU, "
              + "SYSDATE DT_SAKUSEI, "
              + ":CD_SKSISYA CD_SKSISYA, "
              + ":CD_SKSIKINO CD_SKSIKINO "
              + "FROM DUAL ) t101 "
              + "LEFT JOIN TVWL010T t010 "
              + "ON t010.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "AND t010.CD_CSTMR = t101.CD_CSTMR "
              + "LEFT JOIN TVWL010T u010 "
              + "ON u010.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "AND u010.CD_CSTMR = t101.CD_USER_CSTMR "
              + "LEFT JOIN TVWL011T t011 "
              + "ON t011.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "AND t011.CD_VCL = t101.CD_VCL "
              + "AND t011.CD_CSTMR = t101.CD_CSTMR "
              + "LEFT JOIN TBV0200M m200 "
              + "ON m200.CD_HANBAITEN = t011.CD_HANKAISY "
              + "LEFT JOIN TBV0201M m201 "
              + "ON m201.CD_HANBAITEN = m200.CD_HANBAITEN "
              + "AND m201.CD_KAISYA = m200.CD_KAISYA "
              + "AND m201.CD_TENPO = t011.CD_HANTENPO "
              + "LEFT JOIN TVWL224V v224 "
              + "ON v224.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "AND v224.CD_KAISYA = t101.CD_KAISYA "
              + "AND v224.CD_SYAIN = t010.CD_STAFF ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", reserve.CdYoyaku);
            command.Add(":CD_KAISYA", reserve.CdKaisya);
            command.Add(":CD_TENPO", reserve.CdTenpo);
            command.Add(":DT_YOYAKU", reserve.DtYoyaku);
            command.Add(":TM_YOTEI", reserve.TmYotei);
            command.Add(":CD_MOKUTEKI", reserve.CdMokuteki);
            command.Add(":MJ_MOKUP", reserve.MjMokup);
            command.Add(":CD_NYUSYUKKO", reserve.CdNyushukko);
            command.Add(":MJ_MEM", reserve.MjMem);
            command.Add(":CD_STATUS", "01");
            command.Add(":CD_VCL", reserve.CdVcl);
            command.Add(":CD_CSTMR", reserve.CdCstmr);
            command.Add(":CD_USER_CSTMR", cdUserCstmr);
            command.Add(":KB_EXTBIRTH", reserve.KbExtbirth);
            command.Add(":KB_EXTECARE", reserve.KbExtecare);
            command.Add(":KB_EXTVIP", reserve.KbExtvip);
            command.Add(":CD_SKSISYA", this.UserId);
            command.Add(":CD_SKSIKINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 予約情報を更新します。
        /// </summary>
        /// <param name="reserve"></param>
        public void UpdateReservation(ReservationDTO reserve)
        {
            string sql =
                "UPDATE TVWL101T SET "
              + "  DT_YOYAKU = :DT_YOYAKU, "
              + "  TM_YOTEI = :TM_YOTEI, "
              + "  CD_MOKUTEKI = :CD_MOKUTEKI, "
              + "  MJ_MOKUA = :MJ_MOKUA, "
              + "  MJ_MOKUP = :MJ_MOKUP, "
              + "  CD_NYUSYUKKO = :CD_NYUSYUKKO, "
              + "  MJ_MEM = :MJ_MEM, "
              + "  DT_KOSIN = SYSDATE, "
              + "  CD_KSNSYA = :CD_KSNSYA, "
              + "  CD_KSNKINO = :CD_KSNKINO "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_YOYAKU", reserve.DtYoyaku);
            command.Add(":TM_YOTEI", reserve.TmYotei);
            command.Add(":CD_MOKUTEKI", reserve.CdMokuteki);
            command.Add(":MJ_MOKUA", reserve.MjMokup);
            command.Add(":MJ_MOKUP", reserve.MjMokup);
            command.Add(":CD_NYUSYUKKO", reserve.CdNyushukko);
            command.Add(":MJ_MEM", reserve.MjMem);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_YOYAKU", reserve.CdYoyaku);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 予約の顧客情報を更新します。
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="date"></param>
        public void UpdateReservationPerson(decimal cdVcl, decimal cdCstmr, DateTime date)
        {
            string sql =
                "UPDATE TVWL101T upt SET ( "
              + "KN_OKYAKUSE, "
              + "KN_OKYAKUME, "
              + "KJ_OKYAKUM1, "
              + "MJ_SIYOSYA, "
              + "KJ_TANTO, "
              + "CD_TNTSC, "
              + "NO_TEL "
              + ") = ( "
              + "SELECT DISTINCT "
              + "t010.KN_OKYAKUSE, "
              + "t010.KN_OKYAKUME, "
              + "SUBSTRB(t010.KJ_OKYAKUM, 1, 60), "
              + "SUBSTRB(u010.KJ_OKYAKUM, 1, 60), "
              + "SUBSTR(v224.KJ_SYAINMEI,0 ,INSTR(TO_MULTI_BYTE(v224.KJ_SYAINMEI), '　')), "
              + "t010.CD_STAFF, "
              + "t010.NO_TEL "
              + "FROM TVWL101T t101 "
              + "LEFT JOIN TVWL010T t010 "
              + "ON t010.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "AND t010.CD_CSTMR = t101.CD_CSTMR "
              + "LEFT JOIN TVWL013T t013 "
              + "ON t013.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "AND t013.CD_VCL = t101.CD_VCL "
              + "AND t013.CD_CSTMR = t101.CD_CSTMR "
              + "AND t013.CD_KANRENCSTMR <> t101.CD_CSTMR "
              + "AND t013.KB_ZOKUGARA = '0' "
              + "LEFT JOIN TVWL010T u010 "
              + "ON u010.CD_HANBAITEN = t013.CD_HANBAITEN "
              + "AND u010.CD_CSTMR = t013.CD_KANRENCSTMR "
              + "LEFT JOIN TVWL224V v224 "
              + "ON v224.CD_HANBAITEN = t101.CD_HANBAITEN "
              + "AND v224.CD_KAISYA = t101.CD_KAISYA "
              + "AND v224.CD_SYAIN = t010.CD_STAFF "
              + "WHERE t101.CD_HANBAITEN = upt.CD_HANBAITEN "
              + "AND t101.DT_YOYAKU = upt.DT_YOYAKU "
              + "AND t101.CD_VCL = upt.CD_VCL "
              + "AND t101.CD_CSTMR = upt.CD_CSTMR "
              + ") "
              + "WHERE upt.CD_HANBAITEN = :CD_HANBAITEN "
              + "AND upt.DT_YOYAKU >= :DT_YOYAKU "
              + "AND upt.CD_VCL = :CD_VCL "
              + "AND upt.CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_YOYAKU", date.ToString("yyyyMMdd"));
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 予約の車両情報を更新します。
        /// </summary>
        /// <param name="cdVcl"></param>
        /// <param name="cdCstmr"></param>
        /// <param name="date"></param>
        public void UpdateReservationCar(decimal cdVcl, decimal cdCstmr, DateTime date)
        {
            string sql =
                "UPDATE TVWL101T upt SET ( "
              + "CD_NORIKUSI, "
              + "KJ_RIKUSIM, "
              + "KB_NOSYASYU, "
              + "CD_NOGYOTAI, "
              + "CD_NOGYOTAID, "
              + "NO_NOSEIRI, "
              + "MJ_SYAMEI, "
              + "CD_COLOR "
              + ") = ( "
              + "SELECT "
              + "t011.CD_NORIKUSI, "
              + "t011.KJ_RIKUSIM, "
              + "t011.KB_NOSYASYU, "
              + "t011.CD_NOGYOTAI, "
              + "t011.CD_NOGYOTAID, "
              + "t011.NO_NOSEIRI, "
              + "t011.MJ_SYAMEI, "
              + "t011.MJ_COLOR "
              + "FROM TVWL011T t011 "
              + "WHERE t011.CD_HANBAITEN = upt.CD_HANBAITEN "
              + "AND t011.CD_VCL = upt.CD_VCL "
              + "AND t011.CD_CSTMR = upt.CD_CSTMR "
              + ") "
              + "WHERE upt.CD_HANBAITEN = :CD_HANBAITEN "
              + "AND upt.DT_YOYAKU >= :DT_YOYAKU "
              + "AND upt.CD_VCL = :CD_VCL "
              + "AND upt.CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_YOYAKU", date.ToString("yyyyMMdd"));
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 予約の作業終了日時を更新します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="date">作業終了日付</param>
        /// <param name="time">作業終了時刻</param>
        public void UpdateReservationWorkEnd(decimal cdYoyaku, string date, string time)
        {
            string sql =
                "UPDATE TVWL101T SET "
              + "DD_HKYOTEI = :DD_HKYOTEI, "
              + "TM_HKYOTEI = :TM_HKYOTEI, "
              + "DD_SGYOED = :DD_SGYOED, "
              + "TM_SGYOED = :TM_SGYOED "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_YOYAKU = :CD_YOYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":DD_HKYOTEI", date);
            command.Add(":TM_HKYOTEI", time);
            command.Add(":DD_SGYOED", date);
            command.Add(":TM_SGYOED", time);
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// ToDoリストを取得します。
        /// </summary>
        /// <param name="cdTodoId">ToDoリストID</param>
        /// <returns>ToDoリスト</returns>
        public List<TodoDTO> GetTodoList(decimal cdTodoId)
        {
            string sql =
                "SELECT CD_TODOID, CD_KOTEI, CD_RNBAN, MJ_NAIYO, MJ_TUTI, CD_SYAIN, "
              + "DT_SAKUSEI, DT_KOSIN, CD_SKSISYA, CD_KSNSYA, CD_SKSIKINO, CD_KSNKINO "
              + "FROM TVWL014T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_TODOID = :CD_TODOID "
              + "ORDER BY CD_KOTEI, CD_RNBAN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_TODOID", cdTodoId);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<TodoDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 予約と来店通知が関連づいているか判定します。
        /// </summary>
        /// <param name="cdYoyaku"></param>
        /// <param name="cdRtt"></param>
        /// <returns></returns>
        public bool IsConnected(decimal cdYoyaku, decimal cdRtt)
        {
            string sql =
                "SELECT CD_YOYAKU "
              + "FROM TVWL101T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_YOYAKU = :CD_YOYAKU "
              + "  AND CD_RTT = :CD_RTT ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);
            command.Add(":CD_RTT", cdRtt);

            var dt = new DataTable();
            this.Fill(dt, command);

            return (dt.Rows.Count > 0);
        }

        /// <summary>
        /// ToDoリストIDを採番して取得します。
        /// </summary>
        /// <returns>ToDoリストID</returns>
        public decimal GetTodoId()
        {
            string sql = "SELECT TVWL014S.NEXTVAL AS CD_TODOID FROM DUAL ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;

            var dt = new DataTable();
            this.Fill(dt, command);

            return Convert.ToDecimal(dt.Rows[0][0]);
        }

        /// <summary>
        /// ToDoリストを削除します。
        /// </summary>
        /// <param name="cdTodoId">ToDoリストID</param>
        public void DeleteTodoList(decimal cdTodoId)
        {
            string sql = "DELETE TVWL014T "
                + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
                + "AND CD_TODOID = :CD_TODOID ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_TODOID", cdTodoId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 指定された連番より大きいToDoリストを削除します。
        /// </summary>
        /// <param name="cdTdodId"></param>
        /// <param name="cdKotei"></param>
        /// <param name="cdRnban"></param>
        public void DeleteUnnecessaryTodoList(decimal cdTodoId, string cdKotei, string cdRnban)
        {
            string sql =
                "DELETE TVWL014T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_TODOID = :CD_TODOID "
              + "  AND CD_KOTEI = :CD_KOTEI "
              + "  AND CD_RNBAN > :CD_RNBAN ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_TODOID", cdTodoId);
            command.Add(":CD_KOTEI", cdKotei);
            command.Add(":CD_RNBAN", cdRnban);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// ToDoリストを更新します。
        /// </summary>
        /// <param name="todo">ToDoリスト</param>
        public void UpdateTodoList(TodoDTO todo)
        {
            string sql =
                "MERGE INTO TVWL014T "
              + "USING ( SELECT "
              + "  :CD_HANBAITEN CD_HANBAITEN, "
              + "  :CD_TODOID CD_TODOID, "
              + "  :CD_KOTEI CD_KOTEI, "
              + "  :CD_RNBAN CD_RNBAN, "
              + "  :MJ_NAIYO MJ_NAIYO, "
              + "  :MJ_TUTI MJ_TUTI, "
              + "  :CD_SYAIN CD_SYAIN, "
              + "  :CD_SYA CD_SYA, "
              + "  :CD_KINO CD_KINO "
              + "FROM DUAL) t "
              + "ON ( TVWL014T.CD_HANBAITEN = t.CD_HANBAITEN"
              + " AND TVWL014T.CD_TODOID = t.CD_TODOID "
              + " AND TVWL014T.CD_KOTEI = t.CD_KOTEI "
              + " AND TVWL014T.CD_RNBAN = t.CD_RNBAN ) "
              + "WHEN MATCHED THEN "
              + "UPDATE SET "
              + "  MJ_NAIYO = t.MJ_NAIYO, "
              + "  MJ_TUTI = t.MJ_TUTI, "
              + "  CD_SYAIN = t.CD_SYAIN, "
              + "  DT_KOSIN = SYSDATE, "
              + "  CD_KSNSYA = t.CD_SYA, "
              + "  CD_KSNKINO = t.CD_KINO "
              + "WHEN NOT MATCHED THEN "
              + "INSERT ( "
              + "  CD_HANBAITEN, "
              + "  CD_TODOID, "
              + "  CD_KOTEI, "
              + "  CD_RNBAN, "
              + "  MJ_NAIYO, "
              + "  MJ_TUTI, "
              + "  CD_SYAIN, "
              + "  DT_SAKUSEI, "
              + "  CD_SKSISYA, "
              + "  CD_SKSIKINO "
              + ") VALUES ( "
              + "  t.CD_HANBAITEN, "
              + "  t.CD_TODOID, "
              + "  t.CD_KOTEI, "
              + "  t.CD_RNBAN, "
              + "  t.MJ_NAIYO, "
              + "  t.MJ_TUTI, "
              + "  t.CD_SYAIN, "
              + "  SYSDATE, "
              + "  t.CD_SYA, "
              + "  t.CD_KINO "
              + ") ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_TODOID", todo.CdTodoid);
            command.Add(":CD_KOTEI", todo.CdKotei);
            command.Add(":CD_RNBAN", todo.CdRnban);
            command.Add(":MJ_NAIYO", todo.MjNaiyo);
            command.Add(":MJ_TUTI", todo.MjTuti);
            command.Add(":CD_SYAIN", todo.CdSyain);
            command.Add(":CD_SYA", this.UserId);
            command.Add(":CD_KINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店予定リストのToDoリストIDを更新します。
        /// </summary>
        /// <param name="cdYoyaku">予約ID</param>
        /// <param name="cdTodoId">ToDoリストID</param>
        public void UpdateReservationListTodoId(decimal cdYoyaku, decimal? cdTodoId)
        {
            string sql =
                "UPDATE TVWL101T SET "
              + " CD_TODOID = :CD_TODOID, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + " AND CD_YOYAKU = :CD_YOYAKU ";
            if (cdTodoId.HasValue)
            {
                sql = sql + "AND (CD_TODOID IS NULL OR CD_TODOID <> :CD_TODOID2)";
            }
            else
            {
                sql = sql + "AND CD_TODOID IS NOT NULL ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", cdTodoId.HasValue ? (object)cdTodoId : DBNull.Value);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_YOYAKU", cdYoyaku);
            if (cdTodoId.HasValue)
            {
                command.Add(":CD_TODOID2", cdTodoId);
            }

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 来店通知のToDoリストIDを更新します。
        /// </summary>
        /// <param name="cdRtt">来店通知ID</param>
        /// <param name="cdTodoId">ToDoリストID</param>
        public void UpdateRaitenTsuchiListTodoId(decimal cdRtt, decimal? cdTodoId)
        {
            string sql =
                "UPDATE TVWL225T SET "
              + " CD_TODOID = :CD_TODOID, "
              + " DT_KOSIN = SYSDATE, "
              + " CD_KSNSYA = :CD_KSNSYA, "
              + " CD_KSNKINO = :CD_KSNKINO "
              + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + " AND CD_RTT = :CD_RTT ";
            if (cdTodoId.HasValue)
            {
                sql = sql + "AND (CD_TODOID IS NULL OR CD_TODOID <> :CD_TODOID2)";
            }
            else
            {
                sql = sql + "AND CD_TODOID IS NOT NULL ";
            }

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_TODOID", cdTodoId.HasValue ? (object)cdTodoId : DBNull.Value);
            command.Add(":CD_KSNSYA", this.UserId);
            command.Add(":CD_KSNKINO", this.ProgramId);
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_RTT", cdRtt);
            if (cdTodoId.HasValue)
            {
                command.Add(":CD_TODOID2", cdTodoId);
            }

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// おもてなし_車両基本を取得する
        // ※更新時に全データをAPIに渡す必要があるため、画面部品に関係無いデータも全て取得
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public CustomerDetailsCarDTO GetCustomerDetailsCar(decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                " SELECT CD_VCL "
              + "      , CD_CSTMR "
              + "      , CD_KAISYA "
              + "      , CD_NORIKUSI "
              + "      , KJ_RIKUSIM "
              + "      , KB_NOSYASYU "
              + "      , CD_NOGYOTAI "
              + "      , CD_NOGYOTAID "
              + "      , NO_NOSEIRI "
              + "      , MJ_SYAMEI "
              + "      , MJ_COLOR "
              + "      , DD_SYOTORO "
              + "      , CD_HANKAISY "
              + "      , CD_HANTENPO "
              + "      , MJ_FRAMEKAT "
              + "      , NO_FRAME "
              + "      , KB_SYUTOKU "
              + "      , KB_TEMP "
              + "   FROM TVWL011T "
              + "  WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "    AND CD_VCL = :CD_VCL "
              + "    AND CD_CSTMR = :CD_CSTMR ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);
            
            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            var dto = new CustomerDetailsCarDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);
            return dto;
        }

        /// <summary>
        /// 留意事項を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>留意事項</returns>
        public List<CautionDTO> GetCautionList(string cdKaisya, string cdTenpo, decimal cdVcl, decimal cdCstmr)
        {
            string sql =
                "SELECT CD_RYUI, CD_KAISYA, CD_TENPO, "
              + "CD_VCL, CD_CSTMR, CD_KOTEI, MJ_RYUUI "
              + "FROM TVWL012T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA "
              + "  AND (CD_TENPO IS NULL";
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                sql = sql + " OR CD_TENPO = : CD_TENPO";
            }
            sql = sql + ") "
              + "  AND CD_VCL = :CD_VCL "
              + "  AND CD_CSTMR = :CD_CSTMR "
              + "ORDER BY CD_KOTEI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            if (!string.IsNullOrEmpty(cdTenpo))
            {
                command.Add(":CD_TENPO", cdTenpo.PadRight(3));
            }
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            var list = new List<CautionDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);
            return list;
        }

        /// <summary>
        /// 重要メモを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns></returns>
        public string GetZyuyoMemo(string cdKaisya, decimal cdCstmr)
        {
            string sql =
                "SELECT g00.MJ_ZYUYOMEM "
              + "FROM TVWL010T t10 "
              + "JOIN TBTEC00G g00 "
              + "  ON g00.CD_HANBAITEN = t10.CD_HANBAITEN "
              + " AND g00.CD_KAISYA = t10.CD_KAISYA "
              + " AND g00.CD_OKYAKU = t10.CD_DCSTMR "
              + " AND g00.MJ_ZYUYOMEM IS NOT NULL "
              + "WHERE t10.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t10.CD_KAISYA = :CD_KAISYA "
              + "  AND t10.CD_CSTMR = :CD_CSTMR "
              + "ORDER BY g00.DD_JYMTKYMD, g00.TM_SAKUSEI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_CSTMR", cdCstmr);

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    sb.AppendLine(dt.Rows[i].Field<string>(0));
                }
                return sb.ToString();
            }

            return string.Empty;
        }

        /// <summary>
        /// SMBメモを取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="date">対象日</param>
        /// <returns>SMBメモ</returns>
        public string GetSmbMemo(string cdKaisya, decimal cdVcl, decimal cdCstmr, DateTime date)
        {
            DateTime st = date.Date;
            DateTime ed = st.AddDays(1);
            string sql =
                "SELECT g01.MJ_YOYKMEMO "
              + "FROM TVWL011T t11 "
              + "JOIN TVWL010T t10 "
              + "  ON t10.CD_HANBAITEN = t11.CD_HANBAITEN "
              + " AND t10.CD_CSTMR = t11.CD_CSTMR "
              + "JOIN TBSA001G g01 "
              + "  ON g01.CD_HANBAITEN = t11.CD_HANBAITEN "
              + " AND g01.CD_KAISYA = t11.CD_KAISYA "
              + " AND g01.CD_OKYAKU = t10.CD_DCSTMR "
              + " AND g01.CD_NORIKUSI = t11.CD_NORIKUSI "
              + " AND g01.KB_NOSYASYU = t11.KB_NOSYASYU "
              + " AND g01.CD_NOGYOTAI = t11.CD_NOGYOTAI "
              + " AND g01.NO_NOSEIRI = t11.NO_NOSEIRI "
              + " AND g01.MJ_SAKUJYO = '0' "
              + " AND g01.KB_CANCEL = '0' "
              + " AND g01.MJ_YOYKMEMO IS NOT NULL "
              + "WHERE t11.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t11.CD_KAISYA = :CD_KAISYA "
              + "  AND t11.CD_VCL = :CD_VCL "
              + "  AND t11.CD_CSTMR = :CD_CSTMR "
              + "  AND g01.DT_NYUUKOYT >= :DT_NYUUKOYT_ST "
              + "  AND g01.DT_NYUUKOYT < :DT_NYUUKOYT_ED "
              + "ORDER BY g01.DT_NYUUKOYT, g01.DT_SAKUSEI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":DT_NYUUKOYT_ST", date.Date);
            command.Add(":DT_NYUUKOYT_ED", date.Date.AddDays(1));

            var dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                return dt.Rows[0].Field<string>(0);
            }

            return string.Empty;
        }

        /// <summary>
        /// 留意事項を削除します。
        /// </summary>
        /// <param name="caution"></param>
        public void DeleteCautionList(CautionDTO caution)
        {
            string sql =
                "DELETE TVWL012T "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "AND CD_KAISYA = :CD_KAISYA ";
            if (string.IsNullOrEmpty(caution.CdTenpo))
            {
                sql = sql + "AND CD_TENPO IS NULL ";
            }
            else
            {
                sql = sql + "AND CD_TENPO = :CD_TENPO ";
            }
            sql = sql
              + "  AND CD_VCL = :CD_VCL "
              + "  AND CD_CSTMR = :CD_CSTMR "
              + "  AND CD_KOTEI = :CD_KOTEI ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", caution.CdKaisya.PadRight(2));
            if (!string.IsNullOrEmpty(caution.CdTenpo))
            {
                command.Add(":CD_TENPO", caution.CdTenpo.PadRight(3));
            }
            command.Add(":CD_VCL", caution.CdVcl);
            command.Add(":CD_CSTMR", caution.CdCstmr);
            command.Add(":CD_KOTEI", caution.CdKotei);

            this.ExecuteNonQuery(command);
        }

        /// <summary>
        /// 留意事項を更新します。
        /// </summary>
        /// <param name="caution"></param>
        public void UpdateCautionList(CautionDTO caution)
        {
            // MERGE INTO 文では既存データを更新するだけでも
            // シーケンス(TVWL012S)の値が進み欠番が発生するので、
            // UPDATE と INSERT に分ける

            string updateSql = 
                "UPDATE TVWL012T SET "
              + "  MJ_RYUUI = :MJ_RYUUI, "
              + "  DT_KOSIN = SYSDATE, "
              + "  CD_KSNSYA = :CD_SYA, "
              + "  CD_KSNKINO = :CD_KINO "
              + "WHERE CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND CD_KAISYA = :CD_KAISYA ";
            if (string.IsNullOrEmpty(caution.CdTenpo))
            {
                updateSql += "AND CD_TENPO IS NULL ";
            }
            else
            {
                updateSql += "AND CD_TENPO = :CD_TENPO ";
            }
            updateSql = updateSql
              + "  AND CD_VCL = :CD_VCL "
              + "  AND CD_CSTMR = :CD_CSTMR "
              + "  AND CD_KOTEI = :CD_KOTEI ";

            DbCommand updateCommand = this.Connection.CreateCommand();
            updateCommand.CommandText = updateSql;
            updateCommand.Add(":CD_HANBAITEN", this.HanbaitenCd);
            updateCommand.Add(":MJ_RYUUI", caution.MjRyuui);
            updateCommand.Add(":CD_SYA", this.UserId);
            updateCommand.Add(":CD_KINO", this.ProgramId);
            updateCommand.Add(":CD_KAISYA", caution.CdKaisya);
            if (!string.IsNullOrEmpty(caution.CdTenpo))
            {
                updateCommand.Add(":CD_TENPO", caution.CdTenpo);
            }
            updateCommand.Add(":CD_VCL", caution.CdVcl);
            updateCommand.Add(":CD_CSTMR", caution.CdCstmr);
            updateCommand.Add(":CD_KOTEI", caution.CdKotei);

            if (this.ExecuteNonQuery(updateCommand) > 0)
            {
                return;
            }

            string insertSql =
                "INSERT INTO TVWL012T ( "
              + "  CD_HANBAITEN, "
              + "  CD_RYUI, "
              + "  CD_KAISYA, "
              + "  CD_TENPO, "
              + "  CD_VCL, "
              + "  CD_CSTMR, "
              + "  CD_KOTEI, "
              + "  MJ_RYUUI, "
              + "  DT_SAKUSEI, "
              + "  CD_SKSISYA, "
              + "  CD_SKSIKINO "
              + ") VALUES ( "
              + "  :CD_HANBAITEN, "
              + "  TVWL012S.NEXTVAL, "
              + "  :CD_KAISYA, "
              + "  :CD_TENPO, "
              + "  :CD_VCL, "
              + "  :CD_CSTMR, "
              + "  :CD_KOTEI, "
              + "  :MJ_RYUUI, "
              + "  SYSDATE, "
              + "  :CD_SYA, "
              + "  :CD_KINO "
              + ") ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = insertSql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", caution.CdKaisya);
            command.Add(":CD_TENPO", caution.CdTenpo);
            command.Add(":CD_VCL", caution.CdVcl);
            command.Add(":CD_CSTMR", caution.CdCstmr);
            command.Add(":CD_KOTEI", caution.CdKotei);
            command.Add(":MJ_RYUUI", caution.MjRyuui);
            command.Add(":CD_SYA", this.UserId);
            command.Add(":CD_KINO", this.ProgramId);

            this.ExecuteNonQuery(command);
        }
        /// <summary>
        /// LTCフラグをONにする
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="ltcFlag">来店者メモ</param>
        /// <returns>更新件数</returns>
        public int UpdateLtcFlag(decimal cdCstmr, string ltcFlag)
        {
            int ret = 0;
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" UPDATE TVWL010T ");
                    sql.AppendLine("    SET KB_LTC  = :KB_LTC ");
                    sql.AppendLine("      ,DT_KOSIN = SYSDATE");
                    sql.AppendLine("     ,CD_KSNSYA = :CD_KSNSYA");
                    sql.AppendLine("     ,CD_KSNKINO = :CD_KSNKINO");
                    sql.AppendLine("  WHERE CD_HANBAITEN = :CD_HANBAITEN ");
                    sql.AppendLine("    AND CD_CSTMR   = :CD_CSTMR ");
                    command.CommandText = sql.ToString();
                    // パラメータ構築
                    command.Add(":KB_LTC", ltcFlag ?? string.Empty);
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_KSNSYA", this.UserId);
                    command.Add(":CD_KSNKINO", this.ProgramId);
                    ret = this.ExecuteNonQuery(command);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                Log.Error(ex.StackTrace);
            }

            return ret;

        }
        /// <summary>
        /// LTCフラグ取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns>LTCフラグ</returns>
        public string GetLtcFlag(decimal cdCstmr, string kaisyaCd)
        {
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" SELECT    KB_LTC");
                    sql.AppendLine("      FROM  TVWL010T");
                    sql.AppendLine("     WHERE CD_HANBAITEN   = :CD_HANBAITEN ");
                    sql.AppendLine("     AND CD_CSTMR   = :CD_CSTMR ");
                    sql.AppendLine("     AND CD_KAISYA   = :CD_KAISYA");
                    command.CommandText = sql.ToString();
                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_CSTMR", cdCstmr);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    var dt = new DataTable();
                    this.Fill(dt, command);

                    if (dt.Rows.Count > 0)
                    {
                        return dt.Rows[0].Field<string>(0);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                Log.Error(ex.StackTrace);
            }
            return null;
        }
        /// <summary>
        /// LTCフラグ取得
        /// </summary>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <returns>LTCフラグ</returns>
        public List<TVWL010TDTO> GetLtcFlag(List<string> cdCstmr, string kaisyaCd)
        {
            try
            {
                using (DbCommand command = this.Connection.CreateCommand())
                {
                    // SQL構築
                    StringBuilder sql = new StringBuilder();
                    sql.AppendLine(" SELECT  CD_CSTMR ");
                    sql.AppendLine(" , CD_DCSTMR");
                    sql.AppendLine(" , KB_LTC");
                    sql.AppendLine("      FROM  TVWL010T");
                    sql.AppendLine("     WHERE CD_HANBAITEN = :CD_HANBAITEN");
                    sql.AppendLine("     AND CD_CSTMR IN (");
                    for (int i = 0; i < cdCstmr.Count; i++)
                    {
                        sql.Append(cdCstmr[i].ToString());
                        if (i < cdCstmr.Count - 1)
                        {
                            sql.Append(", ");
                        }
                    }
                    sql.AppendLine("  )    AND CD_KAISYA   = :CD_KAISYA");
                    command.CommandText = sql.ToString();
                    // パラメータ構築
                    command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                    command.Add(":CD_KAISYA", kaisyaCd);
                    var dt = new DataTable();
                    this.Fill(dt, command);

                    var list = new List<TVWL010TDTO>();
                    CommonUtil.SetDTOListValueFromDataTable(list, dt);
                    return list;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex);
                Log.Error(ex.StackTrace);
            }
            return null;
        }
    }
}
