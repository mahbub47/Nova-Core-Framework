using System;
using System.Collections.Generic;
using System.Text;

namespace NovaCoreFramework.Routing
{
    public class RouteMatcher
    {
        public static bool TryMatch(string pattern, string path, out Dictionary<string, string> routeParams)
        {
            routeParams = new Dictionary<string, string>();

            string[] patternSegmants = pattern.Split('/', StringSplitOptions.RemoveEmptyEntries);

            string[] pathSegments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (patternSegmants.Length != pathSegments.Length) return false;

            for(int i = 0; i < patternSegmants.Length; i++)
            {
                string patternSegment = patternSegmants[i];
                string pathSegment = pathSegments[i];

                if (patternSegment.StartsWith("{") && patternSegment.EndsWith("}"))
                {
                    string paramName = patternSegment.Trim('{','}');

                    routeParams[paramName] = pathSegment;
                }
                else
                {
                    if(!patternSegment.Equals(pathSegment, StringComparison.OrdinalIgnoreCase)) return false;
                }
            }

            return true;
        }
    }
}
