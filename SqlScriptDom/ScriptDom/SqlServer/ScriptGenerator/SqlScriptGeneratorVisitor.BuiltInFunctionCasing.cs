//------------------------------------------------------------------------------
// <copyright file="SqlScriptGeneratorVisitor.BuiltInFunctionCasing.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace Microsoft.SqlServer.TransactSql.ScriptDom.ScriptGenerator
{
    partial class SqlScriptGeneratorVisitor
    {
        // Emits the name of a built-in function whose name is represented in the AST by a keyword
        // token (for example CONVERT, COALESCE, NULLIF, LEFT, RIGHT). When BuiltInFunctionCasing is
        // Preserve this is a no-op and returns false so the caller emits its default representation
        // (backward-compatible, so the name keeps following KeywordCasing). Otherwise the name is
        // emitted with the configured casing applied, taking precedence over KeywordCasing, and
        // true is returned.
        protected bool TryGenerateBuiltInFunctionName(TSqlTokenType keywordId)
        {
            if (_options.BuiltInFunctionCasing == BuiltInFunctionCasing.Preserve)
            {
                return false;
            }

            string baseText = ScriptGeneratorSupporter.GetLowerCase(keywordId);
            GenerateToken(TSqlTokenType.Identifier, ScriptGeneratorSupporter.GetCasedString(baseText, _options.BuiltInFunctionCasing));
            return true;
        }

        // Emits the name of a built-in function whose name is represented in the AST by a literal
        // string (for example CAST, TRY_CAST, IIF). Behaves like the keyword overload above.
        protected bool TryGenerateBuiltInFunctionName(string name)
        {
            if (_options.BuiltInFunctionCasing == BuiltInFunctionCasing.Preserve)
            {
                return false;
            }

            GenerateToken(TSqlTokenType.Identifier, ScriptGeneratorSupporter.GetCasedString(name, _options.BuiltInFunctionCasing));
            return true;
        }

        // A scalar UDF must be qualified, so an unqualified, undelimited name can use
        // BuiltInFunctionCasing without a catalog of built-ins. PIVOT aggregates use the
        // same rule. Preserve qualified and delimited names, including their original
        // quoting, regardless of the identifier formatting options.
        private void GenerateFunctionName(Identifier name, bool isQualified)
        {
            if (_options.BuiltInFunctionCasing == BuiltInFunctionCasing.Preserve
                || isQualified
                || name?.Value == null
                || name.QuoteType != QuoteType.NotQuoted)
            {
                GenerateWithoutIdentifierFormatting(() => GenerateFragmentIfNotNull(name));
                return;
            }

            // Emitting a raw token bypasses GenerateFragmentIfNotNull. Run its comment
            // hooks so comments next to the name stay outside the argument list.
            HandleCommentsBeforeFragment(name);
            GenerateToken(TSqlTokenType.Identifier, ScriptGeneratorSupporter.GetCasedString(name.Value, _options.BuiltInFunctionCasing));
            HandleCommentsAfterFragment(name);
        }
    }
}
