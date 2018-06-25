using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0Biz.Util;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
namespace Lexus.Omotenashi.L0Biz.Service
{
    public class GetBatchTargetTenpoService : BaseService<L0ServiceContext, L0DbAccessContext>, IGetBatchTargetTenpoService
    {
        #region コンストラクタ
        public GetBatchTargetTenpoService(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }
        #endregion

        #region 定数
        #endregion

        #region 公開関数

        /// <summary>
        /// バッチ処理対象店舗取得
        /// </summary>
        /// <param name="cdProgram">プログラムID</param>
        /// <param name="kbEnable">有効フラグ</param>
        public List<BatchTargetTenpoModel> GetBatchTargetTenpo(string cdProgram)
        {
            // ログに出力
            Log.Trace(string.Format("GetBatchTargetTenpo Start. cdProgram:{0}", cdProgram));

            if (string.IsNullOrEmpty(cdProgram))
            {
                throw new Exception("*** プログラムIDは必須です ***");
            }

            // 対象バッチのバッチ処理対象店舗マスタ取得
            List<BatchTargetTenpoModel> list = new List<BatchTargetTenpoModel>();

            List<BatchTargetTenpoDTO> dto = this.DbContext.GetBatchTargetTenpoRepository.GetBatchTargetTenpo(cdProgram);

            list = CastDtoToModel(dto);

            // ログに出力
            Log.Trace("GetBatchTargetTenpo End.");

            return list;
        }
        #endregion

        #region 非公開関数
        /// <summary>
        /// DTOをモデルにキャスト
        /// </summary>
        /// <param name="dto">対象店舗データ</param>
        public List<BatchTargetTenpoModel> CastDtoToModel(List<BatchTargetTenpoDTO> dto)
        {
            List<BatchTargetTenpoModel> ret = new List<BatchTargetTenpoModel>();

            for (int i = 0; i < dto.Count; i++)
            {
                BatchTargetTenpoModel item = new BatchTargetTenpoModel();

                item.CdKaisya = dto[i].cdKaisya;
                item.CdTenpo = dto[i].cdTenpo;
                item.CdProgram = dto[i].cdProgram;

                ret.Add(item);
            }

            return ret;
        }
        #endregion
    }
}
