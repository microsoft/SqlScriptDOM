//------------------------------------------------------------------------------
// <copyright file="JoinClauseFormattingTests.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

using Microsoft.SqlServer.TransactSql.ScriptDom;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SqlStudio.Tests.AssemblyTools.TestCategory;
using static SqlStudio.Tests.UTSqlScriptDom.ScriptGeneratorTestHelper;

namespace SqlStudio.Tests.UTSqlScriptDom
{
    // Tests for the NewLineAfterJoinKeyword and NewLineBeforeOnClause script-generation options that
    // control how a QualifiedJoin (INNER/LEFT/RIGHT/FULL OUTER JOIN ... ON ...) is formatted.
    [TestClass]
    public class JoinClauseFormattingTests
    {
        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestFeedbackQueryDefaultLayout()
        {
            const string input =
@"
SELECT TOP (100)
	*
FROM sys.objects AS B
INNER JOIN sys.tables AS T
	          ON B.object_id = T.object_id;";
            const string expected =
@"
SELECT TOP (100) *
FROM   sys.objects AS B
       INNER JOIN
       sys.tables AS T
       ON B.object_id = T.object_id;

";

            AssertGeneratedExact(input, new SqlScriptGeneratorOptions(), expected.TrimStart());
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestIndentJoinClauseDefaultIsTrue()
        {
            Assert.IsTrue(new SqlScriptGeneratorOptions().IndentJoinClause);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommonStyleLeadingCommaSelectWithUnindentedJoins(bool preserveComments)
        {
            const string input =
@"
SELECT o.object_id AS ObjectId, o.name AS ObjectName, t.name AS TableName
FROM sys.objects AS o -- base objects
INNER JOIN sys.tables AS t ON o.object_id = t.object_id AND o.schema_id = t.schema_id
WHERE o.type = 'U' AND o.is_ms_shipped = 0
ORDER BY o.name;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeSelectElementsList = true,
                AlignClauseBodies = false,
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true,
                CommaPlacement = CommaPlacement.Leading,
                MultilineWherePredicatesList = true,
                PreserveComments = preserveComments
            };
            string expected = preserveComments
                ? @"
SELECT
    o.object_id AS ObjectId
  , o.name AS ObjectName
  , t.name AS TableName
FROM sys.objects AS o -- base objects
INNER JOIN sys.tables AS t
    ON o.object_id = t.object_id
       AND o.schema_id = t.schema_id
WHERE o.type = 'U'
      AND o.is_ms_shipped = 0
ORDER BY o.name;"
                : @"
SELECT
    o.object_id AS ObjectId
  , o.name AS ObjectName
  , t.name AS TableName
FROM sys.objects AS o
INNER JOIN sys.tables AS t
    ON o.object_id = t.object_id
       AND o.schema_id = t.schema_id
WHERE o.type = 'U'
      AND o.is_ms_shipped = 0
ORDER BY o.name;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommonStyleAlignedEqualsAliasesWithJoin(bool preserveComments)
        {
            const string input =
@"
SELECT o.object_id AS Id, o.name AS ObjectName -- display name
FROM sys.objects AS o
LEFT JOIN sys.tables AS t ON o.object_id = t.object_id
ORDER BY o.name;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeSelectElementsList = true,
                ClauseBodyAlignment = ClauseBodyAlignment.Indented,
                ColumnAliasStyle = ColumnAliasStyle.EqualsSign,
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = false,
                PreserveComments = preserveComments
            };
            string expected = preserveComments
                ? @"
SELECT
    Id         = o.object_id,
    ObjectName = o.name -- display name
FROM
    sys.objects AS o
LEFT OUTER JOIN sys.tables AS t ON o.object_id = t.object_id
ORDER BY
    o.name;"
                : @"
SELECT
    Id         = o.object_id,
    ObjectName = o.name
FROM
    sys.objects AS o
LEFT OUTER JOIN sys.tables AS t ON o.object_id = t.object_id
ORDER BY
    o.name;";

            AssertGenerated(input, options, expected);
            AssertGenerated(Generate(input, options), options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommonStyleTabbedIndentedNestedQueryWithJoin()
        {
            const string input =
@"
SELECT d.id, b.name
FROM (SELECT id FROM dbo.a) AS d
INNER JOIN dbo.b AS b ON d.id = b.id;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeSelectElementsList = true,
                ClauseBodyAlignment = ClauseBodyAlignment.Indented,
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true,
                IndentationMode = IndentationMode.Tabs,
                IndentationSize = 4
            };
            const string expected =
@"
SELECT
	d.id,
	b.name
FROM
	(SELECT
			id
		FROM
			dbo.a) AS d
INNER JOIN dbo.b AS b
	ON d.id = b.id;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommonStyleCompactLowercaseInlineJoins()
        {
            const string input =
@"
SELECT a.id, b.name
FROM dbo.a AS a INNER JOIN dbo.b AS b ON a.id = b.id
WHERE a.status = 1 AND b.active = 1;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeSelectElementsList = true,
                MultilineSelectElementsList = false,
                AlignClauseBodies = false,
                IndentJoinClause = false,
                NewLineBeforeJoinClause = false,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = false,
                MultilineWherePredicatesList = false,
                KeywordCasing = KeywordCasing.Lowercase
            };
            const string expected =
@"
select
    a.id, b.name
from dbo.a as a inner join dbo.b as b on a.id = b.id
where a.status = 1 and b.active = 1;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommonStyleMultilineReportingClausesWithJoin()
        {
            const string input =
@"
SELECT TOP (100) o.type, s.name, COUNT(*) AS Total
FROM sys.objects AS o INNER JOIN sys.schemas AS s ON o.schema_id = s.schema_id
GROUP BY o.type, s.name
HAVING COUNT(*) > 1 AND COUNT(*) < 100
ORDER BY o.type, s.name;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeSelectElementsList = true,
                AlignClauseBodies = false,
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true,
                MultilineGroupByElementsList = true,
                MultilineHavingPredicatesList = true,
                MultilineOrderByElementsList = true
            };
            const string expected =
@"
SELECT TOP (100)
    o.type,
    s.name,
    COUNT(*) AS Total
FROM sys.objects AS o
INNER JOIN sys.schemas AS s
    ON o.schema_id = s.schema_id
GROUP BY o.type,
         s.name
HAVING COUNT(*) > 1
       AND COUNT(*) < 100
ORDER BY o.type,
         s.name;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommonStyleTwoSpaceSelectListWithClassicAlignedJoins()
        {
            const string input =
@"
SELECT a.id, b.name FROM dbo.a AS a INNER JOIN dbo.b AS b ON a.id = b.id;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeSelectElementsList = true,
                AlignClauseBodies = true,
                IndentJoinClause = true,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true,
                IndentationSize = 2
            };
            const string expected =
@"
SELECT
  a.id,
  b.name
FROM dbo.a AS a
     INNER JOIN dbo.b AS b
       ON a.id = b.id;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestJoinWithTableHintsDefaultLayout()
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b WITH (NOLOCK, INDEX(ix)) ON a.x = b.x;";
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN
       b WITH (NOLOCK, INDEX (ix))
       ON a.x = b.x;

";

            AssertGeneratedExact(input, new SqlScriptGeneratorOptions(), expected.TrimStart());
        }

        [DataTestMethod]
        [DataRow(false, false,
@"
SELECT *
FROM a INNER JOIN b WITH (
         NOLOCK,
         INDEX (ix)
     ) ON a.x = b.x;")]
        [DataRow(false, true,
@"
SELECT *
FROM a INNER JOIN b WITH (
         NOLOCK,
         INDEX (ix)
     )
         ON a.x = b.x;")]
        [DataRow(true, false,
@"
SELECT *
FROM a INNER JOIN
     b WITH (
         NOLOCK,
         INDEX (ix)
     ) ON a.x = b.x;")]
        [DataRow(true, true,
@"
SELECT *
FROM a INNER JOIN
     b WITH (
         NOLOCK,
         INDEX (ix)
     )
     ON a.x = b.x;")]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestIndentJoinClausePreservesInlineJoinHintAndChildAlignment(
            bool newLineAfterJoinKeyword, bool newLineBeforeOnClause, string expected)
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b WITH (NOLOCK, INDEX(ix)) ON a.x = b.x;";

            foreach (bool indentJoinClause in new[] { true, false })
            {
                foreach (bool preserveComments in new[] { false, true })
                {
                    var options = new SqlScriptGeneratorOptions
                    {
                        IndentJoinClause = indentJoinClause,
                        AlignClauseBodies = false,
                        NewLineBeforeJoinClause = false,
                        NewLineAfterJoinKeyword = newLineAfterJoinKeyword,
                        NewLineBeforeOnClause = newLineBeforeOnClause,
                        MultilineWithOptionsList = true,
                        PreserveComments = preserveComments
                    };

                    AssertGenerated(input, options, expected);
                }
            }
        }

        [DataTestMethod]
        [DataRow(false, false)]
        [DataRow(false, true)]
        [DataRow(true, false)]
        [DataRow(true, true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestIndentJoinClausePreservesInlineCrossJoinHintAlignment(bool indentJoinClause, bool preserveComments)
        {
            const string input =
@"
SELECT * FROM a CROSS JOIN b WITH (NOLOCK, INDEX(ix));";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = indentJoinClause,
                AlignClauseBodies = false,
                NewLineBeforeJoinClause = false,
                MultilineWithOptionsList = true,
                PreserveComments = preserveComments
            };
            const string expected =
@"
SELECT *
FROM a CROSS JOIN b WITH (
         NOLOCK,
         INDEX (ix)
     );";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestIndentJoinClausePreservesCommaSeparatedTableAlignment(bool indentJoinClause)
        {
            const string input =
@"
SELECT * FROM a -- first table
, b;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = indentJoinClause,
                AlignClauseBodies = false,
                PreserveComments = true
            };
            const string expected =
@"
SELECT *
FROM a, -- first table
     b;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false, false)]
        [DataRow(false, true)]
        [DataRow(true, false)]
        [DataRow(true, true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestIndentJoinClausePreservesMultilineTableHintAlignment(bool indentJoinClause, bool preserveComments)
        {
            const string input =
@"
SELECT * FROM a WITH (NOLOCK, INDEX(ix));";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = indentJoinClause,
                AlignClauseBodies = false,
                PreserveComments = preserveComments,
                MultilineWithOptionsList = true
            };
            const string expected =
@"
SELECT *
FROM a WITH (
         NOLOCK,
         INDEX (ix)
     );";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinPreservesOtherTableSourceAlignment()
        {
            const string input =
@"
SELECT * FROM a -- first table
, b INNER JOIN c ON b.x = c.x;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                AlignClauseBodies = false,
                PreserveComments = true,
                NewLineAfterJoinKeyword = false
            };
            const string expected =
@"
SELECT *
FROM a, -- first table
     b
INNER JOIN c
    ON b.x = c.x;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestFeedbackQueryWithIndependentSelectAndJoinLayout(bool preserveComments)
        {
            const string input =
@"
SELECT TOP (100)
	*
FROM sys.objects AS B
INNER JOIN sys.tables AS T
	          ON B.object_id = T.object_id;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeSelectElementsList = true,
                AlignClauseBodies = false,
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false,
                PreserveComments = preserveComments
            };
            const string expected =
@"
SELECT TOP (100)
    *
FROM sys.objects AS B
INNER JOIN sys.tables AS T
    ON B.object_id = T.object_id;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x;",
@"
SELECT *
FROM   a
INNER JOIN b
    ON a.x = b.x;")]
        [DataRow(
@"
SELECT * FROM a LEFT OUTER JOIN b ON a.x = b.x;",
@"
SELECT *
FROM   a
LEFT OUTER JOIN b
    ON a.x = b.x;")]
        [DataRow(
@"
SELECT * FROM a RIGHT OUTER JOIN b ON a.x = b.x;",
@"
SELECT *
FROM   a
RIGHT OUTER JOIN b
    ON a.x = b.x;")]
        [DataRow(
@"
SELECT * FROM a FULL OUTER JOIN b ON a.x = b.x;",
@"
SELECT *
FROM   a
FULL OUTER JOIN b
    ON a.x = b.x;")]
        [DataRow(
@"
SELECT * FROM a CROSS JOIN b;",
@"
SELECT *
FROM   a
CROSS JOIN b;")]
        [DataRow(
@"
SELECT * FROM a CROSS APPLY dbo.f(a.x) AS b;",
@"
SELECT *
FROM   a
CROSS APPLY dbo.f(a.x) AS b;")]
        [DataRow(
@"
SELECT * FROM a OUTER APPLY dbo.f(a.x) AS b;",
@"
SELECT *
FROM   a
OUTER APPLY dbo.f(a.x) AS b;")]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestJoinAndApplyAlignWithFrom(string input, string expected)
        {
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false
            };

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedChainedJoins()
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x LEFT JOIN c ON b.y = c.y;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false
            };
            const string expected =
@"
SELECT *
FROM   a
INNER JOIN b
    ON a.x = b.x
LEFT OUTER JOIN c
    ON b.y = c.y;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(true, true,
@"
SELECT *
FROM   a
INNER JOIN
    b
    ON a.x = b.x;")]
        [DataRow(true, false,
@"
SELECT *
FROM   a
INNER JOIN
    b ON a.x = b.x;")]
        [DataRow(false, true,
@"
SELECT *
FROM   a
INNER JOIN b
    ON a.x = b.x;")]
        [DataRow(false, false,
@"
SELECT *
FROM   a
INNER JOIN b ON a.x = b.x;")]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinKeepsChildIndentation(bool newLineAfterJoinKeyword, bool newLineBeforeOnClause, string expected)
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = newLineAfterJoinKeyword,
                NewLineBeforeOnClause = newLineBeforeOnClause
            };

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedChainedJoinsWithSeparateTableSources(bool preserveComments)
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x LEFT JOIN c ON b.y = c.y;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                PreserveComments = preserveComments
            };
            const string expected =
@"
SELECT *
FROM   a
INNER JOIN
    b
    ON a.x = b.x
LEFT OUTER JOIN
    c
    ON b.y = c.y;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinChildrenUseConfiguredIndentation()
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                IndentationSize = 2,
                IndentationMode = IndentationMode.Tabs,
                AlignClauseBodies = false
            };
            const string expected =
@"
SELECT *
FROM a
INNER JOIN
	b
	ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(
@"
SELECT * FROM a INNER JOIN (SELECT b.x FROM b INNER JOIN c ON b.x = c.x) AS d ON a.x = d.x;",
@"
SELECT *
FROM a
INNER JOIN
    (SELECT b.x
     FROM b
     INNER JOIN
         c
         ON b.x = c.x) AS d
    ON a.x = d.x;")]
        [DataRow(
@"
SELECT * FROM (a INNER JOIN b ON a.x = b.x) INNER JOIN c ON b.x = c.x;",
@"
SELECT *
FROM (a
      INNER JOIN
          b
          ON a.x = b.x)
INNER JOIN
    c
    ON b.x = c.x;")]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinChildrenKeepNestedScopes(string input, string expected)
        {
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                AlignClauseBodies = false
            };

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinChildrenWithTrailingComment()
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b -- joined table
ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                AlignClauseBodies = false,
                PreserveComments = true
            };
            const string expected =
@"
SELECT *
FROM a
INNER JOIN
    b -- joined table
    ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestIndentJoinClauseDoesNotChangeInlineJoins()
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x CROSS APPLY dbo.f(b.x) AS c;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                NewLineBeforeJoinClause = false,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = false
            };
            const string expected =
@"
SELECT *
FROM   a INNER JOIN b ON a.x = b.x CROSS APPLY dbo.f(b.x) AS c;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinInIndentedClauseBody()
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                ClauseBodyAlignment = ClauseBodyAlignment.Indented,
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false
            };
            const string expected =
@"
SELECT
    *
FROM
    a
INNER JOIN b
    ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinsKeepNestedScopes()
        {
            const string input =
@"
SELECT d.x FROM (SELECT a.x FROM a INNER JOIN b ON a.x = b.x) AS d INNER JOIN c ON d.x = c.x;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                AlignClauseBodies = false,
                NewLineAfterJoinKeyword = false
            };
            const string expected =
@"
SELECT d.x
FROM (SELECT a.x
      FROM a
      INNER JOIN b
          ON a.x = b.x) AS d
INNER JOIN c
    ON d.x = c.x;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinsKeepParenthesisScope()
        {
            const string input =
@"
SELECT * FROM (a INNER JOIN b ON a.x = b.x) INNER JOIN c ON b.x = c.x;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                AlignClauseBodies = false,
                NewLineAfterJoinKeyword = false
            };
            const string expected =
@"
SELECT *
FROM (a
      INNER JOIN b
          ON a.x = b.x)
INNER JOIN c
    ON b.x = c.x;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinsWithCommentsAndMultipleTableSources(bool preserveComments)
        {
            const string input =
@"
SELECT * FROM a, b -- table comment
INNER JOIN c ON b.x = c.x WHERE a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                NewLineAfterJoinKeyword = false,
                AlignClauseBodies = false,
                PreserveComments = preserveComments
            };
            string expected = preserveComments
                ? @"
SELECT *
FROM a, b -- table comment
INNER JOIN c
    ON b.x = c.x
WHERE a.x = b.x;"
                : @"
SELECT *
FROM a, b
INNER JOIN c
    ON b.x = c.x
WHERE a.x = b.x;";

            AssertGenerated(input, options, expected);
            string generated = Generate(input, options);
            Assert.AreEqual(Normalize(generated), Normalize(Generate(generated, options)));
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestNewLineAfterJoinKeywordDefaultIsTrue()
        {
            Assert.AreEqual(true, new SqlScriptGeneratorOptions().NewLineAfterJoinKeyword);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestNewLineBeforeOnClauseDefaultIsTrue()
        {
            Assert.AreEqual(true, new SqlScriptGeneratorOptions().NewLineBeforeOnClause);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestDefaultsReproduceOriginalJoinLayout()
        {
            // Defaults (NewLineAfterJoinKeyword = true, NewLineBeforeOnClause = true) must reproduce
            // the original formatter output exactly: table source on its own line after the JOIN
            // keyword, and ON on a new line aligned with the JOIN keyword (no extra indentation).
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions();
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN
       b
       ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestMostRequestedStyleTableSourceOnJoinLineOnNewLine()
        {
            // Most-requested style: table source kept on the JOIN line, ON on its own line indented
            // one level from the JOIN keyword.
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true
            };
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN b
           ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestBothFalseSingleLineJoin()
        {
            // Both options false: JOIN, table source and ON all stay on a single line.
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = false
            };
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN b ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestTableSourceOnOwnLineOnKeptOnSameLine()
        {
            // Newline after JOIN keyword but ON kept on the same line as the table source.
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = true,
                NewLineBeforeOnClause = false
            };
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN
       b ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestMultiPredicateOnWrapsWithMultilineWherePredicatesList()
        {
            // A multi-predicate ON wraps the AND predicate onto its own line, aligned under the
            // first predicate, when MultilineWherePredicatesList is enabled (the same wrapping used
            // for WHERE predicates).
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x AND a.y = b.y;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true,
                MultilineWherePredicatesList = true
            };
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN b
           ON a.x = b.x
              AND a.y = b.y;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestMultiPredicateOnStaysInlineWhenMultilineDisabled()
        {
            // With MultilineWherePredicatesList disabled, a multi-predicate ON stays on a single line.
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x AND a.y = b.y;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true,
                MultilineWherePredicatesList = false
            };
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN b
           ON a.x = b.x AND a.y = b.y;";

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false, true,
@"
SELECT *
FROM a
INNER JOIN b
    ON a.x = b.x
       AND a.y = b.y;")]
        [DataRow(true, true,
@"
SELECT *
FROM a
INNER JOIN
    b
    ON a.x = b.x
       AND a.y = b.y;")]
        [DataRow(false, false,
@"
SELECT *
FROM a
INNER JOIN b
    ON a.x = b.x AND a.y = b.y;")]
        [DataRow(true, false,
@"
SELECT *
FROM a
INNER JOIN
    b
    ON a.x = b.x AND a.y = b.y;")]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinWithMultipleOnPredicates(bool newLineAfterJoinKeyword, bool multilinePredicates, string expected)
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x AND a.y = b.y;";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                AlignClauseBodies = false,
                NewLineAfterJoinKeyword = newLineAfterJoinKeyword,
                NewLineBeforeOnClause = true,
                MultilineWherePredicatesList = multilinePredicates
            };

            AssertGenerated(input, options, expected);
        }

        [DataTestMethod]
        [DataRow(false, true,
@"
SELECT *
FROM a
INNER JOIN b
    ON a.x = b.x
       AND (a.y = b.y
            OR a.z = b.z);")]
        [DataRow(true, true,
@"
SELECT *
FROM a
INNER JOIN
    b
    ON a.x = b.x
       AND (a.y = b.y
            OR a.z = b.z);")]
        [DataRow(false, false,
@"
SELECT *
FROM a
INNER JOIN b
    ON a.x = b.x AND (a.y = b.y OR a.z = b.z);")]
        [DataRow(true, false,
@"
SELECT *
FROM a
INNER JOIN
    b
    ON a.x = b.x AND (a.y = b.y OR a.z = b.z);")]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestUnindentedJoinWithGroupedOnPredicates(bool newLineAfterJoinKeyword, bool multilinePredicates, string expected)
        {
            const string input =
@"
SELECT * FROM a INNER JOIN b ON a.x = b.x AND (a.y = b.y OR a.z = b.z);";
            var options = new SqlScriptGeneratorOptions
            {
                IndentJoinClause = false,
                AlignClauseBodies = false,
                NewLineAfterJoinKeyword = newLineAfterJoinKeyword,
                NewLineBeforeOnClause = true,
                MultilineWherePredicatesList = multilinePredicates
            };

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestChainedJoinsEachOnIndentedOneLevel()
        {
            // Chained joins: each ON is indented one level from its JOIN, independently.
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x INNER JOIN c ON b.y = c.y;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true
            };
            const string expected =
@"
SELECT *
FROM   a
       INNER JOIN b
           ON a.x = b.x
       INNER JOIN c
           ON b.y = c.y;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCrossJoinUnaffectedByOnClauseOptions()
        {
            // CROSS JOIN has no ON clause (it is an UnqualifiedJoin), so the ON-related options
            // (NewLineAfterJoinKeyword, NewLineBeforeOnClause) do not change its formatting. The
            // leading newline comes from NewLineBeforeJoinClause, which defaults to true.
            const string input = "SELECT * FROM a CROSS JOIN b;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true
            };
            const string expected =
@"
SELECT *
FROM   a
       CROSS JOIN b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCrossApplyUnaffectedByOnClauseOptions()
        {
            // CROSS APPLY has no ON clause either, so the ON-related options leave it unchanged. The
            // leading newline comes from NewLineBeforeJoinClause, which defaults to true.
            const string input = "SELECT * FROM a CROSS APPLY dbo.f(a.id) AS b;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true
            };
            const string expected =
@"
SELECT *
FROM   a
       CROSS APPLY dbo.f(a.id) AS b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCrossApplyNewLineBeforeJoinClauseDefaultTrue()
        {
            // NewLineBeforeJoinClause (default true) applies to CROSS APPLY just like a qualified
            // JOIN: the operator goes on its own line under the first table source.
            const string input = "SELECT * FROM a CROSS APPLY dbo.f(a.id) AS b;";
            var options = new SqlScriptGeneratorOptions();
            const string expected =
@"
SELECT *
FROM   a
       CROSS APPLY dbo.f(a.id) AS b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCrossApplyInlineWhenNewLineBeforeJoinClauseFalse()
        {
            // When NewLineBeforeJoinClause is false, CROSS APPLY stays on the same line as the first
            // table source.
            const string input = "SELECT * FROM a CROSS APPLY dbo.f(a.id) AS b;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeJoinClause = false
            };
            const string expected =
@"
SELECT *
FROM   a CROSS APPLY dbo.f(a.id) AS b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestOuterApplyInlineWhenNewLineBeforeJoinClauseFalse()
        {
            // When NewLineBeforeJoinClause is false, OUTER APPLY stays on the same line as the first
            // table source.
            const string input = "SELECT * FROM a OUTER APPLY dbo.f(a.id) AS b;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeJoinClause = false
            };
            const string expected =
@"
SELECT *
FROM   a OUTER APPLY dbo.f(a.id) AS b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestOuterApplyNewLineBeforeJoinClauseDefaultTrue()
        {
            // NewLineBeforeJoinClause (default true) applies to OUTER APPLY just like a qualified
            // JOIN: the operator goes on its own line under the first table source.
            const string input = "SELECT * FROM a OUTER APPLY dbo.f(a.id) AS b;";
            var options = new SqlScriptGeneratorOptions();
            const string expected =
@"
SELECT *
FROM   a
       OUTER APPLY dbo.f(a.id) AS b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCrossJoinInlineWhenNewLineBeforeJoinClauseFalse()
        {
            // When NewLineBeforeJoinClause is false, CROSS JOIN stays on the same line as the first
            // table source.
            const string input = "SELECT * FROM a CROSS JOIN b;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeJoinClause = false
            };
            const string expected =
@"
SELECT *
FROM   a CROSS JOIN b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCrossJoinNewLineBeforeJoinClauseDefaultTrue()
        {
            // NewLineBeforeJoinClause (default true) applies to CROSS JOIN just like a qualified
            // JOIN: the operator goes on its own line under the first table source.
            const string input = "SELECT * FROM a CROSS JOIN b;";
            var options = new SqlScriptGeneratorOptions();
            const string expected =
@"
SELECT *
FROM   a
       CROSS JOIN b;";

            AssertGenerated(input, options, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestJoinInlineWithFirstTableSourceWhenNewLineBeforeJoinClauseFalse()
        {
            // When NewLineBeforeJoinClause is false, the JOIN keyword stays on the same line as the
            // first table source; the new options still control the table source and ON placement.
            const string input = "SELECT * FROM a INNER JOIN b ON a.x = b.x;";
            var options = new SqlScriptGeneratorOptions
            {
                NewLineBeforeJoinClause = false,
                NewLineAfterJoinKeyword = false,
                NewLineBeforeOnClause = true
            };
            const string expected =
@"
SELECT *
FROM   a INNER JOIN b
           ON a.x = b.x;";

            AssertGenerated(input, options, expected);
        }
    }
}
