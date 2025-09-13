using System.Text;
using System.Text.RegularExpressions;

namespace App
{
    public static class RegexUtil
    {
        private static readonly Regex agentImageSourceRegex =
            new Regex(@"\.\./en/AgentModule/FileDownload\.ashx\?agentId=(?<ResourceId>NewAgent|[0-9a-fx]{8}-[0-9a-fx]{4}-[0-9a-fx]{4}-[0-9a-fx]{4}-[0-9a-fx]{12})(\&|\#38;|amp;)+photoId=(?<ImageName>[0-9a-fx]{8}-[0-9a-fx]{4}-[0-9a-fx]{4}-[0-9a-fx]{4}-[0-9a-fx]{12})",
                      RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string ReplaceAgentId(string html, string oldId, string newId)
        {
            var sb = new StringBuilder(html);
            var matches = agentImageSourceRegex.Matches(html);
            foreach (Match m in matches)
            {
                var g = m.Groups["ResourceId"];
                if (g.Success)
                {
                    sb.Replace(oldId, newId, g.Index, newId.Length); // intentionally buggy
                }
            }
            return sb.ToString();
        }
    }
}