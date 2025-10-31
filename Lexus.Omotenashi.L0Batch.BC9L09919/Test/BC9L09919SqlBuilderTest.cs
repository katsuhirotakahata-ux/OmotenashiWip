using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lexus.Omotenashi.L0Batch.BC9L09919.Biz.Helper;

namespace Lexus.Omotenashi.L0Batch.BC9L09919.Test
{
	[TestClass]
	public class BC9L09919SqlBuilderTest
	{
		[TestInitialize]
		public void Setup()
		{
			// テスト用の主キー設定を追加
			ConfigurationManager.AppSettings["TBV0200M.PK"] = "CD_KAISYA,CD_HANBAITEN";
		}

		[TestMethod]
		public void BuildAll_Insert操作_正常なSQL生成()
		{
			// Arrange
			var jsonData = new List<JsonElement>
			{
				JsonSerializer.Deserialize<JsonElement>(@"{""objectname"":""PRI703J.AI21.TBV0200M"",""optype"":""I"",""timestamp"":""2025-01-24 00:32:58.000113000"",""currenttimestamp"":""2025-01-24 00:33:04.733000000"",""position"":""00000001070204622599"",""CD_KAISYA"":""02"",""CD_HANBAITN"":""53101"",""MJ_TENPOKET"":""2"",""KJ_KAISYATN"":""Ｉ７０３　２"",""KJ_KAISYA"":""ネッツトヨタ水戸ＩＴ７０３株式会社　　　"",""KB_DUOUMU"":"" "",""MJ_2JIKADO"":""1"",""CD_C90KAISY"":""01"",""KB_LEXTNUMU"":""1"",""NO_MYNO"":""HOUJINNO01002"",""MJ_IVTOROKU"":""T5310112345678"",""DD_SAISINUP"":""2025-01-23 00:00:00.000000000""}")
			};
			var tmJikko = new DateTime(2024, 1, 15, 12, 0, 0);
			var tmTorikomi = new DateTime(2024, 1, 15, 11, 0, 0);

			// Act
			var results = BC9L09919SqlBuilder.BuildAll(jsonData, "TBV0200M", tmJikko, tmTorikomi, "99999");

			// Log
			Console.WriteLine("[INSERT操作] " + results[0].Sql);
		}

		[TestMethod]
		public void BuildAll_Update操作_正常なSQL生成()
		{
			// Arrange
			var jsonData = new List<JsonElement>
			{
				JsonSerializer.Deserialize<JsonElement>(@"{""objectname"":""PRI703J.AI21.TBV0200M"",""optype"":""U"",""timestamp"":""2025-01-24 00:32:58.000113000"",""currenttimestamp"":""2025-01-24 00:33:04.733000000"",""position"":""00000001070204622599"",""CD_KAISYA"":""02"",""CD_HANBAITN"":""53101"",""MJ_TENPOKET"":""2"",""KJ_KAISYATN"":""Ｉ７０３　２"",""KJ_KAISYA"":""ネッツトヨタ水戸ＩＴ７０３株式会社　　　"",""KB_DUOUMU"":"" "",""MJ_2JIKADO"":""1"",""CD_C90KAISY"":""01"",""KB_LEXTNUMU"":""1"",""NO_MYNO"":""HOUJINNO01002"",""MJ_IVTOROKU"":""T5310112345678"",""DD_SAISINUP"":""2025-01-23 00:00:00.000000000""}")
			};
			var tmJikko = new DateTime(2024, 1, 15, 12, 0, 0);
			var tmTorikomi = new DateTime(2024, 1, 15, 11, 0, 0);

			// Act
			var results = BC9L09919SqlBuilder.BuildAll(jsonData, "TBV0200M", tmJikko, tmTorikomi, "99999");

			// Log
			Console.WriteLine("[UPDATE操作] " + results[0].Sql);
		}

