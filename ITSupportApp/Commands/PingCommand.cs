// Commands/PingCommand.cs
using System;
using System.Net.NetworkInformation;

namespace ITSupportApp.Commands
{
    public class PingCommand
    {
        public static void Run(string host = "8.8.8.8")
        {
            try
            {
                Ping ping = new Ping();
                PingReply reply = ping.Send(host);

                if (reply.Status == IPStatus.Success)
                {
                    Console.WriteLine($"Ping para {host} bem-sucedido:");
                    Console.WriteLine($"Tempo: {reply.RoundtripTime}ms");
                    Console.WriteLine($"Endereço: {reply.Address}");
                }
                else
                {
                    Console.WriteLine($"Ping falhou: {reply.Status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro no ping: " + ex.Message);
            }
        }
    }
}
