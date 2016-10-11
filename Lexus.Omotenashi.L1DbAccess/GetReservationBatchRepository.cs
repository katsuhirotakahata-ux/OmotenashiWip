using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L1DbAccess
{
    class GetReservationBatchRepository : BaseRepository, IGetReservationBatchRepository
    {
        #region コンストラクタ
        public GetReservationBatchRepository(string programId, string userId, DbConnection connection)
            : base(programId, userId, connection)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 渡された文字列に法人名がある場合、略称に置換して返します。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Kaisya">検索開始日</param>
        /// <param name="CD_Kaisya">検索終了日</param>
        /// <returns>検索した他シスＤＢのリスト</returns>
        public List<GetReservationBatchDTO> GetReservationBatch(string CD_Kaisya, string CD_Tenpo, string DD_SearchSt,string DD_SearchEd)
        {
            StringBuilder sb = new StringBuilder();

            DataTable dt = new DataTable();
            DbCommand command = this.Connection.CreateCommand();
            //Log.Trace("programId.." + this.ProgramId);

            //検索の引数は「CD_Kaisya（会社コード）」、「CD_Tenpo（店舗コード）」、「CD_Bland（ブランド販売店コード）」、
            //「DD_SearchSt（検索期間開始）」、「DD_SearchEd（検索期間終了）」を埋め込み
            //検索期間はプロトタイプ版では『当日』
            sb.AppendLine("select");
            sb.AppendLine(" S.DT_NYUUKOYT");
            sb.AppendLine(",S.DT_SYUKOYT");
            sb.AppendLine(",NVL(R.DD_YOTEI,TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT ELSE S.DT_NYUUKOYT END,'YYYYMMDD')) DD_YOTEI");
            sb.AppendLine(",NVL(R.TM_YOTEI,TO_CHAR(CASE WHEN S.KB_NOUSYA='3' THEN S.DT_SYUKOYT ELSE S.DT_NYUUKOYT END,'HH24MI')) TM_YOTEI");
            sb.AppendLine(",SR.DT_SIYOST");
            sb.AppendLine(",SR.DT_SIYOED");
            sb.AppendLine(",R.CD_KATUMOKU");
            sb.AppendLine(",S.KB_NOUSYA");
            sb.AppendLine(",CM.MJ_KUBUNNAI MJ_NOUSYA");
            sb.AppendLine(",SR.NO_SAGYJUN");
            sb.AppendLine(",SR.KB_KOUTEI");
            sb.AppendLine(",R.KB_SNYUUKO");
            sb.AppendLine(",CM2.MJ_KUBUNNAI MJ_SNYUUKO");
            sb.AppendLine(",SR.KB_NYUUKO");
            sb.AppendLine(",SR.NO_SYOHIN");
            sb.AppendLine(",TSM.KJ_SYOHINM");
            sb.AppendLine(",SR.CD_TEITENSB");
            sb.AppendLine(",TSB.KJ_SEIBIMEI");
            sb.AppendLine(",DM.MJ_DAISYAME");
            sb.AppendLine(",DM.CD_NORIKUSI CD_DNORIKUSI");
            sb.AppendLine(",RKDD.KJ_RIKUSIM KJ_DRIKUSIM");
            sb.AppendLine(",DM.KB_NOSYASYU KB_DNOSYASYU");
            sb.AppendLine(",DM.CD_NOGYOTAI CD_DNOGYOTAI");
            sb.AppendLine(",DM.NO_NOSEIRI NO_DNOSEIRI");
            sb.AppendLine(",S.MJ_ICHKKKJ");
            sb.AppendLine(",SRM.MJ_SYAMEMO1");
            sb.AppendLine(",SRM.MJ_SYAMEMO2");
            sb.AppendLine(",S.CD_NORIKUSI");
            sb.AppendLine(",RKD.KJ_RIKUSIM");
            sb.AppendLine(",S.KB_NOSYASYU");
            sb.AppendLine(",S.CD_NOGYOTAI");
            sb.AppendLine(",S.NO_NOSEIRI");
            sb.AppendLine(",SR.MJ_SYAMEI");
            sb.AppendLine(",SR.CD_COLOR");
            sb.AppendLine(",SYND.KJ_SYAINMEI");
            sb.AppendLine(",SRM.KB_SYAYOBI1");
            sb.AppendLine(",SR.KB_SINCYU");
            sb.AppendLine(",SYND2.KJ_SYAINMEI STALL_KJ_SYAINMEI");
            sb.AppendLine(",TO_CHAR(SR.DD_SYODOTOR,'YYYY/MM/DD') DD_SYODOTOR");
            sb.AppendLine(",TO_CHAR(SR.DD_SYKNMANR,'YYYY/MM/DD') DD_SYKNMANR");
            sb.AppendLine(",SD.MJ_SNTAGYME");
            sb.AppendLine(",REPLACE(JYM.MJ_ZYUYOMEM,CHR(10),' ') MJ_ZYUYOMEM");
            sb.AppendLine(",NYKR.NU_SOUKOUKM");
            sb.AppendLine(",TM.KJ_TENPOMEI");
            sb.AppendLine(",TM2.KJ_TENPOMEI MJ_STAFFTEN");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.NO_YOYAKUID");
            sb.AppendLine(",S.CD_OKYAKU");
            sb.AppendLine(",S.MJ_YOYKMEMO");
            sb.AppendLine(",SR.CD_YOYKMSAI");
            sb.AppendLine(",EP.CD_SYAIN STALL_SYAIN");
            sb.AppendLine(",SR.MJ_GYME");
            sb.AppendLine(",NVL(S.NO_YOYAKUID,R.CD_RAITENID) CD_RAITENID");
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'YYYYMMDD') H_DATE");
            sb.AppendLine(",TO_CHAR(S2.DT_SIYOST,'HH24MI') H_TIME");
            sb.AppendLine(",SY3.KJ_SYAINMEI H_STAFF");
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'YYYYMMDD') N_DATE");
            sb.AppendLine(",TO_CHAR(S3.DT_SIYOST,'HH24MI') N_TIME");
            sb.AppendLine(",SY4.KJ_SYAINMEI N_STAFF");
            sb.AppendLine(",NVL(R2.DD_YOTEI,TO_CHAR(S.DT_SYUKOYT,'YYYYMMDD')) W_DATE");
            sb.AppendLine(",NVL(R2.TM_YOTEI,TO_CHAR(S.DT_SYUKOYT,'HH24MI')) W_TIME");
            sb.AppendLine(",KM.KN_OKYAKUSE");
            sb.AppendLine(",KM.KN_OKYAKUME");
            sb.AppendLine(",KM.KJ_OKYAKUM1");
            sb.AppendLine(",KM.KJ_OKYAKUM2");
            sb.AppendLine(",KF.DD_SEINEN");
            sb.AppendLine(",TO_CHAR(SF.DD_NOUSYA,'YYYY/MM/DD') DD_NOUSYA");
            sb.AppendLine(",TMHN.KJ_TENTANMS");
            sb.AppendLine(",TSS.KB_NYUUKO");
            sb.AppendLine(",TSS.KJ_NYUUKOM");
            sb.AppendLine(",decode(sr.NO_SYOHIN,'30','2','1' ) CD_MOKUTEKI");
            sb.AppendLine(",TSA.MJ_KATEGRME");
            sb.AppendLine(" from TBSA001G@ai21j S ");
            sb.AppendLine(" left join TBSA003G@ai21j SD on SD.CD_KAISYA=S.CD_KAISYA and SD.CD_TENPO=S.CD_TENPO and SD.NO_YOYAKUID=S.NO_YOYAKUID and SD.MJ_SAKUJYO='0'");
            sb.AppendLine(" left join TBSA005G@ai21j SR on SR.CD_KAISYA=S.CD_KAISYA and SR.CD_TENPO=S.CD_TENPO and SR.NO_YOYAKUID=S.NO_YOYAKUID and SR.MJ_SAKUJYO='0' and SR.NO_SAGYJUN='1' and SR.NO_SYOHIN not in ('35','37','39','40','41','42','43','44','45','46','47','48','49','50','52','53')");
            sb.AppendLine(" left join (select * from TBSA005G@ai21j  where KB_KOUTEI='2' and MJ_SAKUJYO='0') S2 on S2.CD_KAISYA=S.CD_KAISYA and S2.CD_TENPO=S.CD_TENPO and S2.NO_YOYAKUID=S.NO_YOYAKUID");
            sb.AppendLine(" left join (select * from TBSA005G@ai21j  where KB_KOUTEI='3' and MJ_SAKUJYO='0') S3 on S3.CD_KAISYA=S.CD_KAISYA and S3.CD_TENPO=S.CD_TENPO and S3.NO_YOYAKUID=S.NO_YOYAKUID");
            sb.AppendLine(" left join TBTLC14G@ai21j R on R.CD_KAISYA=S.CD_KAISYA and R.CD_TENPO=S.CD_TENPO and R.NO_YOYAKUID=S.NO_YOYAKUID and R.KB_SNYUUKO <> '9'");
            sb.AppendLine(" left join TBTLC14G@ai21j R2 on R2.CD_KAISYA=S.CD_KAISYA and R2.CD_TENPO=S.CD_TENPO and R2.NO_YOYAKUID=S.NO_YOYAKUID and R2.KB_SNYUUKO <> '9' and R2.CD_KATUMOKU='14'");
            sb.AppendLine(" left join TBV0231M@ai21j CM on CM.CD_KAISYA=S.CD_KAISYA and CM.MJ_KUBUNID='0030' and CM.MJ_BLOCKID='09' and CM.CD_KUBUN=S.KB_NOUSYA");
            sb.AppendLine(" left join TBV0231M@ai21j CM2 on CM2.CD_KAISYA=R.CD_KAISYA and CM2.MJ_KUBUNID='0364' and CM2.MJ_BLOCKID='08' and CM2.CD_KUBUN=R.KB_SNYUUKO");
            sb.AppendLine(" left join TBSA015M@ai21j TSM on TSM.CD_KAISYA=SR.CD_KAISYA and TSM.CD_TENPO = SR.CD_TENPO and TSM.NO_SYOHIN=SR.NO_SYOHIN");
            sb.AppendLine(" left join TBSA006M@ai21j TSA on TSA.CD_KAISYA=TSM.CD_KAISYA and TSA.CD_SVKATEGR = TSM.CD_SVKATEGR");
            sb.AppendLine(" left join TBFY222M@ai21j TSB on TSB.CD_KAISYA=SR.CD_KAISYA and TSB.CD_TEITENSB=SR.CD_TEITENSB and TSB.KB_DUO='6'");
            sb.AppendLine(" left join TBFY232M@ai21j TSS on TSS.CD_KAISYA=SR.CD_KAISYA and TSS.KB_NYUUKO=SR.KB_NYUUKO and SR.MJ_SAKUJYO='0' and SR.NO_SAGYJUN='1' and SR.NO_SYOHIN not in ('35','37','39','40','41','42','43','44','45','46','47','48','49','50','52','53')");
            sb.AppendLine(" left join TBTPK00G@ai21j D on D.CD_KAISYA=S.CD_KAISYA and D.CD_SYUTENPO=S.CD_TENPO and D.CD_OKYAKU=S.CD_OKYAKU and D.DT_YOYAKSTA <= TO_DATE(:DD_SearchEd || '23:59:59','YYYY/MM/DD HH24:MI:SS') and D.DT_YOYAKEND >= TO_DATE(:DD_SearchSt || '00:00:00','YYYY/MM/DD HH24:MI:SS')");
            sb.AppendLine(" left join TBTPK01M@ai21j DM on DM.CD_KAISYA=D.CD_KAISYA and DM.CD_SYUTENPO=D.CD_SYUTENPO and DM.NO_DAISYA=D.NO_DAISYA");
            sb.AppendLine(" left join TBV0213M@ai21j RKDD on RKDD.CD_KAISYA=DM.CD_KAISYA and RKDD.CD_RIKUSI=DM.CD_NORIKUSI");
            sb.AppendLine(" left join TBAZ017M@ai21j SR on SR.CD_KAISYA=S.CD_KAISYA and SR.CD_NORIKUSI =S.CD_NORIKUSI and SR.KB_NOSYASYU =S.KB_NOSYASYU and SR.CD_NOGYOTAI =S.CD_NOGYOTAI and SR.NO_NOSEIRI =S.NO_NOSEIRI");
            sb.AppendLine(" left join TBAZ020M@ai21j SRM on SRM.CD_KAISYA=S.CD_KAISYA and SRM.CD_NORIKUSI =S.CD_NORIKUSI and SRM.KB_NOSYASYU =S.KB_NOSYASYU and SRM.CD_NOGYOTAI =S.CD_NOGYOTAI and SRM.NO_NOSEIRI =S.NO_NOSEIRI");
            sb.AppendLine(" left join TBV0201M@ai21j TM on TM.CD_KAISYA=S.CD_KAISYA and TM.CD_TENPO=S.CD_TENPO");
            sb.AppendLine(" left join TBAZ006M@ai21j KTD on KTD.CD_KAISYA=S.CD_KAISYA and KTD.CD_OKYAKU=S.CD_OKYAKU and (KTD.KB_TANTOBUN='1' OR KTD.KB_TANTOBUN IS NULL)");
            sb.AppendLine(" left join TBV0201M@ai21j TM2 on TM2.CD_KAISYA=KTD.CD_KAISYA and TM2.CD_TENPO=KTD.CD_STAFFTEN");
            sb.AppendLine(" left join TBV0214M@ai21j SYND on SYND.CD_KAISYA=KTD.CD_KAISYA and SYND.CD_SYAIN=KTD.CD_STAFF");
            sb.AppendLine(" left join TBAZ032M@ai21j NYKR on NYKR.CD_KAISYA=S.CD_KAISYA and NYKR.CD_OKYAKU =S.CD_OKYAKU and NYKR.CD_NORIKUSI =S.CD_NORIKUSI and NYKR.KB_NOSYASYU =S.KB_NOSYASYU and NYKR.CD_NOGYOTAI =S.CD_NOGYOTAI and NYKR.NO_NOSEIRI =S.NO_NOSEIRI");
            sb.AppendLine(" left join (select CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI,min(CD_SYAIN) CD_SYAIN from TBSA012G@ai21j group by CD_KAISYA,CD_TENPO,NO_YOYAKUID,CD_YOYKMSAI) EP on EP.CD_KAISYA=SR.CD_KAISYA and EP.CD_TENPO=SR.CD_TENPO and EP.NO_YOYAKUID=SR.NO_YOYAKUID and EP.CD_YOYKMSAI=SR.CD_YOYKMSAI");
            sb.AppendLine(" left join TBV0214M@ai21j SYND2 on SYND2.CD_KAISYA=EP.CD_KAISYA and SYND2.CD_SYAIN=EP.CD_SYAIN");
            sb.AppendLine(" left join TBSA012G@ai21j EP2 on EP2.CD_KAISYA=S2.CD_KAISYA and EP2.CD_TENPO=S2.CD_TENPO and EP2.NO_YOYAKUID=S2.NO_YOYAKUID and EP2.CD_YOYKMSAI=S2.CD_YOYKMSAI");
            sb.AppendLine(" left join TBV0214M@ai21j SY3 on SY3.CD_KAISYA=EP2.CD_KAISYA and SY3.CD_SYAIN=EP2.CD_SYAIN");
            sb.AppendLine(" left join TBSA012G@ai21j EP3 on EP3.CD_KAISYA=S3.CD_KAISYA and EP3.CD_TENPO=S3.CD_TENPO and EP3.NO_YOYAKUID=S3.NO_YOYAKUID and EP3.CD_YOYKMSAI=S3.CD_YOYKMSAI");
            sb.AppendLine(" left join TBV0214M@ai21j SY4 on SY4.CD_KAISYA=EP3.CD_KAISYA and SY4.CD_SYAIN=EP3.CD_SYAIN");
            sb.AppendLine(" left join TBTEC00G@ai21j JYM on JYM.CD_KAISYA=S.CD_KAISYA and JYM.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" left join (select CD_KAISYA,CD_OKYAKU,sum(NO_POINT) NO_POINT from TBAZ024M@ai21j TCD group by CD_KAISYA,CD_OKYAKU) TCD_SUM on TCD_SUM.CD_KAISYA=S.CD_KAISYA and TCD_SUM.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" left join TBV0213M@ai21j RKD on RKD.CD_KAISYA=S.CD_KAISYA and RKD.CD_RIKUSI=S.CD_NORIKUSI");
            sb.AppendLine(" left join TBAZ000M@ai21j KM on KM.CD_KAISYA=S.CD_KAISYA and KM.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" left join TBAZ001M@ai21j KF on KF.CD_KAISYA=S.CD_KAISYA and KF.CD_OKYAKU=S.CD_OKYAKU");
            sb.AppendLine(" left join TBAZ018M@ai21j SF on SF.CD_KAISYA = s.CD_KAISYA and SF.CD_OKYAKU=S.CD_OKYAKU and SF.CD_NORIKUSI=S.CD_NORIKUSI and SF.KB_NOSYASYU=S.KB_NOSYASYU and SF.CD_NOGYOTAI=S.CD_NOGYOTAI and SF.NO_NOSEIRI=S.NO_NOSEIRI");
            sb.AppendLine(" left join TBV0201M@ai21j TMHN on TMHN.CD_KAISYA=SF.CD_KAISYA and TMHN.CD_TENPO = SF.CD_HANTENPO");
            sb.AppendLine(" where S.CD_KAISYA=:CD_Kaisya and S.CD_TENPO=:CD_Tenpo ");
            sb.AppendLine(" and ((S.DT_NYUUKOYT BETWEEN TO_DATE(:DD_SearchSt || '00:00:00','YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_SearchEd || '23:59:59','YYYY/MM/DD HH24:MI:SS'))");
            sb.AppendLine(" OR (S.DT_SYUKOYT BETWEEN TO_DATE(:DD_SearchSt || '00:00:00','YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_SearchEd || '23:59:59','YYYY/MM/DD HH24:MI:SS')))");
            sb.AppendLine(" and ((NYKR.DT_KOSIN=(select max(DT_KOSIN) from TBAZ032M@ai21j XXX where XXX.CD_KAISYA=S.CD_KAISYA and XXX.CD_OKYAKU=S.CD_OKYAKU and XXX.CD_NORIKUSI=S.CD_NORIKUSI and XXX.KB_NOSYASYU=S.KB_NOSYASYU and XXX.CD_NOGYOTAI=S.CD_NOGYOTAI and XXX.NO_NOSEIRI=S.NO_NOSEIRI)) or NYKR.DT_KOSIN IS NULL)");
            sb.AppendLine(" and ((JYM.DT_KOSIN=(select max(DT_KOSIN) from TBTEC00G@ai21j YYY where YYY.CD_KAISYA=S.CD_KAISYA and YYY.CD_OKYAKU=S.CD_OKYAKU)) or JYM.DT_KOSIN IS NULL)");
            sb.AppendLine(" and S.MJ_SAKUJYO='0'  and S.KB_NOUSYA <> '9' and S.KB_CANCEL='0' and (S.KB_NOUSYA <> '4' or (S.KB_NOUSYA='4' and (R.CD_KATUMOKU='13' or R.CD_KATUMOKU IS NULL)))");
            sb.AppendLine(" and SR.CD_YOYKMSAI IS NOT NULL");

            command.CommandText = sb.ToString();
            //パラメータ
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_SearchSt", DD_SearchSt);
            command.Add(":DD_SearchEd", DD_SearchEd);
            
            this.Fill(dt, command);

            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            return list;
        }
        #endregion
    }
}
