using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AgenciaTurismo.Services;

namespace AgenciaTurismo.Pages
{
    public class LogsModel : PageModel
    {
        private readonly LogService _logService;

        public string? MensagemSucesso { get; set; }

        public List<string> LogsEmMemoria { get; set; } = new();

        public LogsModel()
        {
            _logService = new LogService();
        }

        public void OnGet()
        {
            LogsEmMemoria = LogService.MemoryLogs;
        }

        public void OnPost()
        {
            string mensagem = $"Reserva criada com sucesso em {DateTime.Now:dd/MM/yyyy HH:mm:ss}.";

            // Delegate multicast com três métodos encadeados
            Action<string> registrarLog = _logService.LogToConsole;
            registrarLog += _logService.LogToFile;
            registrarLog += _logService.LogToMemory;

            // Executa todos os métodos ao mesmo tempo
            registrarLog(mensagem);

            MensagemSucesso = "Operação registrada com sucesso nos três destinos de log.";
            LogsEmMemoria = LogService.MemoryLogs;
        }
    }
}