using System;
using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Models
{
    public delegate void CapacityReachedEventHandler(string mensagem);

    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        public string NomeCliente { get; set; } = string.Empty;

        public DateTime DataReserva { get; set; } = DateTime.Now;

        // FK e navegação para Cliente (1-*)
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        // FK e navegação para PacoteTuristico (1-*)
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }

        // Evento e método estáticos (Exercício 4)
        public static event CapacityReachedEventHandler? CapacityReached;

        public static bool TentarReservar(PacoteTuristico pacote, string nomeCliente)
        {
            if (pacote.ReservasAtuais >= pacote.CapacidadeMaxima)
            {
                OnCapacityReached(
                    $"Tentativa bloqueada para '{pacote.Titulo}'. Capacidade: {pacote.CapacidadeMaxima}. Reservas: {pacote.ReservasAtuais}."
                );
                return false;
            }

            pacote.ReservasAtuais++;

            if (pacote.ReservasAtuais == pacote.CapacidadeMaxima)
            {
                OnCapacityReached($"Pacote '{pacote.Titulo}' lotado ({pacote.CapacidadeMaxima} vagas).");
            }

            return true;
        }

        protected static void OnCapacityReached(string mensagem)
        {
            CapacityReached?.Invoke(mensagem);
        }
    }
}