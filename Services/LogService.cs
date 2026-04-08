using System;
using System.Collections.Generic;
using System.IO;

namespace AgenciaTurismo.Services
{
    public class LogService
    {
        // Lista estática para armazenar logs em memória
        private static readonly List<string> _memoryLogs = new();

        // Propriedade pública para leitura dos logs em memória
        public static List<string> MemoryLogs => _memoryLogs;

        // Método para registrar log no console
        public void LogToConsole(string mensagem)
        {
            Console.WriteLine($"[Console] {mensagem}");
        }

        // Método para registrar log em arquivo
        public void LogToFile(string mensagem)
        {
            string pastaLogs = Path.Combine(Directory.GetCurrentDirectory(), "LogsSistema");
            string caminhoArquivo = Path.Combine(pastaLogs, "log.txt");

            if (!Directory.Exists(pastaLogs))
            {
                Directory.CreateDirectory(pastaLogs);
            }

            File.AppendAllText(caminhoArquivo, $"[File] {mensagem}{Environment.NewLine}");
        }

        // Método para registrar log em memória
        public void LogToMemory(string mensagem)
        {
            _memoryLogs.Add($"[Memory] {mensagem}");
        }
    }
}