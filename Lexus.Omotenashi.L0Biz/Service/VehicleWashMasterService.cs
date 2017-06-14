using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Models.Table;
using Lexus.Omotenashi.L0Biz.Models.VehicleWash;
using Lexus.Omotenashi.L0Biz.Models.VehicleWashMaster;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using Lexus.Omotenashi.L0DbAccess.DTO.VehicleWashMaster;
using Lexus.Omotenashi.L0DbAccess.DTO.Table;
using Microsoft.VisualBasic;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class VehicleWashMasterService : BaseService<L0ServiceContext, L0DbAccessContext>, IVehicleWashMasterService
    {

        #region 変数
        #endregion

        #region 定数
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public VehicleWashMasterService(L0ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region 洗車マスタチェック

        /// <summary>
        /// 洗車作業時間情報の排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public bool isChangedWashTimeMaster(CommonParameter commonParam, List<WashWorkerNumInfo> washWorkerNum)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            return false;
        }

        /// <summary>
        /// 洗車作業人数情報の排他チェック
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public bool isChangedWashWorkerNumMaster(CommonParameter commonParam, List<NumberofWashWorkInfo> washWorkInfo)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            return false;
        }
        #endregion



        #region 洗車マスタ取得
        /// <summary>
        /// 洗車作業人数マスタ情報取得
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public List<WashWorkerNumInfo> GetWashWorkerNumList(CommonParameter commonParam)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 洗車作業人数マスタを取得する
            List<TVWL320MDTO> resultDTO = this.DbContext.TVWL320M.SelectAll(commonParam.cdKaisya, commonParam.cdTenpo);
            List<WashWorkerNumInfo> returnModel = new List<WashWorkerNumInfo>();

            if (0 < resultDTO.Count)
            {
                // リクエストの件数だけ結果をセットする
                foreach (var info in resultDTO)
                {
                    returnModel.Add(new WashWorkerNumInfo()
                    {
                        noHourSpec = info.noHourSpec,
                        noWPeople  = info.noWashPeople,
                        dtkoshin   = info.DtKosin
                    });
                }
            }

            return returnModel;
        }

        #endregion

        #region 洗車マスタ登録
        /// <summary>
        /// 洗車枠/作業人数登録
        /// </summary>
        /// <param name="commonParam"></param>
        /// <param name="washWorkInfo"></param>
        /// <param name="washWorkerNum"></param>
        /// <returns></returns>
        public int SetWashWasterInfo(CommonParameter commonParam, 
                                     List<NumberofWashWorkInfo> washWorkInfo,
                                     List<WashWorkerNumInfo> washWorkerNum)
        {
            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (cdKaisya)");
            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (cdTenpo)");

            // 必須項目チェック
            foreach (var data in washWorkInfo)
            {
            }
            // 必須項目チェック
            foreach (var data in washWorkerNum)
            {
            }

            // 洗車作業人数マスタを削除する
            this.DbContext.TVWL320M.DeleteAll(commonParam.cdKaisya, commonParam.cdTenpo);

            // 洗車作業人数マスタを新規作成する
            foreach (var data in washWorkerNum) 
            {
                TVWL320MDTO insertModel = new TVWL320MDTO()
                {
                    cdKaisya = commonParam.cdKaisya,
                    cdTenpo = commonParam.cdTenpo,
                    noHourSpec = data.noHourSpec,
                    noWashPeople = data.noWPeople,
                    DtKosin = DateTime.Now,
                };

                // 洗車作業人数マスタにデータを作成する
                this.DbContext.TVWL320M.Insert(insertModel);
            }

            // 洗車作業時間マスタの更新、洗車時間枠マスタの更新を行う
            this.SetNumberofWashWork(commonParam, washWorkInfo);

            return 0;
        }
        #endregion

        /// <summary>
        /// 洗車作業時間マスタを検索し、対象時間の作業人数を取得する
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetTime">対象時間</param>
        /// <returns></returns>
        public int GetVehicleWashWorkerCount(CommonParameter commonParam, DateTime targetTime)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, targetTime:{2}", commonParam.cdKaisya, commonParam.cdTenpo, targetTime));

            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (commonParam.cdKaisya)");

            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (commonParam.cdTenpo)");

            // 作業人数取得
            List<TVWL321M_DTO> list = DbContext.VehicleWashMaster.GetVehicleWashWorkerCount(commonParam.cdKaisya, commonParam.cdTenpo, targetTime.ToString("HHmm"));

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            // 洗車作業時間マスタ.基本設定フラグが0：追加設定のレコードが取得できた場合
            if (list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.ADD_SETTING).Count() > 0)
            {
                return list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.ADD_SETTING).Single().NoWPeople;
            }
            // 洗車作業時間マスタ.基本設定フラグが1：基本設定のレコードのみの場合
            else if (list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.DEFAULT_SETTING).Count() > 0)
            {
                return list.Where(S => S.FlWDefault == L3Constant.DB.FL_WDEFAULT.DEFAULT_SETTING).Single().NoWPeople;
            }
            //レコードが取得できなかった場合
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 洗車作業時間マスタを検索し、時間毎の作業人数を取得する。
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="targetTime">対象日</param>
        /// <returns></returns>
        public List<NumberofWashWorkInfo> GetNumberofWashWorkList(CommonParameter commonParam, string targetDate)
        {

            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. kaisyaCd:{0}, tenpoCd:{1}, targetDate:{2}", commonParam.cdKaisya, commonParam.cdTenpo, targetDate));

            // 必須項目チェック
            if (String.IsNullOrEmpty(commonParam.cdKaisya))
                throw new ArgumentException("Argument Err (commonParam.cdKaisya)");

            if (String.IsNullOrEmpty(commonParam.cdTenpo))
                throw new ArgumentException("Argument Err (commonParam.cdTenpo)");

            if (String.IsNullOrEmpty(targetDate))
                throw new ArgumentException("Argument Err (targetDate)");

            // 洗車枠情報取得
            List<TVWL321M_DTO> list = DbContext.VehicleWashMaster.GetNumberofWashWorkList(commonParam.cdKaisya, commonParam.cdTenpo, targetDate);


            // 取得した洗車枠情報を戻り値に格納する
            var retList = list.AsParallel().AsOrdered().Select(row => new NumberofWashWorkInfo()
            {
                noSetting = row.NoSetting,      // 洗車枠設定行番号
                flWDefault = row.FlWDefault,    // 基本設定フラグ
                dtWSpecSt = row.DtWSpecSt,      // 洗車枠開始時間
                dtWSpecEd = row.DtWSpecEd,      // 洗車枠終了時間
                noWPeople = row.NoWPeople       // 1時間あたりの作業人数
            }).ToList();

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            
            return retList;
        }

        /// <summary>
        /// 洗車作業時間マスタと洗車時間枠マスタの内容を洗い替える。
        /// </summary>
        /// <param name="washWorkInfo">洗車作業時間情報</param>
        /// <returns></returns>
        public int SetNumberofWashWork(CommonParameter commonParam, List<NumberofWashWorkInfo> washWorkInfo)
        {

            var watch = Stopwatch.StartNew();
            Hashtable noCar = new Hashtable();

            // 必須項目チェック
            for (int i = 0; i < washWorkInfo.Count(); i++)
            {
                Log.Info(string.Format("Begin. dtWSpecSt:{0}, dtWSpecEd:{1}, flWDefault:{2}, {3}レコード目", washWorkInfo[i].dtWSpecSt, washWorkInfo[i].dtWSpecEd, washWorkInfo[i].flWDefault, i));


                if (String.IsNullOrEmpty(washWorkInfo[i].dtWSpecSt))
                    throw new ArgumentException("Argument Err (dtWSpecSt)");

                if (String.IsNullOrEmpty(washWorkInfo[i].dtWSpecEd))
                    throw new ArgumentException("Argument Err (dtWSpecEd)");

                if (String.IsNullOrEmpty(washWorkInfo[i].flWDefault))
                    throw new ArgumentException("Argument Err (flWDefault)");
            }

            // 洗車作業時間マスタ登録
            // 洗車作業時間マスタから洗車作業人数情報を削除する
            this.DbContext.TVWL321M.Delete(commonParam.cdKaisya, commonParam.cdTenpo);

            // 受け取った洗車作業人数情報の件数分、以下の処理を行う
            for (int i = 0; i < washWorkInfo.Count(); i++)
            {
                var dto = new TVWL321MDTO(UserId, ProgramId);
                dto.cdKaisya = commonParam.cdKaisya;            // 会社コード
                dto.cdTenpo = commonParam.cdTenpo;              // 店舗コード
                dto.noWashSetting = washWorkInfo[i].noSetting;      // 洗車枠設定行番号
                dto.flWashDefault = washWorkInfo[i].flWDefault;     // 基本設定フラグ
                dto.tmWashSpecStart = washWorkInfo[i].dtWSpecSt;    // 洗車枠開始時間
                dto.tmWashSpecEnd = washWorkInfo[i].dtWSpecEd;      // 洗車枠終了時間
                dto.noWashPeople = washWorkInfo[i].noWPeople;       // 1時間あたりの作業人数
                this.DbContext.TVWL321M.Insert(dto);

                // 洗車作業人数マスタを検索し、1時間あたりの洗車台数を取得する
                if (!noCar.ContainsKey(washWorkInfo[i].noWPeople))
                {
                    var dto_TVWL320 = this.DbContext.TVWL320M.Select(commonParam.cdKaisya, commonParam.cdTenpo, washWorkInfo[i].noWPeople);
                    noCar.Add(washWorkInfo[i].noWPeople, dto_TVWL320.noHourSpec);
                }
            }

            // 洗車時間枠マスタ登録
            // 洗車時間枠マスタからレコードを削除する
            this.DbContext.TVWL314M.Delete(commonParam.cdKaisya, commonParam.cdTenpo, "*");
            this.DbContext.TVWL314M.Delete(commonParam.cdKaisya, commonParam.cdTenpo, DateTime.Now.ToWashPlan());

            // 洗車時間枠マスタに1：基本設定のレコードを追加する
            var defaultSetting = washWorkInfo.Where(s => s.flWDefault == L3Constant.DB.FL_WDEFAULT.DEFAULT_SETTING);
            var listdefaultSetting = new List<TVWL314MDTO>();
            int stratTime = int.Parse(defaultSetting.Single().dtWSpecSt.Substring(0,2));
            int endTime = int.Parse(defaultSetting.Single().dtWSpecEd.Substring(0, 2));

            // 洗車枠終了時間 - 洗車枠開始時間の分、以下の処理を行う
            for (int i = 0; i < endTime - stratTime; i++)
            {
                var dto = new TVWL314MDTO();
                dto.CdKaisya = commonParam.cdKaisya;                                // 会社コード
                dto.CdTenpo = commonParam.cdTenpo;                                  // 店舗コード
                dto.DdWashplan = "*";                                                           // 洗車計画日
                dto.TmWashHour = i + stratTime;                                                 // 洗車計画時間
                dto.NoHourSpec = int.Parse(noCar[defaultSetting.Single().noWPeople].ToString());   // 1時間あたりの洗車台数
                dto.NoWPeople = defaultSetting.Single().noWPeople;                              // 1時間あたりの作業人数
                //this.DbContext.VehicleWashMaster.InsertWashHourMaster(dto);
                this.DbContext.TVWL314M.Insert(dto);
                listdefaultSetting.Add(dto);
            }

            // 洗車時間枠マスタに0：追加設定のレコードを追加する
            var addSetting = washWorkInfo.Where(s => s.flWDefault == L3Constant.DB.FL_WDEFAULT.ADD_SETTING);

            // 0：追加設定のレコードがある場合、以下の処理を行う
            if (addSetting.Count() > 0)
            {
                // 洗車枠終了時間 - 洗車枠開始時間の分、以下の処理を行う
                for (int i = 0; i < endTime - stratTime; i++)
                {
                    var dto = new TVWL314MDTO();
                    dto.CdKaisya = commonParam.cdKaisya;                            // 会社コード
                    dto.CdTenpo = commonParam.cdTenpo;                              // 店舗コード
                    dto.DdWashplan = DateTime.Now.ToWashPlan();                                 // 洗車計画日
                    dto.TmWashHour = i + stratTime;                                             // 洗車計画時間
                    var add = addSetting.Where(s => int.Parse(s.dtWSpecSt.Substring(0, 2)) <= i + stratTime && int.Parse(s.dtWSpecEd.Substring(0, 2)) > i + stratTime);
                    if (add.Count() > 0)
                    {
                        dto.NoHourSpec = int.Parse(noCar[add.Single().noWPeople].ToString());      // 1時間あたりの洗車台数
                        dto.NoWPeople = add.Single().noWPeople;                                 // 1時間あたりの作業人数
                    }
                    else
                    {
                        dto.NoHourSpec = int.Parse(noCar[defaultSetting.Single().noWPeople].ToString());   // 1時間あたりの洗車台数
                        dto.NoWPeople = defaultSetting.Single().noWPeople;                              // 1時間あたりの作業人数
                    }
                    //this.DbContext.VehicleWashMaster.InsertWashHourMaster(dto);
                    this.DbContext.TVWL314M.Insert(dto);

                }
                // 1：基本設定の開始時間より前の情報を登録
                var addbefore = addSetting.Where(s => int.Parse(s.dtWSpecSt.Substring(0, 2)) < stratTime);
                if (addbefore.Count() > 0)
                {
                    for (int i = 0; i < addbefore.Count(); i++)
                    {
                        for (int j = 0; j < int.Parse(addbefore.ElementAt(i).dtWSpecEd.Substring(0, 2)) - int.Parse(addbefore.ElementAt(i).dtWSpecSt.Substring(0, 2)); j++)
                        {
                            if (j + int.Parse(addbefore.ElementAt(i).dtWSpecSt.Substring(0, 2)) >= stratTime)
                            {
                                break;
                            }
                            var dto = new TVWL314MDTO();
                            dto.CdKaisya = commonParam.cdKaisya;                                 // 会社コード
                            dto.CdTenpo = commonParam.cdTenpo;                                   // 店舗コード
                            dto.DdWashplan = DateTime.Now.ToWashPlan();                                     // 洗車計画日
                            dto.TmWashHour = j + int.Parse(addbefore.ElementAt(i).dtWSpecSt.Substring(0, 2));               // 洗車計画時間
                            dto.NoHourSpec = int.Parse(noCar[addbefore.ElementAt(i).noWPeople].ToString());    // 1時間あたりの洗車台数
                            dto.NoWPeople = addbefore.ElementAt(i).noWPeople;                               // 1時間あたりの作業人数
                            this.DbContext.TVWL314M.Insert(dto);
                        }
                    }
                }
                // 1：基本設定の終了時間より後の情報を登録
                var addafter = addSetting.Where(s => int.Parse(s.dtWSpecEd.Substring(0, 2)) > endTime);
                if (addafter.Count() > 0)
                {
                    for (int i = 0; i < addafter.Count(); i++)
                    {
                        for (int j = int.Parse(addafter.ElementAt(i).dtWSpecEd.Substring(0, 2)) - 1; j >= int.Parse(addafter.ElementAt(i).dtWSpecSt.Substring(0, 2)); j--)
                        {
                            if (j < endTime)
                            {
                                break;
                            }
                            var dto = new TVWL314MDTO();
                            dto.CdKaisya = commonParam.cdKaisya;                                  // 会社コード
                            dto.CdTenpo = commonParam.cdTenpo;                                    // 店舗コード
                            dto.DdWashplan = DateTime.Now.ToWashPlan();                                     // 洗車計画日
                            dto.TmWashHour = j;                // 洗車計画時間
                            dto.NoHourSpec = int.Parse(noCar[addafter.ElementAt(i).noWPeople].ToString());     // 1時間あたりの洗車台数
                            dto.NoWPeople = addafter.ElementAt(i).noWPeople;                                // 1時間あたりの作業人数
                            this.DbContext.TVWL314M.Insert(dto);
                        }
                    }
                }
            }

            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));

            return 0;
        }
    }
}
