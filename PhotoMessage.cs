using System;

namespace app
{
    // PhotoMessage herda da classe base Mensagem
    public class PhotoMessage : Mensagem
    {
        
        public string CaminhoArquivo { get; set; }

        public PhotoMessage(string conteudo, string caminhoArquivo)
            : base(conteudo) // Chama o construtor da classe base (Mensagem)
        {
            this.CaminhoArquivo = caminhoArquivo;
        }

        public override void ExibirDetalhes()
        {
            
            Console.WriteLine($"[FOTO] Conteúdo: {Conteudo}");
            Console.WriteLine($"Arquivo: {CaminhoArquivo}");
            
            Console.WriteLine($"Enviado em: {DataEnvio}"); 
        }
    }
}