using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class CustomerDetailsVisitorMemoService : BaseService<L0ServiceContext, L0DbAccessContext>, ICustomerDetailsVisitorMemoService
    {
        public CustomerDetailsVisitorMemoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// チップ/来店者/情報を取得する
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="CstmrId"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public CustomerDetailsVisitorMemoModel GetVisitorChipInfo(string CdKaisya, string CdTenpo, decimal CstmrId, decimal rttId, decimal chipNo)
        {
            CustomerDetailsVisitorMemoModel model = new CustomerDetailsVisitorMemoModel();
            //ret.CdKaisya = CdKaisya;
            //ret.CdTenpo = CdTenpo;
            //ret.rttCd = rttId;

            // 会社コードエラー
            if (String.IsNullOrEmpty(CdKaisya))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 店舗コードエラー
            if (String.IsNullOrEmpty(CdTenpo))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // チップ情報を取得
            model.chipInfo = GetChipInfo(CdKaisya, CdTenpo, rttId, chipNo);

            // テーブル情報を取得
            model.tableInfo = GetTableInfo(CdKaisya, CdTenpo);

            // 来店者情報を取得
            model.visitorInfo = GetVisitorInfo(CdKaisya, CdTenpo, CstmrId);

            return model;
        }

        /// <summary>
        /// チップ情報を取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public CustomerDetailsVisitorMemoChipInfo GetChipInfo(string CdKaisya, string CdTenpo, decimal rttId, decimal chipNo)
        {
            // 会社コードエラー
            if (String.IsNullOrEmpty(CdKaisya))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            // 店舗コードエラー
            if (String.IsNullOrEmpty(CdTenpo))
                throw new ArgumentException("Argment Err (kaisyaCd)");

            CustomerDetailsVisitorMemoChipInfo wChipData = new CustomerDetailsVisitorMemoChipInfo();
            CustomerDetailsVisitorMemoChipInfoDTO wchipDto = this.DbContext.CustomerDetailsVisitorMemo.GetChipInfo(CdKaisya, CdTenpo, rttId, chipNo);
            wChipData.ChipNo = chipNo;
            wChipData.CdTArea = wchipDto.cdTArea;
            wChipData.CdTableNo = wchipDto.cdTableNo;
            return wChipData;
        }

        /// <summary>
        /// テーブル情報を取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <returns></returns>
        public List<CustomerDetailsVisitorMemoTableInfo> GetTableInfo(string CdKaisya, string CdTenpo)
        {

            List<CustomerDetailsVisitorMemoTableInfoDTO> wTableDto = this.DbContext.CustomerDetailsVisitorMemo.GetTableInfo(CdKaisya, CdTenpo);
            List<CustomerDetailsVisitorMemoTableInfo> Tarea = new List<CustomerDetailsVisitorMemoTableInfo>();
            for (int i = 0; i < wTableDto.Count; i++)
            {
                bool IsExsit = false;
                for (int j = 0; j < Tarea.Count; j++)
                {
                    // 店内エリアコードがあるか
                    if (Tarea[j].cdTArea == wTableDto[i].cdTArea)
                        IsExsit = true;
                }

                // エリアがない
                if (IsExsit == false)
                {
                    CustomerDetailsVisitorMemoTableInfo wArea = new CustomerDetailsVisitorMemoTableInfo();
                    wArea.cdTArea = wTableDto[i].cdTArea;
                    wArea.mjTAreaName = wTableDto[i].mjTAreaName;
                    wArea.cdTableNo = new List<string> { };
                    Tarea.Add(wArea);
                }
            }

            for (int i = 0; i < wTableDto.Count; i++)
            {
                for (int j = 0; j < Tarea.Count; j++)
                {
                    // 店内エリアコードが一緒でテーブルNoがnullではない
                    if (Tarea[j].cdTArea == wTableDto[i].cdTArea && wTableDto[i].cdTableNo != null)
                        Tarea[j].cdTableNo.Add(wTableDto[i].cdTableNo);
                }
            }
            return Tarea;
        }

        /// <summary>
        /// 来店者情報を取得
        /// </summary>
        /// <param name="CdKaisya"></param>
        /// <param name="CdTenpo"></param>
        /// <param name="CstmrId"></param>
        /// <param name="rttId"></param>
        /// <param name="chipNo"></param>
        /// <returns></returns>
        public CustomerDetailsVisitorMemoVisitorInfo GetVisitorInfo(string CdKaisya, string CdTenpo, decimal CstmrId)
        {
            // 来店者情報を取得
            CustomerDetailsVisitorMemoVisitorInfo wVstData = new CustomerDetailsVisitorMemoVisitorInfo();
            CustomerDetailsVisitorMemoVisitorInfoDTO wVstDto = this.DbContext.CustomerDetailsVisitorMemo.GetVisitorInfo(CdKaisya, CdTenpo, CstmrId);
            wVstData.cstmrId = wVstDto.cstmrId;
            if (wVstDto.mjRtMemo != null)
                wVstData.MjRtMemo = wVstDto.mjRtMemo.Replace("\\n", "\n");
            if (wVstDto.dtTJisseki.HasValue)
                wVstData.BeforTeicya = wVstDto.dtTJisseki.Value.ToString("HH:mm");
            wVstData.BeforTeicya = wVstData.BeforTeicya + " " + wVstDto.mjDrink;

            return wVstData;
        }

    }
}
