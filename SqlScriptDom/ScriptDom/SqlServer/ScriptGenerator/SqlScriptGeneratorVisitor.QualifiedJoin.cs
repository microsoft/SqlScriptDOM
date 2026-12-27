//------------------------------------------------------------------------------
// <copyright file="SqlScriptGeneratorVisitor.QualifiedJoin.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace Microsoft.SqlServer.TransactSql.ScriptDom.ScriptGenerator
{
    partial class SqlScriptGeneratorVisitor
    {
        public override void ExplicitVisit(QualifiedJoin node)
        {
            GenerateFragmentIfNotNull(node.FirstTableReference);

            GenerateNewLineOrSpace(_options.NewLineBeforeJoinClause);

            // Emit any pending gap comments before JOIN keywords
            EmitPendingGapComments();

            GenerateQualifiedJoinType(node);

            if (node.JoinHint != JoinHint.None)
            {
                if (node.JoinHint == JoinHint.Replicate)
                {
                    GenerateIdentifierWithoutCasing(CodeGenerationSupporter.Replicate);
                }
                else if (node.JoinHint == JoinHint.Redistribute)
                {
                    GenerateIdentifierWithoutCasing(CodeGenerationSupporter.Redistribute);
                    GenerateParenthesisedFragmentIfNotNull(node.JoinHintColumnsCount);
                }
                else
                {
                    JoinHintHelper.Instance.GenerateSourceForOption(_writer, node.JoinHint);
                }
                GenerateSpace();
            }

            GenerateKeyword(TSqlTokenType.Join);

            //MarkClauseBodyAlignmentWhenNecessary(_options.NewlineBeforeJoinClause);

            // Both new options default to true, which reproduces the original formatting exactly:
            // a newline after the JOIN keyword, then a newline before ON (with no extra indentation).
            GenerateNewLineOrSpace(_options.NewLineAfterJoinKeyword);
            GenerateFragmentIfNotNull(node.SecondTableReference);

            if (_options.NewLineBeforeOnClause)
            {
                NewLine();

                // Opt-in refinement only: when the table source is kept on the JOIN line
                // (NewLineAfterJoinKeyword = false), indent ON one level so it reads as a child of
                // the JOIN. This branch never runs with the default options, so the default output
                // is unchanged.
                if (!_options.NewLineAfterJoinKeyword)
                {
                    Indent();
                }
            }
            else
            {
                GenerateSpace();
            }
            GenerateKeyword(TSqlTokenType.On); 

            GenerateSpaceAndFragmentIfNotNull(node.SearchCondition);
        }

        private void GenerateQualifiedJoinType(QualifiedJoin node)
        {
            bool shortStyle = _options.JoinKeywordStyle == JoinKeywordStyle.Short;
            switch (node.QualifiedJoinType)
            {
                case QualifiedJoinType.Inner:
                    // A join hint requires an explicit join type, e.g. INNER HASH JOIN.
                    if (!shortStyle || node.JoinHint != JoinHint.None)
                    {
                        GenerateKeywordAndSpace(TSqlTokenType.Inner);
                    }
                    return;
                case QualifiedJoinType.LeftOuter:
                    GenerateKeywordAndSpace(TSqlTokenType.Left);
                    break;
                case QualifiedJoinType.RightOuter:
                    GenerateKeywordAndSpace(TSqlTokenType.Right);
                    break;
                case QualifiedJoinType.FullOuter:
                    GenerateKeywordAndSpace(TSqlTokenType.Full);
                    break;
                default:
                    System.Diagnostics.Debug.Assert(false, "Unhandled qualified join type.");
                    return;
            }

            if (!shortStyle)
            {
                GenerateKeywordAndSpace(TSqlTokenType.Outer);
            }
        }
    }
}
