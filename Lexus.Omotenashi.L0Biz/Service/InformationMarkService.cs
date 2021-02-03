using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class InformationMarkService : BaseService<L0ServiceContext, L0DbAccessContext>, IInformationMarkService
    {
        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public InformationMarkService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        /// <summary>
        /// インフォメーションマーク表示有無を取得する（単体）
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="judgeInfo"></param>
        /// <returns></returns>
        public InformationMarkDisplayResultInfo CheckInformationMarkDisplay(string cdKaisya, string cdTenpo, InformationMarkDisplayJudgeInfo judgeInfo)
        {
            //処理開始時間をログ出力
            Log.Info("CheckInformationMarkDisplay Start. ");

            InformationMarkDisplayResultInfo resultInfo = new InformationMarkDisplayResultInfo();

            // 1.入力チェック
            // **************************************************************
            bool inputcheck = true;
            // 会社コード
            if (string.IsNullOrEmpty(cdKaisya))
            {
                Log.Info("入力項目[会社コード]は未入力です。");
                inputcheck = false;
            }
            // 店舗コード
            if (string.IsNullOrEmpty(cdTenpo))
            {
                Log.Info("入力項目[店舗コード]は未入力です。");
                inputcheck = false;
            }
            // 判断情報
            if (judgeInfo == null)
            {
                Log.Info("入力項目[判断情報]はNullです。");
                inputcheck = false;
            }
            // 判断情報 - キー
            if ((judgeInfo != null) &&  string.IsNullOrEmpty(judgeInfo.Key) )
            {
                Log.Info("入力項目[判断情報]の[キー項目]はNullです。");
                inputcheck = false;
            }
            
            //入力チェックエラーの場合、
            if (!inputcheck)
            {
                if (judgeInfo == null)
                {
                    resultInfo.Key = "";
                }
                else
                {
                    resultInfo.Key = judgeInfo.Key;
                }                
                resultInfo.Result = false;
                return resultInfo;
            }

            // 2.インフォメーションマーク表示条件取得
            // **************************************************************
            //取得条件をログ出力
            Log.Info(string.Format("getInformationMarkData 会社コード:{0}, 店舗コード:{1}", cdKaisya, cdTenpo));

            List<InformationMarkDTO>  dtlist =  DbContext.GetInformationMarkRepository.getInformationMarkData(cdKaisya, cdTenpo);

            //DB取得結果0件の場合、
            if (dtlist == null || dtlist.Count == 0)
            {
                Log.Info(string.Format("インフォメーションマーク表示条件取得結果件数：0件です。会社コード:{0}, 店舗コード：{1}", cdKaisya, cdTenpo));
                resultInfo.Key = judgeInfo.Key;
                resultInfo.Result = false;
                return resultInfo;
            }

            // 3.インフォメーションマーク表示判定
            // **************************************************************
            bool bFlg = false;
            foreach (InformationMarkDTO idto in dtlist)
            {
                //①メモあり
                if ((idto.CdDisplay == "01" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Memo))
                {
                    Log.Info("メモあり");
                    bFlg = true;
                    break;
                }
                //②ご用命あり
                else if ((idto.CdDisplay == "02" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Goyomei))
                {
                    Log.Info("ご用命あり");
                    bFlg = true;
                    break;
                }
                //③留意事項あり
                else if ((idto.CdDisplay == "03" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Ryuui))
                {
                    Log.Info("留意事項あり");
                    bFlg = true;
                    break;
                }
                //④車両予備区分記載あり
                else if ((idto.CdDisplay == "04" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.CarYobiKbn))
                {
                    Log.Info("車両予備区分記載あり");
                    bFlg = true;
                    break;
                }
                //⑤顧客予備区分記載あり
                else if ((idto.CdDisplay == "05" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.CustomersYobiKbn))
                {
                    Log.Info("顧客予備区分記載あり");
                    bFlg = true;
                    break;
                }
                //⑥eケア検知あり
                else if ((idto.CdDisplay == "06" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.ECare))
                {
                    Log.Info("eケア検知あり");
                    bFlg = true;
                    break;
                }
                //⑦誕生日登録者前後1週間該当あり
                else if ((idto.CdDisplay == "07" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Birthday))
                {
                    Log.Info("誕生日登録者前後1週間該当あり");
                    bFlg = true;
                    break;
                }
                //⑧代車あり
                else if ((idto.CdDisplay == "08" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Daisya))
                {
                    Log.Info("代車あり");
                    bFlg = true;
                    break;
                }
                //⑨お好みあり
                else if ((idto.CdDisplay == "09" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Okonomi))
                {
                    Log.Info("お好みあり");
                    bFlg = true;
                    break;
                }
                //⑩リコールあり
                else if ((idto.CdDisplay == "10" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Recall))
                {
                    Log.Info("リコールあり");
                    bFlg = true;
                    break;
                }
            }

            resultInfo.Key = judgeInfo.Key;
            resultInfo.Result = bFlg;

            //処理終了時間をログ出力
            Log.Info("CheckInformationMarkDisplay End. ");

            return resultInfo;
        }

        /// <summary>
        /// インフォメーションマーク表示有無を取得する（複数）
        /// </summary>
        /// <param name="cdKaisya"></param>
        /// <param name="cdTenpo"></param>
        /// <param name="judgeInfoList"></param>
        /// <returns></returns>
        public List<InformationMarkDisplayResultInfo> CheckInformationMarkDisplay(string cdKaisya, string cdTenpo, List<InformationMarkDisplayJudgeInfo> judgeInfoList)
        {
            //処理開始時間をログ出力
            Log.Info("CheckInformationMarkDisplay Start. ");

            List<InformationMarkDisplayResultInfo> resultInfoList = new List<InformationMarkDisplayResultInfo>();
            InformationMarkDisplayResultInfo resultInfo;
            bool inputcheck = true;
            bool NoDBError = true;

            // 1.入力チェック
            // **************************************************************

            // 判断情報リストが無い場合
            if ((judgeInfoList == null) || judgeInfoList.Count == 0)
            {
                Log.Info("入力項目[判断情報]リストはNullです。");
                resultInfo = new InformationMarkDisplayResultInfo();
                resultInfo.Key = "";
                resultInfo.Result = false;
                resultInfoList.Add(resultInfo);
                return resultInfoList;
            }

            // 会社コードがない場合、
            if (string.IsNullOrEmpty(cdKaisya))
            {
                Log.Info("入力項目[会社コード]は未入力です。");
                inputcheck = false;
            }
            // 店舗コードがない場合、
            if (string.IsNullOrEmpty(cdTenpo))
            {
                Log.Info("入力項目[店舗コード]は未入力です。");
                inputcheck = false;
            }
            
            // 2.インフォメーションマーク表示条件取得
            // **************************************************************
            List<InformationMarkDTO> dtlist = new List<InformationMarkDTO>();
            if (inputcheck)
            {
                //取得条件をログ出力
                Log.Info(string.Format("getInformationMarkData 会社コード:{0}, 店舗コード:{1}", cdKaisya, cdTenpo));
                
                dtlist = DbContext.GetInformationMarkRepository.getInformationMarkData(cdKaisya, cdTenpo);

                // DB取得結果0件の場合、
                if (dtlist == null || dtlist.Count == 0)
                {
                    Log.Info(string.Format("インフォメーションマーク表示条件取得結果件数：0件です。会社コード:{0}, 店舗コード：{1}", cdKaisya, cdTenpo));
                    NoDBError = false;
                }
            }
    
            // 3.インフォメーションマーク表示判定
            // **************************************************************
            for (int i = 0; i < judgeInfoList.Count; i++)
            {
                Log.Info(string.Format("入力項目[判断情報]リスト:{0}件目", i + 1));

                //判断情報取得
                InformationMarkDisplayJudgeInfo judgeInfo = judgeInfoList[i];

                //判断情報オブジェクト=Nullの場合、
                if (judgeInfo == null)
                {
                    Log.Info("入力項目[判断情報]はNullです。");
                    resultInfo = new InformationMarkDisplayResultInfo();
                    resultInfo.Key = null;
                    resultInfo.Result = false;
                    resultInfoList.Add(resultInfo);
                    continue;
                }
                else
                {
                    //入力チェック/DB取得にエラーが有りました場合、
                    if (!inputcheck || !NoDBError)
                    {
                        resultInfo = new InformationMarkDisplayResultInfo();
                        resultInfo.Key = judgeInfo.Key == null ? "" : judgeInfo.Key;
                        resultInfo.Result = false;
                        resultInfoList.Add(resultInfo);
                        continue;
                    }
                    //キー項目がNullの場合、
                    if (judgeInfo.Key == null || judgeInfo.Key == "" )
                    {
                        Log.Info("入力項目[判断情報]の[キー項目]はNullです。");
                        resultInfo = new InformationMarkDisplayResultInfo();
                        resultInfo.Key = "";
                        resultInfo.Result = false;
                        resultInfoList.Add(resultInfo);
                        continue;
                    }
                }
                
                //判断結果準備
                resultInfo = new InformationMarkDisplayResultInfo();
                resultInfo.Key = judgeInfoList[i].Key;
                bool bFlg = false;

                //毎DBローに対し、判定処理実行
                foreach (InformationMarkDTO idto in dtlist)
                {
                    //①メモあり
                    if ((idto.CdDisplay == "01" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Memo))
                    {
                        Log.Info("メモあり");
                        bFlg = true;
                        break;
                    }
                    //②ご用命あり
                    else if ((idto.CdDisplay == "02" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Goyomei))
                    {
                        Log.Info("ご用命あり");
                        bFlg = true;
                        break;
                    }
                    //③留意事項あり
                    else if ((idto.CdDisplay == "03" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Ryuui))
                    {
                        Log.Info("留意事項あり");
                        bFlg = true;
                        break;
                    }
                    //④車両予備区分記載あり
                    else if ((idto.CdDisplay == "04" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.CarYobiKbn))
                    {
                        Log.Info("車両予備区分記載あり");
                        bFlg = true;
                        break;
                    }
                    //⑤顧客予備区分記載あり
                    else if ((idto.CdDisplay == "05" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.CustomersYobiKbn))
                    {
                        Log.Info("顧客予備区分記載あり");
                        bFlg = true;
                        break;
                    }
                    //⑥eケア検知あり
                    else if ((idto.CdDisplay == "06" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.ECare))
                    {
                        Log.Info("eケア検知あり");
                        bFlg = true;
                        break;
                    }
                    //⑦誕生日登録者前後1週間該当あり
                    else if ((idto.CdDisplay == "07" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Birthday))
                    {
                        Log.Info("誕生日登録者前後1週間該当あり");
                        bFlg = true;
                        break;
                    }
                    //⑧代車あり
                    else if ((idto.CdDisplay == "08" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Daisya))
                    {
                        Log.Info("代車あり");
                        bFlg = true;
                        break;
                    }
                    //⑨お好みあり
                    else if ((idto.CdDisplay == "09" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Okonomi))
                    {
                        Log.Info("お好みあり");
                        bFlg = true;
                        break;
                    }
                    //⑩リコールあり
                    else if ((idto.CdDisplay == "10" && idto.KbDisplay == "1") && !String.IsNullOrEmpty(judgeInfo.Recall))
                    {
                        Log.Info("リコールあり");
                        bFlg = true;
                        break;
                    }

                }//end of DBローループ

                //キー、結果を戻りリストに設置
                resultInfo.Result = bFlg;
                resultInfoList.Add(resultInfo);

            }//end of 判定情報ループ

            //処理終了時間をログ出力
            Log.Info("CheckInformationMarkDisplay End. ");

            //結果リストを戻す
            return resultInfoList;
        }
    }
}
