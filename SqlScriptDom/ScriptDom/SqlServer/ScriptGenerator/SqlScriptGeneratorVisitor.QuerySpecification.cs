//------------------------------------------------------------------------------
// <copyright file="SqlScriptGeneratorVisitor.QuerySpecification.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------
using Microsoft.SqlServer.TransactSql.ScriptDom;
using System.Diagnostics;

namespace Microsoft.SqlServer.TransactSql.ScriptDom.ScriptGenerator
{
    partial class SqlScriptGeneratorVisitor
    {
        public override void ExplicitVisit(QuerySpecification node)
        {
            AlignmentPoint clauseBody = GetAlignmentPointForFragment(node, ClauseBody);
            GenerateQuerySpecification(node, clauseBody, null, null);
        }

        protected void GenerateQuerySpecification(QuerySpecification node, AlignmentPoint clauseBody, SchemaObjectName intoClause, Identifier filegroupClause = null)
        {
            AlignmentPoint start = new AlignmentPoint();
            MarkAndPushAlignmentPoint(start);

#if !PIMODLANGUAGE
            Debug.Assert(clauseBody != null, "Alignment point for clause body is null");
#endif

            GenerateKeyword(TSqlTokenType.Select);

            // The select list cannot go through GenerateClauseBodyStart because any DISTINCT/TOP
            // modifiers are emitted between the keyword and the list. Only mark the river when
            // content stays on SELECT's line, so a bare SELECT does not gain trailing padding.
            bool indentSelectList = _options.NewLineBeforeSelectElementsList ||
                _options.ClauseBodyAlignment == ClauseBodyAlignment.Indented;

            MarkClauseBodyAlignmentWhenNecessary(
                !indentSelectList || node.UniqueRowFilter != UniqueRowFilter.NotSpecified || node.TopRowFilter != null,
                clauseBody);

            GenerateUniqueRowFilter(node.UniqueRowFilter, true);

            GenerateSpaceAndFragmentIfNotNull(node.TopRowFilter);

            // Only the list moves; DISTINCT/TOP modifiers stay on the SELECT line.
            if (indentSelectList)
            {
                NewLineAndIndent();
            }
            else
            {
                GenerateSpace();
            }
            GenerateSelectElementsList(node.SelectElements);

            if (intoClause != null)
            {
                NewLine();
                GenerateKeyword(TSqlTokenType.Into);
                if (GenerateClauseBodyStart(true, clauseBody))
                {
                    GenerateFragmentIfNotNull(intoClause);
                }
                else
                {
                    GenerateSpaceAndFragmentIfNotNull(intoClause);
                }
            }

            if (filegroupClause != null)
            {
                NewLine();
                GenerateKeyword(TSqlTokenType.On);
                if (GenerateClauseBodyStart(true, clauseBody))
                {
                    GenerateFragmentIfNotNull(filegroupClause);
                }
                else
                {
                    GenerateSpaceAndFragmentIfNotNull(filegroupClause);
                }
            }

            GenerateFromClause(node.FromClause, clauseBody);

            if (node.WhereClause != null)
            {
                GenerateSeparatorForWhereClause();

                GenerateFragmentWithAlignmentPointIfNotNull(node.WhereClause, clauseBody);
            }

            if (node.GroupByClause != null)
            {
                GenerateSeparatorForGroupByClause();

                GenerateFragmentWithAlignmentPointIfNotNull(node.GroupByClause, clauseBody);
            }

            if (node.HavingClause != null)
            {
                GenerateSeparatorForHavingClause();

                GenerateFragmentWithAlignmentPointIfNotNull(node.HavingClause, clauseBody);
            }

            if (node.WindowClause != null)
            {
                GenerateSeparatorForWindowClause();

                GenerateFragmentWithAlignmentPointIfNotNull(node.WindowClause, clauseBody);
            }

            if (node.OrderByClause != null)
            {
                GenerateSeparatorForOrderBy();

                GenerateFragmentWithAlignmentPointIfNotNull(node.OrderByClause, clauseBody);
            }

            if (node.OffsetClause != null)
            {
                GenerateSeparatorForOffsetClause();

                GenerateFragmentWithAlignmentPointIfNotNull(node.OffsetClause, clauseBody);
            }

            if (node.ForClause != null)
            {
                NewLine();
                GenerateKeyword(TSqlTokenType.For);
                if (!GenerateClauseBodyStart(true, clauseBody))
                {
                    GenerateSpace();
                }

                AlignmentPoint forBody = new AlignmentPoint();
                MarkAndPushAlignmentPoint(forBody);

                GenerateFragmentIfNotNull(node.ForClause);

                PopAlignmentPoint();
            }

            PopAlignmentPoint();
        }
    }
}
