//------------------------------------------------------------------------------
// <copyright file="SqlScriptGeneratorVisitor.JoinParenthesis.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace Microsoft.SqlServer.TransactSql.ScriptDom.ScriptGenerator
{
    partial class SqlScriptGeneratorVisitor
    {
        public override void ExplicitVisit(JoinParenthesisTableReference node)
        {
            GenerateSymbol(TSqlTokenType.LeftParenthesis);

            AlignmentPoint joinBody = new AlignmentPoint();
            MarkAndPushAlignmentPoint(joinBody);
            AlignmentPoint previousJoinClauseAlignmentPoint = _joinClauseAlignmentPoint;
            _joinClauseAlignmentPoint = joinBody;
            try
            {
                GenerateFragmentIfNotNull(node.Join);
            }
            finally
            {
                _joinClauseAlignmentPoint = previousJoinClauseAlignmentPoint;
                PopAlignmentPoint();
            }

            GenerateSymbol(TSqlTokenType.RightParenthesis);
        }
    }
}
