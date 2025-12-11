namespace Reembolso.Domain;

public enum TipoProcedimento
{
    ConsultaMedica,
    ExameImagem,
    ExameLaboratorial,
    Outros
}

public enum StatusPedido
{
    Aprovado,
    Rejeitado,
    SuspeitoDeFraude
}

public class PedidoReembolso
{
    public int Id { get; set; }
    public TipoProcedimento TipoProcedimento { get; set; }
    public DateTime DataProcedimento { get; set; }
    public decimal ValorPago { get; set; }
    public int ClienteId { get; set; }
}
