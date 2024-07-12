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
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            CustomerCarModel customerCar=GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                throw new ArgumentException("データ存在エラー");
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr)){
                ZyuyoMemoList = GetZyuyoMemoListById(cdKaisya, customerCar.CdDcstmr);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri!=null)
                {
                    ZyuyoMemoList = GetZyuyoMemoListByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri);
                }
            }
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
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
                throw new ArgumentException("データ存在エラー");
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
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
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

        /// <summary>
        /// 基幹顧客IDで最新の重要メモ情報を取得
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
        /// 登録コードで最新の重要メモ情報を取得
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
                throw new ArgumentException("データ存在エラー");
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

    }
    }

