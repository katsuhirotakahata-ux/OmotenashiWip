using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L1DbAccess.DTO;
using Lexus.Omotenashi.L1DbAccess.Interface;
using Lexus.Omotenashi.L1DbAccess.SfApi;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Newtonsoft.Json;

namespace Lexus.Omotenashi.L1DbAccess
{
    /// <summary>
    /// おもてなし予約情報の元となる情報を各他システムから取得する
    /// </summary>
    class GetReservationBatchRepository : BaseRepository, IGetReservationBatchRepository
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public GetReservationBatchRepository(BaseDbAccessContext context)
            : base(context)
        {
        }
        #endregion

        #region 定数
        /// <summary>
        /// 一回の検索で取得する件数
        /// </summary>
        const int pickCount = 1000;

        /// <summary>
        /// ソースシステムコード：SMB
        /// </summary>
        const int SMB_CODE = 1;

        /// <summary>
        /// ソースシステムコード：現行ICJ
        /// </summary>
        const int ICJ_CODE = 2;

        /// <summary>
        /// ソースシステムコード：次期ICJ
        /// </summary>
        const int NEXT_ICJ_CODE = 6;

        /// <summary>
        /// 基幹顧客区分:ai21
        /// </summary>
        public const string DCSTMR_AI21 = "1";

        /// <summary>
        /// 基幹顧客区分:i-CROP-J
        /// </summary>
        public const string DCSTMR_ICJ = "2";

        /// <summary>
        /// 活動名称の最大バイト数
        /// </summary>
        public const int MJ_KATUDOU_BYTE_LEN = 20;

        /// <summary>
        /// UTCと現地時間の差
        /// </summary>
        public const double UtcTimeDiffFromSys = 9;

        /// <summary>
        /// 共通設定：会社コード、店舗コード：*
        /// </summary>
        public const string COMMON_CD_KAISYA_TENPO = "*";

        /// <summary>
        /// ふりわけくんAPI正常終了：200
        /// </summary>
        const int FURIWAKE_RESPONSE_SUCCESS = 200;

        #endregion

