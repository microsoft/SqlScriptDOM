//------------------------------------------------------------------------------
// <copyright file="AutomaticTuningAdvancedIndexRecommendationsOptionsHelper.cs" company="Microsoft">
//         Copyright (c) Microsoft Corporation.  All rights reserved.
// </copyright>
//------------------------------------------------------------------------------

using System;

namespace Microsoft.SqlServer.TransactSql.ScriptDom
{
    /// <summary>
    /// Helper class for Automatic Tuning Advanced Index Recommendations option state.
    /// </summary>
    [Serializable]
    internal class AutomaticTuningAdvancedIndexRecommendationsOptionHelper : OptionsHelper<AutomaticTuningOptionState>
    {
        private AutomaticTuningAdvancedIndexRecommendationsOptionHelper()
        {
            AddOptionMapping(AutomaticTuningOptionState.Off, CodeGenerationSupporter.Off);
            AddOptionMapping(AutomaticTuningOptionState.On, CodeGenerationSupporter.On);
            AddOptionMapping(AutomaticTuningOptionState.Default, CodeGenerationSupporter.Default);
        }

        internal static readonly AutomaticTuningAdvancedIndexRecommendationsOptionHelper Instance = new AutomaticTuningAdvancedIndexRecommendationsOptionHelper();
    }
}
