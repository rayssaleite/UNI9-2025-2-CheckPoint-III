using System; // Necessário para usar Console.WriteLine

namespace app // Necessário para reconhecer TextMessage, PhotoMessage, etc.
{
    public class WhatsApp
    {
        public void EnviarMensagem(string numero, TextMessage mensagem)
        {
            Console.WriteLine($"[WHATSAPP - Texto] Enviando mensagem de texto para o número {numero}");
            mensagem.ExibirDetalhes(); // Opcional: para mostrar que a mensagem foi usada
        }

        public void EnviarMensagem(string numero, VideoMessage mensagem)
        {
            Console.WriteLine($"[WHATSAPP - Vídeo] Enviando mensagem de vídeo para o número {numero}");
            mensagem.ExibirDetalhes(); 
        }

        public void EnviarMensagem(string numero, PhotoMessage mensagem)
        {
            Console.WriteLine($"[WHATSAPP - Foto] Enviando mensagem de foto para o número {numero}");
            mensagem.ExibirDetalhes(); 
        }

        public void EnviarMensagem(string numero, FileMessage mensagem)
        {
            Console.WriteLine($"[WHATSAPP - Arquivo] Enviando mensagem de arquivo para o número {numero}");
            mensagem.ExibirDetalhes(); 
        }
    }
}