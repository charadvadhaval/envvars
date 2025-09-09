using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EnvironmentVariables.Framework
{
    public class EnvVarsService : IEnvVarsService
    {
        private readonly EnvVarsOptions _options;
        private readonly List<string> _sensitivePatterns = new List<string>
        {
            "password", "secret", "key", "token", "connectionstring", "connection_string"
        };

        public EnvVarsService(EnvVarsOptions options)
        {
            _options = options;
        }

        public Dictionary<string, string> GetEnvironmentVariables()
        {
            var envVars = Environment.GetEnvironmentVariables()
                .Cast<System.Collections.DictionaryEntry>()
                .ToDictionary(
                    entry => entry.Key.ToString(),
                    entry => entry.Value?.ToString() ?? string.Empty
                );

            return FilterEnvironmentVariables(envVars);
        }

        private Dictionary<string, string> FilterEnvironmentVariables(Dictionary<string, string> envVars)
        {
            var filteredVars = new Dictionary<string, string>();

            foreach (var envVar in envVars)
            {
                if (ShouldIncludeVariable(envVar.Key, envVar.Value))
                {
                    filteredVars[envVar.Key] = _options.ShowSensitiveVariables || !IsSensitiveVariable(envVar.Key) 
                        ? envVar.Value 
                        : "***HIDDEN***";
                }
            }

            return filteredVars;
        }

        private bool ShouldIncludeVariable(string key, string value)
        {
            // Apply custom filter first
            if (_options.CustomFilter != null && !_options.CustomFilter(key))
                return false;

            // Check exclude patterns
            if (_options.ExcludePatterns.Any(pattern => 
                Regex.IsMatch(key, pattern, RegexOptions.IgnoreCase)))
                return false;

            // If include patterns are specified, only include matching variables
            if (_options.IncludePatterns.Any())
            {
                return _options.IncludePatterns.Any(pattern => 
                    Regex.IsMatch(key, pattern, RegexOptions.IgnoreCase));
            }

            return true;
        }

        private bool IsSensitiveVariable(string key)
        {
            return _sensitivePatterns.Any(pattern => 
                key.ToLowerInvariant().Contains(pattern));
        }
    }
}