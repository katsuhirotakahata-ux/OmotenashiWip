using System;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.Util;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service;
using Lexus.Omotenashi.L3Biz.Common;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3Biz.Models;
using Lexus.Omotenashi.L3Biz.Service.Interface.Views;
using Lexus.Omotenashi.L3Biz.Service.Views;
using Lexus.Omotenashi.L3DbAccess;
using Lexus.Omotenashi.L3DbAccess.DTO;

namespace Lexus.Omotenashi.L3Biz.Service
{
    public partial class L3ServiceContext : BaseServiceContext
    {
        private ISC9L30328Service _SC9L30328 = null;

        public ISC9L30328Service SC9L30328
        {
            get { return _SC9L30328 ?? (_SC9L30328 = new SC9L30328Service(this)); }
        }
    }
}

namespace Lexus.Omotenashi.L3Biz.Service.Views
{
    public class SC9L30328Service : BaseService<L3ServiceContext, L3DbAccessContext>, ISC9L30328Service
    {
        #region 変数
        private const string FUNC_ID = "SC9L30328";
        #endregion

        #region 定数
        
        #endregion

        #region コンストラクタ
        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="context"></param>
        public SC9L30328Service(L3ServiceContext context)
            : base(context)
        {
        }
        #endregion

        #region メソッド
        /// <summary>
        /// 店内利用状況詳細データの取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tareaCd">店内エリアコード</param>
        /// <returns>取得結果</returns>
        public SC9L30328Model GetUsingAreaInfo(string kaisyaCd, string tenpoCd, string tareaCd)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30328:GetUsingAreaInfo  kaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30328:GetUsingAreaInfo  tenpoCd)");
            }
            // 店内エリアコード
            if (string.IsNullOrEmpty(tareaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30328:GetUsingAreaInfo  tareaCd)");
            }

            // 最大収容組数表示区分の取得
            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetKbDispcapa"));
            SC9L30328_DISPCAPA_DTO kbCapa = this.DbContext.SC9L30328.GetKbDispcapa(kaisyaCd, tenpoCd, tareaCd);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetKbDispcapa"));

            // L0 サービスコンテキスト
            L0ServiceContext l0context = new L0ServiceContext(FUNC_ID, ServiceContext);

            // 店内エリアコードをAPI実行形式に変更
            String[] tAreaCds = new String[] { tareaCd };

            SC9L30328Model model = new SC9L30328Model();
            switch (kbCapa.KbDispcapa)
            {
                case L3Constant.DB.KB_DISPCAPA.EMPTY_TABLE:
                    // 店内空き情報取得（エリア単位）APIの実行
                    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetAreaCapacity"));
                    TenpoAreaModel.AreaCapacity areaCapacity = 
                        l0context.TenpoAreaService.GetAreaCapacity(kaisyaCd, tenpoCd, tAreaCds);
                    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetAreaCapacity"));

                    // 指定した店内エリアコードの人数掛を取得
                    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetNoPeople"));
                    SC9L30328_NOPEOPLE_DTO people = this.DbContext.SC9L30328.GetNoPeople(kaisyaCd, tenpoCd, tareaCd);
                    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetNoPeople"));

                    // 取得結果の格納
                    model.SetAreaCapacityParameter(areaCapacity, people.NoPeople);
                    break;
                case L3Constant.DB.KB_DISPCAPA.EMPTY_TABLE_PEOPLE:
                    // 店内空き情報取得（テーブル単位）APIの実行
                    Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, FUNC_ID + "-GetTableCapacity"));
                    TenpoAreaModel.TableCapacity tableCapacity = 
                        l0context.TenpoAreaService.GetTableCapacity(kaisyaCd, tenpoCd, tAreaCds);
                    Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, FUNC_ID + "-GetTableCapacity"));

                    // 取得結果の格納
                    model.SetTableCapacityParameter(tableCapacity);
                    break;
                case L3Constant.DB.KB_DISPCAPA.NONE:
                default:
                    break;
            }
            model.Result = ReturnCode.SUCCESS;

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return model;
        }

        /// <summary>
        /// 満席フラグの更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tareaCd">店内エリアコード</param>
        /// <param name="mansekiKb">満席フラグ</param>
        /// <returns>更新結果</returns>
        public int UpdateKbManseki(string kaisyaCd, string tenpoCd, string tareaCd, string mansekiKb)
        {
            Log.Trace(LogUtil.FuncTraceTimeStart(FUNC_ID, UserId));

            // 会社コード
            if (string.IsNullOrEmpty(kaisyaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30328:UpdateKbManseki  kaisyaCd)");
            }
            // 店舗コード
            if (string.IsNullOrEmpty(tenpoCd))
            {
                throw new ArgumentException("Argment Err (SC9L30328:UpdateKbManseki  tenpoCd)");
            }
            // 店内エリアコード
            if (string.IsNullOrEmpty(tareaCd))
            {
                throw new ArgumentException("Argment Err (SC9L30328:UpdateKbManseki  tareaCd)");
            }
            // 満席フラグ
            if (string.IsNullOrEmpty(mansekiKb))
            {
                throw new ArgumentException("Argment Err (SC9L30328:UpdateKbManseki  mansekiKb)");
            }

            // 満席フラグの更新
            int ret = UpdateTenpoAreaM(kaisyaCd, tenpoCd, tareaCd, mansekiKb);

            // 更新確認
            if (ret == 0)
            {
                // 更新件数が０件ならば、例外処理
                throw new ApplicationException("DB Update Err (SC9L30328 UpdateTenpoAreaM " +
                                                         " パラメータ:" + "kaisyaCd:" + kaisyaCd +
                                                         " tenpoCd:" + tenpoCd +
                                                         " tareaCd:" + tareaCd +
                                                         " mansekiKb:" + mansekiKb);
            }

            Log.Trace(LogUtil.FuncTraceTimeEnd(FUNC_ID, UserId));
            return ReturnCode.SUCCESS;
        }

        /// <summary>
        /// 満席フラグの更新
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="tareaCd">店内エリアコード</param>
        /// <param name="mansekiKb">満席フラグ</param>
        /// <returns>更新結果</returns>
        private int UpdateTenpoAreaM(string kaisyaCd, string tenpoCd, string tareaCd, string mansekiKb)
        {
            var dto = new TenpoAreaM_DTO(FUNC_ID, this.UserId);
            dto.CdKaisya = kaisyaCd;
            dto.CdTenpo = tenpoCd;
            dto.CdTarea = tareaCd;
            dto.KbManseki = mansekiKb.ToString();

            Log.Trace(LogUtil.SqlTraceTimeStart(FUNC_ID, UserId, dto.TableName + "-UpdateTenpoAreaM"));
            int ret = this.DbContext.SC9L30328.UpdateKbManseki(dto);
            Log.Trace(LogUtil.SqlTraceTimeEnd(FUNC_ID, UserId, dto.TableName + "-UpdateTenpoAreaM"));

            return ret;
        }

        #endregion
    }
}
