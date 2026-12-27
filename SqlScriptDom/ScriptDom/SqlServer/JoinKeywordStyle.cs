//------------------------------------------------------------------------------
// <copyright file="JoinKeywordStyle.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

namespace Microsoft.SqlServer.TransactSql.ScriptDom
{
    /// <summary>
    /// Controls whether the script generator writes optional keywords in qualified joins.
    /// </summary>
    public enum JoinKeywordStyle
    {
        /// <summary>
        /// Writes INNER JOIN, LEFT OUTER JOIN, RIGHT OUTER JOIN and FULL OUTER JOIN.
        /// </summary>
        Full,

        /// <summary>
        /// Writes JOIN, LEFT JOIN, RIGHT JOIN and FULL JOIN. Retains INNER before a join hint.
        /// </summary>
        Short
    }
}
