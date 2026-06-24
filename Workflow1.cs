using System;
using System.Collections.Generic;
using System.Data;
using UiPath.CodedWorkflows;
using ACME2.code;

namespace ACME2
{
    public class Workflow1 : CodedWorkflow
    {
        [Workflow]
        public void Execute()
        {
            var rwf = (string p, IDictionary<string, object> a) => RunWorkflow(p, a);
            var items = GetWorkItems.Run(rwf);

            Log($"Got {items.Rows.Count} work items.", LogLevel.Info);

            foreach (DataRow row in items.Rows)
            {
                Log($"Item: {row["WIID"]}", LogLevel.Info);
            }
        }
    }
}
