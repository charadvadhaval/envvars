using System;
using System.Collections.Generic;

namespace EnvironmentVariables.Framework
{
    public class EnvVarsOptions
    {
        public string Path { get; set; } = "/env-vars";
        public bool RequireAuthorization { get; set; } = true;
        public string AuthorizationPolicy { get; set; } = "EnvVarsPolicy";
        public List<string> ExcludePatterns { get; set; } = new List<string>();
        public List<string> IncludePatterns { get; set; } = new List<string>();
        public bool ShowSensitiveVariables { get; set; } = false;
        public Func<string, bool> CustomFilter { get; set; }
    }
}