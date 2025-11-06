// TextMessage.cs
using System;

namespace app
{
    // TextMessage herda corretamente da classe Mensagem
    public class TextMessage : Mensagem 
    {
        // Chama o construtor da classe base (Mensagem)
        public TextMessage(string conteudo) 
            : base(conteudo) 
        {
            // Opcional: Adicionar lógica específica de construção, se houver
        }

        public override void ExibirDetalhes()
        {
            // O conteúdo da mensagem (herdado de Mensagem)
            Console.WriteLine($"[TEXTO] Conteúdo: {Conteudo}");
            
            // Adicionar a DataEnvio, se ela existir na classe base Mensagem
            Console.WriteLine($"Enviado em: {DataEnvio}"); 
        }
    }
}