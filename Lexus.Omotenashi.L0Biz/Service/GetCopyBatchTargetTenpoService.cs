using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class GetCopyBatchTargetTenpoService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetCopyBatchTargetTenpoService
    {
        #region コンストラクタ
        public GetCopyBatchTargetTenpoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region 公開関数
        /// <summary>
        /// バッチ起動時刻取得
        /// </summary>
        /// <param name="cdProgram">プログラムID</param>
        public DateTime GetSysDate()
        {
            List<CopyBatchStartDatetime> list = this.DbContext.GetCopyBatchTargetTenpoRepository.GetSysDate();
            return list[0].sysDate;
        }


        /// <summary>
        /// バッチ処理対象店舗取得
        /// </summary>
        /// <param name="cdProgram">プログラムID</param>
        public List<CopyBatchTargetTenpoModel> GetCopyBatchTargetTenpo(string cdProgram)
        {
            // ログに出力
            Log.Trace(string.Format("GetCopyBatchTargetTenpo Start. cdProgram:{0}", cdProgram));

            if (string.IsNullOrEmpty(cdProgram))
            {
                throw new Exception("*** プログラムIDは必須です ***");
            }

            // 対象バッチのバッチ処理対象店舗マスタ取得
            List<CopyBatchTargetTenpoModel> list = new List<CopyBatchTargetTenpoModel>();

            List<CopyBatchTargetTenpoDTO> dto = this.DbContext.GetCopyBatchTargetTenpoRepository.GetCopyBatchTargetTenpo();

            list = CastDtoToModel(dto);

            // ログに出力
            Log.Trace("GetCopyBatchTargetTenpo End.");

            return list;
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// DTOをモデルにキャスト
        /// </summary>
        /// <param name="dto">対象店舗データ</param>
        private List<CopyBatchTargetTenpoModel> CastDtoToModel(List<CopyBatchTargetTenpoDTO> dto)
        {
            List<CopyBatchTargetTenpoModel> ret = new List<CopyBatchTargetTenpoModel>();

            for (int i = 0; i < dto.Count; i++)
            {
                CopyBatchTargetTenpoModel item = new CopyBatchTargetTenpoModel();

                item.CdFromKaisya = dto[i].cdFromKaisya;
                item.CdToKaisya = dto[i].cdToKaisya;
                item.CdFromTenpo = dto[i].cdFromTenpo;
                item.CdToTenpo = dto[i].cdToTenpo;
                item.MjMokuPrefix = dto[i].mjMokuPrefix;
                item.DtLastUpdate = dto[i].dtLastUpdate;

                ret.Add(item);
            }

            return ret;
        }
        #endregion

    }
}