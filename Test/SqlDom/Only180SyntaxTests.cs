using Microsoft.SqlServer.TransactSql.ScriptDom;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SqlStudio.Tests.AssemblyTools.TestCategory;
using System;
using System.Collections.Generic;
using System.IO;

namespace SqlStudio.Tests.UTSqlScriptDom
{
    public partial class SqlDomTests
    {
        // Note: These filenames are case sensitive, make sure they match the checked-in file exactly
        private static readonly ParserTest[] Only180TestInfos =
        {
            new ParserTest180("DropUnusedIndexTests180.sql", nErrors80: 8, nErrors90: 8, nErrors100: 8, nErrors110: 8, nErrors120: 8, nErrors130: 8, nErrors140: 8, nErrors150: 8, nErrors160: 8, nErrors170: 8),
            new ParserTest180("AdvancedIndexRecommendationsTests180.sql", nErrors80: 4, nErrors90: 4, nErrors100: 4, nErrors110: 4, nErrors120: 4, nErrors130: 4, nErrors140: 4, nErrors150: 4, nErrors160: 4, nErrors170: 4),
            new ParserTest180("AutomaticIndexCompactionTests180.sql", nErrors80: 2, nErrors90: 2, nErrors100: 2, nErrors110: 2, nErrors120: 2, nErrors130: 2, nErrors140: 2, nErrors150: 2, nErrors160: 2, nErrors170: 2),
            new ParserTest180("JsonIndexTests180.sql", nErrors80: 4, nErrors90: 4, nErrors100: 4, nErrors110: 4, nErrors120: 4, nErrors130: 4, nErrors140: 4, nErrors150: 4, nErrors160: 4, nErrors170: 4),
            new ParserTest170("JsonIndexLowPriorityLockWaitTests170.sql"),
            new ParserTest180("TrimFromReturnTests160.sql"),
            new ParserTest180("WindowClauseQuotedNameTests160.sql"),
            new ParserTest180("CreateSemanticIndexTests180.sql"),
            new ParserTest180("AlterDatabaseScopedConfigTxnPriorityTests180.sql", nErrors80: 7, nErrors90: 7, nErrors100: 7, nErrors110: 7, nErrors120: 7, nErrors130: 1, nErrors140: 1, nErrors150: 1, nErrors160: 1, nErrors170: 1),
            new ParserTest180("PersistSamplePercentStatisticsTests130.sql"),
            new ParserTest180("CreateDatabaseCollateBeforeEditionTests120.sql", nErrors120: 0, nErrors130: 0, nErrors140: 0, nErrors150: 0, nErrors160: 0, nErrors170: 0),
            new ParserTest180("AlterAvailabilityGroupBackupPriorityTests.sql"),
            new ParserTest180("AlterAvailabilityGroupCreateAnyDatabaseTests130.sql"),
        };

        private static readonly ParserTest[] SqlAzure180_TestInfos =
        {
            // Add parser tests that have Azure-specific syntax constructs
            // (those that have versioning visitor implemented)
            //
        };

