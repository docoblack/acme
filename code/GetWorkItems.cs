using System;
using System.Collections.Generic;
using System.Data;
using UiPath.CodedWorkflows;

namespace ACME2.code
{
    /// <summary>
    /// Invokes xaml\GetWorkItems.xaml to extract the work items table.
    ///
    /// Call from any CodedWorkflow:
    ///   var rwf = (string p, IDictionary&lt;string, object&gt; a) => RunWorkflow(p, a);
    ///   DataTable items = GetWorkItems.Run(rwf);
    /// </summary>
    public class GetWorkItems : CodedWorkflow
    {
        /// <summary>
        /// Shared extraction logic — add future orchestration (filtering,
        /// caching, error handling) here and both callers pick it up.
        /// </summary>
        public static DataTable Run(
            Func<string, IDictionary<string, object>, IDictionary<string, object>> runWorkflow)
        {
            var outputs = runWorkflow("xaml\\GetWorkItems.xaml", new Dictionary<string, object>());

            var dt = (DataTable)outputs["out_items"];

            // Normalize column names (common gotcha with web extraction)
            foreach (DataColumn col in dt.Columns)
                col.ColumnName = col.ColumnName.Trim();

            return dt;
        }

        [Workflow]
        public void Execute()
        {
            var rwf = (string p, IDictionary<string, object> a) => RunWorkflow(p, a);
            DataTable items = Run(rwf);

            Log($"Extracted {items.Rows.Count} work items.", LogLevel.Info);
        }
    }
}
