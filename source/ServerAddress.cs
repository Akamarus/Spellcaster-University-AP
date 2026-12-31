using System;

namespace UniversityAP {
 internal static class ServerAddress {
  internal static Uri Parse(string address) {
   string text = address.Trim();
   bool explicitScheme = text.Contains("://");
   var uri = new Uri(explicitScheme ? text : "ws://" + text, UriKind.Absolute);
   if ((uri.Scheme != "ws" && uri.Scheme != "wss") || uri.Host.Length == 0 || uri.UserInfo.Length != 0)
    throw new FormatException("Enter host:port or a WebSocket address.");
   string host = uri.Host.TrimEnd('.');
   if (!explicitScheme && (host.Equals("archipelago.gg", StringComparison.OrdinalIgnoreCase)
        || host.EndsWith(".archipelago.gg", StringComparison.OrdinalIgnoreCase)))
    return new Uri("wss://" + text, UriKind.Absolute);
   return uri;
  }
 }
}
