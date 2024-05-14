using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Lexus.Omotenashi.Common.DbUtil.LogMonitoring
{

    /// <summary>
    /// ログの種類
    /// </summary>
    public enum LogKind
    {
        DatabaseLog,
    }

    /// <summary>
    /// ログレベル定義
    /// </summary>
    public enum LogLevel
    {
        Trace = 0,
        Debug = 1,
        Information = 2,
        Warning = 3,
        Error = 4,
        Fatal = 5
    }

    /// <summary>
    /// ログの種類に紐づくデータを保持
    /// </summary>
    /// <remarks>Immutableオブジェクトです</remarks>
    public class LogKindInfo
    {
        public LogKind Kind;
        public String KindName;
        public readonly String TableCreationSqlFormat;
        public readonly String IndexCreationSqlFormat;
        public readonly String SqlPrefixFormat;
        public readonly String ValuesSqlFormat;


        public LogKindInfo(
            LogKind kind,
            String tableCreationSqlFormat,
            String indexCreationSqlFormat,
            String sqlPrefixFormat,
            String valuesSqlFormat)
        {
            this.Kind = kind;
            this.KindName = kind.ToString();
            this.TableCreationSqlFormat = tableCreationSqlFormat;
            this.IndexCreationSqlFormat = indexCreationSqlFormat;
            this.SqlPrefixFormat = sqlPrefixFormat;
            this.ValuesSqlFormat = valuesSqlFormat;

        }
    }

    /// <summary>
    /// ログ出力データインターフェイス
    /// </summary>
    public interface IInputLog
    {
        /// <summary><see cref="Framework.LogKindInfo"/>を取得</summary>
        LogKindInfo LogKindInfo { get; }

        /// <summary>ログの出力日時</summary>
        DateTime OutputDateTime { get; }

        String TableName { get; }


        /// <summary>
        /// INSERT INTO ～ VALUES および パラメータの追加
        /// </summary>
        /// <param name="placeholderIndex">SQLのバインド変数のインデックス</param>
        /// <param name="sqlDestination">SQL文字列の出力先</param>
        /// <param name="command">バインドパラメータの出力先</param>
        void AppendInsertSqlAndParam(
            int placeholderIndex,
            StringBuilder sqlDestination,
            DbCommand command);


        /// <summary>
        /// CSV形式のログデータを整形
        /// </summary>
        /// <returns>CSV形式のログデータ</returns>
        String ToCsvRecord();
    }


    public abstract class AbstractInputLog : IInputLog
    {
        public abstract LogKindInfo LogKindInfo { get; }

        public DateTime OutputDateTime { get; }

        public string TableName { get { return GetTableName(); } }

        public abstract void AppendInsertSqlAndParam(int placeholderIndex, StringBuilder sqlDestination, DbCommand command);

        public abstract string ToCsvRecord();

        public AbstractInputLog(DateTime outputDateTime)
        {
            OutputDateTime = outputDateTime;
        }


        /// <summary>
        /// テーブル名取得
        /// </summary>
        /// <param name="logKindName">ログ種の名前</param>
        /// <param name="dateTime"></param>
        /// <returns>Prefixを除いたテーブル名</returns>
        protected String GetTableName()
        {
            var logKindName = LogKindInfo.KindName;
            var yyyyMMdd = OutputDateTime.ToString("yyyyMMdd", DateTimeFormatInfo.InvariantInfo);

            return "tbs_" + logKindName + "_JP" + yyyyMMdd + "P1";
        }


        /// <summary>
        /// nullをDBNullに変換して返す
        /// </summary>
        /// <param name="value">object</param>
        /// <returns>object</returns>
        protected object ChangeNulltoDBNull(object value)
        {
            if (value == null)
            {
                return DBNull.Value;
            }
            return value;
        }


        /// <summary>
        /// トランザクションIDを新しく生成
        /// </summary>
        /// <returns>トランザクションID</returns>
        protected String CreateTransactionId()
        {
            return ToSafeBase64(Guid.NewGuid().ToByteArray());
        }


        /// <summary>
        /// Base64のセーフエンコード
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        protected String ToSafeBase64(Byte[] bytes)
        {
            Regex UrlSafeBase64ConvertRegex = new Regex(
            "[=+/]", RegexOptions.CultureInvariant | RegexOptions.Compiled);

            var base64 = Convert.ToBase64String(bytes, Base64FormattingOptions.None);
            return UrlSafeBase64ConvertRegex.Replace(base64, match =>
            {
                Char code = match.Value[0];
                return
                    code == '+' ? "-" :
                    code == '/' ? "_" :
                    String.Empty;
            });
        }


        /// <summary>ログ出力用のCSVの行データを生成</summary>
        /// <param name="list">行データリスト</param>
        /// <returns>CSVの行データ</returns>
        protected String CreateCsvRecord(params object[] list)
        {
            return String.Join(",", list.Select(data => EscapeCsv(data)));
        }


        /// <summary>ログ出力用のCSVエスケープ</summary>
        /// <param name="data">CSVの値</param>
        /// <returns>エスケープした値</returns>
        protected String EscapeCsv(object data)
        {
            if (data == null)
            {
                return null;
            }

            var text
                = data is String str ? str
                : data is Int32 integer ? integer.ToString(CultureInfo.InvariantCulture)
                : data is TimeSpan span ? span.TotalMilliseconds.ToString(CultureInfo.InvariantCulture)
                : data is DateTimeOffset offset ? offset.DateTime + "." + offset.Millisecond
                : data is DateTime dateTime ? dateTime.ToString() + "." + dateTime.Millisecond
                : throw new ArgumentException(data.GetType().Name + " isn't supported", nameof(data));

            return text.Any(c => c == ',' || c == '"' || c == '\r' || c == '\n')
                ? "\"" + text.Replace("\"", "\"\"") + "\""
                : text;
        }


        /// <summary>
        /// パラメータ値が指定文字数以上ならTrimする
        /// </summary>
        /// <param name="value">パラメータ値(文字列)</param>
        /// <param name="length">指定文字数</param>
        /// <returns></returns>
        protected String Truncate(String value, Int32 length)
        {
            return value == null || value.Length < length
                ? value
                : value.Substring(0, length);
        }

    }

    /// <summary>
    /// データベース(SQL実行時)ログ出力データ
    /// </summary>
    public class InputDatabaseLog : AbstractInputLog
    {
        /// <summary>SQLパラメータのログ出力上限文字数</summary>
        private static readonly Int32 DEFAULT_PARAMS_LIMIT_SIZE = 1000;
        /// <summary>SQLのログ出力上限文字数</summary>
        private static readonly Int32 DEFAULT_SQL_LIMIT_SIZE = 512;

        public override LogKindInfo LogKindInfo => 
            new LogKindInfo(
                LogKind.DatabaseLog,
                TABLE_CREATION_SQL_FORMAT,
                INDEX_CREATION_SQL_FORMAT,
                SQL_PREFIX_FORMAT,
                VALUES_SQL_FORMAT);

        private DateTime StartDateTime { get; set; }
        private DateTime EndDateTime { get; set; }
        private TimeSpan Elapsed { get; set; }
        private String MethodName { get; set; }
        private String SqlId { get; set; }
        private String SqlValue { get; set; }
        private LogLevel MaxLogLevel { get; set; }
        private String UserId { get; set; }
        private String UserIpAddress { get; set; }
        private String CD_KAISYA { get; set; }
        private String CD_SYOZOTEN { get; set; }
        private String CD_DEALER { get; set; }
        private String TransactionId { get; set; }
        private String MachineName { get; set; }
        

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="methodName"></param>
        public InputDatabaseLog(
            DateTime startDateTime,
            DateTime endDateTime,
            TimeSpan elapsed,
            String methodName,
            String sqlId,
            String sqlValue,
            LogLevel maxLogLevel,
            String userId,
            String userIpAddress,
            String cD_KAISYA,
            String cD_SYOZOTEN,
            String cD_DEALER
            ): base(startDateTime)
        {
            StartDateTime = startDateTime;
            EndDateTime = endDateTime;
            Elapsed = elapsed;
            MethodName = methodName;
            SqlId = sqlId;
            SqlValue = sqlValue;
            MaxLogLevel = maxLogLevel;
            UserId = userId;
            UserIpAddress = userIpAddress;
            CD_KAISYA = cD_KAISYA;
            CD_SYOZOTEN = cD_SYOZOTEN;
            CD_DEALER = cD_DEALER;

            TransactionId = CreateTransactionId();
            MachineName = Environment.MachineName;
        }


        private const String TABLE_CREATION_SQL_FORMAT = @"
CREATE TABLE {0} 
(
    DatabaseLogId NUMBER(19),
    StartDateTime DATE,
    EndDateTime DATE,
    Elapsed NUMBER(10,0),
    TransactionId NVARCHAR2(28),
    MethodName NVARCHAR2(100),
    SqlId NVARCHAR2(100),
    SqlValue NVARCHAR2(2000),
    MaxLogLevel NUMBER(3, 0),
    UserId NVARCHAR2(100),
    UserIpAddress NVARCHAR2(80),
    MachineName NVARCHAR2(100),
    CD_KAISYA CHAR(2),
    CD_SYOZOTEN CHAR(3),
    CD_DEALER CHAR(5),
    CONSTRAINT {0}_PK PRIMARY KEY (DatabaseLogId)
) TABLESPACE USERS
";


        private const String INDEX_CREATION_SQL_FORMAT = @"
CREATE INDEX {0}IX1 ON {0} (TransactionId,StartDateTime,EndDateTime,Elapsed,MethodName,SqlId);
CREATE INDEX {0}IX2 ON {0} (SqlId,StartDateTime,EndDateTime,Elapsed,TransactionId,MethodName,SqlValue,MachineName);
CREATE INDEX {0}IX3 ON {0} (MachineName,Elapsed,MethodName,SqlId)";

        private const String SQL_PREFIX_FORMAT = @"
INTO {0}( 
  DatabaseLogId
  , StartDateTime
  , EndDateTime
  , Elapsed
  , TransactionId
  , MethodName
  , SqlId
  , SqlValue
  , MaxLogLevel
  , UserId
  , UserIpAddress
  , MachineName
  , CD_KAISYA
  , CD_SYOZOTEN
  , CD_DEALER
) 
VALUES 
";
        
        private const String VALUES_SQL_FORMAT = @"
(
get_seq_DatabaseLog,
:StartDateTime{0},
:EndDateTime{0},
:Elapsed{0},
:TransactionId{0},
:MethodName{0},
:SqlId{0},
:SqlValue{0},
:MaxLogLevel{0},
:UserId{0},
:UserIpAddress{0},
:MachineName{0},
:CD_KAISYA{0},
:CD_SYOZOTEN{0},
:CD_DEALER{0})
";


        /// <summary>
        /// INSERT INTO ～ VALUES および パラメータの追加
        /// </summary>
        /// <param name="placeholderIndex">SQLのバインド変数のインデックス</param>
        /// <param name="sqlDestination">SQL文字列の出力先</param>
        /// <param name="command">バインドパラメータの出力先</param>
        public override void AppendInsertSqlAndParam(
            int placeholderIndex,
            StringBuilder sqlDestination,
            DbCommand command)
        {
            // INSERT INTO ～ VALUESまで
            sqlDestination.AppendFormat(CultureInfo.InvariantCulture, LogKindInfo.SqlPrefixFormat, TableName);

            // VALUES以降
            sqlDestination.AppendFormat(CultureInfo.InvariantCulture, LogKindInfo.ValuesSqlFormat, placeholderIndex);

            // パラメータ
            command.Add(":StartDateTime" + placeholderIndex, StartDateTime);
            command.Add(":EndDateTime" + placeholderIndex, EndDateTime);
            command.Add(":Elapsed" + placeholderIndex, (Int32)Elapsed.TotalMilliseconds);
            command.Add(":TransactionId" + placeholderIndex, ChangeNulltoDBNull(TransactionId));
            command.Add(":MethodName" + placeholderIndex, ChangeNulltoDBNull(Truncate(MethodName, 100)));
            command.Add(":SqlId" + placeholderIndex, ChangeNulltoDBNull(SqlId));
            command.Add(":SqlValue" + placeholderIndex, ChangeNulltoDBNull(Truncate(SqlValue, 2000)));
            command.Add(":MaxLogLevel" + placeholderIndex, (Int32)MaxLogLevel);
            command.Add(":UserId" + placeholderIndex, ChangeNulltoDBNull(UserId));
            command.Add(":UserIpAddress" + placeholderIndex, ChangeNulltoDBNull(UserIpAddress));
            command.Add(":MachineName" + placeholderIndex, ChangeNulltoDBNull(MachineName));
            command.Add(":CD_KAISYA" + placeholderIndex, ChangeNulltoDBNull(CD_KAISYA));
            command.Add(":CD_SYOZOTEN" + placeholderIndex, ChangeNulltoDBNull(CD_SYOZOTEN));
            command.Add(":CD_DEALER" + placeholderIndex, ChangeNulltoDBNull(CD_DEALER));
        }


        /// <summary>
        /// CSV形式のログデータを整形
        /// </summary>
        /// <returns>CSV形式のログデータ</returns>
        public override String ToCsvRecord()
        {
            var methodName = Truncate(MethodName, 100);
            return CreateCsvRecord(StartDateTime, EndDateTime, Elapsed,
                TransactionId, methodName, SqlId, SqlValue,
                (Int32)MaxLogLevel, UserId, UserIpAddress, MachineName,
                CD_KAISYA, CD_SYOZOTEN, CD_DEALER);
        }


        /// <summary>
        /// データベースログ用SqlValue(SQL文とパラメータの文字列)を生成
        /// </summary>
        /// <param name="sql">SQL文字列</param>
        /// <param name="parameters">Sqlパラメータリスト</param>
        /// <returns>SQL文とパラメータの文字列</returns>
        public static String CreateSqlDescription(String sql, DbParameterCollection parameters)
        {
            // パラメータ名:パラメータ値 に整形
            var paramsDescription = String.Empty;
            if (parameters != null)
            {
                for( var i = 0; i < parameters.Count; i++)
                {
                    if(i != 0)
                    {
                        paramsDescription += ",";
                    }
                    paramsDescription += parameters[i].ParameterName + ":" + ToLogTextNoThrow(parameters[i].Value);
                }
            }

            // ログ出力上限文字数
            if(int.TryParse(ConfigurationManager.AppSettings["LogMonitoring.SQLParameterLimitSize"] ?? "", out int paramsLimitSize) == false)
            {
                paramsLimitSize = DEFAULT_PARAMS_LIMIT_SIZE;
            }

            if (int.TryParse(ConfigurationManager.AppSettings["LogMonitoring.SQLLimitSize"] ?? "", out int sqlLimitSize) == false)
            {
                sqlLimitSize = DEFAULT_SQL_LIMIT_SIZE;
            }

            // ログ出力上限文字数を超えた分は ... に置き換える
            var paramsTruncated = false;
            if (paramsDescription.Length > paramsLimitSize)
            {
                paramsTruncated = true;
                paramsDescription = paramsDescription.Substring(0, paramsLimitSize) + "...";
            }
            var sqlTruncated = false;
            if (sql.Length > sqlLimitSize)
            {
                sqlTruncated = true;
                sql = sql.Substring(0, sqlLimitSize) + "...";
            }

            // ... に置き換えがあった場合は プレフィックスを生成
            var prefixMessage = String.Empty;
            if (sqlTruncated || paramsTruncated)
            {
                prefixMessage = "[" +
                    (sqlTruncated ? "SQL " : String.Empty) +
                    (sqlTruncated && paramsTruncated ? "And " : String.Empty) +
                    (paramsTruncated ? "SQLParams " : String.Empty) + "truncated]";
            }

            return prefixMessage + "{" + paramsDescription + "}\r\n" + sql;
        }


        /// <summary>
        /// データベースログ用SqlValueのパラメータの値部分を文字列に変換
        /// </summary>
        /// <param name="source">パラメータの値</param>
        /// <returns></returns>
        internal static String ToLogTextNoThrow(Object source)
        {
            String ret;
            try
            {
                ret = source == null
                    ? "(null)"
                    : String.Format(CultureInfo.InvariantCulture, "{0}", source);
            }
            catch (Exception ex)
            {
                try
                {
                    ret = ex.ToString();
                }
                catch (Exception)
                {
                    ret = "(error)";
                }
            }
            return ret;
        }
    }


}
