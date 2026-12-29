//------------------------------------------------------------------------------
// <copyright file="BooleanPredicateCommentTests.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

using Microsoft.SqlServer.TransactSql.ScriptDom;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SqlStudio.Tests.AssemblyTools.TestCategory;

namespace SqlStudio.Tests.UTSqlScriptDom
{
    [TestClass]
    public class BooleanPredicateCommentTests
    {
        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommentedOutPredicateStaysBeforeAnd()
        {
            const string sql = @"
SELECT *
FROM Employee
WHERE  PeriodEnd BETWEEN @StartDate AND @EndDate
       -- AND paying = 1
       AND Employee.AwardCode = @AwardCode
       AND Employee.RateCode <> '1';";
            const string expected = @"
SELECT *
FROM   Employee
WHERE  PeriodEnd BETWEEN @StartDate AND @EndDate
       -- AND paying = 1
       AND Employee.AwardCode = @AwardCode
       AND Employee.RateCode <> '1';";

            ScriptGeneratorTestHelper.AssertGenerated(sql,
                new SqlScriptGeneratorOptions
                {
                    PreserveComments = true,
                    MultilineWherePredicatesList = true
                }, expected);
        }

        [DataTestMethod]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
-- disabled predicate
AND b = 2;",
            @"
SELECT 1
WHERE  a = 1
       -- disabled predicate
       AND b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
-- disabled predicate
OR b = 2;",
            @"
SELECT 1
WHERE  a = 1
       -- disabled predicate
       OR b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
/* disabled predicate */
AND b = 2;",
            @"
SELECT 1
WHERE  a = 1
       /* disabled predicate */
       AND b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
/* disabled predicate */
OR b = 2;",
            @"
SELECT 1
WHERE  a = 1
       /* disabled predicate */
       OR b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
-- disabled predicate
-- another disabled predicate
AND b = 2;",
            @"
SELECT 1
WHERE  a = 1
       -- disabled predicate
       -- another disabled predicate
       AND b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
-- disabled predicate
AND b = 2;",
            @"
SELECT 1
WHERE  a = 1 -- disabled predicate
       AND b = 2;", false)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
-- disabled predicate
OR b = 2;",
            @"
SELECT 1
WHERE  a = 1 -- disabled predicate
       OR b = 2;", false)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
AND -- after
b = 2;",
            @"
SELECT 1
WHERE  a = 1
       AND -- after
       b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
AND -- after
b = 2;",
            @"
SELECT 1
WHERE  a = 1 AND -- after
       b = 2;", false)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
OR /* after */ b = 2;",
            @"
SELECT 1
WHERE  a = 1
       OR /* after */
       b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1
OR /* after */ b = 2;",
            @"
SELECT 1
WHERE  a = 1 OR /* after */
       b = 2;", false)]
        [DataRow(
            @"
SELECT * FROM t INNER JOIN u ON t.a = u.a
-- disabled predicate
AND t.b = u.b;",
            @"
SELECT *
FROM   t
       INNER JOIN
       u
       ON t.a = u.a
          -- disabled predicate
          AND t.b = u.b;", true)]
        [DataRow(
            @"
SELECT * FROM t INNER JOIN u ON t.a = u.a
-- disabled predicate
AND t.b = u.b;",
            @"
SELECT *
FROM   t
       INNER JOIN
       u
       ON t.a = u.a -- disabled predicate
          AND t.b = u.b;", false)]
        [DataRow(
            @"
SELECT a FROM t GROUP BY a HAVING COUNT(*) > 1
-- disabled predicate
OR SUM(b) > 2;",
            @"
SELECT   a
FROM     t
GROUP BY a
HAVING   COUNT(*) > 1
         -- disabled predicate
         OR SUM(b) > 2;", true)]
        [DataRow(
            @"
SELECT a FROM t GROUP BY a HAVING COUNT(*) > 1
-- disabled predicate
OR SUM(b) > 2;",
            @"
SELECT   a
FROM     t
GROUP BY a
HAVING   COUNT(*) > 1 -- disabled predicate
         OR SUM(b) > 2;", false)]
        [DataRow(
            @"
SELECT CASE WHEN a = 1
-- disabled predicate
AND b = 2 THEN 1 ELSE 0 END FROM t;",
            @"
SELECT CASE WHEN a = 1
                 -- disabled predicate
                 AND b = 2 THEN 1 ELSE 0 END
FROM   t;", true)]
        [DataRow(
            @"
SELECT CASE WHEN a = 1
-- disabled predicate
AND b = 2 THEN 1 ELSE 0 END FROM t;",
            @"
SELECT CASE WHEN a = 1 -- disabled predicate
                 AND b = 2 THEN 1 ELSE 0 END
FROM   t;", false)]
        [DataRow(
            @"
SELECT 1 WHERE (a = 1
-- disabled predicate
OR b = 2) AND c = 3;",
            @"
SELECT 1
WHERE  (a = 1
        -- disabled predicate
        OR b = 2)
       AND c = 3;", true)]
        [DataRow(
            @"
SELECT 1 WHERE (a = 1
-- disabled predicate
OR b = 2) AND c = 3;",
            @"
SELECT 1
WHERE  (a = 1 -- disabled predicate
        OR b = 2) AND c = 3;", false)]
        [DataRow(
            @"
SELECT 1 WHERE NOT (a = 1
-- disabled predicate
AND b = 2) OR c = 3;",
            @"
SELECT 1
WHERE  NOT (a = 1
            -- disabled predicate
            AND b = 2)
       OR c = 3;", true)]
        [DataRow(
            @"
SELECT 1 WHERE NOT (a = 1
-- disabled predicate
AND b = 2) OR c = 3;",
            @"
SELECT 1
WHERE  NOT (a = 1 -- disabled predicate
            AND b = 2) OR c = 3;", false)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestBooleanPredicateComments(string sql, string expected, bool multiline)
        {
            ScriptGeneratorTestHelper.AssertGenerated(sql,
                new SqlScriptGeneratorOptions
                {
                    PreserveComments = true,
                    MultilineWherePredicatesList = multiline,
                    MultilineHavingPredicatesList = multiline
                }, expected);
        }

        [DataTestMethod]
        [DataRow(
            @"
SELECT 1 WHERE a = 1 -- note
AND b = 2;",
            @"
SELECT 1
WHERE  a = 1 -- note
       AND b = 2;", false)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1 -- note
OR b = 2;",
            @"
SELECT 1
WHERE  a = 1 -- note
       OR b = 2;", false)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1 -- note
AND b = 2;",
            @"
SELECT 1
WHERE  a = 1 -- note
       AND b = 2;", true)]
        [DataRow(
            @"
SELECT 1 WHERE a = 1 -- note
OR b = 2;",
            @"
SELECT 1
WHERE  a = 1 -- note
       OR b = 2;", true)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestTrailingPredicateCommentStaysBeforeOperator(string sql, string expected, bool multiline)
        {
            ScriptGeneratorTestHelper.AssertGenerated(sql,
                new SqlScriptGeneratorOptions
                {
                    PreserveComments = true,
                    MultilineWherePredicatesList = multiline
                }, expected);
        }

        [DataTestMethod]
        [DataRow(
            @"
SELECT 1 WHERE a = 1 -- note
AND b = 2;",
            @"
SELECT 1
WHERE  a = 1
       AND b = 2;")]
        [DataRow(
            @"
SELECT 1 WHERE a = 1 -- note
OR b = 2;",
            @"
SELECT 1
WHERE  a = 1
       OR b = 2;")]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestTrailingPredicateCommentDefaultFormatting(string sql, string expected)
        {
            ScriptGeneratorTestHelper.AssertGenerated(sql, new SqlScriptGeneratorOptions(), expected);
        }

        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommentBeforeBetweenAndCurrentlyMovesAfterAnd(bool multiline)
        {
            const string sql = @"SELECT 1 WHERE a BETWEEN 1
-- upper bound
AND 2;";
            const string expected = @"
SELECT 1
WHERE  a BETWEEN 1 AND -- upper bound
2;";

            ScriptGeneratorTestHelper.AssertGenerated(sql,
                new SqlScriptGeneratorOptions
                {
                    PreserveComments = true,
                    MultilineWherePredicatesList = multiline
                }, expected);
        }

        [TestMethod]
        [Priority(0)]
        [SqlStudioTestCategory(Category.UnitTest)]
        public void TestCommentedOutPredicateDefaultFormatting()
        {
            const string sql = @"
SELECT *
FROM Employee
WHERE  PeriodEnd BETWEEN @StartDate AND @EndDate
       -- AND paying = 1
       AND Employee.AwardCode = @AwardCode
       AND Employee.RateCode <> '1';";
            const string expected = @"
SELECT *
FROM   Employee
WHERE  PeriodEnd BETWEEN @StartDate AND @EndDate
       AND Employee.AwardCode = @AwardCode
       AND Employee.RateCode <> '1';";

            ScriptGeneratorTestHelper.AssertGenerated(sql, new SqlScriptGeneratorOptions(), expected);
        }
    }
}
