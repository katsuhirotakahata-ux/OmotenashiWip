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
            InformationMarkDisplayResultInfo resultInfo = new InformationMarkDisplayResultInfo();

            // 1.入力チェック
            // 会社コード
            // 店舗コード
            // 判断情報


            // 2.インフォメーションマーク表示条件取得


            // 3.インフォメーションマーク表示判定
            // **************************************************************
            resultInfo.Key = judgeInfo.Key;
            
            bool bFlg = false;

            //①メモあり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.Memo))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //②ご用命あり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.Goyomei))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //③留意事項あり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.Ryuui))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //④車両予備区分記載あり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.CarYobiKbn))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //⑤顧客予備区分記載あり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.CustomersYobiKbn))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //⑥eケア検知あり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.ECare))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //⑦誕生日登録者前後1週間該当あり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.Birthday))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //⑧代車あり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.Daisya))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //⑨お好みあり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.Okonomi))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            //⑩リコールあり
            if (bFlg == false && String.IsNullOrEmpty(judgeInfo.Recall))
            {
                bFlg = false;
            }
            else
            {
                bFlg = true;
            }
            
            resultInfo.Result = bFlg;
            // **************************************************************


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
            List<InformationMarkDisplayResultInfo> resultInfoList = new List<InformationMarkDisplayResultInfo>();

            // 1.入力チェック
            // 会社コード
            // 店舗コード
            // 判断情報


            // 2.インフォメーションマーク表示条件取得


            // 3.インフォメーションマーク表示判定
            // **************************************************************
            for (int i = 0; i < judgeInfoList.Count; i++)
            {
                InformationMarkDisplayResultInfo resultInfo = new InformationMarkDisplayResultInfo();

                resultInfo.Key = judgeInfoList[i].Key;

                bool bFlg = false;

                //①メモあり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].Memo))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //②ご用命あり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].Goyomei))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //③留意事項あり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].Ryuui))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //④車両予備区分記載あり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].CarYobiKbn))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //⑤顧客予備区分記載あり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].CustomersYobiKbn))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //⑥eケア検知あり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].ECare))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //⑦誕生日登録者前後1週間該当あり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].Birthday))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //⑧代車あり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].Daisya))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //⑨お好みあり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].Okonomi))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }
                //⑩リコールあり
                if (bFlg == false && String.IsNullOrEmpty(judgeInfoList[i].Recall))
                {
                    bFlg = false;
                }
                else
                {
                    bFlg = true;
                }

                resultInfo.Result = bFlg;

                resultInfoList.Add(resultInfo);
            }
            // **************************************************************

            return resultInfoList;
        }
    }
}
