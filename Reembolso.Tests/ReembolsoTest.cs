using Reembolso.Domain;
using Reembolso.Application;

namespace Reembolso.Tests;

public class ProcessadorReembolsoTests
{
    [Fact]
    public void ConsultaMedica_DeveReembolsar80PorCentoAteLimite()
    {
        var pedidos = new[] {
            new PedidoReembolso { Id = 1, TipoProcedimento = TipoProcedimento.ConsultaMedica, DataProcedimento = DateTime.Now, ValorPago = 800, ClienteId = 1 }
        };
        var processador = new ProcessadorReembolso();
        var result = processador.Processar(pedidos).First();
        Assert.Equal(500, result.ValorReembolsado); // 80%: 640, limitado a 500
        Assert.Equal("Aprovado", result.Status);
    }

    [Fact]
    public void ForaDoPrazo_DeveRejeitar()
    {
        var pedidos = new[] {
            new PedidoReembolso { Id = 2, TipoProcedimento = TipoProcedimento.ExameImagem, DataProcedimento = DateTime.Now.AddDays(-91), ValorPago = 200, ClienteId = 2 }
        };
        var processador = new ProcessadorReembolso();
        var result = processador.Processar(pedidos).First();
        Assert.Equal(0, result.ValorReembolsado);
        Assert.Equal("Rejeitado", result.Status);
    }

    [Fact]
    public void Fraude_PorQuantidade_DeveMarcarSuspeitoFraude()
    {
        var now = DateTime.Now;
        var pedidos = Enumerable.Range(1, 6).Select(i =>
            new PedidoReembolso {
                Id = i,
                TipoProcedimento = TipoProcedimento.ExameImagem,
                DataProcedimento = now.AddDays(-(5 - i)),
                ValorPago = 100,
                ClienteId = 101
            }
        ).ToList();
        var processador = new ProcessadorReembolso();
        var result = processador.Processar(pedidos);
        Assert.Equal("Suspeito de Fraude", result.Last().Status);
    }

    [Fact]
    public void Fraude_PorValor_DeveMarcarSuspeitoFraude()
    {
        var now = DateTime.Now;
        var pedidos = Enumerable.Range(1, 5).Select(i =>
            new PedidoReembolso {
                Id = i,
                TipoProcedimento = TipoProcedimento.ExameImagem,
                DataProcedimento = now.AddDays(-(5 - i)),
                ValorPago = 333,
                ClienteId = 102
            }
        ).ToList();
        // 5 pedidos * 333 * 0,9 = 1498,5 (< 1500)
        // Adiciona um sexto para explodir
        pedidos.Add(new PedidoReembolso {
            Id = 6,
            TipoProcedimento = TipoProcedimento.ExameImagem,
            DataProcedimento = now,
            ValorPago = 50,
            ClienteId = 102
        });
        var processador = new ProcessadorReembolso();
        var result = processador.Processar(pedidos);
        Assert.Equal("Suspeito de Fraude", result.Last().Status);
    }
    
    [Fact]
    public void ExameLaboratorial_DeveReembolsar70PorCento()
    {
        var pedidos = new[] {
            new PedidoReembolso { Id = 3, TipoProcedimento = TipoProcedimento.ExameLaboratorial, DataProcedimento = DateTime.Now, ValorPago = 200, ClienteId = 3 }
        };
        var processador = new ProcessadorReembolso();
        var result = processador.Processar(pedidos).First();
        Assert.Equal(140, result.ValorReembolsado); // 70% de 200
        Assert.Equal("Aprovado", result.Status);
    }
}
