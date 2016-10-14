using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3Biz.DTO
{
    public abstract class BaseDTO
    {
        #region カラム名定義
        /// <summary>カラム名：会社コード</summary>
        public const string CD_KAISYA = "CD_KAISYA";

        /// <summary>カラム名：店舗コード</summary>
        public const string CD_TENPO = "CD_TENPO";

        /// <summary>カラム名：データ作成日時</summary>
        public const string DT_SAKUSEI = "DT_SAKUSEI";

        /// <summary>カラム名：テータ更新日時</summary>
        public const string DT_KOSIN = "DT_KOSIN";

        /// <summary>カラム名：データ作成ユーザーID</summary>
        public const string CD_SKSISYA = "CD_SKSISYA";

        /// <summary>カラム名：データ更新ユーザーID</summary>
        public const string CD_KSNSYA = "CD_KSNSYA";

        /// <summary>カラム名：データ作成アプリＩＤ</summary>
        public const string CD_SKSIKINO = "CD_SKSIKINO";

        /// <summary>カラム名：データ更新アプリＩＤ</summary>
        public const string CD_KSNKINO = "CD_KSNKINO";
        #endregion

        /// <summary>テーブル名</summary>
        public readonly string TableName = "";

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="tableName">テーブル名</param>
        protected BaseDTO(string tableName, string funcId, string user)
        {
            TableName = tableName;

            CdSksikino = funcId;
            CdSksisya = user;
            CdKsnkino = funcId;
            CdKsnsya = user;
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
        /// データ作成日時
        /// </summary>
        [Column(DT_SAKUSEI)]
        public DateTime? DtSakusei { get; set; }

        /// <summary>
        /// テータ更新日時
        /// </summary>
        [Column(DT_KOSIN)]
        public DateTime? DtKosin { get; set; }

        /// <summary>
        /// データ作成ユーザーID
        /// </summary>
        [Column(CD_SKSISYA)]
        public string CdSksisya { get; set; }

        /// <summary>
        /// データ更新ユーザーID
        /// </summary>
        [Column(CD_KSNSYA)]
        public string CdKsnsya { get; set; }

        /// <summary>
        /// データ作成アプリＩＤ
        /// </summary>
        [Column(CD_SKSIKINO)]
        public string CdSksikino { get; set; }

        /// <summary>
        /// データ更新アプリＩＤ
        /// </summary>
        [Column(CD_KSNKINO)]
        public string CdKsnkino { get; set; }
        #endregion
    }
}
