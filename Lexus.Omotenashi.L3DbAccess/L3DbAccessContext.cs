using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Reflection;
using System.Text;
using Lexus.Omotenashi.Common.MVCUtil;
using Lexus.Omotenashi.Common.DbUtil;
using Lexus.Omotenashi.Common.DbUtil.Attribute;
using Lexus.Omotenashi.L3Biz.DTO;
using Lexus.Omotenashi.L3DbAccess.Interface;
using Lexus.Omotenashi.L3DbAccess.Repository;
using Lexus.Omotenashi.L3DbAccess.Interface.Common;
using Lexus.Omotenashi.L3DbAccess.Repository.Common;
using Lexus.Omotenashi.L3DbAccess.Repository.WebService;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義

        #region Views
        private ISC9L30313Repository _SC9L30313 = null;                    // ドリンクマスタ画面
        private ISC9L30332Repository _SC9L30332 = null;                    // 統合画面
        private ISC9L30333Repository _SC9L30333 = null;                    // フロア画面
        private ISC9L30334Repository _SC9L30334 = null;                    // 退店画面
        private ISC9L30337Repository _SC9L30337 = null;                    // お客様チップ
        private ISC9L30341Repository _SC9L30341 = null;                    // 外出画面
        private ISC9L30342Repository _SC9L30342 = null;                    // 車両検索画面
        private ISC9L30918Repository _SC9L30918 = null;                    // RFIDタグ紐づけ
        #endregion

        #region Batch
        #endregion

        #region Aplication
        private IVisitorRepository _visitor = null;                        // 顧客管理共通API
        private IL3PushNotifyRepository _L3PushNotify = null;              // プッシュ通知送信API

        private IScStaffRepository _scStaff = null;                        // スタッフ情報取得/登録API
        private IVisitorAreaSetPosiRepository _visitorAreaSetPosi = null;  // お客様移動登録API
        private IVisitorTenpoOutRepository _visitorTenpoOut = null;        // 退店登録API
        #endregion

        #region WebService
        private IIC9L30326Repository _IC9L30326 = null;                    // 店内エリア一覧取得I/F
        private IIC9L30333Repository _IC9L30333 = null;                    // 店内エリア一覧取得I/F
        private IIC9L30327Repository _IC9L30327 = null;                    // 店内エリア顧客情報取得I/F
        private IIC9L30328Repository _IC9L30328 = null;                    // 店内エリア別ウォッチ表示選択状態登録
        private IIC9L30329Repository _IC9L30329 = null;                    // 顧客詳細情報取得I/F
        private IIC9L30330Repository _IC9L30330 = null;                    // 近辺エリア顧客情報取得I/F
        private IIC9L30331Repository _IC9L30331 = null;                    // 作業通知別ウォッチ表示選択状態取得
        private IIC9L30332Repository _IC9L30332 = null;                    // 作業通知別ウォッチ表示選択状態登録
        private IIC9L30505Repository _IC9L30505 = null;                    // 作業応対連携I/F
        private IIC9L30907Repository _IC9L30907 = null;                    // 洗車実績登録I/F
        private IIC9L30909Repository _IC9L30909 = null;                    // 洗車情報一覧取得I/F
        private IIC9L30919Repository _IC9L30919 = null;                    // セルフ洗車／サービス洗車一覧取得
        private IIC9L30917Repository _IC9L30917 = null;                    // 洗車実績登録I/F
        private IIC9L30920Repository _IC9L30920 = null;                    // 洗車有無切り替えI/F
        #endregion 

        #endregion

        #region コンストラクタ
        public L3DbAccessContext(string programId)
            : base(programId)
        {
        }

        public L3DbAccessContext(string programId, DbConnection dbConnection, TransactionHolder tranHolder)
            : base(programId, dbConnection, tranHolder)
        {
        }
        #endregion

        #region リポジトリ

        #region Views
        /// <summary>
        /// ドリンクマスタ画面
        /// </summary>
        public ISC9L30313Repository SC9L30313
        {
            get { return _SC9L30313 ?? (_SC9L30313 = DbProxy<ISC9L30313Repository>.Create(new SC9L30313Repository(this))); }
        }

        /// <summary>
        /// 統合画面
        /// </summary>
        public ISC9L30332Repository SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = DbProxy<ISC9L30332Repository>.Create(new SC9L30332Repository(this))); }
        }

        /// <summary>
        /// フロア画面
        /// </summary>
        public ISC9L30333Repository SC9L30333
        {
            get { return _SC9L30333 ?? (_SC9L30333 = DbProxy<ISC9L30333Repository>.Create(new SC9L30333Repository(this))); }
        }

        /// <summary>
        /// 退店画面
        /// </summary>
        public ISC9L30334Repository SC9L30334
        {
            get { return _SC9L30334 ?? (_SC9L30334 = DbProxy<ISC9L30334Repository>.Create(new SC9L30334Repository(this))); }
        }

        /// <summary>
        /// お客様チップ
        /// </summary>
        public ISC9L30337Repository SC9L30337
        {
            get { return _SC9L30337 ?? (_SC9L30337 = DbProxy<ISC9L30337Repository>.Create(new SC9L30337Repository(this))); }
        }

        /// <summary>
        /// 外出画面
        /// </summary>
        public ISC9L30341Repository SC9L30341
        {
            get { return _SC9L30341 ?? (_SC9L30341 = DbProxy<ISC9L30341Repository>.Create(new SC9L30341Repository(this))); }
        }

        /// <summary>
        /// お客様チップ検索画面
        /// </summary>
        public ISC9L30342Repository SC9L30342
        {
            get { return _SC9L30342 ?? (_SC9L30342 = DbProxy<ISC9L30342Repository>.Create(new SC9L30342Repository(this))); }
        }

        /// <summary>
        /// RFIDタグ紐づけ
        /// </summary>
        public ISC9L30918Repository SC9L30918
        {
            get { return _SC9L30918 ?? (_SC9L30918 = DbProxy<ISC9L30918Repository>.Create(new SC9L30918Repository(this))); }
        }
        #endregion

        #region Batch
        #endregion

        #region Aplication
        /// <summary>
        /// 顧客管理共通API
        /// </summary>
        public IVisitorRepository Visitor
        {
            get { return _visitor ?? (_visitor = DbProxy<IVisitorRepository>.Create(new VisitorRepository(this))); }
        }

        /// <summary>
        /// プッシュ通知送信API
        /// </summary>
        public IL3PushNotifyRepository L3PushNotify
        {
            get { return _L3PushNotify ?? (_L3PushNotify = DbProxy<IL3PushNotifyRepository>.Create(new L3PushNotifyRepository(this))); }
        }

        /// <summary>
        /// スタッフ情報取得/登録
        /// </summary>
        public IScStaffRepository scStaff
        {
            get { return _scStaff ?? (_scStaff = DbProxy<IScStaffRepository>.Create(new ScStaffRepository(this))); }
        }

        /// <summary>
        /// お客様移動登録
        /// </summary>
        public IVisitorAreaSetPosiRepository visitorAreaSetPosi
        {
            get { return _visitorAreaSetPosi ?? (_visitorAreaSetPosi = DbProxy<IVisitorAreaSetPosiRepository>.Create(new VisitorAreaSetPosiRepository(this))); }
        }

        /// <summary>
        /// 退店登録API
        /// </summary>
        public IVisitorTenpoOutRepository visitorTenpoOut
        {
            get { return _visitorTenpoOut ?? (_visitorTenpoOut = DbProxy<IVisitorTenpoOutRepository>.Create(new VisitorTenpoOutRepository(this))); }
        }
        #endregion

        #region WebService
        /// <summary>
        /// 店内エリア一覧取得I/F
        /// </summary>
        public IIC9L30326Repository IC9L30326
        {
            get { return _IC9L30326 ?? (_IC9L30326 = DbProxy<IIC9L30326Repository>.Create(new IC9L30326Repository(this))); }
        }

        /// <summary>
        /// 店内エリア一覧取得I/F
        /// </summary>
        public IIC9L30333Repository IC9L30333
        {
            get { return _IC9L30333 ?? (_IC9L30333 = DbProxy<IIC9L30333Repository>.Create(new IC9L30333Repository(this))); }
        }

        /// <summary>
        /// 店内エリア顧客情報取得I/F
        /// </summary>
        public IIC9L30327Repository IC9L30327
        {
            get { return _IC9L30327 ?? (_IC9L30327 = DbProxy<IIC9L30327Repository>.Create(new IC9L30327Repository(this))); }
        }

        /// <summary>
        /// 店内エリア別ウォッチ表示選択状態登録I/F
        /// </summary>
        public IIC9L30328Repository IC9L30328
        {
            get { return _IC9L30328 ?? (_IC9L30328 = DbProxy<IIC9L30328Repository>.Create(new IC9L30328Repository(this))); }
        }

        /// <summary>
        /// 顧客詳細情報取得I/F
        /// </summary>
        public IIC9L30329Repository IC9L30329
        {
            get { return _IC9L30329 ?? (_IC9L30329 = DbProxy<IIC9L30329Repository>.Create(new IC9L30329Repository(this))); }
        }

        /// <summary>
        /// 近辺エリア顧客情報取得I/F
        /// </summary>
        public IIC9L30330Repository IC9L30330
        {
            get { return _IC9L30330 ?? (_IC9L30330 = DbProxy<IIC9L30330Repository>.Create(new IC9L30330Repository(this))); }
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態取得I/F
        /// </summary>
        public IIC9L30331Repository IC9L30331
        {
            get { return _IC9L30331 ?? (_IC9L30331 = DbProxy<IIC9L30331Repository>.Create(new IC9L30331Repository(this))); }
        }

        /// <summary>
        /// 作業通知別ウォッチ表示選択状態登録I/F
        /// </summary>
        public IIC9L30332Repository IC9L30332
        {
            get { return _IC9L30332 ?? (_IC9L30332 = DbProxy<IIC9L30332Repository>.Create(new IC9L30332Repository(this))); }
        }

        /// <summary>
        /// 作業応対連携I/F
        /// </summary>
        public IIC9L30505Repository IC9L30505
        {
            get { return _IC9L30505 ?? (_IC9L30505 = DbProxy<IIC9L30505Repository>.Create(new IC9L30505Repository(this))); }
        }
        
        /// <summary>
        /// 洗車実績登録API
        /// </summary>
        public IIC9L30907Repository IC9L30907
        {
            get { return _IC9L30907 ?? (_IC9L30907 = DbProxy<IIC9L30907Repository>.Create(new IC9L30907Repository(this))); }
        }

        /// <summary>
        /// 洗車情報一覧を取得する
        /// </summary>
        public IIC9L30909Repository IC9L30909
        {
            get { return _IC9L30909 ?? (_IC9L30909 = DbProxy<IIC9L30909Repository>.Create(new IC9L30909Repository(this))); }
        }

        /// <summary>
        /// セルフ洗車／サービス洗車一覧取得
        /// </summary>
        public IIC9L30919Repository IC9L30919
        {
            get { return _IC9L30919 ?? (_IC9L30919 = DbProxy<IIC9L30919Repository>.Create(new IC9L30919Repository(this))); }
        }

        /// <summary>
        /// カルテレスで検知した洗車実績を登録する
        /// </summary>
        public IIC9L30917Repository IC9L30917
        {
            get { return _IC9L30917 ?? (_IC9L30917 = DbProxy<IIC9L30917Repository>.Create(new IC9L30917Repository(this))); }
        }

        /// <summary>
        /// 洗車有無切り替えWebService
        /// </summary>
        public IIC9L30920Repository IC9L30920
        {
            get { return _IC9L30920 ?? (_IC9L30920 = DbProxy<IIC9L30920Repository>.Create(new IC9L30920Repository(this))); }
        }

        #endregion

        #endregion

        #region 共通処理
        /// <summary>
        /// 件数取得
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dto"></param>
        /// <param name="isNeedOpen"></param>
        /// <param name="txn"></param>
        /// <returns></returns>
        public int CountRow<T>(T dto, bool isNeedOpen = false, DbTransaction txn = null) where T : BaseDTO
        {
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dto.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null &&
                            p.GetValue(dto) != null);

            // プロパティからカラム名と値を取得する共通処理
            var selector = new Func<PropertyInfo, dynamic>(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });

            var columns = props.Select(selector);

            // 主キーカラムを取得
            var primaryKeys = props
                .Where(p => p.IsPrimaryKey())
                .Select(selector);

            var sb = new StringBuilder();
            sb.AppendFormat("SELECT COUNT(*)");
            sb.AppendFormat(" FROM {0}", dto.TableName);
            sb.AppendFormat(" WHERE {0}",
                String.Join(" AND ",
                    primaryKeys.Select(c => c.Name + " = :" + c.Name)));

            var cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            foreach (var c in primaryKeys)
            {
                var param = cmd.CreateParameter();
                param.ParameterName = ":" + c.Name;
                param.SourceColumn = c.Name;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = c.Value;
                cmd.Parameters.Add(param);
            }

            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            var count = Decimal.ToInt32((decimal)cmd.ExecuteScalar());

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

        /// <summary>
        /// DTOからカラム名を抽出
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private IEnumerable<string> GetColumnNames<T>() where T : BaseDTO
        {
            var dtoType = typeof(T);
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dtoType.GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // プロパティの対応カラム名を取得
            var insColumns = props
                .Where(p => p.GetCustomAttribute(typeof(SequenceAttribute), true) == null)
                .Select(p =>
                {
                    var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                    return attr.ColumnName;
                });
            return insColumns;
        }

        /// <summary>
        /// DTOからカラム名と値を抽出
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dto"></param>
        /// <returns></returns>
        private IEnumerable<dynamic> GetColumnValues<T>(T dto) where T : BaseDTO
        {
            var dtoType = dto.GetType();

            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dtoType.GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // プロパティの対応カラム名を取得
            var insColumns = props
            .Where(p => p.GetCustomAttribute(typeof(SequenceAttribute), true) == null)
            .Select(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });
            return insColumns;
        }

        /// <summary>
        /// DTOからSEQUENCE対象カラムを抽出
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private IEnumerable<dynamic> GetSequences<T>() where T : BaseDTO
        {
            var dtoType = typeof(T);
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dtoType.GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // SEQUENCEカラムを取得
            var seqColumns = props
            .Where(p => p.GetCustomAttribute(typeof(SequenceAttribute), true) != null)
            .Select(p =>
            {
                var col = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                var seq = p.GetCustomAttribute(typeof(SequenceAttribute), true) as SequenceAttribute;
                return new { Name = col.ColumnName, Value = seq.SequenceName };
            });
            return seqColumns;
        }

        /// <summary>
        /// インサート処理(複数件)
        /// </summary>
        /// <typeparam name="T">DTOクラス</typeparam>
        /// <param name="dtoList">インサートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        public int Insert<T>(IEnumerable<T> dtoList, bool isNeedOpen = false, DbTransaction txn = null) where T : BaseDTO
        {
            if (dtoList.Count() <= 0)
                return -1;

            var columnNames = GetColumnNames<T>();
            var seqColumns = GetSequences<T>();

            var sb = new StringBuilder();
            sb.Append("INSERT INTO ");
            sb.Append(dtoList.First().TableName);
            sb.AppendFormat(" ({0}) ",
                String.Join(", ",
                    columnNames.Select(c => c).Concat(seqColumns.Select(c => c.Name))));
            sb.Append(" VALUES ");

            sb.Append(string.Join(",",
                dtoList
                .Select((d, i) => new { DTO = d, Index = i })
                .Select(set => sb.AppendFormat("({0})",
                        columnNames
                        .Select(c => ":" + c + set.Index)
                        .Concat(seqColumns.Select(s => s.Value + ".NEXTVAL"))))));

            var cmd = this.Connection.CreateCommand();

            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            foreach (var dto in dtoList.Select((d, i) => new { DTO = d, Index = i }))
            {
                var values = GetColumnValues<T>(dto.DTO);
                foreach (var c in values.Select((v, i) => new { Name = v.Name, Value = v.Value, Index = i }))
                {
                    var param = cmd.CreateParameter();
                    param.ParameterName = ":" + c.Name + c.Index;
                    param.SourceColumn = c.Name;
                    param.SourceVersion = DataRowVersion.Current;
                    param.Direction = ParameterDirection.Input;
                    param.Value = c.Value;
                    cmd.Parameters.Add(param);
                }
            }

            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            var count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

        /// <summary>
        /// インサート処理
        /// </summary>
        /// <typeparam name="T">DTOクラス</typeparam>
        /// <param name="dto">インサートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        public int Insert<T>(T dto, bool isNeedOpen = false, DbTransaction txn = null) where T : BaseDTO
        {
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dto.GetType().GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null);
            // プロパティの対応カラム名を取得
            var insColumns = props
            .Where(p => p.GetCustomAttribute(typeof(SequenceAttribute), true) == null)
            .Select(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });
            // SEQUENCEカラムを取得
            var seqColumns = GetSequences<T>();

            var sb = new StringBuilder();
            sb.Append("INSERT INTO ");
            sb.Append(dto.TableName);
            sb.AppendFormat(" ({0}) ",
                String.Join(", ",
                    insColumns.Select(c => c.Name).Concat(seqColumns.Select(c => c.Name))));
            sb.Append(" VALUES ");
            sb.AppendFormat("({0})",
                String.Join(", ",
                    insColumns.Select(c => ":" + c.Name).Concat(seqColumns.Select(s => s.Value + ".NEXTVAL"))));

            var cmd = this.Connection.CreateCommand();

            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            foreach (var c in insColumns)
            {
                var param = cmd.CreateParameter();
                param.ParameterName = ":" + c.Name;
                param.SourceColumn = c.Name;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = c.Value == null ? DBNull.Value : c.Value;
                cmd.Parameters.Add(param);
            }

            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            var count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }

        /// <summary>
        /// アップデート処理
        /// </summary>
        /// <typeparam name="T">DTOクラス</typeparam>
        /// <param name="dto">アップデートデータ</param>
        /// <param name="isNeedOpen">DB接続のOpen実行フラグ</param>
        /// <param name="txn">トランザクション</param>
        /// <returns>更新件数</returns>
        public int Update<T>(T dto, bool isNeedOpen = false, DbTransaction txn = null) where T : BaseDTO
        {
            // DBカラムに対応するプロパティを取得
            IEnumerable<PropertyInfo> props = dto.GetType()
                .GetProperties(BindingFlags.GetProperty | BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy)
                .Where(p => p.GetCustomAttribute(typeof(ColumnAttribute), true) != null &&
                            p.GetValue(dto) != null);

            // プロパティからカラム名と値を取得する共通処理
            var selector = new Func<PropertyInfo, dynamic>(p =>
            {
                var attr = p.GetCustomAttribute(typeof(ColumnAttribute), true) as ColumnAttribute;
                return new { Name = attr.ColumnName, Value = p.GetValue(dto) };
            });

            // 更新対象カラム名を取得
            var updateColumns = props
                .Where(p => !p.IsPrimaryKey())
                .Select(selector)
                .Where(d => d.Name != BaseDTO.CD_SKSIKINO &&
                            d.Name != BaseDTO.CD_SKSISYA &&
                            d.Name != BaseDTO.DT_SAKUSEI); // 作成者・作成機能・作成日時は更新しない
            // 主キーカラムを取得
            var primaryKeys = props
                .Where(p => p.IsPrimaryKey())
                .Select(selector);

            // UPDATE文を生成
            var sb = new StringBuilder();
            sb.AppendFormat("UPDATE {0} SET", dto.TableName);
            sb.AppendFormat(" {0} ",
                String.Join(", ",
                    updateColumns.Select(c => string.Format("{0} = :{0}", c.Name))));
            sb.AppendFormat("WHERE {0}",
                String.Join(" AND ",
                    primaryKeys.Select(k => string.Format("{0} = :{0}", k.Name))));

            var cmd = this.Connection.CreateCommand();
            cmd.CommandText = sb.ToString();
            if (txn != null)
                cmd.Transaction = txn;

            // パラメータ情報を生成
            var parameters = updateColumns.Concat(primaryKeys);
            foreach (var t in parameters)
            {
                var param = cmd.CreateParameter();
                param.ParameterName = string.Format(":{0}", t.Name);
                param.SourceColumn = t.Name;
                param.SourceVersion = DataRowVersion.Current;
                param.Direction = ParameterDirection.Input;
                param.Value = t.Value;
                cmd.Parameters.Add(param);
            }

            // コマンド実行
            if (isNeedOpen && this.Connection.State != ConnectionState.Open)
                this.Connection.Open();

            int count = cmd.ExecuteNonQuery();

            if (isNeedOpen)
                this.Connection.Close();

            return count;
        }
        #endregion
    }
}
