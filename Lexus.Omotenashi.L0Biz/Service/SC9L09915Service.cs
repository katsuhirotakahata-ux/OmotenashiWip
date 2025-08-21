using System.Collections.Generic;
using System.Linq;
using Lexus.Omotenashi.Common.Constant;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.L0Biz.Models;
using Lexus.Omotenashi.L0Biz.Service.Interface;
using Lexus.Omotenashi.L0DbAccess;
using Lexus.Omotenashi.L0DbAccess.DTO;
using static Lexus.Omotenashi.Common.Constant.L3Constant.DB;
using static Lexus.Omotenashi.L0Biz.Models.SC9L09915Model;

namespace Lexus.Omotenashi.L0Biz.Service
{
    public class SC9L09915Service : BaseService<L0ServiceContext, L0DbAccessContext>, ISC9L09915Service
    {

        #region コンストラクタ

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="serviceContext"></param>
        public SC9L09915Service(L0ServiceContext serviceContext)
            : base(serviceContext)
        {
        }

        /// <summary>
        /// 機能ID
        /// </summary>
        private readonly string FUNC_ID = "SC9L09915";

        /// <summary>
        /// 成否を表す定数
        /// </summary>
        public static class BOOL
        {
            /// <summary>
            /// False
            /// </summary>
            public static readonly string False = "0";

            /// <summary>
            /// True
            /// </summary>
            public static readonly string True = "1";
        }

        /// <summary>
        /// 作業通知コード
        /// </summary>
        private static class WORK_NOTICE_CODE
        {
            /// <summary>
            /// 作業完了
            /// </summary>
            public const string Complete = "1";

            /// <summary>
            /// 作業遅延
            /// </summary>
            public const string Delayed = "2";

            /// <summary>
            /// 再呈茶
            /// </summary>
            public const string PresentingTea = "3";

            /// <summary>
            /// 作業完了前
            /// </summary>
            public const string BeforeComplete = "4";
        }

        /// <summary>
        /// 件数初回登録
        /// </summary>
        public static readonly string NUMBER_OF_ITEMS = "10";

        /// <summary>
        /// 並び順初回登録
        /// </summary>
        public static readonly int INITIAL_ORDER = 1;

        public static readonly int INITIAL_MAX_ORDER = 5;
        #endregion

        /// <summary>
        /// 工程情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>工程情報</returns>
        public List<SC9L09915_GetProcessList_DTO> GetProcessList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            // 工程情報取得
            List<SC9L09915_GetProcessList_DTO> list = this.DbContext.SC9L09915.GetProcessList(kaisyaCd, tenpoCd, shainCd);

            foreach (SC9L09915_GetProcessList_DTO dto in list)
            {
                // ウォッチ表示選択状態に登録がないレコードは追加
                if (dto.FlSelection == null)
                {
                    dto.FlSelection = BOOL.True;
                    dto.FlNotification = BOOL.True;
                    dto.FlOwnAssignedOnly = BOOL.False;

                    dto.FlService = BOOL.False;
                    dto.FlReference = BOOL.True;
                    dto.NoReference = NUMBER_OF_ITEMS;
                    dto.NoSendoff = NUMBER_OF_ITEMS;
                    dto.FlDefault = BOOL.False;
                    DbContext.SC9L09915.InsertProcessWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, dto.CdProcess, dto.FlSelection, dto.FlNotification, dto.FlOwnAssignedOnly, dto.FlService, dto.FlReference, dto.NoReference, dto.NoSendoff, dto.FlDefault);
                }
            }

