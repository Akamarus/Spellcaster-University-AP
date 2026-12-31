using System;
using UniversityAP;
class ServerAddressTest {
 static void Check(string input, string expected) {
  if (ServerAddress.Parse(input).AbsoluteUri != expected) throw new Exception(input);
 }
 static void Main() {
  Check(" archipelago.gg:38281 ", "wss://archipelago.gg:38281/");
  Check("ARCHIPELAGO.GG:38282", "wss://archipelago.gg:38282/");
  Check("archipelago.gg", "wss://archipelago.gg/");
  Check("room.archipelago.gg:38283", "wss://room.archipelago.gg:38283/");
  Check("127.0.0.1:38281", "ws://127.0.0.1:38281/");
  Check("localhost:38281", "ws://localhost:38281/");
  var ipv6 = ServerAddress.Parse("[::1]:38281");
  if (!ipv6.IsLoopback || ipv6.Scheme != "ws" || ipv6.Port != 38281) throw new Exception("IPv6 loopback");
  Check("ws://archipelago.gg:38284", "ws://archipelago.gg:38284/");
  Check("wss://example.org:4000/ap", "wss://example.org:4000/ap");
  Check("notarchipelago.gg:4000", "ws://notarchipelago.gg:4000/");
  foreach (var bad in new[]{"", "https://archipelago.gg:1234", "archipelago.gg:99999", "archipelago.gg:abc"}) {
   try { ServerAddress.Parse(bad); } catch (FormatException) { continue; }
   throw new Exception("Accepted invalid address " + bad);
  }
  Console.WriteLine("14 address checks passed");
 }
}
