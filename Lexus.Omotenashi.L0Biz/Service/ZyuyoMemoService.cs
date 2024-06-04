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
            Log.Trace(string.Format("★2：GetCustomerInfo Begin ****************"));
            CustomerCarDTO customer=  this.DbContext.ZyuyoMemoRepository.GetCustomerInfo(cdKaisya, cdCstmr);
            if (customer == null)
            {
                Log.Trace(string.Format("★2：GetCustomerInfo fail ****************"));
                return null;
            }
            Log.Trace(string.Format("★2：GetCustomerInfo success ****************"));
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
            Log.Trace(string.Format("★１：GetZyuyoMemoList Begin. cdKaisya:{0}, cdCstmr:{1}", cdKaisya, cdCstmr));
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            CustomerCarModel customerCar=GetCustomerInfo(cdKaisya, cdCstmr);
            Log.Trace(string.Format("★4：get customerCar Begin ****************"));
            if (customerCar == null)
            {
                Log.Trace(string.Format("★4：customerCar is null ****************"));
                throw new ArgumentException("データ存在エラー");
            }
            Log.Trace(string.Format("★4：get customerCar success ****************"));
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
            Log.Trace(string.Format("★１：GetZyuyoMemoList End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdCstmr">おもてなし顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public ZyuyoMemoModel GetZyuyoMemoNew(string cdKaisya, decimal cdCstmr)
        {
            var watch = Stopwatch.StartNew();
           
            ZyuyoMemoModel zyuyoMemoModel = new ZyuyoMemoModel();
            CustomerCarModel customerCar = GetCustomerInfo(cdKaisya, cdCstmr);
            if (customerCar == null)
            {
                throw new ArgumentException("データ存在エラー");
            }
            if (!string.IsNullOrEmpty(customerCar.CdDcstmr))
            {
                zyuyoMemoModel = GetZyuyoMemoNewById(cdKaisya, customerCar.CdDcstmr);
            }
            else
            {
                if (customerCar.CdNoRikusi != null && customerCar.CdNoGyotai != null && customerCar.KbNoSyasyu != null && customerCar.NoNoSeiri != null)
                {
                    zyuyoMemoModel = GetZyuyoMemoNewByNo(cdKaisya, customerCar.CdNoRikusi, customerCar.CdNoGyotai.Trim(), customerCar.KbNoSyasyu, customerCar.NoNoSeiri);
                }
            }
            Log.Trace(string.Format("GetZyuyoMemoNew End. elapsed:{0}", watch.Elapsed.ToString("s'.'ffff")));
            return zyuyoMemoModel;
        }

        /// <summary>
        /// 基幹顧客IDで重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        private List<ZyuyoMemoModel> GetZyuyoMemoListById(string cdKaisya, string cdDcstmr)
        {
            Log.Trace(string.Format("★5：get GetZyuyoMemoListById Begin ****************"));
            List<ZyuyoMemoDTO> dtoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoList(cdKaisya, cdDcstmr);
            List <ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList != null && dtoList.Count > 0)
            {
                foreach(ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            Log.Trace(string.Format("★5：get GetZyuyoMemoListById End ****************"));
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
            Log.Trace(string.Format("★5：get GetZyuyoMemoListByNo Begin ****************"));
            List<ZyuyoMemoDTO> dtoList = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoListByNo(cdKaisya, cdNorikusi,cdNogyotai,kbNosyasyu,noNoseiri);
            List<ZyuyoMemoModel> ZyuyoMemoList = new List<ZyuyoMemoModel>();
            if (dtoList!=null&&dtoList.Count > 0)
            {
                foreach (ZyuyoMemoDTO dto in dtoList)
                {
                    ZyuyoMemoList.Add(new ZyuyoMemoModel(dto));
                }
            }
            Log.Trace(string.Format("★5：get GetZyuyoMemoListByNo End ****************"));
            return ZyuyoMemoList;
        }

        /// <summary>
        /// 基幹顧客IDで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public ZyuyoMemoModel GetZyuyoMemoNewById(string cdKaisya, string cdDcstmr)
        {
            ZyuyoMemoModel zyuyoMemo=new ZyuyoMemoModel();
            ZyuyoMemoDTO dto = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNew(cdKaisya, cdDcstmr);
            if (dto != null)
            {
                zyuyoMemo.CdZyuyoMemt = dto.CdZyuyoMem;
                zyuyoMemo.MjZyuyoMem = dto.MjZyuyoMem;
                zyuyoMemo.JymtkyMd=dto.JymtkyMd;
            }
            return zyuyoMemo;
        }

        /// <summary>
        /// 登録コードで最新の重要メモ情報を取得
        /// </summary>
        /// <param name="cdKaisya">会社コード</param>
        /// <param name="cdDcstmr">基幹顧客ID</param>
        /// <returns>顧客車両情報</returns>
        public ZyuyoMemoModel GetZyuyoMemoNewByNo(string cdKaisya, string cdNorikusi, string cdNogyotai, string kbNosyasyu, string noNoseiri)
        {
            ZyuyoMemoModel zyuyoMemo = new ZyuyoMemoModel();
            ZyuyoMemoDTO dto = this.DbContext.ZyuyoMemoRepository.GetZyuyoMemoNewByNo(cdKaisya, cdNorikusi, cdNogyotai, kbNosyasyu, noNoseiri);
            if (dto != null)
            {
                zyuyoMemo.CdZyuyoMemt = dto.CdZyuyoMem;
                zyuyoMemo.MjZyuyoMem = dto.MjZyuyoMem;
                zyuyoMemo.JymtkyMd = dto.JymtkyMd;
            }
            return zyuyoMemo;
        }
    }
    }

