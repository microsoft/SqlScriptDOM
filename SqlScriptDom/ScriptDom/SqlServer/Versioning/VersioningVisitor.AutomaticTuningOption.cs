//------------------------------------------------------------------------------
// <copyright file="VersioningVisitor.AutomaticTuningOption.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

namespace Microsoft.SqlServer.TransactSql.ScriptDom.Versioning
{
    partial class VersioningVisitor
    {
        /// <summary>
        /// Checks the version of the DROP_UNUSED_INDEX automatic tuning sub-option.
        /// </summary>
        public override void ExplicitVisit(AutomaticTuningDropUnusedIndexOption node)
        {
            if (_targetVersion < SqlVersion.Sql180)
            {
                AddVersioningError(node.StartOffset, node.StartLine, node.StartColumn,
                    CodeGenerationSupporter.DROP_UNUSED_INDEX);
            }
        }
    }
}
