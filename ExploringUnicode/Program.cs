
using System.Text;
using System.Text.Json;

var eurekaTXT = "eureka.txt";

File.WriteAllText(eurekaTXT, "שלום", Encoding.Unicode);
//File.WriteAllText(eurekaTXT, "Eureka!");


byte[] eurekaBytes = File.ReadAllBytes(eurekaTXT);

foreach (byte b in eurekaBytes)
    Console.Write("{0} ", b);

//Console.WriteLine(Encoding.UTF16.GetString(eurekaBytes));

foreach (byte b in eurekaBytes)
    Console.Write("{0:x2} ", b);

Console.WriteLine(JsonSerializer.Serialize("ש"));

File.WriteAllText("elephant1.txt", "\uD83D\uDC18");
File.WriteAllText("elephant2.txt", "\U0001F418");