            return list;
        }

        /// <summary>
        /// 工程情報を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        public void RegisterProcessWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915ModelProcess> ProcessList)
        {
            DbContext.SC9L09915.DeleteProcessWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            if (ProcessList == null)
            {
                return;
            }

            foreach (var data in ProcessList)
            {
                DbContext.SC9L09915.InsertProcessWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdProcess, data.FlSelection, data.FlNotification, data.FlOwnAssignedOnly, data.FlService, data.FlReference, data.NoReference, data.NoSendoff, data.FlDefault);
            }
        }

        /// <summary>
        /// 初期表示情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>工程情報</returns>
        public List<SC9L09915InitialData> GetInitialDisplayList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            // 初期表示情報取得
            List<SC9L09915InitialData> list = this.DbContext.SC9L09915.GetInitialDisplayList(kaisyaCd, tenpoCd, shainCd);

            foreach (SC9L09915InitialData dto in list)
            {
                // 初期表示画面設定に登録がないレコードは追加
                if (dto.FlDefault == null)
                {
                    dto.FlDefault = BOOL.False;
                    DbContext.SC9L09915.InsertProcessInitialDisplay(kaisyaCd, tenpoCd, shainCd, dto.CdProcess, dto.FlDefault);
                }
            }

            return list;
        }

        /// <summary>
        /// エリア情報一覧を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>エリア情報一覧</returns>
        public List<SC9L09915AreaInfoDataDTO> GetTAreaInfo(string kaisyaCd, string tenpoCd, string shainCd)
        {
            // エリア情報一覧を取得する
            List<SC9L09915AreaInfoDataDTO> list = this.DbContext.SC9L09915.GetTAreaInfo(kaisyaCd, tenpoCd, shainCd);
            if (list.Count < 1)
            {
                return null;
            }

            foreach (SC9L09915AreaInfoDataDTO data in list)
            {
                // ウォッチ表示選択状態に登録がないレコードは追加
                if (data.FlSelection == null)
                {
                    string flVariableInitialValue = GetFlVariableInitialValue(data.KbnTarea);
                    data.FlSelection = flVariableInitialValue;
                    data.FlWorNotiection = flVariableInitialValue;
                    data.FlFlorMove = BOOL.False;

                    DbContext.SC9L09915.InsertInStoreAreaWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdTarea, data.FlSelection, data.FlWorNotiection, data.FlFlorMove);
                }
            }
            return list;
        }

        /// <summary>
        /// 店内エリア区分によって分かれる選択の初期値
        /// </summary>
        /// <param name="kbTarea">店内エリア区分</param>
        /// <returns>結果</returns>
        private string GetFlVariableInitialValue(string kbTarea)
        {
            switch (kbTarea)
            {
                case KB_TAREA.TENPO_AREA:
                case KB_TAREA.RAITEN:
                case KB_TAREA.NEGOTIATION:
                case KB_TAREA.RECEPTION_COUNTER:
                    return BOOL.True;
                case KB_TAREA.TENPO_OUT:
                case KB_TAREA.ENTRANCE:
                default:
                    return BOOL.False;
            }
        }

        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        public void RegisterInStoreAreaWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915AreaInfoData> dataList)
        {
            DbContext.SC9L09915.DeleteInStoreAreaWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            if (dataList == null)
            {
                return;
            }

            foreach (SC9L09915AreaInfoData data in dataList)
            {
                DbContext.SC9L09915.InsertInStoreAreaWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdTarea, data.FlSelection, data.FlWorkNotiection, data.FlFlorMove);
            }
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態取得
        /// </summary>
        /// <param name = "kaisyaCd" > 会社コード </ param >
        /// < param name="tenpoCd">店舗コード</param>
        /// <param name = "shainCd" > 社員コード </ param >
        /// < returns > 作業通知別ウォッチ表示選択状態 </ returns >
        public List<SC9L09915WorkNotificationWatchDisplaySelectionDTO> GetWorkNotificationWatchDisplaySelectionList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            List<SC9L09915WorkNotificationWatchDisplaySelectionDTO> list = DbContext.SC9L09915.GetWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            List<string> workNoticeCodes = new List<string>()
            {
                WORK_NOTICE_CODE.Complete,
                WORK_NOTICE_CODE.Delayed,
                WORK_NOTICE_CODE.PresentingTea
            };

            // 作業完了前通知有無区分がONの場合は、結果に作業完了前を含める。
            L0ServiceContext l0Service = new L0ServiceContext(FUNC_ID, ServiceContext);
            SettingMasterModel useNotifyBeforeCompleteModel = l0Service.SettingMaster.GetSettingMaster(kaisyaCd, tenpoCd, L3Constant.DB.CD_GMBLOCK.L03, L3Constant.CD_SETTING.WORK_COMPBFR_NOTICE);
            if ((useNotifyBeforeCompleteModel?.SettingValue ?? L3Constant.DB.KB_WORK_COMPBFR_NOTICE.OFF) == L3Constant.DB.KB_WORK_COMPBFR_NOTICE.ON)
            {
                workNoticeCodes.Add(WORK_NOTICE_CODE.BeforeComplete);
            }

            foreach (string code in workNoticeCodes)
            {
                SC9L09915WorkNotificationWatchDisplaySelectionDTO data = list.FirstOrDefault(x => x.CdWorkNoti == code);

                // ウォッチ表示選択状態に登録がないレコードは追加
                if (data == null)
                {
                    string flVariableInitialValue = code == WORK_NOTICE_CODE.BeforeComplete ? BOOL.False : BOOL.True;
                    data = new SC9L09915WorkNotificationWatchDisplaySelectionDTO()
                    {
                        CdWorkNoti = code,
                        FlSelect = BOOL.True,
                        FlSmbServ = flVariableInitialValue,
                        FlWash = flVariableInitialValue,
                        FlOwnAsgOnly = BOOL.False
                    };

                    DbContext.SC9L09915.InsertWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdWorkNoti, data.FlSelect, data.FlSmbServ, data.FlWash, data.FlOwnAsgOnly);
                    list.Add(data);
                }
            }

            return list;
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        public void RegisterWorkNotificationWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915WorkNotificationWatchDisplaySelectionData> WorkList)
        {
            DbContext.SC9L09915.DeleteWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            if (WorkList == null)
            {
                return;
            }

            foreach (SC9L09915WorkNotificationWatchDisplaySelectionData data in WorkList)
            {
                DbContext.SC9L09915.InsertWorkNotificationWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdWorkNoti, data.FlSelect, data.FlSmbServ, data.FlWash, data.FlOwnAsgOnly);
            }
        }

        /// <summary>
        /// ゲートカメラ情報を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>ゲートカメラ情報</returns>
        public List<SC9L09915GateCameraDataDTO> GetGateCameraInfo(string kaisyaCd, string tenpoCd, string shainCd)
        {
            // 非通知種別情報を取得
            List<SC9L09915GateCameraDataDTO> list = this.DbContext.SC9L09915.GetGateCameraInfo(kaisyaCd, tenpoCd, shainCd);

            if (list.Count < 1)
            {
                return null;
            }

            foreach (SC9L09915GateCameraDataDTO data in list)
            {
                // ウォッチ表示選択状態に登録がないレコードは追加
                if (data.FlSelection == null)
                {
                    data.FlSelection = BOOL.True;
                    DbContext.SC9L09915.InsertGateCameraWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdGcamera, data.FlSelection);
                }
            }

            return list;
        }

        /// <summary>
        /// ゲートカメラ別ウォッチ表示選択状態登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="dataList">データリスト</param>
        public void RegisterGateCameraWatchDisplaySelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915GateCameraData> GateCameraData)
        {
            DbContext.SC9L09915.DeleteGateCameraWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd);

            if (GateCameraData == null)
            {
                return;
            }

            foreach (SC9L09915GateCameraData data in GateCameraData)
            {
                DbContext.SC9L09915.InsertGateCameraWatchDisplaySelection(kaisyaCd, tenpoCd, shainCd, data.CdGcamera, data.FlSelection);
            }
        }

        /// <summary>
        /// 詳細並び順を取得
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <returns>詳細並び順</returns>
        public List<SC9L09915DetailDataDTO> GetDetailSortOrderList(string kaisyaCd, string tenpoCd, string shainCd)
        {
            // 非通知種別情報を取得
            var list = this.DbContext.SC9L09915.GetDetailSortOrderList(kaisyaCd, tenpoCd, shainCd);

            // 初期登録
            if (list == null || list.Count == 0)
            {
                SeedInitialDetails(kaisyaCd, tenpoCd, shainCd);
                return this.DbContext.SC9L09915.GetDetailSortOrderList(kaisyaCd, tenpoCd, shainCd);
            }

            //　詳細並び順に登録がないレコードは追加
            foreach (var data in list)
            {
                if (string.IsNullOrEmpty(data.CdDetail))
                {
                    SeedInitialDetails(kaisyaCd, tenpoCd, shainCd);
                    break;
                }
            }

            return list;
        }

        private void SeedInitialDetails(string kaisyaCd, string tenpoCd, string shainCd)
        {
            for (int i = INITIAL_ORDER; i <= INITIAL_MAX_ORDER; i++)
            {
                string cdDetail = i.ToString("D2");
                string dispOrder = i.ToString();

                DbContext.SC9L09915.InsertGetDetailSortOrderList(kaisyaCd, tenpoCd, shainCd, cdDetail, dispOrder);
            }
        }

        /// <summary>
        /// 詳細並び順を登録
        /// </summary>
        /// <param name="kaisyaCd">会社コード</param>
        /// <param name="tenpoCd">店舗コード</param>
        /// <param name="shainCd">社員コード</param>
        /// <param name="DetailSortOrder">データリスト</param>
        public void RegisterDetailSortSelection(string kaisyaCd, string tenpoCd, string shainCd, List<SC9L09915DetailSortOrderData> DetailSortOrder)
        {
            DbContext.SC9L09915.DeleteDetailSortOrderList(kaisyaCd, tenpoCd, shainCd);

            if (DetailSortOrder == null)
            {
                return;
            }

            foreach (SC9L09915DetailSortOrderData data in DetailSortOrder)
            {
                DbContext.SC9L09915.InsertGetDetailSortOrderList(kaisyaCd, tenpoCd, shainCd, data.CdDetail, data.NuDispordr);
            }
        }
    }
}