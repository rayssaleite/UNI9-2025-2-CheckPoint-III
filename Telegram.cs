using System;

namespace app // ADICIONADO: Garante que Mensagem é reconhecida
{
    public class Telegram
    {
        public void EnviarMensagemPorNumero(string numero, Mensagem mensagem) // Mensagem agora é reconhecida
        {
            Console.WriteLine($"[TELEGRAM - Número] Enviando mensagem para o número: {numero}");
            mensagem.ExibirDetalhes();
            Console.WriteLine("-------------------------------------");
        }

        public void EnviarMensagemPorUsuario(string usuario, Mensagem mensagem) // Mensagem agora é reconhecida
        {
            Console.WriteLine($"[TELEGRAM - Usuário] Enviando mensagem para o usuário: @{usuario}");
            mensagem.ExibirDetalhes();
            Console.WriteLine("-------------------------------------");
        }
    }
}