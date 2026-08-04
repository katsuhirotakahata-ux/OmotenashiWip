using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.SfApi;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Remoting.Contexts;
using System.ServiceModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class ZyuyoMemoService : BaseService<L0ServiceContext, L0DbAccessContext>, IZyuyoMemoService
    {
        public ZyuyoMemoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        #region 列挙体
        /// <summary>
        /// 出力ログ切替フラグ
        /// </summary>
        private enum LogFlgs
        {
            Id,
            No
        }

        private enum RetDataTypes
        {
            String,
            DataTable
        }
        #endregion

        #region 非公開定数
        /// <summary>	
        /// DB更新対象テーブル名	
        /// </summary>	
        private const string UPDATE_DB = "TBTEC00G,TBTLC41G";
        #endregion

        /// <summary>
        /// 顧客車両情報を取得する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private CustomerCarModel GetCustomerInfo(string cdKaisya, decimal cdCstmr)
        {
            CustomerCarDTO customer=  this.DbContext.ZyuyoMemoRepository.GetCustomerInfo(cdKaisya, cdCstmr);
            if (customer == null)
            {
                return null;
            }
            return new CustomerCarModel(customer);
        }

        /// <summary>
        /// 重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <param name="skipHaramochiUpdate">
        /// true指定時は本メソッド内での腹持ち更新(ふりわけくんAPI)を行わず、
        /// 重要メモ情報もふりわけくんAPI照会ではなくローカルの腹持ちテーブルから直接取得する。          <br />
        /// 呼び出し元で既に腹持ち更新済みであることが前提（例：IC9L20101 ナンバー受信IF）。既定値はfalseで、従来動作から変更なし。
        /// </param>
        /// <returns>顧客車両情報</returns>
        public List<ZyuyoMemoModel> GetZyuyoMemoList(string cdKaisya, decimal cdCstmr, bool skipHaramochiUpdate = false)
        {
            var watch = Stopwatch.StartNew();
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            CustomerCarModel customerCar=GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return ZyuyoMemoList;
            }

            if (!skipHaramochiUpdate)
            {
                // 腹持ち更新処理
                RunFuriwakePeriodic("TBTEC00G", cdKaisya, customerCar);
                RunFuriwakePeriodic("TBTLC41G", cdKaisya, customerCar);
            }

            if (!string.IsNullOrEmpty(customerCar.CdDcstmr)){
                ZyuyoMemoList = skipHaramochiUpdate
                    ? GetZyuyoMemoListByIdLocal(cdKaisya, customerCar.CdDcstmr)
                    : GetZyuyoMemoListById(cdKaisya, customerCar.CdDcstmr);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri!=null)
                {
                    ZyuyoMemoList = skipHaramochiUpdate
                        ? GetZyuyoMemoListByNoLocal(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri)
                        : GetZyuyoMemoListByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri);
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// LTCを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>ltc</returns>
        public int CheckLTC(string cdKaisya, decimal cdCstmr, string[] ltcValues)
        {
            var watch = Stopwatch.StartNew();
            int i = -1;
            CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return i;
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr))
            {
                i = CheckLTCById(cdKaisya, customerCar.CdDcstmr, ltcValues);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri != null)
                {
                    i = CheckLTCByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri,ltcValues);
                }
            }
            Log.Trace(string.Format("CheckLTC End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return i;
        }

        /// <summary>
        /// 基幹顧客IDで重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListById(string cdKaisya, string cdDcstmr)
        {
            List<ZyuyoMemoDTO> dtoList = (List<ZyuyoMemoDTO>)Task.Run(() => GetFuriwakeData(this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoList(cdKaisya, cdDcstmr), LogFlgs.Id)).Result;
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 登録コードで重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            List<ZyuyoMemoDTO> dtoList = (List<ZyuyoMemoDTO>)Task.Run(() => GetFuriwakeData(this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoListByNo(cdKaisya, cdNorikusi,cdNogyotai,kbNosyasyu,noNoseiri), LogFlgs.No)).Result;
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 基幹顧客IDで重要メモ情報をローカルの腹持ちテーブルから直接取得する（ふりわけくんAPIを呼ばない）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListByIdLocal(string cdKaisya, string cdDcstmr)
        {
            List<ZyuyoMemoDTO> dtoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoListLocal(cdKaisya, cdDcstmr);
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 登録コードで重要メモ情報をローカルの腹持ちテーブルから直接取得する（ふりわけくんAPIを呼ばない）
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdNorikusi">登録ＮＯ陸支コード</param>
        /// <param name="cdNogyotai">登録ＮＯ業態コード</param>
        /// <param name="kbNosyasyu">登録ＮＯ車種区分</param>
        /// <param name="noNoseiri">登録ＮＯ整理番号</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListByNoLocal(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            List<ZyuyoMemoDTO> dtoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoListByNoLocal(cdKaisya, cdNorikusi, cdNogyotai, kbNosyasyu, noNoseiri);
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 基幹顧客IDでLTCを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public int CheckLTCById(string cdKaisya, string cdDcstmr, string[] ltcValues)
        {
            int i = this.DbContext.ZyuyoMemoRepository.CheckLTC(cdKaisya, cdDcstmr, ltcValues);
            return i;
        }

        /// <summary>
        /// 登録コードでLTCを取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public int CheckLTCByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri, string[] ltcValues)
        {
            int i = this.DbContext.ZyuyoMemoRepository.CheckLTC(cdKaisya, cdNorikusi, cdNogyotai, kbNosyasyu, noNoseiri,ltcValues);
            return i;
        }
        /// <summary>
        /// 最新の重要メモには文字列が含まれるかを判断
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>ltc</returns>
        public int SearchZyuyo(string cdKaisya, decimal cdCstmr, string searchText)
        {
            var watch = Stopwatch.StartNew();
            int i = -1;
            CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return i;
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr))
            {
                i = this.DbContext.ZyuyoMemoRepository.SearchZyuyo(cdKaisya, customerCar.CdDcstmr, searchText);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri != null)
                {
                    i = this.DbContext.ZyuyoMemoRepository.SearchZyuyo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri, searchText);
                }
            }
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return i;
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>memo</returns>
        public List<ZyuyoMemoModel> GetZyuyoMemoNew(string cdKaisya, List<TVWL010TDTO> cstmrList)
        {

            var watch = Stopwatch.StartNew();
            ZyuyoMemoModel model = new ZyuyoMemoModel();
            var ZyuyoMemoIdList = new List<TVWL010TDTO>();
            var ZyuyoMemoNoList = new List<TVWL010TDTO>();
            foreach (var cstmr in cstmrList)
            {
                if (string.IsNullOrEmpty(cstmr.CdDcstmr))
                {
                    ZyuyoMemoNoList.Add(cstmr);  //基幹顧客コードなし
                }
                else
                {
                    ZyuyoMemoIdList.Add(cstmr);  //基幹顧客コードあり
                }
            }
            List<ZyuyoMemoModel> zyuyoMemoByIdList = new List<ZyuyoMemoModel>();
            if (ZyuyoMemoIdList.Count > 0)
            {
                zyuyoMemoByIdList = GetZyuyoMemoNewsById(cdKaisya, ZyuyoMemoIdList);
            }
            List<ZyuyoMemoModel> zyuyoMemoByNoList = new List<ZyuyoMemoModel>();
            if (ZyuyoMemoNoList.Count > 0)
            {
                zyuyoMemoByNoList=GetZyuyoMemoNewsByNo(cdKaisya,ZyuyoMemoNoList);
            }
            List<ZyuyoMemoModel> zyuyoMemoList = new List<ZyuyoMemoModel>();
            if (zyuyoMemoByIdList != null && zyuyoMemoByIdList.Any())
            {
                zyuyoMemoList.AddRange(zyuyoMemoByIdList);
            }

            if (zyuyoMemoByNoList != null && zyuyoMemoByNoList.Any())
            {
                zyuyoMemoList.AddRange(zyuyoMemoByNoList);
            }
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return zyuyoMemoList;
        }

        /// <summary>
        /// 顧客IDで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="ZyuyoMemoIdList">基幹顧客コード</param>
        /// <returns>memo</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoNewsById(string cdKaisya, List<TVWL010TDTO> ZyuyoMemoIdList)
        {
            List<ZyuyoMemoDTO> zyuyoMemoByIdList = new List<ZyuyoMemoDTO>();
            zyuyoMemoByIdList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNew(cdKaisya, ZyuyoMemoIdList.Select(dto => dto.CdDcstmr).ToList());
            List<ZyuyoMemoModel> zyuyoMemoList = new List<ZyuyoMemoModel>();
            if (zyuyoMemoByIdList.Count > 0)
            {
                Dictionary<string, TVWL010TDTO> ZyuyoMemoIdDictionary = ZyuyoMemoIdList.ToDictionary(dto => dto.CdDcstmr);
                foreach (var dto in zyuyoMemoByIdList)
                {
                    if (ZyuyoMemoIdDictionary.TryGetValue(dto.CdDcstmr, out var tVWL010TDTO))
                    {
                        ZyuyoMemoModel zyuyoMemoModel = new ZyuyoMemoModel();
                        zyuyoMemoModel.CdCstmr = (decimal)tVWL010TDTO.CdCstmr;
                        zyuyoMemoModel.MjZyuyoMem = dto.MjZyuyoMem;
                        zyuyoMemoList.Add(zyuyoMemoModel);
                    }

                }


            }
            return zyuyoMemoList;
        }

        /// <summary>
        /// 登録ナンバーで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="ZyuyoMemoNoList">登録ナンバー</param>
        /// <returns>memo</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoNewsByNo(string cdKaisya, List<TVWL010TDTO> ZyuyoMemoNoList)
        {
            List<CustomerCarDTO> customerCars = new List<CustomerCarDTO>();
            List<ZyuyoMemoDTO> zyuyoMemoByNoList = new List<ZyuyoMemoDTO>();
            List<ZyuyoMemoModel> zyuyoMemoList = new List<ZyuyoMemoModel>();
            customerCars = this.DbContext.ZyuyoMemoRepository.GetCustomerInfo(cdKaisya, ZyuyoMemoNoList.Select(dto => dto.CdCstmr).ToList());
            customerCars = customerCars.Where(car => !string.IsNullOrEmpty(car.CdNoRikusi)
                          && !string.IsNullOrEmpty(car.CdNoGyotai)
                          && !string.IsNullOrEmpty(car.KbNoSyasyu)
                          && !string.IsNullOrEmpty(car.NoNoSeiri))
                          .ToList();
            if (customerCars.Count > 0)
            {
                zyuyoMemoByNoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNewByNo(cdKaisya, customerCars);
                if (zyuyoMemoByNoList.Count > 0)
                {
                    var carDictionary = customerCars.ToDictionary(dto => $"{dto.CdNoRikusi}|{dto.CdNoGyotai.Trim()}|{dto.KbNoSyasyu}|{dto.NoNoSeiri}", dto => dto);
                    foreach (var ZyuyoMemo in zyuyoMemoByNoList)
                    {
                        var key = $"{ZyuyoMemo.CdNoRikusi}|{ZyuyoMemo.CdNoGyotai.Trim()}|{ZyuyoMemo.KbNoSyasyu}|{ZyuyoMemo.NoNoSeiri}";
                        if (carDictionary.TryGetValue(key, out var customerCar))
                        {
                            ZyuyoMemoModel zyuyoMemoModel = new ZyuyoMemoModel();
                            zyuyoMemoModel.CdCstmr = (decimal)customerCar.CdCstmr;
                            zyuyoMemoModel.MjZyuyoMem = ZyuyoMemo.MjZyuyoMem;
                            zyuyoMemoList.Add(zyuyoMemoModel);

                        }
                    }
                }
            }
            return zyuyoMemoList;
        }
        /// <summary>
        /// 重要メモのレコードIDを取得し、重要メモ編集画面（次期J画面）のURLを返却する
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        public string GetZyuyoMemoRecordJikiJUrl(string cdKaisya, decimal cdCstmr)
        {
            var watch = Stopwatch.StartNew();
            try
            {
                CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
                if (customerCar == null)
                {
                    return "";
                }

                if (ConfigurationManager.AppSettings["IsMock"] == "1")
                {
                    // ----テスト用、SSL通信で信頼されない証明書を回避する-------------------------------------------------
                    ServicePointManager.ServerCertificateValidationCallback += (s, cert, chain, sslPolicyErrors) => true;
                    // ----------------------------------------------------------------------------------------------------
                }
                System.Net.ServicePointManager.SecurityProtocol =
                    System.Net.SecurityProtocolType.Tls12 | System.Net.ServicePointManager.SecurityProtocol;

                // サービスコンテキスト生成
                L0ServiceContext l0ServiceContext = new L0ServiceContext(this.ServiceContext.ProgramId, this.ServiceContext.HanbaitenCd);

                Dictionary<string, object> data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("SFDCPASSWORD,CD_SFDCUSERID");

                string username = (data["CD_SFDCUSERID"].ToString()).Trim();
                string password = (data["SFDCPASSWORD"].ToString()).Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    Log.Info(string.Format("GetReservationBatchEnd. No SFDC UserID Password"));
                    return null;
                }

                SoapClient loginClient = new SoapClient();
                LoginResult lr;

                lr = loginClient.login(null, null, username, password);

                SoapClient queryClient = new SoapClient("Soap", new EndpointAddress(new Uri(lr.serverUrl)));
                QueryResult result = new QueryResult();

                SessionHeader sh = new SessionHeader();
                sh.sessionId = lr.sessionId;

                string recordId = "";

                string gaibuKey = cdKaisya + customerCar.CdDcstmr;

                string soql = @"SELECT
                                     id
                                 FROM 
                                     Contact
                                 WHERE
                                     tcrm__GaibuKey__c = '"+ gaibuKey + "'";

                queryClient.query(sh, null, null, null, null, soql, out result);

                // 実施結果を判断
                if (result.done)
                {
                    // 実行成功の場合
                    if (result.size > 0)
                    {
                        foreach (var item in result.records)
                        {
                            recordId = item.Id;
                        }
                    }
                }
                else
                {
                    // 実行失敗の場合
                    throw new ArgumentException("SOAPクライアント.queryを呼び出しに失敗しました");
                }

                string url = "";

                if (recordId != "")
                {
                    data = new Dictionary<string, object>();
                    data = l0ServiceContext.GetRiyouHanbaitenMasterService.GetConfigValue("MJ_JIKIJDOMAIN");
                    string JikiJDomain = data["MJ_JIKIJDOMAIN"].ToString();
                    if (String.IsNullOrEmpty(JikiJDomain)) {
                        Log.Info(string.Format("GetReservationBatchEnd. No JikiJDomain"));
                        return null;
                    } else
                    {
                        url = JikiJDomain + "/lightning/r/Contact/" + recordId + "/view";
                    }
                }

                return url;
            }
            catch
            {
                Log.Warn("次期Jへのアクセスに失敗しました", watch.Elapsed.ToString("s'.'ffff"));
                return "";
            }
        }

        /// <summary>
        /// 次期J連携区分を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        public string GetJikiJRenkeiKbn(string cdKaisya, string tenpoCd, decimal cdCstmr)
        {
            var l0Context = new L0ServiceContext(this.ProgramId, this.ServiceContext);
            var settingManager = new L0Biz.Service.GetSettingMasterService(l0Context);

            var settingMaster = settingManager.GetSettingMaster(cdKaisya, tenpoCd, L0Constant.TVWL003MConst.L0.CdGmBlock, L0Constant.TVWL003MConst.L0.JikiJRenkeiKbn.CdSetting);
            if (String.IsNullOrEmpty(settingMaster.SettingValue) || settingMaster.SettingValue == "0")
            {
                return "0";
            }
            else
            {
                CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
                if (customerCar == null || customerCar.CdDcstmr == null)
                {
                    return "0";
                }
                return settingMaster.SettingValue;
            }
        }
        /// <summary>
        /// 基幹顧客IDで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private ZyuyoMemoModel GetZyuyoMemoNewById(string cdKaisya, string cdDcstmr)
        {
            ZyuyoMemoDTO dto = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNew(cdKaisya, cdDcstmr);
            return new ZyuyoMemoModel(dto);
        }

        /// <summary>
        /// 登録コードで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <returns>顧客車両情報</returns>
        private ZyuyoMemoModel GetZyuyoMemoNewByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            ZyuyoMemoDTO dto = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNewByNo(cdKaisya, cdNorikusi, cdNogyotai, kbNosyasyu, noNoseiri);
            return new ZyuyoMemoModel(dto);
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>memo</returns>
        public string GetZyuyoMemoNew(string cdKaisya, decimal cdCstmr)
        {

            var watch = Stopwatch.StartNew();
            ZyuyoMemoModel model = new ZyuyoMemoModel();
            CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                return null;
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr))
            {
                model = GetZyuyoMemoNewById(cdKaisya, customerCar.CdDcstmr);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri != null)
                {
                    model = GetZyuyoMemoNewByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri);
                }
            }
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return model.MjZyuyoMem;
        }

        /// <summary>
        /// ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <param name="logFlg">出力ログ切替フラグ</param>
        /// <returns>重要メモ情報</returns>
        private async Task<List<ZyuyoMemoDTO>> GetFuriwakeData(string sqlText, LogFlgs logFlg)
        {
            // 出力ログ設定
            string sLogStr = string.Empty;
            string eLogStr = string.Empty;
            if (logFlg == LogFlgs.Id)
            {
                sLogStr = string.Format("★6：get GetZyuyoMemoList SQL Begin ****************");
                eLogStr = string.Format("★6：get GetZyuyoMemoList SQL Success ****************");
            }
            else if (logFlg == LogFlgs.No)
            {
                sLogStr = string.Format("★6：get GetZyuyoMemoListByNo SQL Begin ****************");
                eLogStr = string.Format("★6：get GetZyuyoMemoListByNo SQL Success ****************");
            }

            // 開始ログ出力
            Log.Trace(sLogStr);

            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.DbContext.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == (int)HttpStatusCode.OK))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }
            // 配列の準備
            var list = new List<ZyuyoMemoDTO>();
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
            // 重要メモ情報が存在する場合は返却
            if (dt.Rows.Count > 0 && dt.Columns.Count > 0)
            {
                CommonUtil.SetDTOListValueFromDataTable(list, dt);
            }

            // 終了ログ出力
            Log.Trace(eLogStr);

            return list;
        }

        /// <summary>
        ///  腹持ち更新
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="customerCar">重要メモ情報</param>
        /// <exception cref="Exception"></exception>
        private void RunFuriwakePeriodic(string tableId, string kaisyaCd,  CustomerCarModel customerCar)
        {
            try
            {
                // ai21レプリカDB更新日時取得
                string getMjDtTargetSql = this.DbContext.ZyuyoMemoRepository.CreateSqlForGetMjDtTarget();
                var arrMjDtTarget = JArray.Parse((string)Task.Run(() => GetFuriwakeDataUpDate(getMjDtTargetSql, RetDataTypes.String)).Result);
                if (arrMjDtTarget.Count < 0)
                {
                    throw new Exception("ai21レプリカDB更新日時取得失敗");
                }
                string mjDtTarget = (arrMjDtTarget[0]["mj_dttarget"]
                  ?? arrMjDtTarget[0]["MJ_DTTARGET"])?.ToString();


                // 取得対象テーブルIDに対応する抽出SQLを生成
                string selectSql = this.DbContext.ZyuyoMemoRepository.CreateSqlForGetTableData(tableId, kaisyaCd, customerCar.CdDcstmr, customerCar.CdNoRikusi, customerCar.KbNoSyasyu, customerCar.CdNoGyotai, customerCar.NoNoSeiri, mjDtTarget);
                if (string.IsNullOrEmpty(selectSql))
                {
                    throw new Exception("抽出SQL生成失敗");
                }

                // ふりわけくんAPIの実行
                string furiwakeResData = (string)Task.Run(() => GetFuriwakeDataUpDate(selectSql, RetDataTypes.String)).Result;

                // ふりわけくんのレスポンスデータがない場合
                if (furiwakeResData == "[ ]")
                {
                    return;
                }

                var list = JsonConvert.DeserializeObject<List<dynamic>>(furiwakeResData);
                for (int i = 0; i < list.Count; i++)
                {
                    var item = list[i];
                    // 主キー情報の取得
                    string pkConfig = tableId + ".PK";
                    string tablePk = ConfigurationManager.AppSettings[pkConfig];
                    if (string.IsNullOrWhiteSpace(tablePk))
                    {
                        throw new Exception(string.Format("{0}: 主キー情報未定義", tableId));
                    }

                    string jsonFormat = "[" + JsonConvert.SerializeObject(item) + "]";

                    // SQL(MERGE)文動的生成
                    string mergeSql = CreateSql(tableId, jsonFormat, mjDtTarget);

                    if (string.IsNullOrWhiteSpace(mergeSql))
                    {
                        throw new Exception(string.Format("テーブルID:{0}がマージSQL対象にありません", tableId));
                    }

                    // 腹持ちDBデータ登録
                    try
                    {
                        this.DbContext.ZyuyoMemoRepository.MergeWorkTable(mergeSql);
                    }
                    catch (Exception)
                    {
                        throw new Exception("腹持ちテーブル取込エラー");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                return;
            }
        }

        /// <summary>
        /// 腹持ち更新用ふりわけくんAPIの実行
        /// </summary>
        /// <param name="sqlText">SQLテキスト</param>
        /// <param name="type">返却するデータ種別</param>
        /// <returns>引数で指定したデータ種別</returns>
        private async Task<object> GetFuriwakeDataUpDate(string sqlText, RetDataTypes type)
        {
            // サービス処理を呼び出し
            IC9L09914Service furiwakeService = new IC9L09914Service(new AppSettingsProvider(), new HttpClient());
            // リクエスト内容を作成
            IC9L09914RequestModel furiwakeRequest = new IC9L09914RequestModel
            {
                Sql = sqlText,
                CdHanbaiten = this.DbContext.HanbaitenCd
            };
            // レスポンス用の値を作成
            IC9L09914ResponseModel furiwakeResponse = await furiwakeService.ExecuteAsync(furiwakeRequest);
            // 失敗時はエラーを出力
            if (!(furiwakeResponse.StatusCode == (int)HttpStatusCode.OK))
            {
                throw new Exception("ふりわけくんデータ取得API失敗");
            }

            // 配列の準備
            DataTable dt = new DataTable();

            // 引数で指定したデータ種別に加工
            switch (type)
            {
                case RetDataTypes.DataTable:
                    // 配列の準備
                    dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResponse.Data);
                    return dt;
                case RetDataTypes.String:
                default:
                    return furiwakeResponse.Data;
            }
        }

        /// <summary>
        /// SQL生成振り分け
        /// </summary>
        /// <param name="tableId">テーブルID</param>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        private string CreateSql(string tableId, string furiwakeResData, string mjDtTarget)
        {
            switch (tableId)
            {
                case "TBTEC00G":
                    return CreateSqlTBTEC00G(furiwakeResData, mjDtTarget);
                case "TBTLC41G":
                    return CreateSqlTBTLC41G(furiwakeResData, mjDtTarget);
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTEC00G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTEC00G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // キー（大文字カラム名）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP 型カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順カラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_OKYAKU",
            "CD_ZYUYOMEM",
            "MJ_ZYUYOMEM",
            "DD_JYMTKYMD",
            "TM_SAKUSEI",
            "CD_WRITESTF",
            "CD_KYUOKYAK",
            "MJ_NAYOMASY",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTEC00G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT … FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_OKYAKU   = S.CD_OKYAKU");
            sb.AppendLine("   AND T.CD_ZYUYOMEM = S.CD_ZYUYOMEM");
            sb.AppendLine(")");

            // UPDATE
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            // 主キー以外（インデックス 4 以降）を UPDATE
            for (int i = 4; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        /// SQL(MERGE)文動的生成(TBTLC41G)
        /// </summary>
        /// <param name="furiwakeResData">ふりわけくんAPIレスポンスデータ</param>
        /// <param name="mjDtTarget">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private string CreateSqlTBTLC41G(string furiwakeResData, string mjDtTarget)
        {
            // JSON → DataTable
            DataTable dt = JsonConvert.DeserializeObject<DataTable>(furiwakeResData);
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new ArgumentException("JSONからDataTableが作成できないか、データが0件です。");
            }

            DataRow row = dt.Rows[0];

            // JSONキー（大文字）→ 値
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataColumn col in dt.Columns)
            {
                string key = col.ColumnName.ToUpperInvariant();
                values[key] = row[col] == DBNull.Value ? null : row[col].ToString();
            }

            // DATE / TIMESTAMP カラム
            var dateColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DT_SAKUSEI",
            "DT_KOSIN",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            // DDL順のカラム一覧
            string[] cols =
            {
            "CD_HANBAITEN",
            "CD_KAISYA",
            "CD_NORIKUSI",
            "KB_NOSYASYU",
            "CD_NOGYOTAI",
            "NO_NOSEIRI",
            "CD_ZYUYOMEM",
            "MJ_ZYUYOMEM",
            "DD_JYMTKYMD",
            "TM_SAKUSEI",
            "CD_WRITESTF",
            "DT_SAKUSEI",
            "DT_KOSIN",
            "CD_SKSISYA",
            "CD_KSNSYA",
            "CD_SKSIAPP",
            "CD_KSNAPP",
            "TM_JIKKOU",
            "TM_TORIKOMI"
        };

            var sb = new StringBuilder();

            sb.AppendLine("MERGE INTO TBTLC41G T");
            sb.AppendLine("USING (");
            sb.AppendLine("    SELECT");

            // USING (SELECT ... FROM dual)
            for (int i = 0; i < cols.Length; i++)
            {
                string col = cols[i];
                string literal;

                if (col.Equals("TM_TORIKOMI", StringComparison.OrdinalIgnoreCase))
                {
                    // TM_TORIKOMI は mjDtTarget を優先
                    literal = BuildLiteral(col, values, dateColumns, mjDtTarget);
                }
                else
                {
                    literal = BuildLiteral(col, values, dateColumns, null);
                }

                sb.Append("        ")
                  .Append(literal)
                  .Append(" AS ")
                  .Append(col);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    FROM dual");
            sb.AppendLine(") S");

            // 主キー条件
            sb.AppendLine("ON (");
            sb.AppendLine("       T.CD_HANBAITEN = S.CD_HANBAITEN");
            sb.AppendLine("   AND T.CD_KAISYA   = S.CD_KAISYA");
            sb.AppendLine("   AND T.CD_NORIKUSI = S.CD_NORIKUSI");
            sb.AppendLine("   AND T.KB_NOSYASYU = S.KB_NOSYASYU");
            sb.AppendLine("   AND T.CD_NOGYOTAI = S.CD_NOGYOTAI");
            sb.AppendLine("   AND T.NO_NOSEIRI  = S.NO_NOSEIRI");
            sb.AppendLine("   AND T.CD_ZYUYOMEM = S.CD_ZYUYOMEM");
            sb.AppendLine(")");

            // UPDATE（主キー以外：インデックス 7 以降）
            sb.AppendLine("WHEN MATCHED THEN");
            sb.AppendLine("    UPDATE SET");

            for (int i = 7; i < cols.Length; i++)
            {
                sb.Append("        T.")
                  .Append(cols[i])
                  .Append(" = S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");
                sb.AppendLine();
            }

            // INSERT
            sb.AppendLine("WHEN NOT MATCHED THEN");
            sb.AppendLine("    INSERT (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        ")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");
            sb.AppendLine("    VALUES (");

            for (int i = 0; i < cols.Length; i++)
            {
                sb.Append("        S.")
                  .Append(cols[i]);

                if (i < cols.Length - 1)
                    sb.Append(",");

                sb.AppendLine();
            }

            sb.AppendLine("    )");

            return sb.ToString();
        }

        /// <summary>
        ///  日付を変換
        /// </summary>
        /// <param name="columnName">カラム名</param>
        /// <param name="values">カラムに対する値</param>
        /// <param name="dateColumns">DATE型カラム</param>
        /// <param name="overrideRaw">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        private string BuildLiteral(string columnName, Dictionary<string, string> values, HashSet<string> dateColumns, string overrideRaw)
        {
            string raw = overrideRaw;
            if (string.IsNullOrEmpty(raw))
            {
                values.TryGetValue(columnName, out raw);
            }

            if (dateColumns.Contains(columnName))
            {
                if (string.IsNullOrWhiteSpace(raw))
                    return "NULL";

                var norm = NormalizeDate(raw).Replace("'", "''");
                return "TO_DATE('" + norm + "', 'YYYY/MM/DD HH24:MI:SS')";
            }
            else
            {
                if (raw == null)
                    return "NULL";

                return "'" + raw.Replace("'", "''") + "'";
            }
        }

        /// <summary>
        ///  日付文字列を変換
        /// </summary>
        /// <param name="raw">ai21レプリカDB更新日時</param>
        /// <returns></returns>
        private string NormalizeDate(string raw)
        {
            var s = Regex.Replace(raw.Trim(), "\\s+", " ");

            DateTime dt;
            if (DateTime.TryParse(s, out dt))
            {
                return dt.ToString("yyyy/MM/dd HH:mm:ss");
            }

            return s;
        }
    }
}
