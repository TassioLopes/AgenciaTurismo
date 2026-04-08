using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AgenciaTurismo.Pages
{
    public class ViewNotesModel : PageModel
    {
        public List<string> ArquivosDisponiveis { get; set; } = new();
        public string? ConteudoArquivo { get; set; }
        public string? Mensagem { get; set; }
        public string? NomeArquivoVisualizado { get; set; }

        private readonly string _pastaFiles = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");

        public void OnGet()
        {
            CarregarListaArquivos();
        }

        public IActionResult OnPost(string conteudoNota)
        {
            if (string.IsNullOrWhiteSpace(conteudoNota))
            {
                Mensagem = "A nota não pode estar vazia.";
                CarregarListaArquivos();
                return Page();
            }

            string nomeArquivo = $"nota_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
            string caminhoCompleto = Path.Combine(_pastaFiles, nomeArquivo);

            try
            {
                System.IO.Directory.CreateDirectory(_pastaFiles);
                System.IO.File.WriteAllText(caminhoCompleto, conteudoNota, System.Text.Encoding.UTF8);
                Mensagem = $"Nota salva como '{nomeArquivo}'.";
            }
            catch (Exception ex)
            {
                Mensagem = $"Erro ao salvar: {ex.Message}";
            }

            CarregarListaArquivos();
            return Page();
        }

        public IActionResult OnGetView(string? filename)
        {
            if (string.IsNullOrEmpty(filename) || !filename.EndsWith(".txt") || filename.Contains(".."))
            {
                Mensagem = "Arquivo inválido.";
                return RedirectToPage();
            }

            string caminhoCompleto = Path.Combine(_pastaFiles, filename);
            if (!System.IO.File.Exists(caminhoCompleto))
            {
                Mensagem = "Arquivo não encontrado.";
                return RedirectToPage();
            }

            try
            {
                ConteudoArquivo = System.IO.File.ReadAllText(caminhoCompleto, System.Text.Encoding.UTF8);
                NomeArquivoVisualizado = filename;
                CarregarListaArquivos();
            }
            catch (Exception ex)
            {
                Mensagem = $"Erro ao ler: {ex.Message}";
            }

            return Page();
        }

        private void CarregarListaArquivos()
        {
            if (!System.IO.Directory.Exists(_pastaFiles))
            {
                System.IO.Directory.CreateDirectory(_pastaFiles);
            }

            ArquivosDisponiveis = System.IO.Directory.GetFiles(_pastaFiles, "*.txt")
                .Select(System.IO.Path.GetFileName)
                .OrderByDescending(f => f)
                .ToList();
        }
    }
}