		[TestMethod]
		public void BuildAll_Delete操作_正常なSQL生成()
		{
			// Arrange
			var jsonData = new List<JsonElement>
			{
				JsonSerializer.Deserialize<JsonElement>(@"{""objectname"":""PRI703J.AI21.TBV0200M"",""optype"":""D"",""timestamp"":""2025-01-24 00:32:58.000113000"",""currenttimestamp"":""2025-01-24 00:33:04.733000000"",""position"":""00000001070204622599"",""CD_KAISYA"":""02"",""CD_HANBAITN"":""53101"",""MJ_TENPOKET"":""2"",""KJ_KAISYATN"":""Ｉ７０３　２"",""KJ_KAISYA"":""ネッツトヨタ水戸ＩＴ７０３株式会社　　　"",""KB_DUOUMU"":"" "",""MJ_2JIKADO"":""1"",""CD_C90KAISY"":""01"",""KB_LEXTNUMU"":""1"",""NO_MYNO"":""HOUJINNO01002"",""MJ_IVTOROKU"":""T5310112345678"",""DD_SAISINUP"":""2025-01-23 00:00:00.000000000""}")
				};
			var tmJikko = new DateTime(2024, 1, 15, 12, 0, 0);
			var tmTorikomi = new DateTime(2024, 1, 15, 11, 0, 0);

			// Act
			var results = BC9L09919SqlBuilder.BuildAll(jsonData, "TBV0200M", tmJikko, tmTorikomi, "99999");

			// Log
			Console.WriteLine("[DELETE操作] " + results[0].Sql);
		}

		[TestMethod]
		public void No6_BuildAll_GenSQL()
		{
			// Arrange
			var jsonData = new List<JsonElement>
			{
				JsonSerializer.Deserialize<JsonElement>(@"{""objectname"":""PRI703J.AI21.TBV0200M"",""optype"":""I"",""timestamp"":""2025-01-24 00:32:58.000113000"",""currenttimestamp"":""2025-01-24 00:33:04.733000000"",""position"":""00000001070204622599"",""CD_KAISYA"":""02"",""CD_HANBAITN"":""53101"",""MJ_TENPOKET"":""2"",""KJ_KAISYATN"":""Ｉ７０３　２"",""KJ_KAISYA"":""ネッツトヨタ水戸ＩＴ７０３株式会社　　　"",""KB_DUOUMU"":"" "",""MJ_2JIKADO"":""1"",""CD_C90KAISY"":""01"",""KB_LEXTNUMU"":""1"",""NO_MYNO"":""HOUJINNO01002"",""MJ_IVTOROKU"":""T5310112345678"",""DD_SAISINUP"":""2025-01-23 00:00:00.000000000""}"),
				JsonSerializer.Deserialize<JsonElement>(@"{""objectname"":""PRI703J.AI21.TBV0200M"",""optype"":""U"",""timestamp"":""2025-01-24 00:32:58.000113000"",""currenttimestamp"":""2025-01-24 00:33:04.733000000"",""position"":""00000001070204622599"",""CD_KAISYA"":""02"",""CD_HANBAITN"":""53101"",""MJ_TENPOKET"":""2"",""KJ_KAISYATN"":""Ｉ７０３　２"",""KJ_KAISYA"":""ネッツトヨタ水戸ＩＴ７０３株式会社　　　"",""KB_DUOUMU"":"" "",""MJ_2JIKADO"":""1"",""CD_C90KAISY"":""01"",""KB_LEXTNUMU"":""1"",""NO_MYNO"":""HOUJINNO01002"",""MJ_IVTOROKU"":""T5310112345678"",""DD_SAISINUP"":""2025-01-23 00:00:00.000000000""}"),
				JsonSerializer.Deserialize<JsonElement>(@"{""objectname"":""PRI703J.AI21.TBV0200M"",""optype"":""D"",""timestamp"":""2025-01-24 00:32:58.000113000"",""currenttimestamp"":""2025-01-24 00:33:04.733000000"",""position"":""00000001070204622599"",""CD_KAISYA"":""02"",""CD_HANBAITN"":""53101"",""MJ_TENPOKET"":""2"",""KJ_KAISYATN"":""Ｉ７０３　２"",""KJ_KAISYA"":""ネッツトヨタ水戸ＩＴ７０３株式会社　　　"",""KB_DUOUMU"":"" "",""MJ_2JIKADO"":""1"",""CD_C90KAISY"":""01"",""KB_LEXTNUMU"":""1"",""NO_MYNO"":""HOUJINNO01002"",""MJ_IVTOROKU"":""T5310112345678"",""DD_SAISINUP"":""2025-01-23 00:00:00.000000000""}")
			};
			var tmJikko = new DateTime(2024, 1, 15, 12, 0, 0);
			var tmTorikomi = new DateTime(2024, 1, 15, 11, 0, 0);

			// Act
			var results = BC9L09919SqlBuilder.BuildAll(jsonData, "TBV0200M", tmJikko, tmTorikomi, "99999");

			// Log
			for (int i = 0; i < results.Count; i++)
			{
				Console.WriteLine($"[複数操作{i + 1}] " + results[i].Sql);
			}
		}
	}
}