using System;
using System.Collections.Generic;
using System.Security;
using UiPath.CodedWorkflows;

namespace ACME2.code
{
    /// <summary>
    /// Retrieves the "Acme Login" credential via GetCredential.Execute()
    /// and delegates to xaml\login.xaml.
    /// </summary>
    public class PerformLogin : CodedWorkflow
    {
        [Workflow]
        public void Execute()
        {
            // Use the shared static method — any extra logic in GetCredential
            // (caching, retry, audit) runs here, not just the raw XAML call.
            var rwf = (string p, IDictionary<string, object> a) => RunWorkflow(p, a);
            var (username, password) = GetCredential.Run(rwf);

            Log($"Logging in as {username}", LogLevel.Info);

            RunWorkflow("xaml\\login.xaml", new Dictionary<string, object>
            {
                { "in_Username", username },
                { "in_Password", password }
            });

            Log("Login completed.", LogLevel.Info);
        }
    }
}
