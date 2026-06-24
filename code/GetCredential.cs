using System;
using System.Collections.Generic;
using System.Security;
using UiPath.CodedWorkflows;

namespace ACME2.code
{
    /// <summary>
    /// Orchestrates credential retrieval via xaml\GetCredential.xaml.
    ///
    /// Call from any CodedWorkflow:
    ///   var rwf = (string p, IDictionary&lt;string, object&gt; a) => RunWorkflow(p, a);
    ///   var (username, password) = GetCredential.Execute(rwf);
    /// </summary>
    public class GetCredential : CodedWorkflow
    {
        /// <summary>
        /// Shared credential logic — add future orchestration (caching, retry,
        /// audit logging) here and both callers pick it up automatically.
        /// </summary>
        public static (string Username, SecureString Password) Run(
            Func<string, IDictionary<string, object>, IDictionary<string, object>> runWorkflow)
        {
            var outputs = runWorkflow("xaml\\GetCredential.xaml", new Dictionary<string, object>());
            return (
                (string)outputs["out_username"],
                (SecureString)outputs["out_password"]
            );
        }

        [Workflow]
        public void Execute()
        {
            var rwf = (string p, IDictionary<string, object> a) => RunWorkflow(p, a);
            var (username, password) = Run(rwf);

            Log($"Retrieved credential for user: {username}", LogLevel.Info);

            // username and password available for downstream use
        }
    }
}
