using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;


namespace Lexus.Omotenashi.L0Biz.Service
{
    public class ZyuyoMemoService : BaseService<L0ServiceContext, L0DbAccessContext>, IZyuyoMemoService
    {
        public ZyuyoMemoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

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
        /// <returns>顧客車両情報</returns>
        public List<ZyuyoMemoModel> GetZyuyoMemoList(string cdKaisya, decimal cdCstmr)
        {
            var watch = Stopwatch.StartNew();
            Log.Trace(string.Format("Begin. cdKaisya:{0}, cdCstmr:{1}", cdKaisya, cdCstmr));
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            CustomerCarModel customerCar=GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                throw new ArgumentException("データ存在エラー");
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr)){
                ZyuyoMemoList= GetZyuyoMemoListById(cdKaisya, customerCar.CdDcstmr);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.CdNoGyotai!=null && customerCar.NoNoSeiri!=null)
                {
                    ZyuyoMemoList = GetZyuyoMemoListByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri);
                }
            }
            Log.Trace(string.Format("End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 基幹顧客IDで重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListById(string cdKaisya, string cdDcstmr)
        {
            List<ZyuyoMemoDTO> dtoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoList(cdKaisya, cdDcstmr);
            List <ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach(ZyuyoMemoDTO dto in dtoList)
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
            List<ZyuyoMemoDTO> dtoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoListByNo(cdKaisya, cdNorikusi,cdNogyotai,kbNosyasyu,noNoseiri);
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList!=null&&dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            return ZyuyoMemoList;
        }
    }
    }

