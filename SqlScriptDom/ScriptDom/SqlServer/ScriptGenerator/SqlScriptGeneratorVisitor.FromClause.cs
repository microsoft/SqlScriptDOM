//------------------------------------------------------------------------------
// <copyright file="SqlScriptGeneratorVisitor.FromClause.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------
using Microsoft.SqlServer.TransactSql.ScriptDom;
using System.Collections.Generic;

namespace Microsoft.SqlServer.TransactSql.ScriptDom.ScriptGenerator
{
    partial class SqlScriptGeneratorVisitor
    {
        // JOIN placement must not change the alignment of table-source continuations.
        private AlignmentPoint _joinClauseAlignmentPoint;

        public override void ExplicitVisit(FromClause node)
        {
            GenerateFromClause(node, null);
        }

        protected void GenerateFromClause(FromClause fromClause, AlignmentPoint clauseBody)
        {
            if (fromClause != null)
            {
                IList<TableReference> tableSources = fromClause.TableReferences;
                if (tableSources.Count > 0)
                {
                    if (HasPendingGapComments())
                    {
                        NewLine();
                    }
                    else
                    {
                        GenerateSeparatorForFromClause();
                    }
                    EmitPendingGapComments();

                    AlignmentPoint start = new AlignmentPoint();
                    MarkAndPushAlignmentPoint(start);

                    GenerateKeyword(TSqlTokenType.From);

                    if (!GenerateClauseBodyStart(_options.NewLineBeforeFromClause, clauseBody))
                    {
                        GenerateSpace();
                    }

                    AlignmentPoint fromItems = new AlignmentPoint();
                    MarkAndPushAlignmentPoint(fromItems);

                    AlignmentPoint previousJoinClauseAlignmentPoint = _joinClauseAlignmentPoint;
                    _joinClauseAlignmentPoint = start;
                    try
                    {
                        GenerateCommaSeparatedList(tableSources);
                    }
                    finally
                    {
                        _joinClauseAlignmentPoint = previousJoinClauseAlignmentPoint;
                        PopAlignmentPoint();
                        PopAlignmentPoint();
                    }
                }
            }
        }
    }
}