        [DataTestMethod]
        [DataRow("ON", AutomaticTuningOptionState.On, "ON", AutomaticTuningOptionState.On)]
        [DataRow("ON", AutomaticTuningOptionState.On, "OFF", AutomaticTuningOptionState.Off)]
        [DataRow("ON", AutomaticTuningOptionState.On, "DEFAULT", AutomaticTuningOptionState.Default)]
        [DataRow("OFF", AutomaticTuningOptionState.Off, "ON", AutomaticTuningOptionState.On)]
        [DataRow("OFF", AutomaticTuningOptionState.Off, "OFF", AutomaticTuningOptionState.Off)]
        [DataRow("OFF", AutomaticTuningOptionState.Off, "DEFAULT", AutomaticTuningOptionState.Default)]
        [DataRow("DEFAULT", AutomaticTuningOptionState.Default, "ON", AutomaticTuningOptionState.On)]
        [DataRow("DEFAULT", AutomaticTuningOptionState.Default, "OFF", AutomaticTuningOptionState.Off)]
        [DataRow("DEFAULT", AutomaticTuningOptionState.Default, "DEFAULT", AutomaticTuningOptionState.Default)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void DropUnusedIndexAstAndTokenRanges(string parentValue, AutomaticTuningOptionState expectedParentState,
            string value, AutomaticTuningOptionState expectedState)
        {
            string childText = $"DROP_UNUSED_INDEX = {value}";
            string parentText = $"DROP_INDEX={parentValue}({childText})";
            string sql = $"ALTER DATABASE Current SET AUTOMATIC_TUNING ({parentText})";
            var parser = new TSql180Parser(true);
            using (var reader = new StringReader(sql))
            {
                var script = (TSqlScript)parser.Parse(reader, out var errors);
                Assert.AreEqual(0, errors.Count);
                var statement = (AlterDatabaseSetStatement)script.Batches[0].Statements[0];
                var tuning = (AutomaticTuningDatabaseOption)statement.Options[0];
                var dropIndex = (AutomaticTuningDropIndexOption)tuning.Options[0];
                AutomaticTuningDropUnusedIndexOption child = dropIndex.DropUnusedIndexOption;

                Assert.IsTrue(statement.UseCurrent);
                Assert.AreEqual(AutomaticTuningOptionKind.Drop_Index, dropIndex.OptionKind);
                Assert.AreEqual(expectedParentState, dropIndex.Value);
                Assert.IsNotNull(child);
                Assert.AreEqual(AutomaticTuningOptionKind.Drop_Unused_Index, child.OptionKind);
                Assert.AreEqual(expectedState, child.Value);
                Assert.AreEqual(childText, sql.Substring(child.StartOffset, child.FragmentLength));
                Assert.AreEqual(parentText, sql.Substring(dropIndex.StartOffset, dropIndex.FragmentLength));
                Assert.AreEqual(sql, sql.Substring(statement.StartOffset, statement.FragmentLength));
                Assert.AreEqual(1, child.StartLine);
                Assert.AreEqual(child.StartOffset + 1, child.StartColumn);
                Assert.AreEqual(child.StartOffset, child.ScriptTokenStream[child.FirstTokenIndex].Offset);
                Assert.AreEqual(value, child.ScriptTokenStream[child.LastTokenIndex].Text);
                Assert.AreEqual(")", dropIndex.ScriptTokenStream[dropIndex.LastTokenIndex].Text);

                var generator = new Sql180ScriptGenerator();
                generator.GenerateScript(script, out string generated, out var versioningErrors);
                Assert.AreEqual(0, versioningErrors.Count);
                using (var generatedReader = new StringReader(generated))
                {
                    var reparsed = (TSqlScript)parser.Parse(generatedReader, out errors);
                    Assert.AreEqual(0, errors.Count);
                    var reparsedStatement = (AlterDatabaseSetStatement)reparsed.Batches[0].Statements[0];
                    var reparsedTuning = (AutomaticTuningDatabaseOption)reparsedStatement.Options[0];
                    var reparsedDropIndex = (AutomaticTuningDropIndexOption)reparsedTuning.Options[0];
                    Assert.AreEqual(expectedParentState, reparsedDropIndex.Value);
                    Assert.AreEqual(expectedState, reparsedDropIndex.DropUnusedIndexOption.Value);
                    generator.GenerateScript(reparsed, out string regenerated);
                    Assert.AreEqual(generated, regenerated);
                }
            }
        }

        [DataTestMethod]
        [DataRow("ON", false)]
        [DataRow("OFF", false)]
        [DataRow("DEFAULT", false)]
        [DataRow("ON", true)]
        [DataRow("OFF", true)]
        [DataRow("DEFAULT", true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void DropUnusedIndexOptionalChild(string parentValue, bool hasChild)
        {
            string options = $"DROP_INDEX = {parentValue}" + (hasChild ? " (DROP_UNUSED_INDEX = DEFAULT)" : "");
            string sql = $"ALTER DATABASE db SET AUTOMATIC_TUNING ({options});";
            var parser = new TSql180Parser(true);
            using (var reader = new StringReader(sql))
            {
                var script = (TSqlScript)parser.Parse(reader, out var errors);
                Assert.AreEqual(0, errors.Count);
                var statement = (AlterDatabaseSetStatement)script.Batches[0].Statements[0];
                var tuning = (AutomaticTuningDatabaseOption)statement.Options[0];
                var dropIndex = (AutomaticTuningDropIndexOption)tuning.Options[0];
                if (hasChild)
                {
                    Assert.IsNotNull(dropIndex.DropUnusedIndexOption);
                    Assert.AreEqual(AutomaticTuningOptionState.Default, dropIndex.DropUnusedIndexOption.Value);
                }
                else
                {
                    Assert.IsNull(dropIndex.DropUnusedIndexOption);
                }

                new Sql180ScriptGenerator().GenerateScript(script, out string generated);
                Assert.AreEqual($"ALTER DATABASE db{Environment.NewLine}    SET AUTOMATIC_TUNING ({options});", generated.Trim());
            }
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void DropUnusedIndexVersionGates()
        {
            string sql = ParserTestUtils.GetStringFromResource(GlobalConstants.TestScriptsNameSpace + ".DropUnusedIndexTests180.sql");
            foreach (SqlVersion version in Enum.GetValues(typeof(SqlVersion)))
            {
                if (version == SqlVersion.Sql180)
                    continue;

                TSqlParser parser = TSqlParser.CreateParser(version, true);
                using (var reader = new StringReader(sql))
                {
                    parser.Parse(reader, out var errors);
                    Assert.AreEqual(8, errors.Count, version.ToString());
                }

                var child = new AutomaticTuningDropUnusedIndexOption
                {
                    OptionKind = AutomaticTuningOptionKind.Drop_Unused_Index,
                    Value = AutomaticTuningOptionState.On
                };
                var dropIndex = new AutomaticTuningDropIndexOption
                {
                    OptionKind = AutomaticTuningOptionKind.Drop_Index,
                    Value = AutomaticTuningOptionState.On,
                    DropUnusedIndexOption = child
                };
                ParserTestUtils.CreateScriptGen(version).GenerateScript(dropIndex, out string generated, out var versioningErrors);
                Assert.AreEqual(1, versioningErrors.Count, version.ToString());
                Assert.AreEqual(46117, versioningErrors[0].Number);
            }
        }

        /// <summary>
        /// This test runs only the graph syntax tests.
        /// </summary>
        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void GraphTSql180SyntaxParserTest()
        {
            TSql180Parser parser = new TSql180Parser(true);
            SqlScriptGenerator scriptGen = ParserTestUtils.CreateScriptGen(SqlVersion.Sql180);
            foreach (ParserTest ti in GraphTestsOnly)
            {
                ParserTest.ParseAndVerify(parser, scriptGen, ti._scriptFilename, ti._result180);
            }

            // Parsing both for Azure and standalone flavors - explicitly set
            // enum value to 'All'
            //
            parser = new TSql180Parser(true, SqlEngineType.All);
            scriptGen = ParserTestUtils.CreateScriptGen(SqlVersion.Sql180);
            scriptGen.Options.SqlEngineType = SqlEngineType.All;
            foreach (ParserTest ti in GraphTestsOnly)
            {
                ParserTest.ParseAndVerify(parser, scriptGen, ti._scriptFilename, ti._result180);
            }

            // Explicitly ask for 'standalone' and parse
            //
            parser = new TSql180Parser(true, SqlEngineType.Standalone);
            scriptGen = ParserTestUtils.CreateScriptGen(SqlVersion.Sql180);
            scriptGen.Options.SqlEngineType = SqlEngineType.Standalone;
            foreach (ParserTest ti in GraphTestsOnly)
            {
                ParserTest.ParseAndVerify(parser, scriptGen, ti._scriptFilename, ti._result180);
            }
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TSql180SyntaxTests()
        {
            TSql180Parser parser = new TSql180Parser(true);
            SqlScriptGenerator scriptGen = ParserTestUtils.CreateScriptGen(SqlVersion.Sql180);
            foreach (ParserTest ti in Only180TestInfos)
            {
                ParserTest.ParseAndVerify(parser, scriptGen, ti._scriptFilename, ti._result180);
            }
        }

        /// <summary>
        /// This test runs SQL Azure syntax tests - explicit check for Azure
        /// </summary>
        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TSql180AzureOnlySyntaxTests()
        {
            TSql180Parser parser = new TSql180Parser(true, SqlEngineType.SqlAzure);
            SqlScriptGenerator scriptGen = ParserTestUtils.CreateScriptGen(SqlVersion.Sql180);
            scriptGen.Options.SqlEngineType = SqlEngineType.SqlAzure;
            foreach (ParserTest ti in SqlAzure180_TestInfos)
            {
                ParserTest.ParseAndVerify(parser, scriptGen, ti._scriptFilename, ti._result180);
            }
        }
    }
}
