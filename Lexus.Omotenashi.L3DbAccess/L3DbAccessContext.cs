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
using Lexus.Omotenashi.L3DbAccess.Common.Attribute;

namespace Lexus.Omotenashi.L3DbAccess
{
    public partial class L3DbAccessContext : BaseDbAccessContext
    {
        #region 変数定義

        #region Views
        private ISC9L30332Repository _SC9L30332 = null;                       // 統合管理画面
        private ISC9L30337Repository _SC9L30337 = null;                       // お客様チップ
        #endregion

        #region Batch
        #endregion

        #region Aplication
        #endregion

        #region WebService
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
        /// 統合管理画面
        /// </summary>
        public ISC9L30332Repository SC9L30332
        {
            get { return _SC9L30332 ?? (_SC9L30332 = DbProxy<ISC9L30332Repository>.Create(new SC9L30332Repository(this))); }
        }

        /// <summary>
        /// お客様チップ
        /// </summary>
        public ISC9L30337Repository SC9L30337
        {
            get { return _SC9L30337 ?? (_SC9L30337 = DbProxy<ISC9L30337Repository>.Create(new SC9L30337Repository(this))); }
        }
        #endregion

        #region Batch
        #endregion

        #region Aplication
        #endregion

        #region WebService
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
