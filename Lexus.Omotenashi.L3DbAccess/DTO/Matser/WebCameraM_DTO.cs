using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;
using System.Data;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    /// <summary>
    /// Webカメラマスタ
    /// </summary>
    public class WebCameraM_DTO : BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：カメラID</summary>
        public const string CD_CAMERA = "CD_CAMERA";

        /// <summary>カラム名：カメラ区分</summary>
        public const string KB_CAMERA = "KB_CAMERA";

        /// <summary>カラム名：駐車場エリアCD</summary>
        public const string CD_PAREA = "CD_PAREA";

        /// <summary>カラム名：店内エリアCD</summary>
        public const string CD_TAREA = "CD_TAREA";

        /// <summary>カラム名：IPアドレス</summary>
        public const string MJ_IP_ADDRESS = "MJ_IP_ADDRESS";

        /// <summary>カラム名：カメラ名称</summary>
        public const string MJ_CNAME = "MJ_CNAME";

        /// <summary>カラム名：接続先URL</summary>
        public const string MJ_CONNECT_URL = "MJ_CONNECT_URL";

        /// <summary>カラム名：移動操作単位</summary>
        public const string NU_MOVE_ACTION = "NU_MOVE_ACTION";

        /// <summary>カラム名：ズーム操作単位</summary>
        public const string NU_ZOOM_ACTION = "NU_ZOOM_ACTION";
        #endregion

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public WebCameraM_DTO(string funcId, string user)
            : base("TVWL304M", funcId, user)
        {
        }

        #region 列プロパティ定義
        /// <summary>
        /// 会社コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_KAISYA)]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [PrimaryKey]
        [Column(CD_TENPO)]
        public string CdTenpo { get; set; }

        /// <summary>
        /// カメラID
        /// </summary>
        [PrimaryKey]
        [Column(CD_CAMERA)]
        public string CdCamera { get; set; }

        /// <summary>
        /// カメラ区分
        /// </summary>
        [Column(KB_CAMERA)]
        public string KbCamera { get; set; }

        /// <summary>
        /// 駐車場エリアID
        /// </summary>
        [Column(CD_PAREA)]
        public string CdParea { get; set; }

        /// <summary>
        /// 店内エリアID
        /// </summary>
        [Column(CD_TAREA)]
        public string CdTarea { get; set; }

        /// <summary>
        /// IPアドレス：ポート
        /// </summary>
        [Column(MJ_IP_ADDRESS)]
        public string MjIpAddress { get; set; }

        /// <summary>
        /// カメラ名称
        /// </summary>
        [Column(MJ_CNAME)]
        public string MjCname { get; set; }

        /// <summary>
        /// 接続先URL
        /// </summary>
        [Column(MJ_CONNECT_URL)]
        public string MjConnectUrl { get; set; }

        /// <summary>
        /// 移動操作単位
        /// </summary>
        [Column(NU_MOVE_ACTION)]
        public int NuMoveAction { get; set; }

        /// <summary>
        /// ズーム操作単位
        /// </summary>
        [Column(NU_ZOOM_ACTION)]
        public int NuZoomAction { get; set; }
        #endregion
    }
}
