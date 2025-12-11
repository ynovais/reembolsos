using Reembolso.Domain;

namespace Reembolso.Application;

public class ResultadoProcessamento
{
    public int Id { get; set; }
    public string TipoProcedimento { get; set; } = string.Empty;
    public DateTime DataProcedimento { get; set; }
    public decimal ValorPago { get; set; }
    public decimal ValorReembolsado { get; set; }
    public int ClienteId { get; set; }
    public string Status { get; set; } = string.Empty;
}

public interface IProcessadorReembolso
{
    IEnumerable<ResultadoProcessamento> Processar(IEnumerable<PedidoReembolso> pedidos);
}

public class ProcessadorReembolso : IProcessadorReembolso
{
    public IEnumerable<ResultadoProcessamento> Processar(IEnumerable<PedidoReembolso> pedidos)
    {
        var resultados = new List<ResultadoProcessamento>();
        var pedidosList = pedidos.ToList();
        var now = DateTime.Now;

        // Agrupar pedidos por cliente para as regras de fraude
        var gruposPorCliente = pedidosList.GroupBy(p => p.ClienteId);

        foreach (var grupo in gruposPorCliente)
        {
            var clientePedidos = grupo.OrderBy(p => p.DataProcedimento).ToList();

            for (int i = 0; i < clientePedidos.Count; i++)
            {
                var pedido = clientePedidos[i];
                var resultado = new ResultadoProcessamento
                {
                    Id = pedido.Id,
                    TipoProcedimento = pedido.TipoProcedimento.ToString().Replace("Medica", " Médica").Replace("Imagem", " de Imagem").Replace("Laboratorial", " Laboratorial"),
                    DataProcedimento = pedido.DataProcedimento,
                    ValorPago = pedido.ValorPago,
                    ClienteId = pedido.ClienteId
                };

                // Regra de prazo (90 dias)
                if ((now - pedido.DataProcedimento).TotalDays > 90)
                {
                    resultado.Status = "Rejeitado";
                    resultado.ValorReembolsado = 0;
                    resultados.Add(resultado);
                    continue;
                }

                // Regras de fraude - janela de 30 dias
                var inicioJanela = pedido.DataProcedimento.AddDays(-30);
                var pedidosUltimos30Dias = clientePedidos.Where(p => p.DataProcedimento > inicioJanela && p.DataProcedimento <= pedido.DataProcedimento).ToList();

                if (pedidosUltimos30Dias.Count > 5)
                {
                    resultado.Status = "Suspeito de Fraude";
                    resultado.ValorReembolsado = CalcularReembolso(pedido);
                    resultado.ValorReembolsado = Math.Min(resultado.ValorReembolsado, 500);
                    resultados.Add(resultado);
                    continue;
                }

                var valorTotalUltimos30Dias = pedidosUltimos30Dias.Sum(p => Math.Min(CalcularReembolso(p), 500));
                if (valorTotalUltimos30Dias > 1500)
                {
                    resultado.Status = "Suspeito de Fraude";
                    resultado.ValorReembolsado = CalcularReembolso(pedido);
                    resultado.ValorReembolsado = Math.Min(resultado.ValorReembolsado, 500);
                    resultados.Add(resultado);
                    continue;
                }

                // Processo normal
                resultado.ValorReembolsado = CalcularReembolso(pedido);
                resultado.ValorReembolsado = Math.Min(resultado.ValorReembolsado, 500);
                resultado.Status = "Aprovado";

                resultados.Add(resultado);
            }
        }

        return resultados;
    }

    private decimal CalcularReembolso(PedidoReembolso pedido)
    {
        return pedido.TipoProcedimento switch
        {
            TipoProcedimento.ConsultaMedica => pedido.ValorPago * 0.8m,
            TipoProcedimento.ExameImagem => pedido.ValorPago * 0.9m,
            TipoProcedimento.ExameLaboratorial => pedido.ValorPago * 0.7m,
            _ => pedido.ValorPago * 0.5m
        };
    }
}