        /// <summary>
        /// SMBから予約情報を抽出する。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <returns>SMBから取得した予約データのリスト</returns>
        public List<GetReservationBatchDTO> GetSMBReservationBatch(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var listSmb = new List<GetReservationBatchDTO>();

            //SMBストール予約DBから取得
            LastestUpdateDTO smbLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == SMB_CODE && a.CdKaisya == COMMON_CD_KAISYA_TENPO.PadRight(2) && a.CdTenpo == COMMON_CD_KAISYA_TENPO.PadRight(3)).First();
            listSmb = GetReservationBatchFromSmb(CD_Kaisya_Tenpo, DD_CurrentDate, smbLastUpdate.DtLastUpdatefrom, smbLastUpdate.DtLastUpdateto);
            //ai,icjから顧客車両情報を取得
            GetCustomerAndCarInfo(listSmb);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return listSmb;
        }

        /// <summary>
        /// 現行i-CROP-Jから予約情報を抽出する。
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <returns>現行i-CROP-Jから取得した予約データのリスト</returns>
        public List<GetReservationBatchDTO> GetGenkouICJReservationBatch(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var listGenkouIcropj = new List<GetReservationBatchDTO>();
            //ICJ来店予定DBから取得
            LastestUpdateDTO icjLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == ICJ_CODE && a.CdKaisya == COMMON_CD_KAISYA_TENPO.PadRight(2) && a.CdTenpo == COMMON_CD_KAISYA_TENPO.PadRight(3)).First();
            List<GetReservationBatchDTO> getReservationBatchFromICj = GetReservationBatchFromICj(CD_Kaisya_Tenpo, DD_CurrentDate, icjLastUpdate.DtLastUpdatefrom, icjLastUpdate.DtLastUpdateto);

            // 来店予定リスト取得
            List<GetVisitCustomerDTO> getVisitCustomer = GetVisitCustomer(CD_Kaisya_Tenpo);

            listGenkouIcropj = getReservationBatchFromICj.
                                SelectMany(ai21SelectValue => getVisitCustomer
                                .Where(tvwl101t => 
                                    tvwl101t.CdKaisya == ai21SelectValue.CdKaisya &&
                                    tvwl101t.CdTenpo == ai21SelectValue.CDTENPO &&
                                    tvwl101t.CdOkyaku == ai21SelectValue.CDOKYAKU &&
                                    tvwl101t.DtYoyaku == ai21SelectValue.DDYOTEI &&
                                    tvwl101t.TmYotei == ai21SelectValue.TMYOTEI &&
                                    (
                                        tvwl101t.CdNorikusi == ai21SelectValue.CDNORIKUSI ||
                                        (tvwl101t.CdNorikusi == null && string.IsNullOrWhiteSpace(ai21SelectValue.CDNORIKUSI))
                                    ) &&
                                    (
                                        tvwl101t.KbNosyasyu == ai21SelectValue.KBNOSYASYU ||
                                        (tvwl101t.KbNosyasyu == null && string.IsNullOrWhiteSpace(ai21SelectValue.KBNOSYASYU))
                                    ) &&
                                    (
                                        tvwl101t.CdNogyotai == ai21SelectValue.CDNOGYOTAI ||
                                        (tvwl101t.CdNogyotai == null && string.IsNullOrWhiteSpace(ai21SelectValue.CDNOGYOTAI))
                                    ) &&
                                    (
                                        tvwl101t.NoNoseiri == ai21SelectValue.NONOSEIRI ||
                                        (tvwl101t.NoNoseiri == null && string.IsNullOrWhiteSpace(ai21SelectValue.NONOSEIRI))
                                    ) &&
                                    tvwl101t.KbTorokMot == L1Constant.TVWL101TConst.KB_TOROKMOT.NextICJ
                                )
                                .DefaultIfEmpty(),
                                (ai21SelectValue, tvwl101t) => new { AI21SELECTVALUE = ai21SelectValue, TVWL101T = tvwl101t}
                                )
                                .Select(x => x.AI21SELECTVALUE)
                                .ToList();

            //システム由来を２(ICJ)に設定
            listGenkouIcropj.ForEach(a =>
            {
                a.CDSRCSYS = ICJ_CODE;
                a.KB_DCSTMR = DCSTMR_ICJ;
            });

            //来店情報に各種項目を埋める
            foreach (var r in listGenkouIcropj)
            {
                r.KBNOUSYA = "0";
                r.MJNOUSYA = "待ち";
            }

            //ai,icjから顧客車両情報を取得
            GetCustomerAndCarInfo(listGenkouIcropj);

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return listGenkouIcropj;
        }

        /// <summary>
        /// 次期i-CROP-J予約情報の項目変換、顧客車両情報抽出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="lstUpdateLatest">最新更新日リスト</param>
        /// <param name="serverUrl">サーバURL</param>
        /// <param name="sessionId">セッションId</param>
        /// <returns>次期i-CROP-J予約データのリスト</returns>
        public List<GetReservationBatchDTO> GetJikiICJReservationBatch(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, List<LastestUpdateDTO> lstUpdateLatest, string serverUrl, string sessionId)
        {
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            var listJikiIcropj = new List<GetReservationBatchDTO>();
            
           // LastestUpdateDTO nextIcjLastUpdate = lstUpdateLatest.Where(a => a.CdSrcsys == 6).First();
            //予約最新更新日自
            DateTime now = DateTime.Now;         
            //予約最新更新日至
            string dtLastUpdateto = getDate();//nextIcjLastUpdate.DtLastUpdateto;
            if (!string.IsNullOrEmpty(dtLastUpdateto))
            {
                DateTime formatTime = DateTime.Parse(dtLastUpdateto);
            }
            //処理当日
            if (!string.IsNullOrEmpty(DD_CurrentDate))
            {
                DateTime formatTime = DateTime.Now;
                DateTime.TryParseExact(DD_CurrentDate, "yyyyMMdd", null, System.Globalization.DateTimeStyles.None, out formatTime);
                DD_CurrentDate = formatTime.ToString("yyyy-MM-dd");
            }
            string soqlCondition = " AND(  ";
            if (CD_Kaisya_Tenpo!=null&& CD_Kaisya_Tenpo.Count>0)
            {
                for (int i = 0; i < CD_Kaisya_Tenpo.Count; i++)
                {
                    string sqol = CD_Kaisya_Tenpo[i].Replace("(", "").Replace(")", "").Replace("'", "").Trim();
                    string[] kaisha_tenpo = sqol.Split(',');
                    string kaishaCode = kaisha_tenpo[0].Trim();
                    string tenpoCode = kaisha_tenpo[1].Trim();
                    soqlCondition += $"(tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c = '{kaishaCode}' AND tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c = '{tenpoCode}')";
                    if (i < CD_Kaisya_Tenpo.Count - 1)
                    {
                        soqlCondition += " OR ";
                    }
                }
            }
            soqlCondition += " )";
            //納期CS以外来店情報抽出SQL
            string soql1 = @"SELECT 
                            Id
                            ,tcrm__ShujitsuFlg__c
                            ,tcrm__KatsudoKaishiBi__c
                            ,tcrm__KatsudoKaishiJikan__c
                            ,tcrm__KatsudoShuryoBi__c
                            ,tcrm__KatsudoShuryoJikan__c
                            ,tcrm__NyukoKubunMei__r.tcrm__KubunCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoShashuKubun__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoGyotaiCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanasei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanamei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji1__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji2__c
                            ,tcrm__Sharyo__r.tcrm__TorokuNoSeiriBango__c
                            ,tcrm__KatsudoStaff__r.tcrm__StaffCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c
                            ,tcrm__YoyakuID__c
                            ,LastModifiedDate
                            ,tcrm__Sharyo__r.tcrm__TorokuNoRikushiMeisho__r.Name
                            ,tcrm__KatsudoTenpo__r.Name
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoTanshukuMeisho__c
                            ,toLabel(tcrm__KatsudoNoShurui_ChuBunrui__c)
                            ,tcrm__Mokuteki__c
                             FROM tcrm__T_T_TJKatsudoSesshokuMeisai__c
                             WHERE tcrm__Kenmei_Formula__c LIKE '%来店%'
                               AND (NOT tcrm__Kenmei_Formula__c LIKE '%来店（%')
                               AND tcrm__CancelKatsudo__c = False
                               AND tcrm__HyojiTaishoFlg__c = True
                               AND tcrm__KatsudoNoShurui_DaiBunrui__c IN ('01','02','03','04','05')
                               AND tcrm__YoyakuID__c = null
                               AND tcrm__KatsudoKaishiBi__c >= " + DD_CurrentDate + @"
                               AND tcrm__KatsudoKaishiBi__c <= " + dtLastUpdateto;
            soql1= soql1  + soqlCondition;

            //納期CS来店情報抽出SQL
            string soql2 = @"SELECT 
                            Id
                            ,tcrm__ShujitsuFlg__c
                            ,tcrm__KatsudoKaishiBi__c
                            ,tcrm__KatsudoKaishiJikan__c
                            ,tcrm__KatsudoShuryoBi__c
                            ,tcrm__KatsudoShuryoJikan__c
                            ,tcrm__NyukoKubunMei__r.tcrm__KubunCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.tcrm__RikushiCode__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoShashuKubun__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoGyotaiCode__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanasei__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaKanamei__c
                            ,tcrm__NokiCs__r.tcrm__OkyakusamaMeiKana__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji1__c
                            ,tcrm__Okyakusama__r.tcrm__OkyakusamaMeiKanji2__c
                            ,tcrm__NokiCs__r.tcrm__OkyakusamaMeiKanji__c
                            ,tcrm__NokiCs__r.tcrm__TorokuNoSeiriBango__c
                            ,tcrm__KatsudoStaff__r.tcrm__StaffCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__KaishaCode__c
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoCode__c
                            ,tcrm__YoyakuID__c
                            ,LastModifiedDate
                            ,tcrm__NokiCs__r.tcrm__TorokuNoRikushiMeisho__r.Name
                            ,tcrm__KatsudoTenpo__r.Name
                            ,tcrm__KatsudoTenpo__r.tcrm__TenpoTanshukuMeisho__c
                            ,toLabel(tcrm__KatsudoNoShurui_ChuBunrui__c)
                            ,tcrm__Mokuteki__c
                              FROM tcrm__T_T_TJKatsudoSesshokuMeisai__c
                             WHERE tcrm__Kenmei_Formula__c LIKE '%来店%' 
                               AND (NOT tcrm__Kenmei_Formula__c LIKE '%来店（%')
                               AND tcrm__CancelKatsudo__c = False
                               AND tcrm__HyojiTaishoFlg__c = True
                               AND tcrm__KatsudoNoShurui_DaiBunrui__c IN ('06','07')
                               AND tcrm__YoyakuID__c = null
                               AND tcrm__NokiCs__c <> null
                               AND tcrm__KatsudoKaishiBi__c >= " + DD_CurrentDate + @"
                               AND tcrm__KatsudoKaishiBi__c <= " + dtLastUpdateto;
           
            soql2 = soql2 +soqlCondition;

            // 納期CS引取車抽出SQL
            string soql3 = @"SELECT 
                             tcrm__TorokuNo__r.name
                             ,tcrm__TorokuNo__r.tcrm__TorokuNoRikushiMeisho__r.Name
                              FROM tcrm__T_T_TJSateiJoho__c
                             WHERE tcrm__Okyakusama__r.tcrm__OkyakusamaCode__c = ':OkyakusamaCode'
                               AND (tcrm__SateiGaku__c != null
                                    OR tcrm__ShitadoriTenyuryokuSharyoMei__c != null
                                    OR tcrm__ShitadoriSharyoNenshiki__c != null)
                             ORDER BY tcrm__DataSakuseiNichiji__c DESC Limit 1";

            List<GetJikiICJReservationBatchDTO> dtoList = new List<GetJikiICJReservationBatchDTO>();

            // SOAPクライアントを作成する
            SoapClient sc = new SoapClient("Soap", new EndpointAddress(new Uri(serverUrl)));

            SessionHeader sh = new SessionHeader();
            sh.sessionId = sessionId;

            QueryResult result = new QueryResult();

            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving data...", DateTime.Now);
            // SOAPクライアント.queryを呼び出す、納期CS以外来店の予約抽出
            sc.query(sh, null, null, null, null, soql1, out result);
            // 実施結果を判断
            if (result.done)
            {
                // 実行成功の場合
                if (result.size > 0)
                {
                    foreach (var item in result.records)
                    {
                        // 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
                        GetJikiICJReservationBatchDTO dto = SetJikiICJDto(item.Any);
                            dtoList.Add(dto);
                        }
                }
            }
            else
            {
                // 実行失敗の場合
                throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
            }
            // SOAPクライアント.queryを呼び出す、納期CS来店の予約抽出
            result = new QueryResult();
            sc.query(sh, null, null, null, null, soql2, out result);
            // 実施結果を判断
            if (result.done)
            {
                // 実行成功の場合
                if (result.size > 0)
                {
                    // 納期CS引取車抽出用の結果セットを用意
                    QueryResult resultTradeInVehicle = null;

                    foreach (var item in result.records)
                    {
                        // 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
                        GetJikiICJReservationBatchDTO dto = SetJikiICJDto(item.Any);

                        // 納期CS引取車の取得(お客様コードを取得できた場合のみ)
                        if (!string.IsNullOrEmpty(dto.OkyakusamaCode))
                        {
                            resultTradeInVehicle = new QueryResult();
                            sc.query(sh, null, null, null, null
                                , soql3.Replace(":OkyakusamaCode", dto.OkyakusamaCode), out resultTradeInVehicle);

                            // 納期CS引取車の適用
                            ReplaceTradeInVehicle(dto.KaishaCode, resultTradeInVehicle, ref dto);
                        }

                        dtoList.Add(dto);
                    }
                }
            }
            else
            {
                // 実行失敗の場合
                throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
            }
            //項目変換
            FillReservationList(listJikiIcropj, dtoList);

            //ai,icjから顧客車両情報を取得
            GetCustomerAndCarInfo(listJikiIcropj);
            Console.WriteLine("{0:yyyy/MM/dd HH:mm:ss}:Retrieving completed.", DateTime.Now);

            return listJikiIcropj;
        }

        /// <summary>
        /// 次期i-CROP-J来店予定情報に格納されている車両情報を納期CS引取車の情報に置き換える
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="resultTradeInVehicle">納期CS引取車の取得結果</param>
        /// <param name="dto">次期i-CROP-J来店予定情報</param>
        private void ReplaceTradeInVehicle(string cdKaisya, QueryResult resultTradeInVehicle, ref GetJikiICJReservationBatchDTO dto)
        {
            try
            {
                // 納期CS引取車の取得結果のチェック
                // 取得結果がNGである場合はログを出力して置換処理を中断
                if (!resultTradeInVehicle.done)
                {
                    Log.Warn("納期CS引取車の取得に失敗しました (お客様コード=" + dto.OkyakusamaCode + ")");
                    return;
                }
                // 取得件数が0件である場合も引取車なしとして中断
                else if (resultTradeInVehicle.size == 0)
                {
                    return;
                }

                // 納期CS引取車の抽出項目の取得
                XmlElement[] xml = resultTradeInVehicle.records[0].Any;
                IEnumerable<XmlElement> xmlItem = xml.Where(x => x.LocalName == "tcrm__TorokuNo__r");
                XmlNodeList nodeList = xmlItem.First().ChildNodes;
                XmlNodeList nodeList2 = nodeList.Cast<XmlNode>().Where(x => x.LocalName == "tcrm__TorokuNoRikushiMeisho__r").First().ChildNodes;

                // 納期CS引取車.登録No
                string torokuNo = nodeList.Cast<XmlNode>().Where(x => x.LocalName == "Name").First().InnerText;
                // 納期CS引取車.陸支名称
                string rikushiName = nodeList2.Cast<XmlNode>().Where(x => x.LocalName == "Name").First().InnerText;

                // 登録ＮＯ車種区分、登録ＮＯ業態コード、登録ＮＯ整理番号の取得処理
                string torokuNoShashuKubun = null;  // 登録ＮＯ車種区分
                string torokuNoGyotaiCode = null;   // 登録ＮＯ業態コード
                string torokuNoSeiriBango = null;   // 登録ＮＯ整理番号

                // 納期CS引取車.登録Noを1文字ずつ抽出して登録ＮＯ車種区分、登録ＮＯ業態コード、登録ＮＯ整理番号を組み立てる
                for (int index = torokuNo.Length - 1; index >= 0; index--)
                {
                    string oneChar = torokuNo.Substring(index, 1);

                    // 登録ＮＯ業態コードが未設定かつ、対象が半角数字、全角数字である場合
                    if (torokuNoGyotaiCode == null && Regex.IsMatch(oneChar, @"[0-9０-９]"))
                    {
                        // 半角数字に統一して登録ＮＯ整理番号に設定
                        torokuNoSeiriBango = ConvertOneChar(oneChar) + torokuNoSeiriBango;
                    }
                    // 登録ＮＯ整理番号が設定済かつ、登録ＮＯ業態コードが未設定かつ、
                    // 対象がかな、全角カナ、半角ｶﾅ、全角ローマ字、半角ﾛｰﾏ字である場合
                    else if (torokuNoSeiriBango != null && torokuNoGyotaiCode == null
                        && Regex.IsMatch(oneChar, @"[あ-んア-ンｱ-ﾝａ-ｚＡ-Ｚa-zA-Z]"))
                    {
                        // 半角文字に統一して登録ＮＯ業態コードに設定
                        torokuNoGyotaiCode = ConvertOneChar(oneChar);
                    }
                    // 登録ＮＯ業態コードが設定済かつ、
                    // 対象文字が半角数字、全角数字、全角ローマ字、半角ﾛｰﾏ字である場合
                    else if (torokuNoGyotaiCode != null
                        && Regex.IsMatch(oneChar, @"[0-9０-９ａ-ｚＡ-Ｚa-zA-Z]"))
                    {
                        // 半角文字に統一して登録ＮＯ車種区分に設定
                        torokuNoShashuKubun = ConvertOneChar(oneChar) + torokuNoShashuKubun;
                    }
                }

                // 抽出値のチェック
                // 該当する場合は中断
                if (
                    // 登録ＮＯ車種区分のチェック
                    (string.IsNullOrEmpty(torokuNoShashuKubun)
                        || !(torokuNoShashuKubun.Length >= 1 && torokuNoShashuKubun.Length <= 3))
                    // 登録ＮＯ業態コードのチェック
                    || (string.IsNullOrEmpty(torokuNoGyotaiCode)
                        || torokuNoGyotaiCode.Length != 1)
                    // 登録ＮＯ整理番号のチェック
                    || (string.IsNullOrEmpty(torokuNoSeiriBango)
                        || !(torokuNoSeiriBango.Length >= 1 && torokuNoSeiriBango.Length <= 4))
                    // 陸支名称のチェック
                    || string.IsNullOrEmpty(rikushiName))
                {
                    Log.Warn("引取車の登録Noの抽出に失敗しました (お客様コード=" + dto.OkyakusamaCode
                                + ", 登録No=" + torokuNo
                                + ", 陸支名称=" + rikushiName + ")");
                    return;
                }

                // 陸支コードの取得
                // 納期CS引取車.陸支名称から空白を除去
                string rikushiNameRemovedSpace = rikushiName.Trim();
                string cdRikusi = GetCdRikusi(cdKaisya, rikushiNameRemovedSpace);

                // 陸支コードを取得できなかった場合は中断
                if (cdRikusi == null)
                {
                    Log.Warn("陸支コードの取得に失敗しました (会社コード=" + cdKaisya
                                + ", 陸支名称=" + rikushiName
                                + ", お客様コード=" + dto.OkyakusamaCode + ")");
                    return;
                }

                // 車両情報の置換
                dto.TorokuNoShashuKubun2 = torokuNoShashuKubun;
                dto.TorokuNoGyotaiCode2 = torokuNoGyotaiCode;
                dto.TorokuNoSeiriBango2 = torokuNoSeiriBango;
                dto.RikushiName2 = rikushiNameRemovedSpace;
                dto.RikushiCode2 = cdRikusi;
            }
            catch (Exception ex)
            {
                Log.Warn("納期CS引取車の取得で問題が発生しました。エラー内容は次のログをご確認ください (お客様コード=" + dto.OkyakusamaCode + ")");
                Log.Warn(ex.Message);
                return;
            }
        }

        /// <summary>
        /// 陸支名称から陸支コードを取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="kjRikusim">陸支名称</param>
        /// <returns>陸支コード ※取得できない場合はnull</returns>
        private string GetCdRikusi(string cdKaisya, string kjRikusim)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_RIKUSI");
            sql.AppendLine("  FROM TBV0213M");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("   AND RTRIM(KJ_RIKUSIM,'　') = :KJ_RIKUSIM");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":KJ_RIKUSIM", kjRikusim);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            //データが0件の場合、nullを返却
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return dt.Rows[0]["CD_RIKUSI"].ToString();
            }
        }

        /// <summary>
        /// 1文字を以下のルールに従って変換する
        /// ・数字     ⇒ 全て半角数字
        /// ・カナ     ⇒ 全て半角ｶﾅ
        /// ・ローマ字 ⇒ 全て半角ﾛｰﾏ字(大文字)
        /// ※ただし、変換不要な文字は変換しない
        /// </summary>
        /// <param name="oneChar">1文字</param>
        /// <returns>変換後の文字</returns>
        private string ConvertOneChar(string oneChar)
        {
            // 全角数字 ⇒ 半角数字
            // 全角カナ ⇒ 半角ｶﾅ
            // 全角ローマ字(大文字) ⇒ 半角ﾛｰﾏ字(大文字)
            if (Regex.IsMatch(oneChar, @"[０-９ア-ンＡ-Ｚ]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Narrow, 0x411);
            }
            // かな ⇒ 半角ｶﾅ
            else if (Regex.IsMatch(oneChar, @"[あ-ん]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Narrow | VbStrConv.Katakana, 0x411);
            }
            // 全角ローマ字(小文字) ⇒ 半角ﾛｰﾏ字(大文字)
            else if (Regex.IsMatch(oneChar, @"[ａ-ｚ]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Narrow | VbStrConv.Uppercase, 0x411);
            }
            // 半角ﾛｰﾏ字(小文字) ⇒ 半角ﾛｰﾏ字(大文字)
            else if (Regex.IsMatch(oneChar, @"[a-z]"))
            {
                return Strings.StrConv(oneChar, VbStrConv.Uppercase, 0x411);
            }

            return oneChar;
        }

        /// <summary>
        /// 取得した次期i-CROP-J予約情報を次期i-CROP-J来店予定情報DTOへ設定する
        /// </summary>
        /// <param name="xml">取得した次期i-CROP-J予約情報XML</param>
        /// <returns></returns>
        private GetJikiICJReservationBatchDTO SetJikiICJDto(System.Xml.XmlElement[] xml)
        {

            GetJikiICJReservationBatchDTO dto = new GetJikiICJReservationBatchDTO();

            IEnumerable<PropertyInfo> properties = dto.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance
                                                   | BindingFlags.Public).Where(o => o.GetCustomAttributes(typeof(ColumnAttribute), true).Length > 0);

            foreach (PropertyInfo p in properties)
            {
                // DTO項目のColumnAttributeを取得する
                CustomAttributeData columnAttribute = p.CustomAttributes.First(o => o.AttributeType.Name == "ColumnAttribute");

                // DTO項目がColumnAttributeを設定された場合
                if (columnAttribute != null)
                {
                    // 列名
                    string columnNm = columnAttribute.ConstructorArguments[0].Value.ToString();
                    IEnumerable<XmlElement> xmlItem;
                    if (columnNm.IndexOf('.') < 0)
                    {
                        xmlItem = xml.Where(a => a.LocalName == columnNm);
                        if (xmlItem.Count() > 0)
                        {
                            SetValue(dto, p, xmlItem.First().InnerText);
                        }
                    }
                    else
                    {
                        // 他のオブジェクトの列を設定
                        string[] columnList = columnNm.Split('.');
                        xmlItem = xml.Where(a => a.LocalName == columnList[0]);
                        if (xmlItem != null && xmlItem.Count() > 0)
                        {
                            XmlNodeList nodeList = xmlItem.First().ChildNodes;
                            foreach (XmlNode node in nodeList)
                            {
                                if (node.LocalName == columnList[1])
                                {
                                    if (columnList.Length == 2)
                                    {
                                        SetValue(dto, p, node.InnerText);
                                    }
                                    else
                                    {
                                        foreach (XmlNode node2 in node.ChildNodes)
                                        {
                                            if (node2.LocalName == columnList[2])
                                            {
                                                SetValue(dto, p, node2.InnerText);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }

            dto.CdSrcsys = NEXT_ICJ_CODE;
            dto.KbNousya = "0";
            dto.MjNousya = "待ち";

            return dto;
        }

        /// <summary>
        /// DTOのプロパティのタイプに合わせて値を設定する
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="p"></param>
        /// <param name="val"></param>
        private void SetValue(GetJikiICJReservationBatchDTO dto, PropertyInfo p, string val)
        {
            switch (p.PropertyType.FullName)
            {
                case "System.String":
                    p.SetValue(dto, val.Trim().Trim('　'));
                    break;
                case "System.Boolean":
                    p.SetValue(dto, Convert.ToBoolean(val));
                    break;
                default:
                    p.SetValue(dto, val);
                    break;
            }
        }

        /// <summary>
        /// 取得した次期i-CROP-J予約情報の項目を変換する、変換した予約情報DTOへ移送する
        /// </summary>
        /// <param name="reservationList">予約情報DTOリスト</param>
        /// <param name="jikiReservationList">次期i-CROP-Jから取得した予約データリストDTO</param>
        private void FillReservationList(List<GetReservationBatchDTO> reservationList, List<GetJikiICJReservationBatchDTO> jikiReservationList)
        {
            foreach (var item in jikiReservationList)
            {
                GetReservationBatchDTO dto = new GetReservationBatchDTO();

                //活動開始時間
                dto.TMYOTEI = "0000";
                if (!string.IsNullOrEmpty(item.KatsudoKaishiJikan))
                {
                    try
                    {
                        DateTime formatTime = DateTime.Parse(item.KatsudoKaishiJikan, null, System.Globalization.DateTimeStyles.RoundtripKind);
                        formatTime = formatTime.AddHours(UtcTimeDiffFromSys);
                        dto.TMYOTEI = formatTime.ToString("HHmm");
                    }
                    catch (Exception ex)
                    {
                        // 変換エラー時は"0000"
                        dto.TMYOTEI = "0000";
                    }
                }
                //活動開始日
                dto.DDYOTEI = item.KatsudoKaishiBi.Replace("-", "");
                //お客様コード
                dto.CDOKYAKU = item.OkyakusamaCode;
                //陸支コード
                if (!string.IsNullOrEmpty(item.RikushiCode1))
                {
                    dto.CDNORIKUSI = item.RikushiCode1.PadRight(5);
                }
                else if (!string.IsNullOrEmpty(item.RikushiCode2))
                {
                    dto.CDNORIKUSI = item.RikushiCode2.PadRight(5);
                }
                else
                {
                    dto.CDNORIKUSI = string.Empty;
                }
                //登録ＮＯ車種区分
                if (!string.IsNullOrEmpty(item.TorokuNoShashuKubun1))
                {
                    dto.KBNOSYASYU = item.TorokuNoShashuKubun1;
                }
                else if (!string.IsNullOrEmpty(item.TorokuNoShashuKubun2))
                {
                    dto.KBNOSYASYU = item.TorokuNoShashuKubun2;
                }
                else
                {
                    dto.KBNOSYASYU = string.Empty;
                }
                //登録ＮＯ業態コード
                if (!string.IsNullOrEmpty(item.TorokuNoGyotaiCode1))
                {
                    dto.CDNOGYOTAI = item.TorokuNoGyotaiCode1;
                }
                else if (!string.IsNullOrEmpty(item.TorokuNoGyotaiCode2))
                {
                    dto.CDNOGYOTAI = item.TorokuNoGyotaiCode2;
                }
                else
                {
                    dto.CDNOGYOTAI = string.Empty;
                }
                //登録ＮＯ整理番号
                if (!string.IsNullOrEmpty(item.TorokuNoSeiriBango1))
                {
                    dto.NONOSEIRI = item.TorokuNoSeiriBango1;
                }
                else if (!string.IsNullOrEmpty(item.TorokuNoSeiriBango2))
                {
                    dto.NONOSEIRI = item.TorokuNoSeiriBango2;
                }
                else
                {
                    dto.NONOSEIRI = string.Empty;
                }
                //陸支名称
                if (!string.IsNullOrEmpty(item.RikushiName1))
                {
                    dto.KJRIKUSIM = item.RikushiName1;
                }
                else if (!string.IsNullOrEmpty(item.RikushiName2))
                {
                    dto.KJRIKUSIM = item.RikushiName2;
                }
                else
                {
                    dto.KJRIKUSIM = string.Empty;
                }
                //お客様名カナ姓
                dto.KNOKYAKUSE = item.OkyakusamaKanasei;
                //お客様名カナ名
                dto.KNOKYAKUME = item.OkyakusamaKanamei;
                //お客様名漢字１
                dto.KJOKYAKUM1 = item.OkyakusamaMeiKanji1;
                //お客様名漢字２
                dto.KJOKYAKUM2 = item.OkyakusamaMeiKanji2;

                //お客様コードがnullの場合、お客様名カナとお客様名漢字を設定
                if(string.IsNullOrEmpty(item.OkyakusamaCode))
                {
                    //お客様名カナ
                    dto.MJICHKKKN = item.OkyakusamaMeiKana;
                    //お客様名漢字
                    dto.MJICHKKKJ = item.OkyakusamaMeiKanji;
                }

                //社員コード
                dto.CDSTAFF = item.StaffCode;
                //会社コード
                dto.CdKaisya = item.KaishaCode;
                //店舗コード
                dto.CDTENPO = item.TenpoCode.PadRight(3);
                //予約来店ID
                dto.CDRAITENID = GetCdSmbyoyaku(dto.CdKaisya, dto.CDTENPO, item.Id);
                //最終更新日
                if (!string.IsNullOrEmpty(item.LastModifiedDate))
                {
                    DateTime formatTime = DateTime.Parse(item.LastModifiedDate, null, System.Globalization.DateTimeStyles.RoundtripKind);
                    formatTime = formatTime.AddHours(UtcTimeDiffFromSys);
                    dto.DTKOSIN = formatTime.ToString("yyyy/MM/dd HH:mm:ss");
                }
                //店舗短縮名
                dto.KJTENTANMS = item.TenpoTanshukuMeisho;
                //目的名称
                string mokutekiStr = string.Empty;
                if (!string.IsNullOrEmpty(item.Mokuteki))
                {
                    //目的
                    mokutekiStr = item.Mokuteki;
                }
                else if (!string.IsNullOrEmpty(item.KatsudoNoShurui))
                {
                    //活動種類
                    mokutekiStr = item.KatsudoNoShurui;
                }
                if (!string.IsNullOrEmpty(mokutekiStr))
                {
                    Encoding e = Encoding.GetEncoding("Shift_JIS");
                    //最大バイト数を判断
                    if (e.GetByteCount(mokutekiStr) > MJ_KATUDOU_BYTE_LEN)
                    {
                        dto.KJKMNM = new String(mokutekiStr.TakeWhile((c, i) => e.GetByteCount(mokutekiStr.Substring(0, i + 1)) <= MJ_KATUDOU_BYTE_LEN).ToArray());
                    }
                    else {
                        dto.KJKMNM = mokutekiStr;
                    }
                }
                //納車区分
                dto.KBNOUSYA = item.KbNousya;
                //納車名称
                dto.MJNOUSYA = item.MjNousya;
                //ソースシステム
                dto.CDSRCSYS = item.CdSrcsys;

                reservationList.Add(dto);
            }
        }

        #region SMB取得メソッド
        /// <summary>
        /// SMBの予約情報を抽出し、ストール予約テーブルの更新日時の昇順でリストを返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　ストール予約テーブルの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　ストール予約テーブルの入庫、出庫予定日が処理当日以降のもの
        /// 整列条件：SMB更新日時の昇順（一番新しい更新日時を最新更新日マスタに登録するため）
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コードと店舗コードの組み合わせ</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したSMBデータのリスト</returns>
        private List<GetReservationBatchDTO> GetReservationBatchFromSmb(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine("      CASE WHEN S.KB_NOUSYA = '0'");
            sb.AppendLine("           THEN S5.DT_SIYOED");
            sb.AppendLine("           ELSE S.DT_SYUKOYT");
            sb.AppendLine("      END DT_SYUKOYT");                                               //ストール予約DB.出庫予定日時
            sb.AppendLine("    , TO_CHAR(");
            sb.AppendLine("          CASE WHEN S.KB_NOUSYA = '3'");
            sb.AppendLine("                   THEN S.DT_SYUKOYT");
            sb.AppendLine("               WHEN S.KB_NOUSYA = '0'");
            sb.AppendLine("                   THEN S5.DT_SIYOST");
            sb.AppendLine("               ELSE S.DT_NYUUKOYT");
            sb.AppendLine("          END");
            sb.AppendLine("      , 'YYYYMMDD') DD_YOTEI");                                       //ストール予約DB.来店予定日
            sb.AppendLine("    , TO_CHAR(");
            sb.AppendLine("          CASE WHEN S.KB_NOUSYA = '3'");
            sb.AppendLine("                   THEN S.DT_SYUKOYT");
            sb.AppendLine("               WHEN S.KB_NOUSYA = '0'");
            sb.AppendLine("                   THEN S5.DT_SIYOST");
            sb.AppendLine("               ELSE S.DT_NYUUKOYT");
            sb.AppendLine("          END");
            sb.AppendLine("      , 'HH24MI') TM_YOTEI");                                         //ストール予約DB.来店予定時間
            sb.AppendLine("    , TO_CHAR(");
            sb.AppendLine("          CASE WHEN S.KB_NOUSYA = '0'");
            sb.AppendLine("               THEN S5.DT_SIYOST");
            sb.AppendLine("               ELSE S4.DT_SIYOST");
            sb.AppendLine("          END");
            sb.AppendLine("      , 'YYYYMMDD') DD_SIYOST");                                      //ストール予約明細ＤＢ.使用開始日
            sb.AppendLine("    , TO_CHAR(");
            sb.AppendLine("          CASE WHEN S.KB_NOUSYA = '0'");
            sb.AppendLine("               THEN S5.DT_SIYOST");
            sb.AppendLine("               ELSE S4.DT_SIYOST");
            sb.AppendLine("          END");
            sb.AppendLine("      , 'HH24MI') TM_SIYOST");                                        //ストール予約明細ＤＢ.使用開始日時間
            sb.AppendLine("    , SR.CD_JISEKIST");                                               //ストール予約明細ＤＢ.実績ステータス
            sb.AppendLine("    , R.CD_KATUMOKU");                                                //来店予定DB.活動目的コード
            sb.AppendLine("    , S.KB_NOUSYA");                                                  //ストール予約DB.納車区分
            sb.AppendLine("    , SR.NO_SAGYJUN");                                                //ストール予約明細ＤＢ.作業順
            sb.AppendLine("    , SR.KB_KOUTEI");                                                 //ストール予約明細ＤＢ.工程区分
            sb.AppendLine("    , R.KB_SNYUUKO");                                                 //来店予定DB.サービス入庫区分
            sb.AppendLine("    , SR.NO_SYOHIN");                                                 //ストール予約明細ＤＢ.
            sb.AppendLine("    , SR.CD_TEITENSB");                                               //ストール予約明細ＤＢ.定点整備コード
            sb.AppendLine("    , DM.MJ_DAISYAME");                                               //代車マスタ.代車名
            sb.AppendLine("    , S.MJ_ICHKKKJ");                                                 //ストール予約DB.一見顧客名漢字
            sb.AppendLine("    , S.MJ_ICHKKKN");                                                 //ストール予約DB.一見顧客名カナ
            sb.AppendLine("    , S.CD_NORIKUSI");                                                //ストール予約DB.登録NO陸支コード
            sb.AppendLine("    , RKD.KJ_RIKUSIM");                                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine("    , S.KB_NOSYASYU");                                                //ストール予約DB.登録NO車種コード
            sb.AppendLine("    , S.CD_NOGYOTAI");                                                //ストール予約DB.登録NO業態コード
            sb.AppendLine("    , S.NO_NOSEIRI");                                                 //ストール予約DB.登録NO整理番号
            sb.AppendLine("    , DM.CD_NORIKUSI AS CD_DNORIKUSI");                               //代車マスタDB.登録ＮＯ陸支コード
            sb.AppendLine("    , RKD2.KJ_RIKUSIM AS KJ_DRIKUSIM");                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine("    , DM.KB_NOSYASYU AS KB_DNOSYASYU");                               //代車マスタDB.登録ＮＯ車種区分
            sb.AppendLine("    , DM.CD_NOGYOTAI AS CD_DNOGYOTAI");                               //代車マスタDB.登録ＮＯ業態コード
            sb.AppendLine("    , DM.NO_NOSEIRI AS NO_DNOSEIRI");                                 //代車マスタDB.登録ＮＯ整理番号
            sb.AppendLine("    , SYND2.KJ_SYAINMEI STALL_KJ_SYAINMEI");                          //社員DB.ストール社員名(エンジニア単位）
            sb.AppendLine("    , SD.MJ_SNTAGYME");                                               //ストール予約詳細DB.その他ご用命
            sb.AppendLine("    , S.CD_KAISYA");                                                  //ストール予約DB.会社コード
            sb.AppendLine("    , S.CD_TENPO");                                                   //ストール予約DB.店舗コード
            sb.AppendLine("    , S.NO_YOYAKUID");                                                //ストール予約DB.予約ID
            sb.AppendLine("    , S.CD_OKYAKU");                                                  //ストール予約DB.お客様コード
            sb.AppendLine("    , SR.CD_YOYKMSAI");                                               //ストール予約明細ＤＢ.予約明細コード
            sb.AppendLine("    , SYNS.KJ_SYAINMEI STALL_SYAINM");                                //社員DB.ストール社員名
            sb.AppendLine("    , NVL(S.NO_YOYAKUID,R.CD_RAITENID) CD_RAITENID");                 //ストール予約DB.予約ID または 来店予定DB.来店ID
            sb.AppendLine("    , TO_CHAR(S2.DT_SIYOST_H,'YYYYMMDD') H_DATE");                    //ストール予約明細ＤＢ.引取予定日(開始)
            sb.AppendLine("    , TO_CHAR(S2.DT_SIYOST_H,'HH24MI') H_TIME");                      //ストール予約明細ＤＢ.引取予定時間(開始)
            sb.AppendLine("    , TO_CHAR(S2.DT_SIYOED_N,'YYYYMMDD') NE_DATE");                   //ストール予約明細ＤＢ.納車予定日(終了)
            sb.AppendLine("    , TO_CHAR(S2.DT_SIYOED_N,'HH24MI') NE_TIME");                     //ストール予約明細ＤＢ.納車予定時間(終了)
            sb.AppendLine("    , CASE WHEN TRIM(TM.CD_LEXHAN) IS NOT NULL AND TM.KB_DUOTENPO = '6'");
            sb.AppendLine("           THEN TSA.MJ_KATEGRME");
            sb.AppendLine("           ELSE");
            sb.AppendLine("                CASE SR.CD_TEITENSB");
            sb.AppendLine("                     WHEN :CD_TEITENSB_NOT_SET");
            sb.AppendLine("                          THEN TSA.MJ_KATEGRME");
            sb.AppendLine("                          ELSE TSA2.MJ_KATEGRME");
            sb.AppendLine("                END");
            sb.AppendLine("      END MJ_KATEGRME");                                              //サービスカテゴリマスタＤＢ.カテゴリ名称
            sb.AppendLine("    , GREATEST(");
            sb.AppendLine("            NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS'))");
            sb.AppendLine("          , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00','YYYY/MM/DD HH24:MI:SS'))");
            sb.AppendLine("      ) DT_KOSIN");                                                   //ストール予約DB.更新年月日
            sb.AppendLine("    , S.MJ_YOYKMEMO");                                                //ストール予約DB.予約時メモ
            sb.AppendLine("    , CASE WHEN S.KB_NOUSYA='0'");
            sb.AppendLine("           THEN S5.DT_SIYOED");
            sb.AppendLine("           ELSE S4.DT_SIYOED");
            sb.AppendLine("      END DT_SIYOED");                                                //ストール予約明細DB.使用終了日時
            sb.AppendLine("    , SR.NO_STALL");                                                  //ストール予約明細DB.ストール番号
            sb.AppendLine("    , SR.KB_DUO");                                                    //ストール予約明細DB.DUO区分
            sb.AppendLine("    ,S.KB_SENSHA");                                                   //ストール予約DB.洗車区分
            sb.AppendLine(" FROM");
            // ストール予約DB
            sb.AppendLine("     TBSA001G S");
            // ストール予約明細DB(納入区分：待ち、作業工程：通常／最終)
            sb.AppendLine(" LEFT JOIN (");
            sb.AppendLine("     SELECT");
            sb.AppendLine("           G001.CD_KAISYA");
            sb.AppendLine("         , G001.CD_TENPO");
            sb.AppendLine("         , G001.NO_YOYAKUID");
            sb.AppendLine("         , MIN(G005.NO_SAGYJUN) NO_SAGYJUN");
            sb.AppendLine("         , MIN(G005.DT_SIYOST) DT_SIYOST");
            sb.AppendLine("         , MAX(G005.DT_SIYOED) DT_SIYOED");
            sb.AppendLine("     FROM");
            sb.AppendLine("         TBSA001G G001");
            sb.AppendLine("     INNER JOIN");
            sb.AppendLine("         TBSA005G G005");
            sb.AppendLine("       ON G005.CD_KAISYA = G001.CD_KAISYA");
            sb.AppendLine("      AND G005.CD_TENPO = G001.CD_TENPO");
            sb.AppendLine("      AND G005.NO_YOYAKUID = G001.NO_YOYAKUID");
            sb.AppendLine("      AND G005.MJ_SAKUJYO = '0'");
            sb.AppendLine("      AND G001.MJ_SAKUJYO = '0'");
            sb.AppendLine("     WHERE");
            sb.AppendLine("           G001.KB_NOUSYA = '0'");
            sb.AppendLine("     GROUP BY");
            sb.AppendLine("           G001.CD_KAISYA");
            sb.AppendLine("         , G001.CD_TENPO");
            sb.AppendLine("         , G001.NO_YOYAKUID");
            sb.AppendLine("         , TRUNC(G005.DT_SIYOST)");  // 使用開始日時
            sb.AppendLine(" ) S5");
            sb.AppendLine("   ON S5.CD_KAISYA = S.CD_KAISYA");
            sb.AppendLine("  AND S5.CD_TENPO = S.CD_TENPO");
            sb.AppendLine("  AND S5.NO_YOYAKUID = S.NO_YOYAKUID");
            // ストール予約明細DB（作業順の最小と結合、NULLなら'1'を）
            // ※WHERE句でレコードなしなら除外
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBSA005G SR");
            sb.AppendLine("   ON SR.CD_KAISYA = S.CD_KAISYA");
            sb.AppendLine("  AND SR.CD_TENPO = S.CD_TENPO");
            sb.AppendLine("  AND SR.NO_YOYAKUID = S.NO_YOYAKUID");
            sb.AppendLine("  AND SR.MJ_SAKUJYO = '0'");
            sb.AppendLine("  AND SR.NO_SAGYJUN = NVL(S5.NO_SAGYJUN, '1')");
            // ストール予約明細DB(作業工程：通常／最終)
            sb.AppendLine(" LEFT JOIN (");
            sb.AppendLine("     SELECT");
            sb.AppendLine("           S1.CD_KAISYA");
            sb.AppendLine("         , S1.CD_TENPO");
            sb.AppendLine("         , S1.NO_YOYAKUID");
            sb.AppendLine("         , MIN(G5.DT_SIYOST) DT_SIYOST");
            sb.AppendLine("         , MAX(G5.DT_SIYOED) DT_SIYOED");
            sb.AppendLine("     FROM");
            sb.AppendLine("         TBSA001G S1");
            sb.AppendLine("     INNER JOIN");
            sb.AppendLine("         TBSA005G G5");
            sb.AppendLine("       ON G5.CD_KAISYA = S1.CD_KAISYA");
            sb.AppendLine("      AND G5.CD_TENPO = S1.CD_TENPO");
            sb.AppendLine("      AND G5.NO_YOYAKUID = S1.NO_YOYAKUID");
            sb.AppendLine("      AND G5.MJ_SAKUJYO = '0'");
            sb.AppendLine("      AND S1.MJ_SAKUJYO = '0'");
            sb.AppendLine("     WHERE");
            sb.AppendLine("           G5.KB_KOUTEI IN('0', '1')");
            sb.AppendLine("     GROUP BY");
            sb.AppendLine("           S1.CD_KAISYA");
            sb.AppendLine("         , S1.CD_TENPO");
            sb.AppendLine("         , S1.NO_YOYAKUID");
            sb.AppendLine(" ) S4");
            sb.AppendLine("   ON S.CD_KAISYA = S4.CD_KAISYA");
            sb.AppendLine("  AND S.CD_TENPO = S4.CD_TENPO");
            sb.AppendLine("  AND S.NO_YOYAKUID = S4.NO_YOYAKUID");
            // ストール予約明細DB(作業工程：引取／納車)
            sb.AppendLine(" LEFT JOIN (");
            sb.AppendLine("     SELECT");
            sb.AppendLine("           S1.CD_KAISYA");
            sb.AppendLine("         , S1.CD_TENPO");
            sb.AppendLine("         , S1.NO_YOYAKUID");
            sb.AppendLine("         , MAX(");
            sb.AppendLine("               CASE WHEN G5.KB_KOUTEI = '2'");
            sb.AppendLine("                    THEN G5.DT_SIYOST");
            sb.AppendLine("                    ELSE NULL");
            sb.AppendLine("               END");
            sb.AppendLine("           ) DT_SIYOST_H");
            sb.AppendLine("         , MAX(");
            sb.AppendLine("               CASE WHEN G5.KB_KOUTEI = '3'");
            sb.AppendLine("                    THEN G5.DT_SIYOED");
            sb.AppendLine("                    ELSE NULL");
            sb.AppendLine("               END");
            sb.AppendLine("           ) DT_SIYOED_N");
            sb.AppendLine("         , MAX(G5.DT_KOSIN) DT_KOSIN");
            sb.AppendLine("     FROM");
            sb.AppendLine("         TBSA001G S1");
            sb.AppendLine("     INNER JOIN");
            sb.AppendLine("         TBSA005G G5");
            sb.AppendLine("       ON G5.CD_KAISYA = S1.CD_KAISYA");
            sb.AppendLine("      AND G5.CD_TENPO = S1.CD_TENPO");
            sb.AppendLine("      AND G5.NO_YOYAKUID = S1.NO_YOYAKUID");
            sb.AppendLine("      AND G5.MJ_SAKUJYO = '0'");
            sb.AppendLine("      AND S1.MJ_SAKUJYO = '0'");
            sb.AppendLine("     WHERE");
            sb.AppendLine("           G5.KB_KOUTEI IN('2', '3')");
            sb.AppendLine("     GROUP BY");
            sb.AppendLine("           S1.CD_KAISYA");
            sb.AppendLine("         , S1.CD_TENPO");
            sb.AppendLine("         , S1.NO_YOYAKUID");
            sb.AppendLine(" ) S2");
            sb.AppendLine("   ON S.CD_KAISYA = S2.CD_KAISYA");
            sb.AppendLine("  AND S.CD_TENPO = S2.CD_TENPO");
            sb.AppendLine("  AND S.NO_YOYAKUID = S2.NO_YOYAKUID");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBTLC14G R");
            sb.AppendLine("   ON R.CD_KAISYA = S.CD_KAISYA");
            sb.AppendLine("  AND R.CD_TENPO = S.CD_TENPO");
            sb.AppendLine("  AND R.NO_YOYAKUID = S.NO_YOYAKUID");
            sb.AppendLine("  AND R.KB_SNYUUKO <> '9'");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBSA003G SD");
            sb.AppendLine("   ON SD.CD_KAISYA = S.CD_KAISYA");
            sb.AppendLine("  AND SD.CD_TENPO = S.CD_TENPO");
            sb.AppendLine("  AND SD.NO_YOYAKUID = S.NO_YOYAKUID");
            sb.AppendLine("  AND SD.MJ_SAKUJYO = '0'");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBTPK00G D");
            sb.AppendLine("   ON D.CD_KAISYA = SD.CD_KAISYA");
            sb.AppendLine("  AND D.CD_SYUTENPO = SD.CD_TENPO");
            sb.AppendLine("  AND D.NO_DAIYOYAK = SD.CD_DASYYOYK");
            sb.AppendLine(" LEFT JOIN (");
            sb.AppendLine("     SELECT");
            sb.AppendLine("           CD_KAISYA");
            sb.AppendLine("         , CD_TENPO");
            sb.AppendLine("         , NO_YOYAKUID");
            sb.AppendLine("         , CD_YOYKMSAI");
            sb.AppendLine("         , MIN(CD_SYAIN) CD_SYAIN");
            sb.AppendLine("         , MAX(DT_KOSIN) DT_KOSIN");
            sb.AppendLine("     FROM");
            sb.AppendLine("         TBSA012G");
            sb.AppendLine("     GROUP BY");
            sb.AppendLine("           CD_KAISYA");
            sb.AppendLine("         , CD_TENPO");
            sb.AppendLine("         , NO_YOYAKUID");
            sb.AppendLine("         , CD_YOYKMSAI");
            sb.AppendLine(" ) EP");
            sb.AppendLine("   ON EP.CD_KAISYA = SR.CD_KAISYA");
            sb.AppendLine("  AND EP.CD_TENPO = SR.CD_TENPO");
            sb.AppendLine("  AND EP.NO_YOYAKUID = SR.NO_YOYAKUID");
            sb.AppendLine("  AND EP.CD_YOYKMSAI = SR.CD_YOYKMSAI");
            sb.AppendLine(" LEFT JOIN (");
            sb.AppendLine("     SELECT");
            sb.AppendLine("           CD_KAISYA");
            sb.AppendLine("         , CD_TENPO");
            sb.AppendLine("         , DT_SAGYO");
            sb.AppendLine("         , NO_STALL");
            sb.AppendLine("         , MIN(CD_SYAIN) CD_SYAIN");
            sb.AppendLine("         , MAX(DT_KOSIN) DT_KOSIN");
            sb.AppendLine("     FROM");
            sb.AppendLine("         TBSA011G");
            sb.AppendLine("     GROUP BY");
            sb.AppendLine("           CD_KAISYA");
            sb.AppendLine("         , CD_TENPO");
            sb.AppendLine("         , DT_SAGYO");
            sb.AppendLine("         , NO_STALL");
            sb.AppendLine(" ) SSW");
            sb.AppendLine("   ON SSW.CD_KAISYA = SR.CD_KAISYA");
            sb.AppendLine("  AND SSW.CD_TENPO = SR.CD_TENPO");
            sb.AppendLine("  AND SSW.NO_STALL = SR.NO_STALL");
            sb.AppendLine("  AND TRUNC(SSW.DT_SAGYO) = TRUNC(SR.DT_SIYOST)");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBSA015M TSM");
            sb.AppendLine("   ON TSM.CD_KAISYA = SR.CD_KAISYA");
            sb.AppendLine("  AND TSM.CD_TENPO = SR.CD_TENPO");
            sb.AppendLine("  AND TSM.NO_SYOHIN = SR.NO_SYOHIN");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBSA006M TSA");
            sb.AppendLine("   ON TSA.CD_KAISYA = TSM.CD_KAISYA");
            sb.AppendLine("  AND TSA.CD_SVKATEGR = TSM.CD_SVKATEGR");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBSA014M KSM");
            sb.AppendLine("   ON KSM.CD_KAISYA = SR.CD_KAISYA");
            sb.AppendLine("  AND KSM.CD_TEITENSB = SR.CD_TEITENSB");
            sb.AppendLine("  AND KSM.KB_DUO = SR.KB_DUO");
            sb.AppendLine("  AND SR.CD_TEITENSB <> :CD_TEITENSB_NOT_SET");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBSA006M TSA2");
            sb.AppendLine("   ON TSA2.CD_KAISYA = KSM.CD_KAISYA");
            sb.AppendLine("  AND TSA2.CD_SVKATEGR = KSM.CD_SVKATEGR");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBTPK01M DM");
            sb.AppendLine("   ON DM.CD_KAISYA = D.CD_KAISYA");
            sb.AppendLine("  AND DM.CD_SYUTENPO = D.CD_SYUTENPO");
            sb.AppendLine("  AND DM.NO_DAISYA = D.NO_DAISYA");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBV0201M TM");
            sb.AppendLine("   ON TM.CD_KAISYA = S.CD_KAISYA");
            sb.AppendLine("  AND TM.CD_TENPO = S.CD_TENPO");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBV0214M SYND2");
            sb.AppendLine("   ON SYND2.CD_KAISYA = EP.CD_KAISYA");
            sb.AppendLine("  AND SYND2.CD_SYAIN = EP.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBV0214M SYNS");
            sb.AppendLine("   ON SYNS.CD_KAISYA = SSW.CD_KAISYA");
            sb.AppendLine("  AND SYNS.CD_SYAIN = SSW.CD_SYAIN");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBV0213M RKD");
            sb.AppendLine("   ON RKD.CD_KAISYA = S.CD_KAISYA");
            sb.AppendLine("  AND RKD.CD_RIKUSI = S.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN");
            sb.AppendLine("     TBV0213M RKD2");
            sb.AppendLine("   ON RKD2.CD_KAISYA = DM.CD_KAISYA");
            sb.AppendLine("  AND RKD2.CD_RIKUSI = DM.CD_NORIKUSI");
            sb.AppendLine(" WHERE");
            sb.AppendLine("       (S.CD_KAISYA, S.CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine("   AND GREATEST(");
            sb.AppendLine("         NVL(S.DT_KOSIN,  TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))");
            sb.AppendLine("       , NVL(SR.DT_KOSIN, TO_DATE('1900/01/01 00:00:00', 'YYYY/MM/DD HH24:MI:SS'))");
            sb.AppendLine("       ) BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo, 'YYYY/MM/DD HH24:MI:SS')");
            sb.AppendLine("   AND (S.DT_NYUUKOYT >= TO_DATE(:DD_CurrentDate, 'YYYY/MM/DD HH24:MI:SS')");
            sb.AppendLine("     OR S.DT_SYUKOYT >= TO_DATE(:DD_CurrentDate, 'YYYY/MM/DD HH24:MI:SS'))");
            sb.AppendLine("   AND S.MJ_SAKUJYO = '0'");
            sb.AppendLine("   AND S.KB_NOUSYA <> '9'");
            sb.AppendLine("   AND S.KB_CANCEL='0'");
            sb.AppendLine("   AND (S.KB_NOUSYA <> '4'");
            sb.AppendLine("     OR (S.KB_NOUSYA = '4' AND (R.CD_KATUMOKU = '13' OR R.CD_KATUMOKU IS NULL)))");
            sb.AppendLine("   AND S.DT_NYUUKOYT <= TO_DATE(:DT_NyuukoYt_NextMonth, 'YYYY/MM/DD HH24:MI:SS')");
            sb.AppendLine("   AND SR.CD_YOYKMSAI IS NOT NULL");
            sb.AppendLine(" ORDER BY");
            sb.AppendLine("       S.DT_KOSIN");

            // SQLコマンドの置換
            sb.Replace(":DD_LastupdateFrom", $"'{DD_LastupdateFrom}'");
            sb.Replace(":DD_LastupdateTo", $"'{DD_LastupdateTo}'");
            // 処理当日("yyyyMMdd")を変換
            DateTime ddCurrentDate = DateTime.ParseExact(DD_CurrentDate, "yyyyMMdd", null);
            sb.Replace(":DD_CurrentDate", $"'{ddCurrentDate.Date.ToString()}'");
            // 処理当日の翌月の月末
            sb.Replace(":DT_NyuukoYt_NextMonth", $"'{new DateTime(ddCurrentDate.Year, ddCurrentDate.Month, 1).AddMonths(2).AddDays(-1).ToString()}'");
            sb.Replace(":CD_TEITENSB_NOT_SET", $"'{L1Constant.TVWL103MConst.CD_TEITENSB.NotSet}'");
            string sbText = sb.ToString();

            DataTable dt = new DataTable();
            dt = GetFuriwakeData(sbText).GetAwaiter().GetResult();
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            foreach (var itm in list)
            {
                //システム由来を１(SMB)に設定する
                itm.CDSRCSYS = SMB_CODE;
                itm.KB_DCSTMR = DCSTMR_AI21;
            }

            return list;
        }

        /// <summary>
        /// 家族DBから家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>家族の誕生日</returns>
        public List<string> GetCustomerFamilyBirthday(string cdKaisya, string cdOkyaku)
        {
            if (string.IsNullOrEmpty(cdOkyaku))
            {
                return null;
            }
            string sql =
                "SELECT t1.DD_SEINEN DD_SEINEN "
              + "FROM TBAZ016M t1 "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            var lstFamilyBirthday = new List<string>();
            foreach (DataRow field in dt.Rows)
            {
                string birthday = field[0].ToString();
                if (birthday != "00000000")
                {
                    lstFamilyBirthday.Add(birthday);
                }
            }
            return lstFamilyBirthday;

        }

        /// <summary>
        /// 家族DB(ICJ)から家族の誕生日を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdOkyaku">お客様コード</param>
        /// <returns>家族の誕生日</returns>
        public List<string> GetCustomerFamilyBirthdayIcj(string cdKaisya, string cdOkyaku)
        {
            if (string.IsNullOrEmpty(cdOkyaku))
            {
                return null;
            }
            string sql =
                "SELECT t1.DD_SEINEN DD_SEINEN "
              + "FROM TBTEC10G t1 "
              + "WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);
            command.Add(":CD_OKYAKU", cdOkyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            var lstFamilyBirthday = new List<string>();
            foreach (DataRow field in dt.Rows)
            {
                string birthday = field[0].ToString();
                if (birthday != "00000000")
                {
                    lstFamilyBirthday.Add(birthday);
                }
            }
            return lstFamilyBirthday;
        }


        /// <summary>
        /// コード区分DBから指定された区分IDの情報を取得します。
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="idList">区分IDリスト</param>
        /// <returns>コード区分リスト</returns>
        public List<CodeKubunDTO> GetCodeKubunListDB(string cdKaisya, string idList)
        {
            string sql =
                  "SELECT MJ_KUBUNID, CD_KUBUN, MJ_KUBUNMEI, MJ_KUBUNNAI FROM TBV0231M "
                + " WHERE CD_HANBAITEN = :CD_HANBAITEN "
                + " AND CD_KAISYA = :CD_KAISYA "
                + " AND MJ_BLOCKID = '02' "
                + " AND MJ_KUBUNID IN(" + idList + ") "
                + " ORDER BY MJ_KUBUNID,CD_KUBUN";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya);

            var dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<CodeKubunDTO>();
            CommonUtil.SetDTOListValueFromDataTable<CodeKubunDTO>(list, dt);
            return list;
        }

        #endregion

        #region ICJ取得メソッド
        /// <summary>
        /// ICJ来店予定DBの非連動データを抽出し、リストを返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　予約ID が０でサービス区分コードが空白のものかつ
        /// 　　　　　来店予定DBの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　来店予定DBの入庫、出庫予定日が処理当日以降のもの
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コード, 店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したICJデータのリスト</returns>
        private List<GetReservationBatchDTO> GetReservationBatchFromICj(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" S.DD_YOTEI");
            sb.AppendLine(",S.TM_YOTEI");
            sb.AppendLine(",S.CD_KATUMOKU");                                                //来店予定DB.活動目的コード
            sb.AppendLine(",S32.KJ_KMNM");                                                  //活動目的DB.活動目的名
            sb.AppendLine(",S32.KJ_STDKMNM");                                               //活動目的DB.標準活動目的名

            //sb.AppendLine(",S26.KJ_KIKKAKE");                                               //活動種別DB.活動種別名
            sb.AppendLine(",S.KB_SNYUUKO");                                                 //来店予定DB.サービス入庫区分
            sb.AppendLine(",S.CD_OKYAKU");                                                  //来店予定DB.お客様コード
            sb.AppendLine(",S.CD_NORIKUSI");                                                //来店予定DB.登録NO陸支コード
            sb.AppendLine(",S.KB_NOSYASYU");                                                //来店予定DB.登録NO車種コード
            sb.AppendLine(",S.CD_NOGYOTAI");                                                //来店予定DB.登録NO業態コード

            //!来店予定お客様名を移送しておく。顧客マスタで見つかったらこれらの値は上書きされる。
            sb.AppendLine(",S.KN_RAIOKANS KN_OKYAKUSE");                                    //来店予定DB.来店お客様名カナ姓
            sb.AppendLine(",S.KN_RAIOKANM KN_OKYAKUME");                                    //来店予定DB.来店お客様名カナ名
            sb.AppendLine(",S.KJ_RAIOKAN1 KJ_OKYAKUM1");                                    //来店予定DB.来店お客様名漢字１
            sb.AppendLine(",S.KJ_RAIOKAN2 KJ_OKYAKUM2");                                    //来店予定DB.来店お客様名漢字２

            sb.AppendLine(",S.NO_NOSEIRI");                                                 //来店予定DB.登録NO整理番号
            sb.AppendLine(",S.CD_OTASTF CD_SYAIN");                                         //来店予定DB.応対予定社員コード
            sb.AppendLine(",S.KB_NYUSYUKO");                                                //来店予定DB.入出庫区分
            sb.AppendLine(",S.CD_ACTITEM");                                                 //来店予定DB.活動項目ID
            sb.AppendLine(",S.NO_ACTITMDT");                                                //来店予定DB.活動項目明細NO
            sb.AppendLine(",S.CD_KAISYA");                                                  //来店予定DB.会社コード
            sb.AppendLine(",S.CD_TENPO");                                                   //来店予定DB.店舗コード
            sb.AppendLine(",S.CD_RAITENID");                                                //来店予定DB.来店予定ID
            sb.AppendLine(",S.NO_YOYAKUID");                                                //来店予定DB.予約ＩＤ
            sb.AppendLine(",S.DT_KOSIN");                                                   //来店予定DB.更新日時
            sb.AppendLine(",RKD.KJ_RIKUSIM");                                               //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",TM.KJ_TENPOMEI");                                               //共通店舗DB.店舗名

            sb.AppendLine(",TMHN.KJ_TENTANMS");                                             //共通店舗DB.販売店舗名称

            sb.AppendLine(" FROM TBTLC14G S");
            sb.AppendLine(" LEFT JOIN TBTLC32M S32 ON S32.CD_KAISYA=S.CD_KAISYA AND S32.CD_BDHANTEN=S.CD_BDHANTEN AND S32.CD_KATUMOKU = S.CD_KATUMOKU AND DD_SAKUZYO = '        ' ");

            //sb.AppendLine(" LEFT JOIN TBTQC26M@ai21j S26 ON S26.CD_KAISYA=S.CD_KAISYA AND S26.CD_BDHANTEN=S.CD_BDHANTEN AND S26.CD_KIKKAKE = S.CD_KIKKAKE");
            sb.AppendLine(" LEFT JOIN TBV0213M RKD ON RKD.CD_KAISYA=S.CD_KAISYA AND RKD.CD_RIKUSI=S.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBV0201M TM ON TM.CD_KAISYA=S.CD_KAISYA AND TM.CD_TENPO=S.CD_TENPO");
            sb.AppendLine(" LEFT JOIN TBV0201M TMHN ON TMHN.CD_KAISYA=S.CD_KAISYA AND TMHN.CD_TENPO=S.CD_BDHANTEN");

            sb.AppendLine(" WHERE (S.CD_KAISYA, S.CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine(" AND S.DT_KOSIN BETWEEN TO_DATE("+ "'" + DD_LastupdateFrom + "'" + ",'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(" + "'" + DD_LastupdateTo + "'" + ",'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND S.DD_YOTEI >= " + "'" + DD_CurrentDate + "'");
            sb.AppendLine(" AND S.NO_YOYAKUID = 0 ");
            sb.AppendLine(" AND S.KB_SNYUUKO = ' '");

            DataTable dt = new DataTable();
            try
            {
                dt = GetFuriwakeData(sb.ToString()).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            var list = new List<GetReservationBatchDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetReservationBatchDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// 来店予定リストを取得
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コード, 店舗コード</param>
        /// <returns>来店予定リスト</returns>
        private List<GetVisitCustomerDTO> GetVisitCustomer(List<string> CD_Kaisya_Tenpo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT ");
            sb.AppendLine("     CD_KAISYA ");
            sb.AppendLine("     , CD_TENPO ");
            sb.AppendLine("     , CD_OKYAKU ");
            sb.AppendLine("     , DT_YOYAKU ");
            sb.AppendLine("     , TM_YOTEI ");
            sb.AppendLine("     , CD_NORIKUSI ");
            sb.AppendLine("     , KB_NOSYASYU ");
            sb.AppendLine("     , CD_NOGYOTAI ");
            sb.AppendLine("     , NO_NOSEIRI ");
            sb.AppendLine(" FROM ");
            sb.AppendLine("     TVWL101T ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine("     CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine("     AND (CD_KAISYA, CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine("     AND CD_YOYAKU IS NULL");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();

            command.Add(":CD_HANBAITEN", this.HanbaitenCd);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            var list = new List<GetVisitCustomerDTO>();
            CommonUtil.SetDTOListValueFromDataTable<GetVisitCustomerDTO>(list, dt);

            return list;
        }
        #endregion

        /// <summary>
        /// 顧客情報・車両情報を取得する 
        /// ai21, icjの順で顧客情報を検索し、見つかったシステムの車両情報を取得する
        /// </summary>        
        /// <param name="reservations">来店予定DTO</param>
        private void GetCustomerAndCarInfo(IEnumerable<GetReservationBatchDTO> reservations)
        {
            foreach (var rsv in reservations.Where(a => !string.IsNullOrEmpty(a.CDOKYAKU)))
            {
                BatchCustomerDTO customer = null;
                BatchCarInfoDTO carinfo = null;
                customer = GetCustomerFromAi21(rsv.CdKaisya, rsv.CDOKYAKU, rsv.CDTENPO);
                if (customer == null)
                {
                    customer = GetCustomerFromIcj(rsv.CdKaisya, rsv.CDOKYAKU);
                    if (customer == null)
                    {
                        // TODO NOAから顧客情報を取得する
                    }
                    else
                    {

                        // ICJ車両取得
                        carinfo = GetCarInfoFromIcj(rsv);
                    }
                }
                else
                {
                    // ai車両取得
                    carinfo = GetCarInfoFromAi21(rsv);
                }

                // 来店予定情報に顧客情報を埋め込み
                FillCustomerData(rsv, customer);

                // 来店予定情報に車両情報を埋め込み
                FillCarInfoData(rsv, carinfo);
            }
        }

        /// <summary>
        /// ai21から顧客情報を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <param name="CD_TENPO">店舗コード</param>
        /// <returns>顧客情報DTO</returns>
        private BatchCustomerDTO GetCustomerFromAi21(string CD_Kaisya, string CD_Okyaku, string CD_TENPO)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" C1.CD_KAISYA");                 //顧客基本DB.会社コード
            sb.AppendLine(",C1.CD_OKYAKU");                 //顧客基本DB.お客コード
            sb.AppendLine(",C1.KN_OKYAKUSE");               //顧客基本DB.お客様カナ姓
            sb.AppendLine(",C1.KN_OKYAKUME");               //顧客基本DB.お客様カナ名
            sb.AppendLine(",C1.KJ_OKYAKUM1");               //顧客基本DB.お客さま名漢字1
            sb.AppendLine(",C1.KJ_OKYAKUM2");               //顧客基本DB.お客さま名漢字2
            sb.AppendLine(",C1.NO_TEL");                    //顧客基本DB.電話番号
            sb.AppendLine(",C1.KB_KYAMASYO");               //顧客基本DB.顧客抹消区分
            sb.AppendLine(",C1.DT_KOSIN");                  //顧客基本DB.更新日時

            sb.AppendLine(",C2.KB_SEIBETU");                //顧客付加DB.性別区分
            sb.AppendLine(",C2.NO_KEITAI");                 //顧客付加DB.携帯電話番号
            sb.AppendLine(",C2.DD_SEINEN");                 //顧客付加DB.生年月日

            //TANTOBUN='5'を取込
            sb.AppendLine(",C4.CD_STAFFTEN");               //顧客担当DB.スタッフ店舗コード
            sb.AppendLine(",C4.CD_STAFF");                  //顧客担当DB.スタッフコード
            sb.AppendLine(",SYND.KJ_SYAINMEI");             //顧客担当社員名

            sb.AppendLine(",C3.KB_KYAYOBI1 ");              //顧客メモDB.顧客予備区分１ 
            sb.AppendLine(",C3.KB_KYAYOBI2 ");              //顧客メモDB.顧客予備区分２ 
            sb.AppendLine(",C3.KB_KYAYOBI3 ");              //顧客メモDB.顧客予備区分３ 
            sb.AppendLine(",C3.KB_KYAYOBI4 ");              //顧客メモDB.顧客予備区分４ 
            sb.AppendLine(",C3.KB_KYAYOBI5 ");              //顧客メモDB.顧客予備区分５ 
            sb.AppendLine(",C3.KB_KYAYOBI6 ");              //顧客メモDB.顧客予備区分６ 
            sb.AppendLine(",C3.KB_KYAYOBI7 ");              //顧客メモDB.顧客予備区分７ 
            sb.AppendLine(",C3.KB_KYAYOBI8 ");              //顧客メモDB.顧客予備区分８ 
            sb.AppendLine(",C3.KB_KYAYOBI9 ");              //顧客メモDB.顧客予備区分９ 
            sb.AppendLine(",C3.KB_KYAYOB10 ");              //顧客メモDB.顧客予備区分１０ 

            sb.AppendLine(" FROM TBAZ000M C1");
            sb.AppendLine(" LEFT JOIN TBAZ001M C2");
            sb.AppendLine("    ON C2.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C2.CD_KAISYA=C1.CD_KAISYA AND C2.CD_OKYAKU=C1.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBAZ015M C3");
            sb.AppendLine("    ON C3.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C3.CD_KAISYA=C1.CD_KAISYA AND C3.CD_OKYAKU=C1.CD_OKYAKU");

            // おもてなし-1242 2019/11/18 sh.ka START
            //sb.AppendLine(" LEFT JOIN TBAZ006M@ai21j C4 ON C4.CD_KAISYA = C1.CD_KAISYA AND C4.CD_OKYAKU = C1.CD_OKYAKU AND C4.KB_TANTOBUN='5'");
            sb.AppendLine("   LEFT JOIN  ");
            sb.AppendLine("     (   ");
            sb.AppendLine("       SELECT T.CD_HANBAITEN ");
            sb.AppendLine("            , T.CD_KAISYA    ");
            sb.AppendLine("            , T.CD_OKYAKU    ");
            sb.AppendLine("            , T.CD_STAFFTEN   ");
            sb.AppendLine("            , T.CD_STAFF   ");
            sb.AppendLine("         FROM    ");
            sb.AppendLine("         (   ");
            sb.AppendLine("          SELECT UT.CD_HANBAITEN    ");
            sb.AppendLine("               , UT.CD_KAISYA    ");
            sb.AppendLine("               , UT.CD_OKYAKU    ");
            sb.AppendLine("               , UT.CD_STAFFTEN , UT.CD_STAFF    ");
            sb.AppendLine("               , ROW_NUMBER() OVER (   ");
            sb.AppendLine("                   PARTITION BY UT.CD_HANBAITEN  ");
            sb.AppendLine("                               , UT.CD_KAISYA    ");
            sb.AppendLine("                               , UT.CD_OKYAKU    ");
            sb.AppendLine("                       ORDER BY CASE WHEN UT.CD_STAFFTEN = :CD_Tenpo  THEN 0    ");
            sb.AppendLine("                                       ELSE 1  ");
            sb.AppendLine("                                  END  ");
            sb.AppendLine("                               ,CASE WHEN UT.KB_TANTOBUN = '3' THEN 2 --ＤＵＯ担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '5' THEN 3 --レクサス担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '1' THEN 4 --主担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '4' THEN 5 --Ｕ－Ｃａｒ担当");
            sb.AppendLine("                                     WHEN UT.KB_TANTOBUN = '2' THEN 6 --サブ担当");
            sb.AppendLine("                                       ELSE 7  ");
            sb.AppendLine("                                  END  ");
            sb.AppendLine("                 ) PICK   ");
            sb.AppendLine("            FROM TBAZ006M UT   ");
            sb.AppendLine("           WHERE UT.CD_HANBAITEN = :CD_Hanbaiten  ");
            sb.AppendLine("             AND UT.CD_KAISYA = :CD_Kaisya  ");
            sb.AppendLine("         ) T   ");
            sb.AppendLine("        WHERE T.PICK = 1   ");
            sb.AppendLine("     )  C4 /* 顧客担当DB */ ");
            sb.AppendLine("     ON  C1.CD_HANBAITEN = C4.CD_HANBAITEN ");
            sb.AppendLine("     AND  C1.CD_KAISYA = C4.CD_KAISYA ");
            sb.AppendLine("     AND  C1.CD_OKYAKU = C4.CD_OKYAKU ");
            // おもてなし-1242 2019/11/18 sh.ka END

            sb.AppendLine(" LEFT JOIN TBV0214M SYND");
            sb.AppendLine("    ON SYND.CD_HANBAITEN = C4.CD_HANBAITEN");
            sb.AppendLine("   AND SYND.CD_KAISYA=C4.CD_KAISYA AND SYND.CD_SYAIN=C4.CD_STAFF");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   C1.CD_HANBAITEN = :CD_Hanbaiten");
            sb.AppendLine(" AND C1.CD_KAISYA = :CD_Kaisya");
            sb.AppendLine(" AND C1.CD_OKYAKU = :CD_Okyaku");
            sb.AppendLine(" AND C1.KB_KYAMASYO != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Okyaku", CD_Okyaku);

            // おもてなし-1242 2019/11/18 sh.ka START
            command.Add(":CD_Tenpo", CD_TENPO);
            // おもてなし-1242 2019/11/18 sh.ka END

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var dtoCust = new BatchCustomerDTO();
            CommonUtil.SetDTOValueFromDataTable(dtoCust, dt);

            //家族誕生日の追加
            dtoCust.FMLBTHS = GetCustomerFamilyBirthday(CD_Kaisya, CD_Okyaku);

            //担当SCの設定
            if (string.IsNullOrEmpty(dtoCust.CD_STAFF))
            {
                var lstTanto = GetSmbKokyakuTanto(CD_Kaisya, CD_TENPO, CD_Okyaku);
                if (lstTanto != null)
                {
                    dtoCust.CD_STAFF = lstTanto.CD_STAFF;
                    dtoCust.CD_STAFFTEN = lstTanto.CD_STAFFTEN;
                    dtoCust.KJ_SYAINMEI = lstTanto.KJ_SYAINMEI;
                }
            }

            //システム由来を1(ai21)に設定
            dtoCust.CD_SRCSYS = 1;
            dtoCust.KB_DCSTMR = DCSTMR_AI21;

            return dtoCust;
        }

        /// <summary>
        /// 顧客担当DBから担当SC情報を取得する
        /// </summary>
        /// <param name="CD_KAISYA">会社コード</param>
        /// <param name="CD_TENPO">店舗コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <returns>顧客担当DTO</returns>
        private BatchTBAZ006MDTO GetSmbKokyakuTanto(string CD_KAISYA, string CD_TENPO, string CD_Okyaku)
        {
            string sql =
                " SELECT t1.CD_KAISYA, t1.CD_OKYAKU, t1.KB_TANTOBUN, t1.CD_STAFFTEN, t1.CD_STAFF, SYND.KJ_SYAINMEI"
              + " FROM TBAZ006M t1 "
              + " LEFT JOIN TBV0214M SYND"
              + "    ON SYND.CD_HANBAITEN = t1.CD_HANBAITEN"
              + "   AND SYND.CD_KAISYA=t1.CD_KAISYA AND SYND.CD_SYAIN=t1.CD_STAFF"
              + " WHERE t1.CD_HANBAITEN = :CD_HANBAITEN "
              + "  AND t1.CD_KAISYA = :CD_KAISYA "
              + "  AND t1.CD_OKYAKU = :CD_OKYAKU ";

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sql;
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_KAISYA);
            command.Add(":CD_OKYAKU", CD_Okyaku);

            var dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<BatchTBAZ006MDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            //担当区分=5は採用
            var lstTgt = list.Where(a => a.KB_TANTOBUN == "5");
            if (lstTgt.Any())
            {
                return lstTgt.First();
            }

            //自店舗、担当区分順リスト
            var lstPrim = list.Where(a => a.CD_STAFFTEN == CD_TENPO).OrderBy(b => b.KB_TANTOBUN);
            if (lstPrim.Any())
            {
                return lstPrim.First();
            }
            //他店舗、担当区分順リスト
            var lstSecd = list.Where(a => a.CD_STAFFTEN != CD_TENPO).OrderBy(b => b.KB_TANTOBUN).OrderBy(b => b.CD_STAFFTEN);
            if (lstSecd.Any())
            {
                return lstSecd.First();
            }

            return null;
        }

        /// <summary>
        /// i-CROP-jから顧客情報を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Okyaku">お客様コード</param>
        /// <returns>顧客情報DTO</returns>
        private BatchCustomerDTO GetCustomerFromIcj(string CD_Kaisya, string CD_Okyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" C1.CD_KAISYA");                 //顧客管理DB.会社コード
            sb.AppendLine(",C1.CD_OKYAKU");                 //顧客管理DB.お客コード
            sb.AppendLine(",C1.KN_OKYAKUSE");               //顧客管理DB.お客様カナ姓
            sb.AppendLine(",C1.KN_OKYAKUME");               //顧客管理DB.お客様カナ名
            // 漢字姓名が共に全角ブランクの場合、短縮名を設定
            sb.AppendLine(",CASE WHEN TRIM(BOTH '　' FROM TRIM(C1.KJ_OKYAKUM1)) IS NULL");  //顧客管理DB.お客さま名漢字1
            sb.AppendLine("      AND  TRIM(BOTH '　' FROM TRIM(C1.KJ_OKYAKUM2)) IS NULL");
            sb.AppendLine("THEN C1.MJ_TANSYUKU");
            sb.AppendLine("ELSE C1.KJ_OKYAKUM1");
            sb.AppendLine("END");
            sb.AppendLine("AS KJ_OKYAKUM1");               
            sb.AppendLine(",C1.KJ_OKYAKUM2");               //顧客管理DB.お客さま名漢字2
            sb.AppendLine(",C1.NO_TEL");                    //顧客管理DB.電話番号
            sb.AppendLine(",C1.KB_KYAMASYO");               //顧客管理DB.顧客抹消区分
            sb.AppendLine(",C1.DT_KOSIN");                  //顧客管理DB.更新日時

            sb.AppendLine(",C2.KB_SEIBETU");                //Ｊ顧客付加ＤＢ.性別区分
            sb.AppendLine(",C2.NO_KEITAI");                 //Ｊ顧客付加ＤＢ.携帯電話番号
            sb.AppendLine(",C2.DD_SEINEN");                 //Ｊ顧客付加ＤＢ.生年月日

            sb.AppendLine(",C2.CD_JTTENPO CD_STAFFTEN");    //Ｊ顧客付加ＤＢ.スタッフ店舗コード
            sb.AppendLine(",C2.CD_JTSTAFF CD_STAFF");       //Ｊ顧客付加ＤＢ.スタッフコード
            sb.AppendLine(",SYND.KJ_SYAINMEI");             //顧客担当社員名

            sb.AppendLine(",C3.KB_KYAYOBI1 ");              //Ｊ顧客メモDB.顧客予備区分１ 
            sb.AppendLine(",C3.KB_KYAYOBI2 ");              //Ｊ顧客メモDB.顧客予備区分２ 
            sb.AppendLine(",C3.KB_KYAYOBI3 ");              //Ｊ顧客メモDB.顧客予備区分３ 
            sb.AppendLine(",C3.KB_KYAYOBI4 ");              //Ｊ顧客メモDB.顧客予備区分４ 
            sb.AppendLine(",C3.KB_KYAYOBI5 ");              //Ｊ顧客メモDB.顧客予備区分５ 
            sb.AppendLine(",C3.KB_KYAYOBI6 ");              //Ｊ顧客メモDB.顧客予備区分６ 
            sb.AppendLine(",C3.KB_KYAYOBI7 ");              //Ｊ顧客メモDB.顧客予備区分７ 
            sb.AppendLine(",C3.KB_KYAYOBI8 ");              //Ｊ顧客メモDB.顧客予備区分８ 
            sb.AppendLine(",C3.KB_KYAYOBI9 ");              //Ｊ顧客メモDB.顧客予備区分９ 
            sb.AppendLine(",C3.KB_KYAYOB10 ");              //Ｊ顧客メモDB.顧客予備区分１０ 

            sb.AppendLine(" FROM TBTEC04G C1");
            sb.AppendLine(" LEFT JOIN TBTEC08G C2");
            sb.AppendLine("    ON C2.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C2.CD_KAISYA=C1.CD_KAISYA AND C2.CD_OKYAKU=C1.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBTEC13G C3");
            sb.AppendLine("    ON C3.CD_HANBAITEN = C1.CD_HANBAITEN");
            sb.AppendLine("   AND C3.CD_KAISYA=C1.CD_KAISYA AND C3.CD_OKYAKU=C1.CD_OKYAKU");
            sb.AppendLine(" LEFT JOIN TBV0214M SYND");
            sb.AppendLine("    ON SYND.CD_HANBAITEN = C2.CD_HANBAITEN");
            sb.AppendLine("   AND SYND.CD_KAISYA=C2.CD_KAISYA AND SYND.CD_SYAIN=C2.CD_JTSTAFF");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   C1.CD_HANBAITEN = :CD_Hanbaiten");
            sb.AppendLine(" AND C1.CD_KAISYA = :CD_Kaisya");
            sb.AppendLine(" AND C1.CD_OKYAKU = :CD_Okyaku");
            sb.AppendLine(" AND C1.KB_KYAMASYO != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Okyaku", CD_Okyaku);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var dto = new BatchCustomerDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            //家族誕生日の追加
            dto.FMLBTHS = GetCustomerFamilyBirthdayIcj(CD_Kaisya, CD_Okyaku);

            //システム由来を2(icj)に設定
            dto.CD_SRCSYS = 2;
            dto.KB_DCSTMR = DCSTMR_ICJ;

            return dto;
        }

        /// <summary>
        /// 取得した顧客情報を予約情報DTOへ移送する
        /// </summary>
        /// <param name="reservation">予約情報DTO</param>
        /// <param name="customer">顧客情報DTO</param>
        private void FillCustomerData(GetReservationBatchDTO reservation, BatchCustomerDTO customer)
        {
            if (customer != null)
            {
                reservation.KNOKYAKUSE = customer.KN_OKYAKUSE;                     //顧客基本DB.お客様名カナ（姓）
                reservation.KNOKYAKUME = customer.KN_OKYAKUME;                     //顧客基本DB.お客様名カナ（名）
                reservation.KJOKYAKUM1 = customer.KJ_OKYAKUM1;                     //顧客基本DB.お客様名（姓）
                reservation.KJOKYAKUM2 = customer.KJ_OKYAKUM2;                     //顧客基本DB.お客様名（名）
                reservation.NOTEL = customer.NO_TEL;                               //顧客基本DB.電話番号
                reservation.DDSEINEN = customer.DD_SEINEN;                         //顧客付加DB.生年月日
                reservation.KBSEIBETU = customer.KB_SEIBETU;                       //顧客付加DB.性別
                reservation.NOKEITAI = customer.NO_KEITAI;                         //顧客付加DB.携帯電話番号
                reservation.FMLBTHS = customer.FMLBTHS;                            //家族DB.生年月日
                reservation.KBKYAYOBI1 = customer.KB_KYAYOBI1;                     //顧客メモDB.顧客予備区分１
                reservation.KBKYAYOBI2 = customer.KB_KYAYOBI2;                     //顧客メモDB.顧客予備区分２
                reservation.KBKYAYOBI3 = customer.KB_KYAYOBI3;                     //顧客メモDB.顧客予備区分３
                reservation.KBKYAYOBI4 = customer.KB_KYAYOBI4;                     //顧客メモDB.顧客予備区分４
                reservation.KBKYAYOBI5 = customer.KB_KYAYOBI5;                     //顧客メモDB.顧客予備区分５
                reservation.KBKYAYOBI6 = customer.KB_KYAYOBI6;                     //顧客メモDB.顧客予備区分６
                reservation.KBKYAYOBI7 = customer.KB_KYAYOBI7;                     //顧客メモDB.顧客予備区分７
                reservation.KBKYAYOBI8 = customer.KB_KYAYOBI8;                     //顧客メモDB.顧客予備区分８
                reservation.KBKYAYOBI9 = customer.KB_KYAYOBI9;                     //顧客メモDB.顧客予備区分９
                reservation.KBKYAYOB10 = customer.KB_KYAYOB10;                     //顧客メモDB.顧客予備区分１0
                reservation.CDSTAFFTEN = customer.CD_STAFFTEN;                     //スタッフ店舗コード
                reservation.CDSTAFF = customer.CD_STAFF;                           //スタッフコード
                reservation.KJSYAINMEI = customer.KJ_SYAINMEI;                     //スタッフ名
                
                reservation.KB_DCSTMR = customer.KB_DCSTMR;                        //基幹顧客区分
            }
        }

        /// <summary>
        /// ai21から車両情報を取得する
        /// </summary>
        /// <param name="dto">予約情報DTO</param>
        /// <returns>車両情報DTO</returns>
        private BatchCarInfoDTO GetCarInfoFromAi21(GetReservationBatchDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT");
            sb.AppendLine(" S1.CD_KAISYA");                                         //車両基本DB.会社コード
            sb.AppendLine(",S1.CD_OKYAKU");                                         //車両基本DB.お客さまコード
            sb.AppendLine(",S1.CD_NORIKUSI");                                       //車両基本DB.登録ＮＯ陸支コード
            sb.AppendLine(",S1.KB_NOSYASYU");                                       //車両基本DB.登録ＮＯ車種区分
            sb.AppendLine(",S1.CD_NOGYOTAI");                                       //車両基本DB.登録ＮＯ業態コード
            sb.AppendLine(",S1.NO_NOSEIRI");                                        //車両基本DB.登録ＮＯ整理番号
            sb.AppendLine(",RKD.KJ_RIKUSIM");                                       //陸支コードDB.登録NO陸支名称
            sb.AppendLine(",S1.MJ_SYAMEI");                                         //車両基本DB.車名
            sb.AppendLine(",S1.CD_COLOR");                                          //車両基本DB.カラーコード
            sb.AppendLine(",S1.KB_SINCYU");                                         //車両基本DB.顧客分類（新中区分）
            sb.AppendLine(",TO_CHAR(S1.DD_SYODOTOR,'YYYY/MM/DD') DD_SYODOTOR");     //車両基本DB.初度登録年月日
            sb.AppendLine(",TO_CHAR(S1.DD_SYKNMANR,'YYYY/MM/DD') DD_SYKNMANR");     //車両基本DB.車検満了日
            sb.AppendLine(",TO_CHAR(S2.DD_NOUSYA,'YYYY/MM/DD') DD_NOUSYA");         //車両付加DB.納車日
            sb.AppendLine(",S2.CD_HANKAISY");                                       //車両付加DB.販売会社
            sb.AppendLine(",S2.CD_HANTENPO");                                       //車両付加DB.販売店舗コード
            sb.AppendLine(",S2.MJ_SIYOSYA");                                        //車両付加DB.使用者
            sb.AppendLine(",S2.KB_SYRYSKBT");                                       //車両付加DB.車両識別区分
            sb.AppendLine(",S1.MJ_FRAMEKAT");                                       //車両基本DB.フレーム型式
            sb.AppendLine(",S1.NO_FRAME");                                          //車両基本DB.フレームＮＯ
            sb.AppendLine(",S1.DT_KOSIN");                                          //車両基本DB.更新日時
            sb.AppendLine(",TMHN.KJ_TENTANMS");                                     //共通店舗DB.販売店舗名称
            sb.AppendLine(",SRMM.KB_SYAYOBI1 ");              //車両メモDB.車両予備区分１ 
            sb.AppendLine(",SRMM.KB_SYAYOBI2 ");              //車両メモDB.車両予備区分２ 
            sb.AppendLine(",SRMM.KB_SYAYOBI3 ");              //車両メモDB.車両予備区分３ 
            sb.AppendLine(",SRMM.KB_SYAYOBI4 ");              //車両メモDB.車両予備区分４ 
            sb.AppendLine(",SRMM.KB_SYAYOBI5 ");              //車両メモDB.車両予備区分５ 
            sb.AppendLine(",SRMM.KB_SYAYOBI6 ");              //車両メモDB.車両予備区分６ 
            sb.AppendLine(",SRMM.KB_SYAYOBI7 ");              //車両メモDB.車両予備区分７ 
            sb.AppendLine(",SRMM.KB_SYAYOBI8 ");              //車両メモDB.車両予備区分８ 
            sb.AppendLine(",SRMM.KB_SYAYOBI9 ");              //車両メモDB.車両予備区分９ 
            sb.AppendLine(",SRMM.KB_SYAYOB10 ");              //車両メモDB.車両予備区分１０ 

            sb.AppendLine(" FROM TBAZ017M S1");
            sb.AppendLine(" LEFT JOIN TBV0213M RKD");
            sb.AppendLine("    ON RKD.CD_HANBAITEN = S1.CD_HANBAITEN");
            sb.AppendLine("   AND RKD.CD_KAISYA=S1.CD_KAISYA AND RKD.CD_RIKUSI=S1.CD_NORIKUSI");
            sb.AppendLine(" LEFT JOIN TBAZ018M S2");
            sb.AppendLine("    ON S2.CD_HANBAITEN = S1.CD_HANBAITEN");
            sb.AppendLine("   AND S2.CD_KAISYA=S1.CD_KAISYA AND S2.CD_NORIKUSI=S1.CD_NORIKUSI AND S2.KB_NOSYASYU=S1.KB_NOSYASYU AND S2.CD_NOGYOTAI=S1.CD_NOGYOTAI AND S2.NO_NOSEIRI=S1.NO_NOSEIRI");
            sb.AppendLine(" LEFT JOIN TBV0201M TMHN");
            sb.AppendLine("    ON TMHN.CD_HANBAITEN = S2.CD_HANBAITEN");
            sb.AppendLine("   AND TMHN.CD_KAISYA=S2.CD_KAISYA AND TMHN.CD_TENPO=S2.CD_HANTENPO");
            sb.AppendLine(" LEFT JOIN TBAZ020M SRMM ON SRMM.CD_HANBAITEN = S1.CD_HANBAITEN");
            sb.AppendLine("                            AND SRMM.CD_KAISYA = S1.CD_KAISYA");
            sb.AppendLine("                            AND S1.CD_OKYAKU = SRMM.CD_OKYAKU");
            sb.AppendLine("                            AND S1.CD_NORIKUSI = SRMM.CD_NORIKUSI");
            sb.AppendLine("                            AND S1.KB_NOSYASYU = SRMM.KB_NOSYASYU");
            sb.AppendLine("                            AND S1.CD_NOGYOTAI = SRMM.CD_NOGYOTAI");
            sb.AppendLine("                            AND S1.NO_NOSEIRI = SRMM.NO_NOSEIRI");

            sb.AppendLine(" WHERE ");
            sb.AppendLine("   S1.CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine(" AND S1.CD_KAISYA = :CD_KAISYA");
            sb.AppendLine(" AND S1.CD_OKYAKU = :CD_OKYAKU");
            sb.AppendLine(" AND S1.CD_NORIKUSI = :CD_NORIKUSI");
            sb.AppendLine(" AND S1.KB_NOSYASYU = :KB_NOSYASYU");
            sb.AppendLine(" AND S1.CD_NOGYOTAI = :CD_NOGYOTAI");
            sb.AppendLine(" AND S1.NO_NOSEIRI = :NO_NOSEIRI");
            sb.AppendLine(" AND S1.KB_SYAMASSY != '1'");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", dto.CdKaisya);
            command.Add(":CD_OKYAKU", dto.CDOKYAKU);
            command.Add(":CD_NORIKUSI", dto.CDNORIKUSI);
            command.Add(":KB_NOSYASYU", dto.KBNOSYASYU);
            command.Add(":CD_NOGYOTAI", dto.CDNOGYOTAI);
            command.Add(":NO_NOSEIRI", dto.NONOSEIRI);

            DataTable dt = new DataTable();
            try
            {
                this.Fill(dt, command);
            }
            catch (Exception ex)
            {
                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }
            if (dt.Rows.Count == 0)
            {
                return null;
            }
            var val = new BatchCarInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(val, dt);

            //システム由来を1(ai21)に設定
            val.CD_SRCSYS = 1;
            val.KB_DCSTMR = DCSTMR_AI21;
            return val;
        }

        /// <summary>
        /// i-CROP-jから車両情報を取得する
        /// </summary>
        /// <param name="dto">予約情報DTO</param>
        /// <returns>車両情報DTO</returns>
        private BatchCarInfoDTO GetCarInfoFromIcj(GetReservationBatchDTO dto)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(" SELECT");
            sb.Append(" S1.CD_KAISYA");                                         //車両管理DB.会社コード
            sb.Append(",S1.CD_OKYAKU");                                         //車両管理DB.お客さまコード
            sb.Append(",S1.CD_NORIKUSI");                                       //車両管理DB.登録ＮＯ陸支コード
            sb.Append(",S1.KB_NOSYASYU");                                       //車両管理DB.登録ＮＯ車種区分
            sb.Append(",S1.CD_NOGYOTAI");                                       //車両管理DB.登録ＮＯ業態コード
            sb.Append(",S1.NO_NOSEIRI");                                        //車両管理DB.登録ＮＯ整理番号
            sb.Append(",RKD.KJ_RIKUSIM");                                       //陸支コードDB.登録NO陸支名称
            //--車名空白の場合はTBV0232Mより取得
            sb.Append(",CASE WHEN TRIM(BOTH '　' FROM TRIM(S1.MJ_SYAMEI)) IS NULL ");  //車両管理DB.車名
            sb.Append("     THEN SRSC.MJ_SYAMEI");
            sb.Append("     ELSE S1.MJ_SYAMEI END");
            sb.Append(" as MJ_SYAMEI");
            sb.Append(",S1.CD_COLOR");                                          //車両管理DB.カラーコード
            sb.Append(",S1.KB_SINCYU");                                         //車両管理DB.顧客分類（新中区分）
            sb.Append(",S1.DD_SYOTORO DD_SYODOTOR");                            //車両管理DB.初度登録年月日
            sb.Append(",S1.DD_SYAKENMN DD_SYKNMANR");                           //車両管理DB.車検満了日
            //sb.AppendLine(",S2.CD_HANKAISY");                                       //車両付加DB.販売会社
            //sb.AppendLine(",S2.CD_HANTENPO");                                       //車両付加DB.販売店舗コード
            //sb.AppendLine(",S2.MJ_SIYOSYA");                                        //車両付加DB.使用者
            sb.Append(",S1.MJ_FRAMEKAT");                                       //車両管理DB.フレーム型式
            sb.Append(",S1.NO_FRAME");                                          //車両管理DB.フレームＮＯ
            sb.Append(",S1.DT_KOSIN");                                          //車両管理DB.更新日時
            sb.Append(",SRMM.KB_SYAYOBI1 ");              //Ｊ車両メモDB.車両予備区分１
            sb.Append(",SRMM.KB_SYAYOBI2 ");              //Ｊ車両メモDB.車両予備区分２ 
            sb.Append(",SRMM.KB_SYAYOBI3 ");              //Ｊ車両メモDB.車両予備区分３ 
            sb.Append(",SRMM.KB_SYAYOBI4 ");              //Ｊ車両メモDB.車両予備区分４ 
            sb.Append(",SRMM.KB_SYAYOBI5 ");              //Ｊ車両メモDB.車両予備区分５ 
            sb.Append(",SRMM.KB_SYAYOBI6 ");              //Ｊ車両メモDB.車両予備区分６ 
            sb.Append(",SRMM.KB_SYAYOBI7 ");              //Ｊ車両メモDB.車両予備区分７ 
            sb.Append(",SRMM.KB_SYAYOBI8 ");              //Ｊ車両メモDB.車両予備区分８ 
            sb.Append(",SRMM.KB_SYAYOBI9 ");              //Ｊ車両メモDB.車両予備区分９ 
            sb.Append(",SRMM.KB_SYAYOB10 ");              //Ｊ車両メモDB.車両予備区分１０ 

            sb.Append(" FROM TBTEC05G S1");
            sb.Append(" LEFT JOIN TBV0213M RKD ON RKD.CD_KAISYA=S1.CD_KAISYA AND RKD.CD_RIKUSI=S1.CD_NORIKUSI");
            sb.Append(" LEFT JOIN TBTEC12G SRMM ON SRMM.CD_KAISYA=S1.CD_KAISYA");
            sb.Append("                               AND S1.CD_OKYAKU = SRMM.CD_OKYAKU");
            sb.Append("                               AND S1.CD_NORIKUSI = SRMM.CD_NORIKUSI");
            sb.Append("                               AND S1.KB_NOSYASYU = SRMM.KB_NOSYASYU");
            sb.Append("                               AND S1.CD_NOGYOTAI = SRMM.CD_NOGYOTAI");
            sb.Append("                               AND S1.NO_NOSEIRI = SRMM.NO_NOSEIRI");
            sb.Append(" LEFT JOIN TBV0232M SRSC ON S1.CD_KAISYA = SRSC.CD_KAISYA");
            sb.Append("                               AND S1.CD_21SYAMEI = SRSC.CD_SYAMEI");
            sb.Append(" WHERE ");
            sb.Append("   S1.CD_KAISYA = :CD_KAISYA");
            sb.Append(" AND S1.CD_OKYAKU = :CD_OKYAKU");
            sb.Append(" AND S1.CD_NORIKUSI = :CD_NORIKUSI");
            sb.Append(" AND S1.KB_NOSYASYU = :KB_NOSYASYU");
            sb.Append(" AND S1.CD_NOGYOTAI = :CD_NOGYOTAI");
            sb.Append(" AND S1.NO_NOSEIRI = :NO_NOSEIRI");
            sb.Append(" AND S1.KB_SYAMASSY != '1'");

            // SQLコマンドの置換
            string sbText = sb.ToString();
            sbText = sbText.Replace(":CD_KAISYA", "'" + (dto.CdKaisya != null ? dto.CdKaisya.Trim() : "") + "'");
            sbText = sbText.Replace(":CD_OKYAKU", "'" + (dto.CDOKYAKU != null ? dto.CDOKYAKU.Trim() : "") + "'");
            sbText = sbText.Replace(":CD_NORIKUSI", "'" + (dto.CDNORIKUSI != null ? dto.CDNORIKUSI.Trim().PadRight(5) : "") + "'");
            string noGyotaiCd = dto.CDNOGYOTAI != null ? dto.CDNOGYOTAI.Trim() : "";
            string keyNoGyotaiCd = Microsoft.VisualBasic.Strings.StrConv(noGyotaiCd,
            Microsoft.VisualBasic.VbStrConv.Katakana |
            Microsoft.VisualBasic.VbStrConv.Narrow,
            0x411);
            sbText = sbText.Replace(":CD_NOGYOTAI", "'" + keyNoGyotaiCd + "'");
            string keyNoSyasyuKb = (dto.KBNOSYASYU ?? string.Empty).Trim().PadRight(3);
            sbText = sbText.Replace(":KB_NOSYASYU", "'" + keyNoSyasyuKb + "'");
            string keyNoSeiriNo = (dto.NONOSEIRI ?? string.Empty).Trim().PadLeft(4, '0');
            sbText = sbText.Replace(":NO_NOSEIRI", "'" + keyNoSeiriNo + "'");
            DataTable dt = new DataTable();

            try
            {
                // 処理の実行
                dt = GetFuriwakeData(sbText).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {

                Log.Error(string.Format("message:{0}", ex.Message));
                Console.WriteLine("{2:yyyy/MM/dd HH:mm:ss}:Retrieve Error:{0}. message:{1}", System.Reflection.MethodBase.GetCurrentMethod().Name, ex.Message, DateTime.Now);
                throw;
            }

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            var val = new BatchCarInfoDTO();
            CommonUtil.SetDTOValueFromDataTable(val, dt);

            //システム由来を2(icj)に設定
            val.CD_SRCSYS = 2;
            val.KB_DCSTMR = DCSTMR_ICJ;

            if (!string.IsNullOrEmpty(val.DD_SYODOTOR) && val.DD_SYODOTOR.Length == 8)
            {
                val.DD_SYODOTOR = string.Format("{0}/{1}/{2}", val.DD_SYODOTOR.Substring(0, 4), val.DD_SYODOTOR.Substring(4, 2), val.DD_SYODOTOR.Substring(6, 2));
            }
            if (!string.IsNullOrEmpty(val.DD_SYKNMANR) && val.DD_SYKNMANR.Length == 8)
            {
                val.DD_SYKNMANR = string.Format("{0}/{1}/{2}", val.DD_SYKNMANR.Substring(0, 4), val.DD_SYKNMANR.Substring(4, 2), val.DD_SYKNMANR.Substring(6, 2));
            }
            return val;
        }

        /// <summary>
        /// 取得した車両情報を予約情報DTOへ移送する
        /// </summary>
        /// <param name="reservation">予約情報DTO</param>
        /// <param name="carinfo"></param>
        private void FillCarInfoData(GetReservationBatchDTO reservation, BatchCarInfoDTO carinfo)
        {
            if (carinfo != null)
            {
                reservation.CDNORIKUSI = carinfo.CD_NORIKUSI;               //車両基本DB.登録ＮＯ陸支コード
                reservation.KBNOSYASYU = carinfo.KB_NOSYASYU;               //車両基本DB.登録ＮＯ車種区分
                reservation.CDNOGYOTAI = carinfo.CD_NOGYOTAI;               //車両基本DB.登録ＮＯ業態コード
                reservation.NONOSEIRI = carinfo.NO_NOSEIRI;                 //車両基本DB.登録ＮＯ整理番号
                reservation.KJRIKUSIM = carinfo.KJ_RIKUSIM;                 //陸支コードDB.登録NO陸支名称
                reservation.MJSYAMEI = carinfo.MJ_SYAMEI;                   //車両基本DB.車名
                reservation.CDCOLOR = carinfo.CD_COLOR;                     //車両基本DB.カラーコード
                reservation.KBSINCYU = carinfo.KB_SINCYU;                   //車両基本DB.顧客分類（新中区分）
                reservation.DDSYODOTOR = carinfo.DD_SYODOTOR;               //車両基本DB.初度登録年月日
                reservation.DDSYKNMANR = carinfo.DD_SYKNMANR;               //車両基本DB.車検満了日
                reservation.CDHANKAISY = carinfo.CD_HANKAISY;               //車両付加DB.販売会社
                reservation.CDHANTENPO = carinfo.CD_HANTENPO;               //車両付加DB.販売店舗コード
                reservation.MJSIYOSYA = carinfo.MJ_SIYOSYA;                 //車両付加DB.使用者
                reservation.KBSYRYSKBT = carinfo.KB_SYRYSKBT;               //車両付加DB.車両識別区分
                reservation.MJFRAMEKAT = carinfo.MJ_FRAMEKAT;               //車両基本DB.フレーム型式
                reservation.NOFRAME = carinfo.NO_FRAME;                     //車両基本DB.フレームＮＯ
                reservation.KJTENTANMS = carinfo.KJ_TENTANMS;               //共通店舗DB.販売店舗名称
                reservation.DDNOUSYA = carinfo.DD_NOUSYA;                    //車両付加DB.納車日
                reservation.KBSYAYOBI1 = carinfo.KB_SYAYOBI1;                     //顧客メモDB.顧客予備区分１
                reservation.KBSYAYOBI2 = carinfo.KB_SYAYOBI2;                     //顧客メモDB.顧客予備区分２
                reservation.KBSYAYOBI3 = carinfo.KB_SYAYOBI3;                     //顧客メモDB.顧客予備区分３
                reservation.KBSYAYOBI4 = carinfo.KB_SYAYOBI4;                     //顧客メモDB.顧客予備区分４
                reservation.KBSYAYOBI5 = carinfo.KB_SYAYOBI5;                     //顧客メモDB.顧客予備区分５
                reservation.KBSYAYOBI6 = carinfo.KB_SYAYOBI6;                     //顧客メモDB.顧客予備区分６
                reservation.KBSYAYOBI7 = carinfo.KB_SYAYOBI7;                     //顧客メモDB.顧客予備区分７
                reservation.KBSYAYOBI8 = carinfo.KB_SYAYOBI8;                     //顧客メモDB.顧客予備区分８
                reservation.KBSYAYOBI9 = carinfo.KB_SYAYOBI9;                     //顧客メモDB.顧客予備区分９
                reservation.KBSYAYOB10 = carinfo.KB_SYAYOB10;                     //顧客メモDB.顧客予備区分１0

                reservation.KB_DCSTMR = carinfo.KB_DCSTMR;                        //基幹顧客区分

            }
        }

        #region NOA取得メソッド
        /// <summary>
        /// NOA予約情報を抽出し、NOA予約テーブルをリストで返します。
        /// 抽出条件：対象の会社コード、店舗コードと一致するものかつ
        /// 　　　　　活動予定テーブルの更新日時が最新更新日マスタの最新更新日自から最新更新日至のものかつ
        /// 　　　　　活動予定テーブルの活動予定日が処理当日以降のもの
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns>検索したNOAデータのリスト</returns>
        private List<GetReservationBatchDTO> getReservationBatchFromNoa(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            //システム由来を3(NOA)に設定
            //list.ForEach(a => a.CDSRCSYS = 3);

            return new List<GetReservationBatchDTO>();
        }
        #endregion


        /// <summary>
        /// 顧客担当DBの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckTantoDTO> GetReservationModifiedTBAZ006M(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.CD_YOYAKU");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.DT_YOYAKU");
            sb.AppendLine(",S.CD_SMBYOYAKU");
            sb.AppendLine(",S.CD_OKYAKU");

            sb.AppendLine(",S.CD_CSTMR");
            sb.AppendLine(",S.DT_KOSIN");

            sb.AppendLine(",KTD.DT_KOSIN DT_KOSIN_SMB");                                        //

            sb.AppendLine(" FROM  ");
            sb.AppendLine(" (  ");
            sb.AppendLine("  SELECT ");
            sb.AppendLine("    S.CD_HANBAITEN, ");
            sb.AppendLine("    S.CD_YOYAKU, ");
            sb.AppendLine("    S.CD_KAISYA, ");
            sb.AppendLine("    S.CD_TENPO, ");
            sb.AppendLine("    S.DT_YOYAKU, ");
            sb.AppendLine("    S.CD_SMBYOYAKU, ");
            sb.AppendLine("    S.CD_OKYAKU, ");
            sb.AppendLine("    S.CD_CSTMR, ");
            sb.AppendLine("    S.DT_KOSIN ");
            sb.AppendLine("  FROM TVWL101T S ");
            sb.AppendLine("  WHERE S.CD_HANBAITEN = :CD_Hanbaiten ");
            sb.AppendLine("    AND S.CD_KAISYA = :CD_Kaisya ");
            sb.AppendLine("    AND S.CD_TENPO = :CD_Tenpo ");
            sb.AppendLine("    AND (S.KB_DELETE = '0' OR S.KB_DELETE IS NULL) ");
            sb.AppendLine("    AND S.DT_YOYAKU >= :DD_CurrentDate ");
            sb.AppendLine(") S ");
            sb.AppendLine("INNER JOIN  TBAZ006M KTD ");
            sb.AppendLine("    ON KTD.CD_HANBAITEN = S.CD_HANBAITEN ");
            sb.AppendLine("    AND KTD.CD_KAISYA = S.CD_KAISYA ");
            sb.AppendLine("    AND KTD.CD_OKYAKU = S.CD_OKYAKU ");
            sb.AppendLine("    AND KTD.DT_KOSIN BETWEEN ");
            sb.AppendLine("            TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine("            AND TO_DATE(:DD_LastupdateTo, 'YYYY/MM/DD HH24:MI:SS') ");
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_CurrentDate", DD_CurrentDate);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<ReservationCheckTantoDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckTantoDTO>(list, dt);

            foreach (var dtoCust in list)
            {
                //担当SCの設定
                var lstTanto = GetSmbKokyakuTanto(CD_Kaisya, CD_Tenpo, dtoCust.CdOkyaku);
                if (lstTanto != null)
                {
                    dtoCust.CD_STAFF_NEW = lstTanto.CD_STAFF;
                    dtoCust.CD_STAFFTEN_NEW = lstTanto.CD_STAFFTEN;
                    dtoCust.KJ_SYAINMEI_NEW = lstTanto.KJ_SYAINMEI;
                }
            }

            return list;
        }

        /// <summary>
        /// エンジニア計画DBの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckMekaDTO> GetReservationModifiedTBSA012G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            // 取得API呼び出し
            StringBuilder sbAi = new StringBuilder();
            sbAi.Append(" SELECT ");
            sbAi.Append(" SR.CD_KAISYA ");
            sbAi.Append(" , SR.CD_TENPO ");
            sbAi.Append(" , SR.NO_YOYAKUID ");
            sbAi.Append(" , SR.CD_YOYKMSAI ");
            sbAi.Append(" , EP.CD_SYAIN STALL_SYAIN_NEW ");
            sbAi.Append(" , SYND2.KJ_SYAINMEI STALL_SYAINM_NEW ");
            sbAi.Append(" , EP.DT_KOSIN DT_KOSIN_SMB ");
            sbAi.Append(" FROM ");
            sbAi.Append(" TBSA005G SR ");
            sbAi.Append(" LEFT JOIN( ");
            sbAi.Append(" SELECT ");
            sbAi.Append(" CD_KAISYA ");
            sbAi.Append(" , CD_TENPO ");
            sbAi.Append(" , NO_YOYAKUID ");
            sbAi.Append(" , CD_YOYKMSAI ");
            sbAi.Append(" , MIN(CD_SYAIN) CD_SYAIN ");
            sbAi.Append(" , MAX(DT_KOSIN) DT_KOSIN ");
            sbAi.Append(" FROM ");
            sbAi.Append(" TBSA012G ");
            sbAi.Append(" GROUP BY ");
            sbAi.Append(" CD_KAISYA ");
            sbAi.Append(" , CD_TENPO ");
            sbAi.Append(" , NO_YOYAKUID ");
            sbAi.Append(" , CD_YOYKMSAI ");
            sbAi.Append(" ) EP ");
            sbAi.Append(" ON EP.CD_KAISYA = SR.CD_KAISYA ");
            sbAi.Append(" AND EP.CD_TENPO = SR.CD_TENPO ");
            sbAi.Append(" AND EP.NO_YOYAKUID = SR.NO_YOYAKUID ");
            sbAi.Append(" AND EP.CD_YOYKMSAI = SR.CD_YOYKMSAI ");
            sbAi.Append(" LEFT JOIN TBV0214M SYND2 ");
            sbAi.Append(" ON SYND2.CD_KAISYA = EP.CD_KAISYA ");
            sbAi.Append(" AND SYND2.CD_SYAIN = EP.CD_SYAIN ");
            sbAi.Append(" WHERE ");
            sbAi.Append(" SR.MJ_SAKUJYO = '0' ");
            sbAi.Append(" AND EP.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo, 'YYYY/MM/DD HH24:MI:SS') ");
            // SQLコマンドの置換
            string sbText = sbAi.ToString();
            sbText = sbText.Replace(":DD_LastupdateTo", "'" + DD_LastupdateTo + "'");
            sbText = sbText.Replace(":DD_LastupdateFrom", "'" + DD_LastupdateFrom + "'");
            DataTable dtAi = new DataTable();
            // API処理の実行
            dtAi = GetFuriwakeData(sbText).GetAwaiter().GetResult();

            // おもてなしテーブル参照
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT ");
            sb.AppendLine(" S.CD_YOYAKU ");
            sb.AppendLine(" , S.CD_KAISYA ");
            sb.AppendLine(" , S.CD_TENPO ");
            sb.AppendLine(" , S.DT_YOYAKU ");
            sb.AppendLine(" , S.CD_SMBYOYAKU ");
            sb.AppendLine(" , S.DT_KOSIN ");
            sb.AppendLine(" , S.CD_YOYKMSAI ");
            sb.AppendLine(" FROM ");
            sb.AppendLine(" TVWL101T S ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine(" S.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND S.CD_KAISYA = :CD_Kaisya ");
            sb.AppendLine(" AND S.CD_TENPO = :CD_Tenpo ");
            sb.AppendLine(" AND(S.KB_DELETE = '0' OR S.KB_DELETE IS NULL) ");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_CurrentDate ");
            // コマンドの設定
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_CurrentDate", DD_CurrentDate);
            // SQLの実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            // LINQで結合
            var result = dt.AsEnumerable()
                .Join(
                    dtAi.AsEnumerable(),
                    a => new 
                    {
                        CD_KAISYA = a.Field<string>("CD_KAISYA")  
                        ,CD_TENPO = a.Field<string>("CD_TENPO") 
                        ,NO_YOYAKUID = a["CD_SMBYOYAKU"] == DBNull.Value ? "" : a.Field<string>("CD_SMBYOYAKU").Substring(1)
                        ,CD_YOYKMSAI = (long)(a.Field<int?>("CD_YOYKMSAI") ?? 0)
                    },
                    b => new 
                    {
                        CD_KAISYA = b.Table.Columns.Contains("CD_KAISYA") ? b.Field<string>("CD_KAISYA") : ""
                        ,CD_TENPO = b.Table.Columns.Contains("CD_TENPO") ? b.Field<string>("CD_TENPO") : ""
                        ,NO_YOYAKUID = b.Table.Columns.Contains("NO_YOYAKUID") ? b["NO_YOYAKUID"] == DBNull.Value ? "" : b.Field<long>("NO_YOYAKUID").ToString() : ""
                        ,CD_YOYKMSAI = b.Table.Columns.Contains("CD_YOYKMSAI") ? b.Field<long?>("CD_YOYKMSAI") ?? 0 : 0
                    },
                    (a, b) => new
                    {
                        CD_YOYAKU = a.Field<long>("CD_YOYAKU")
                        , CD_KAISYA = a.Field<string>("CD_KAISYA")
                        , CD_TENPO = a.Field<string>("CD_TENPO")
                        , DT_YOYAKU = a.Field<string>("DT_YOYAKU")
                        , CD_SMBYOYAKU = a.Field<string>("CD_SMBYOYAKU")
                        , DT_KOSIN = a.Field<DateTime>("DT_KOSIN")
                        , STALL_SYAIN_NEW = b.Field<string>("STALL_SYAIN_NEW")
                        , STALL_SYAINM_NEW = b.Field<string>("STALL_SYAINM_NEW")
                        , DT_KOSIN_SMB = b.Field<DateTime>("DT_KOSIN_SMB")
                    }
                );
            // 結果をデータテーブルに保存
            DataTable resultDt = new DataTable();
            resultDt = ToDataTable(result);
            // モデルに組み込み
            var list = new List<ReservationCheckMekaDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckMekaDTO>(list, resultDt);

            list.ForEach(a => a.NO_PRIO = 1);
            return list;
        }

        /// <summary>
        /// スタッフストール割当ＤＢの変更検出
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationCheckMekaDTO> GetReservationModifiedTBSA011G(string CD_Kaisya, string CD_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sbAi = new StringBuilder();
            sbAi.Append(" SELECT ");
            sbAi.Append(" SSW.CD_SYAIN ");
            sbAi.Append(" ,SSW.DT_KOSIN ");
            sbAi.Append(" ,SR.CD_KAISYA ");
            sbAi.Append(" ,SR.CD_TENPO ");
            sbAi.Append(" ,SR.NO_YOYAKUID ");
            sbAi.Append(" ,SR.CD_YOYKMSAI ");
            sbAi.Append(" FROM ");
            sbAi.Append(" TBSA005G SR ");
            sbAi.Append(" LEFT JOIN TBSA011G SSW ");
            sbAi.Append(" ON SSW.CD_KAISYA = SR.CD_KAISYA ");
            sbAi.Append(" AND SSW.CD_TENPO = SR.CD_TENPO ");
            sbAi.Append(" AND SSW.NO_STALL = SR.NO_STALL ");
            sbAi.Append(" AND TO_CHAR(SSW.DT_SAGYO, 'YYYYMMDD') = TO_CHAR(SR.DT_SIYOST, 'YYYYMMDD') ");
            sbAi.Append(" WHERE ");
            sbAi.Append(" SR.MJ_SAKUJYO = '0' ");
            sbAi.Append(" AND SSW.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom, 'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo, 'YYYY/MM/DD HH24:MI:SS') ");
            // SQLコマンドの置換
            string sbText = sbAi.ToString();
            sbText = sbText.Replace(":DD_LastupdateTo", "'" + DD_LastupdateTo + "'");
            sbText = sbText.Replace(":DD_LastupdateFrom", "'" + DD_LastupdateFrom + "'");
            // API処理の実行
            DataTable dtAi = new DataTable();
            dtAi = GetFuriwakeData(sbText).GetAwaiter().GetResult();

            // おもてなしテーブル参照
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" SELECT ");
            sb.AppendLine(" S.CD_YOYAKU ");
            sb.AppendLine(" , S.CD_KAISYA ");
            sb.AppendLine(" , S.CD_TENPO ");
            sb.AppendLine(" , S.DT_YOYAKU ");
            sb.AppendLine(" , S.CD_SMBYOYAKU ");
            sb.AppendLine(" , S.DT_KOSIN ");
            sb.AppendLine(" , S.CD_YOYKMSAI ");
            sb.AppendLine(" FROM ");
            sb.AppendLine(" TVWL101T S ");
            sb.AppendLine(" WHERE ");
            sb.AppendLine(" S.CD_HANBAITEN = :CD_HANBAITEN ");
            sb.AppendLine(" AND S.CD_KAISYA = :CD_Kaisya ");
            sb.AppendLine(" AND S.CD_TENPO = :CD_Tenpo ");
            sb.AppendLine(" AND (S.KB_DELETE = '0' OR S.KB_DELETE IS NULL) ");
            sb.AppendLine(" AND S.DT_YOYAKU >= :DD_CurrentDate ");
            // コマンドの設定
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_Kaisya", CD_Kaisya);
            command.Add(":CD_Tenpo", CD_Tenpo);
            command.Add(":DD_CurrentDate", DD_CurrentDate);
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            // LINQで結合（１回目）
            var smallResult = dt.AsEnumerable()
                .Join(
                    dtAi.AsEnumerable(),
                    a => new
                    {
                        CD_KAISYA = a.Field<string>("CD_KAISYA"),
                        CD_TENPO = a.Field<string>("CD_TENPO"),
                        NO_YOYAKUID = a["CD_SMBYOYAKU"] == DBNull.Value ? "" : a.Field<string>("CD_SMBYOYAKU").Substring(1),
                        CD_YOYKMSAI = (long)(a.Field<int?>("CD_YOYKMSAI") ?? 0)
                    },
                    b => new
                    {
                        CD_KAISYA = b.Table.Columns.Contains("CD_KAISYA") ? b.Field<string>("CD_KAISYA") : "",
                        CD_TENPO = b.Table.Columns.Contains("CD_TENPO") ? b.Field<string>("CD_TENPO") : "",
                        NO_YOYAKUID = b.Table.Columns.Contains("NO_YOYAKUID") ? b["NO_YOYAKUID"] == DBNull.Value ? "" : b.Field<long>("NO_YOYAKUID").ToString() : "",
                        CD_YOYKMSAI = b.Table.Columns.Contains("CD_YOYKMSAI") ? b.Field<long?>("CD_YOYKMSAI") ?? 0 : 0
                    },
                    (a, b) => new { a, b }
                )
                .GroupBy(x => new
                {
                    CD_YOYAKU = x.a.Field<long>("CD_YOYAKU"),
                    CD_KAISYA = x.a.Field<string>("CD_KAISYA"),
                    CD_TENPO = x.a.Field<string>("CD_TENPO"),
                    DT_YOYAKU = x.a.Field<string>("DT_YOYAKU"),
                    CD_SMBYOYAKU = x.a.Field<string>("CD_SMBYOYAKU"),
                    DT_KOSIN = x.a.Field<DateTime>("DT_KOSIN")
                })
                .Select(g => { 
                    var maxDtKosin = g.Max(x => x.b.Field<DateTime>("DT_KOSIN"));
                    return new
                    {
                        g.Key.CD_YOYAKU,
                        g.Key.CD_KAISYA,
                        g.Key.CD_TENPO,
                        g.Key.DT_YOYAKU,
                        g.Key.CD_SMBYOYAKU,
                        g.Key.DT_KOSIN,
                        DT_KOSIN_SMB = maxDtKosin,
                        STALL_SYAIN_NEW = g
                            .Where(x => x.b.Field<DateTime>("DT_KOSIN") == maxDtKosin)
                            .Select(x => x.b.Field<string>("CD_SYAIN"))
                            .Min()
                    };
                });

            DataTable smallDt = new DataTable();
            this.Fill(dt, command);
            // おもてなしテーブル参照２
            StringBuilder sbb = new StringBuilder();
            sbb.AppendLine(" SELECT ");
            sbb.AppendLine(" SYNS.CD_KAISYA ");
            sbb.AppendLine(" ,SYNS.CD_SYAIN ");
            sbb.AppendLine(" ,SYNS.KJ_SYAINMEI STALL_SYAINM_NEW ");
            sbb.AppendLine(" FROM ");
            sbb.AppendLine(" TBV0214M SYNS ");
            sbb.AppendLine(" WHERE ");
            sbb.AppendLine(" SYNS.CD_HANBAITEN = :CD_HANBAITEN ");
            // コマンドの設定
            DbCommand tbvCommand = this.Connection.CreateCommand();
            tbvCommand.Add(":CD_HANBAITEN", this.HanbaitenCd);
            tbvCommand.CommandText = sbb.ToString();
            DataTable dtt = new DataTable();
            this.Fill(dtt, tbvCommand);
            // LINQで結合（２回目）
            var result = smallResult.GroupJoin(
                dtt.AsEnumerable(),
                a => new
                {
                    CD_KAISYA = a.CD_KAISYA
                    , STALL_SYAIN_NEW = a.STALL_SYAIN_NEW
                },
                b => new
                {
                    CD_KAISYA = b.Field<string>("CD_KAISYA")
                    ,STALL_SYAIN_NEW = b.Field<string>("CD_SYAIN")
                },
                (a, gj) => new { a, gj }
            ).SelectMany(
                x => x.gj.DefaultIfEmpty(),
                (x, b) => new
                {
                    x.a.CD_YOYAKU
                    , x.a.CD_KAISYA
                    , x.a.CD_TENPO
                    , x.a.DT_YOYAKU
                    , x.a.CD_SMBYOYAKU
                    , x.a.DT_KOSIN
                    , x.a.STALL_SYAIN_NEW
                    , x.a.DT_KOSIN_SMB
                    , STALL_SYAINM_NEW = b.Field<string>("STALL_SYAINM_NEW")
                }
            );

            DataTable resultDt = new DataTable();
            resultDt = ToDataTable(result);
            var list = new List<ReservationCheckMekaDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationCheckMekaDTO>(list, resultDt);

            list.ForEach(a => a.NO_PRIO = 2);
            return list;
        }

        /// <summary>
        /// ストール予約DBの削除フラグより来店予定DBから削除対象を検出
        /// </summary>
        /// <param name="CD_Kaisya_Tenpo">会社コードと店舗コードの組み合わせ</param>
        /// <param name="DD_CurrentDate">処理当日</param>
        /// <param name="DD_LastupdateFrom">最新更新日自</param>
        /// <param name="DD_LastupdateTo">最新更新日至</param>
        /// <returns></returns>
        public List<ReservationDeleteCheckDTO> GetReservationDeletedTBSA001G(List<string> CD_Kaisya_Tenpo, string DD_CurrentDate, string DD_LastupdateFrom, string DD_LastupdateTo)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine(" S.NO_YOYAKUID");
            sb.AppendLine(",S.CD_KAISYA");
            sb.AppendLine(",S.CD_TENPO");
            sb.AppendLine(",S.DT_KOSIN");

            sb.AppendLine(" FROM TBSA001G S ");
            sb.AppendLine(" WHERE S.CD_HANBAITEN = :CD_Hanbaiten ");
            sb.AppendLine(" AND (S.CD_KAISYA, S.CD_TENPO) IN (" + string.Join(",", CD_Kaisya_Tenpo) + ")");
            sb.AppendLine(" AND S.DT_KOSIN BETWEEN TO_DATE(:DD_LastupdateFrom,'YYYY/MM/DD HH24:MI:SS') AND TO_DATE(:DD_LastupdateTo,'YYYY/MM/DD HH24:MI:SS') ");
            sb.AppendLine(" AND S.MJ_SAKUJYO='1' ");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_Hanbaiten", this.HanbaitenCd);
            command.Add(":DD_LastupdateFrom", DD_LastupdateFrom);
            command.Add(":DD_LastupdateTo", DD_LastupdateTo);

            DataTable dt = new DataTable();
            this.Fill(dt, command);
            var list = new List<ReservationDeleteCheckDTO>();
            CommonUtil.SetDTOListValueFromDataTable<ReservationDeleteCheckDTO>(list, dt);

            return list;
        }

        /// <summary>
        /// バッチで作成した予約IDを取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Smbyoyaku">SMB予約ID</param>
        /// <returns>予約ID</returns>
        public List<string> GetYoyakuId(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku)
        {
            List<string> yoyakuIdList = new List<string>();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_YOYAKU");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND CD_SMBYOYAKU = :CD_SMBYOYAKU");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            command.Add(":CD_SMBYOYAKU", CD_Smbyoyaku);

            var dt = new DataTable();
            this.Fill(dt, command);

            dt.Select().ToList().ForEach(row => yoyakuIdList.Add(row[0].ToString()));

            return yoyakuIdList;
        }

        /// <summary>
        /// バッチで作成した予約を取得する
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Smbyoyaku">SMB予約ID</param>
        /// <param name="DT_Yoyaku">予約年月日</param>
        /// <returns>予約情報</returns>
        public ReservationDTO GetYoyaku(string CD_Kaisya, string CD_Tenpo, string CD_Smbyoyaku, string DT_Yoyaku)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT *");
            sb.AppendLine("  FROM TVWL101T");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND CD_SMBYOYAKU = :CD_SMBYOYAKU");
            sb.AppendLine("   AND DT_YOYAKU = :DT_YOYAKU");
            sb.AppendLine("   AND KB_DELETE = :KB_DELETE");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            command.Add(":CD_SMBYOYAKU", CD_Smbyoyaku);
            command.Add(":DT_YOYAKU", DT_Yoyaku);
            command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.UnDelete);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            ReservationDTO dto = new ReservationDTO();
            CommonUtil.SetDTOValueFromDataTable(dto, dt);

            return dto;
        }

        /// <summary>
        /// サービス飛び込みの来店通知IDを取得します
        /// </summary>
        /// <param name="CD_Kaisya">会社コード</param>
        /// <param name="CD_Tenpo">店舗コード</param>
        /// <param name="CD_Cstmr">顧客ID</param>
        /// <param name="CD_Vcl">車両ID</param>
        /// <returns>来店通知ID</returns>
        public string GetWalkInServiceId(string CD_Kaisya, string CD_Tenpo, string CD_Cstmr, string CD_Vcl)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT CD_RTT");
            sb.AppendLine("  FROM TVWL225V");
            sb.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sb.AppendLine("   AND CD_KAISYA = :CD_KAISYA");
            sb.AppendLine("   AND CD_TENPO = :CD_TENPO");
            sb.AppendLine("   AND (DT_UKETSIKE >= :DT_TODAY");
            sb.AppendLine("   AND  DT_UKETSIKE < :DT_NEXTDAY)");
            sb.AppendLine("   AND CD_CSTMR = :CD_CSTMR");
            sb.AppendLine("   AND CD_VCL = :CD_VCL");
            sb.AppendLine("   AND CD_UMOKUTEKI_ALL LIKE '%' || :CD_UMOKUTEKI || '%'");
            sb.AppendLine("   AND DT_TAITEN IS NULL");

            DateTime toDay = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", CD_Kaisya);
            command.Add(":CD_TENPO", CD_Tenpo);
            command.Add(":DT_TODAY", toDay);
            command.Add(":DT_NEXTDAY", toDay.AddDays(1));
            command.Add(":CD_CSTMR", CD_Cstmr);
            command.Add(":CD_VCL", CD_Vcl);
            command.Add(":CD_UMOKUTEKI", L2Constant.TVWL221MConst.CD_MOKUTEKI.WalkInService);

            var dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count != 1)
            {
                return null;
            }

            return dt.Rows[0].Field<object>(0).ToString();
        }

        /// <summary>
        /// 日付と時刻の文字列からDateTimeへ変換する
        /// </summary>
        /// <param name="dd"></param>
        /// <param name="tm"></param>
        /// <returns></returns>
        private DateTime ToDateTime(string dd, string tm)
        {
            DateTime result = DateTime.MinValue;
            if (string.IsNullOrEmpty(dd) || dd.Length != 8)
            {
                return DateTime.MinValue;
            }

            if (string.IsNullOrEmpty(tm))
            {
                string strdd = string.Format("{0}/{1}/{2}", dd.Substring(0, 4), dd.Substring(4, 2), dd.Substring(6, 2));
                result = DateTime.Parse(strdd);
            }
            else if (tm.Length == 4)
            {
                var strdd = string.Format("{0}/{1}/{2} {3}:{4}:00", dd.Substring(0, 4), dd.Substring(4, 2), dd.Substring(6, 2), tm.Substring(0, 2), tm.Substring(2, 2));
                result = DateTime.Parse(strdd);
            }
            return result;
        }

        /// <summary>
        /// ナンバーからおもてなし_顧客基本とおもてなし_車両基本を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="rikusimKj">登録NO陸支名称</param>
        /// <param name="noSyasyuKb">登録NO車種区分</param>
        /// <param name="noGyotaiCd">登録NO業態コード</param>
        /// <param name="noSeiriNo">登録NO整理番号</param>
        /// <returns>車両情報</returns>
        public DataTable GetCarAndCostomerInfoForOmotenashi(string kaisyaCd, string tenpoCd, string rikusimKj, string noSyasyuKb, string noGyotaiCd, string noSeiriNo)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT");
            sql.AppendLine("  T1.*");
            sql.AppendLine("  , T2.*");
            sql.AppendLine("FROM");
            sql.AppendLine("  TVWL011T T1");
            sql.AppendLine("  INNER JOIN TVWL010T T2");
            sql.AppendLine("    ON T1.CD_HANBAITEN = T2.CD_HANBAITEN");
            sql.AppendLine("   AND T1.CD_CSTMR = T2.CD_CSTMR");
            sql.AppendLine("WHERE");
            sql.AppendLine("  T1.CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("  AND T1.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T2.CD_KAISYA = :CD_KAISYA");
            sql.AppendLine("  AND T1.KJ_RIKUSIM= :KJ_RIKUSIM");
            sql.AppendLine("  AND T1.KB_NOSYASYU= :KB_NOSYASYU");
            sql.AppendLine("  AND T1.CD_NOGYOTAID= :CD_NOGYOTAID");
            sql.AppendLine("  AND T1.NO_NOSEIRI= :NO_NOSEIRI");
            sql.AppendLine("  AND T2.KB_ITIGEN = '1'"); // 一見客データのみ対象
            sql.AppendLine("ORDER BY T1.DT_SAKUSEI DESC");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", kaisyaCd);
            //command.Add(":CD_TENPO", tenpoCd);
            string keyRikusimKj = (rikusimKj ?? string.Empty).Trim();
            keyRikusimKj = ChangeValue(keyRikusimKj, 8);
            command.Add(":KJ_RIKUSIM", keyRikusimKj);
            string keyNoSyasyuKb = (noSyasyuKb ?? string.Empty).Trim().PadRight(3);
            command.Add(":KB_NOSYASYU", keyNoSyasyuKb);
            string cdNogyotaid = (noGyotaiCd ?? string.Empty).Trim();
            cdNogyotaid = ChangeValue(cdNogyotaid, 3);
            command.Add(":CD_NOGYOTAID", cdNogyotaid);
            string keyNoSeiriNo = (noSeiriNo ?? string.Empty).Trim().PadLeft(4, '0');
            command.Add(":NO_NOSEIRI", keyNoSeiriNo);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// SMBの単位(ストール表示区分)を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>SMBの単位(0:ストール単位 1:エンジニア単位)</returns>
        public string GetSmbUnit(string cdKaisya, string cdTenpo)
        {
            string result = string.Empty;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();

                sql.AppendLine("SELECT ");
                sql.AppendLine("	M016.NO_STALLHYJ ");
                sql.AppendLine("FROM ");
                sql.AppendLine("	TBSA016M M016 ");
                sql.AppendLine("WHERE ");
                sql.AppendLine("	M016.CD_HANBAITEN = :CD_HANBAITEN ");
                sql.AppendLine("	AND M016.CD_KAISYA = :CD_KAISYA ");
                sql.AppendLine("	AND M016.CD_TENPO = :CD_TENPO ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo.PadRight(3, ' '));

                // 実行
                DataTable dt = new DataTable();
                this.Fill(dt, command);

                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0]["NO_STALLHYJ"].ToString();
                }
            }

            return result;
        }

        /// <summary>
        /// 顧客関連性情報の取得(本人以外)
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <returns>顧客関連性情報</returns>
        public DataTable IsHasTVWL013T(decimal cdVcl, decimal cdCstmr)
        {
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT * ");
            sql.AppendLine("   FROM TVWL013T T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_VCL = :CD_VCL ");
            sql.AppendLine("    AND T1.CD_CSTMR = :CD_CSTMR ");
            sql.AppendLine("    AND T1.KB_ZOKUGARA <> :KB_ZOKUGARA ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_VCL", cdVcl);
            command.Add(":CD_CSTMR", cdCstmr);
            command.Add(":KB_ZOKUGARA", L2Constant.TVWL227TConst.KB_ZOKUGARA.Principal);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            return dt;
        }

        /// <summary>
        /// 顧客関連性の新規・更新処理
        /// </summary>
        /// <param name="cdVcl">車両ID</param>
        /// <param name="cdCstmr">顧客ID</param>
        /// <param name="cdKanrenCstmr">関連顧客ID</param>
        /// <returns>処理結果件数</returns>
        public int MergeTVWL013T(decimal cdVcl, decimal cdCstmr, decimal cdKanrenCstmr)
        {
            int ret = 0;

            using (DbCommand command = this.Connection.CreateCommand())
            {
                // SQL構築
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(" MERGE INTO TVWL013T T1 ");
                sql.AppendLine(" USING ( ");
                sql.AppendLine("       SELECT :CD_HANBAITEN AS CD_HANBAITEN ");
                sql.AppendLine("            , :CD_VCL AS CD_VCL ");
                sql.AppendLine("            , :CD_CSTMR AS CD_CSTMR ");
                sql.AppendLine("            , :KB_ZOKUGARA AS KB_ZOKUGARA ");
                sql.AppendLine("         FROM DUAL  ");
                sql.AppendLine("       ) T2 ");
                sql.AppendLine("    ON ( ");
                sql.AppendLine("             T1.CD_HANBAITEN = T2.CD_HANBAITEN ");
                sql.AppendLine("         AND T1.CD_VCL = T2.CD_VCL ");
                sql.AppendLine("         AND T1.CD_CSTMR = T2.CD_CSTMR ");
                sql.AppendLine("         AND T1.KB_ZOKUGARA = T2.KB_ZOKUGARA ");
                sql.AppendLine("       ) ");
                sql.AppendLine("  WHEN MATCHED THEN ");
                sql.AppendLine("       UPDATE  ");
                sql.AppendLine("         SET T1.DT_KOSIN = SYSDATE ");
                sql.AppendLine("           , T1.CD_KSNSYA = :CD_KSNSYA ");
                sql.AppendLine("           , T1.CD_KSNKINO = :CD_KSNKINO ");
                sql.AppendLine("  WHEN NOT MATCHED THEN ");
                sql.AppendLine("       INSERT ( ");
                sql.AppendLine("            CD_HANBAITEN ");
                sql.AppendLine("          , CD_VCL ");
                sql.AppendLine("          , CD_CSTMR ");
                sql.AppendLine("          , CD_KANRENCSTMR ");
                sql.AppendLine("          , KB_ZOKUGARA ");
                sql.AppendLine("          , DT_SAKUSEI ");
                sql.AppendLine("          , DT_KOSIN ");
                sql.AppendLine("          , CD_SKSISYA ");
                sql.AppendLine("          , CD_KSNSYA ");
                sql.AppendLine("          , CD_SKSIKINO ");
                sql.AppendLine("          , CD_KSNKINO ");
                sql.AppendLine("       ) ");
                sql.AppendLine("       VALUES( ");
                sql.AppendLine("            :CD_HANBAITEN ");
                sql.AppendLine("          , :CD_VCL ");
                sql.AppendLine("          , :CD_CSTMR ");
                sql.AppendLine("          , :CD_KANRENCSTMR ");
                sql.AppendLine("          , :KB_ZOKUGARA ");
                sql.AppendLine("          , SYSDATE ");
                sql.AppendLine("          , SYSDATE ");
                sql.AppendLine("          , :CD_SKSISYA ");
                sql.AppendLine("          , :CD_KSNSYA ");
                sql.AppendLine("          , :CD_SKSIKINO ");
                sql.AppendLine("          , :CD_KSNKINO ");
                sql.AppendLine("       ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_VCL", cdVcl);
                command.Add(":CD_CSTMR", cdCstmr);
                command.Add(":CD_KANRENCSTMR", cdKanrenCstmr);
                command.Add(":KB_ZOKUGARA", L0Constant.TVWL013TConst.KB_ZOKUGARA.Principal);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                ret = this.ExecuteNonQuery(command);
            }
            return ret;
        }

        /// <summary>
        /// SMB予約IDを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <param name="cdCstmObjId">カスタムオブジェクトID</param>
        /// <returns>SMB予約ID</returns>
        public string GetCdSmbyoyaku(string cdKaisya, string cdTenpo, string cdCstmObjId)
        {
            string cdSmbyoyaku = string.Empty;
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT T1.CD_SMBYOYAKU ");
            sql.AppendLine("   FROM TVWL115T T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");
            sql.AppendLine("    AND T1.CD_CSTMOBJID = :CD_CSTMOBJID ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));
            command.Add(":CD_CSTMOBJID", cdCstmObjId);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            if (dt.Rows.Count > 0)
            {
                // 既に登録済
                cdSmbyoyaku = dt.Rows[0]["CD_SMBYOYAKU"].ToString();
            }
            else
            {
                // 新規登録
                sql = new StringBuilder();
                sql.AppendLine(" INSERT INTO TVWL115T ");
                sql.AppendLine("   ( ");
                sql.AppendLine("     CD_HANBAITEN, ");
                sql.AppendLine("     CD_KAISYA, ");
                sql.AppendLine("     CD_TENPO, ");
                sql.AppendLine("     CD_SMBYOYAKU, ");
                sql.AppendLine("     CD_CSTMOBJID, ");
                sql.AppendLine("     DT_SAKUSEI, ");
                sql.AppendLine("     DT_KOSIN, ");
                sql.AppendLine("     CD_SKSISYA, ");
                sql.AppendLine("     CD_KSNSYA, ");
                sql.AppendLine("     CD_SKSIKINO, ");
                sql.AppendLine("     CD_KSNKINO ");
                sql.AppendLine("   ) ");
                sql.AppendLine(" VALUES ");
                sql.AppendLine("   ( ");
                sql.AppendLine("     :CD_HANBAITEN, ");
                sql.AppendLine("     :CD_KAISYA, ");
                sql.AppendLine("     :CD_TENPO, ");
                sql.AppendLine("     LPAD(TVWL115S.NEXTVAL, 10, 0), ");
                sql.AppendLine("     :CD_CSTMOBJID, ");
                sql.AppendLine("     SYSDATE, ");
                sql.AppendLine("     SYSDATE, ");
                sql.AppendLine("     :CD_SKSISYA, ");
                sql.AppendLine("     :CD_KSNSYA, ");
                sql.AppendLine("     :CD_SKSIKINO, ");
                sql.AppendLine("     :CD_KSNKINO ");
                sql.AppendLine("   ) ");

                command.CommandText = sql.ToString();

                // パラメータ構築
                command.Add(":CD_HANBAITEN", this.HanbaitenCd);
                command.Add(":CD_KAISYA", cdKaisya);
                command.Add(":CD_TENPO", cdTenpo);
                command.Add(":CD_CSTMOBJID", cdCstmObjId);
                command.Add(":CD_SKSISYA", this.UserId);
                command.Add(":CD_KSNSYA", this.UserId);
                command.Add(":CD_SKSIKINO", this.ProgramId);
                command.Add(":CD_KSNKINO", this.ProgramId);

                int result = this.ExecuteNonQuery(command);
                if (result > 0)
                {
                    // SMB予約ID取得のために再起呼び出し
                    return GetCdSmbyoyaku(cdKaisya, cdTenpo, cdCstmObjId);
                }

            }
            return cdSmbyoyaku;
        }

        /// <summary>
        /// 除外ストールマスタから取込対象外ストールNo取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdTenpo">店舗コード</param>
        /// <returns>取込対象外ストールNoリスト</returns>
        public List<int> GetOutStallNoList(string cdKaisya, string cdTenpo)
        {
            List<int> list = new List<int>();
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine(" SELECT T1.NO_STALL ");
            sql.AppendLine("   FROM TVWL116M T1 ");
            sql.AppendLine("  WHERE T1.CD_HANBAITEN = :CD_HANBAITEN ");
            sql.AppendLine("    AND T1.CD_KAISYA = :CD_KAISYA ");
            sql.AppendLine("    AND T1.CD_TENPO = :CD_TENPO ");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":CD_KAISYA", cdKaisya.PadRight(2));
            command.Add(":CD_TENPO", cdTenpo.PadRight(3));

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);

            foreach (DataRow item in dt.Rows)
            {
                list.Add(int.Parse(item["NO_STALL"].ToString()));
            }

            return list;
        }
        private string getDate()
        {
            DateTime currentDate = DateTime.Now;
            DateTime nextMonthDate = currentDate.AddMonths(1);
            DateTime resultDate = new DateTime(nextMonthDate.Year, nextMonthDate.Month, nextMonthDate.Day, 0, 0, 0);
            string resultDateString = resultDate.ToString("yyyy-MM-dd");
            return resultDateString;
        }        /// <summary>
        /// SYSDATE取得
        /// </summary>
        public DateTime GetSysDate()
        {
            DateTime result = DateTime.MaxValue;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("SELECT");
            sb.AppendLine("    SYSDATE");
            sb.AppendLine("FROM");
            sb.AppendLine("    DUAL");

            DbCommand command = this.Connection.CreateCommand();
            command.CommandText = sb.ToString();

            DataTable dt = new DataTable();
            this.Fill(dt, command);

            if (dt.Rows.Count > 0)
            {
                result = DateTime.Parse(dt.Rows[0]["SYSDATE"].ToString());
            }

            return result;
        }
        /// <summary>
        /// 削除された予約IDを取得
        /// </summary>
        /// <param name="cdKaisyaTenpo">バッチ実行対象会社、店舗</param>
        /// <param name="dtKosin">バッチ実行開始時間(DBシステム日時)</param>
        /// <returns></returns>
        public List<ReservationDeleteCheckDTO> GetDeletedYoyakuId(List<string> cdKaisyaTenpo, DateTime dtKosin)
        {            
            DbCommand command = this.Connection.CreateCommand();

            // SQL構築
            StringBuilder sql = new StringBuilder();

            sql.AppendLine("SELECT CD_KAISYA, CD_TENPO, CD_YOYAKU NO_YOYAKUID");
            sql.AppendLine("  FROM TVWL101T");
            sql.AppendLine(" WHERE CD_HANBAITEN = :CD_HANBAITEN");
            sql.AppendLine("   AND (CD_KAISYA, CD_TENPO) IN (" + string.Join(",", cdKaisyaTenpo) + ")");
            sql.AppendLine("   AND DT_KOSIN >= :DT_KOSIN");
            sql.AppendLine("   AND KB_DELETE = :KB_DELETE");

            command.CommandText = sql.ToString();

            // パラメータ構築
            command.Add(":CD_HANBAITEN", this.HanbaitenCd);
            command.Add(":DT_KOSIN", dtKosin);
            command.Add(":KB_DELETE", L1Constant.TVWL101TConst.KB_DELETE.Delete);

            // 実行
            DataTable dt = new DataTable();
            this.Fill(dt, command);
            List<ReservationDeleteCheckDTO> list = new List<ReservationDeleteCheckDTO>();
            CommonUtil.SetDTOListValueFromDataTable(list, dt);

            return list;
           }
        private string ChangeValue(string parameter, int length)
        {
            while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) < length)
            {
                parameter += " ";
            }
            if (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
            {
                while (System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(parameter) > length)
                {
                    parameter = parameter.Substring(0, parameter.Length - 1);
                }
            }
            return parameter;
        }

        /// <summary>
        /// IEnumerableをデータテーブルに変換
        /// </summary>
        /// <param name="data">IEnumerable</param>
        /// <returns>データテーブル</returns>
        private DataTable ToDataTable(IEnumerable data)
        {
            DataTable table = new DataTable();

            if (data == null)
                return table;

            bool columnsCreated = false;

            foreach (var item in data)
            {
                if (!columnsCreated)
                {
                    // 最初の要素から列を作成
                    PropertyInfo[] properties = item.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                    foreach (var prop in properties)
                    {
                        Type columnType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                        table.Columns.Add(prop.Name, columnType);
                    }
                    columnsCreated = true;
                }

                // 行を追加
                var values = new object[table.Columns.Count];
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    values[i] = item.GetType().GetProperty(table.Columns[i].ColumnName).GetValue(item) ?? DBNull.Value;
                }
                table.Rows.Add(values);
            }

            return table;
        }

        /// <summary>
        /// ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <returns>データテーブル</returns>
        private async Task<DataTable> GetFuriwakeData(string sqlText)
        {
            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == FURIWAKE_RESPONSE_SUCCESS))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }
            // 配列の準備
            DataTable list = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
            // テーブルを返却
            return list;
        }
    }
}
