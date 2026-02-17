using System.Collections.Generic;

namespace WebApp_Auth_NET_Groups.Utils
{
    public static class GroupHelper
    {
        // Map Azure AD Group Object IDs to friendly names
        private static readonly Dictionary<string, string> GroupNames = new Dictionary<string, string>
        {
            { "e2b87c05-3c9e-487b-b09e-b64a595b5543", "ADAppTestGroup" },
            { "87654321-4321-4321-4321-210987654321", "Users" },
            { "abcdef12-3456-7890-abcd-ef1234567890", "Managers" }
            // Add your actual Azure AD group object IDs here
        };

        public static string GetFriendlyName(string groupId)
        {
            return GroupNames.ContainsKey(groupId) ? GroupNames[groupId] : groupId;
        }
    }
}