using Reembolso.Domain;
using Reembolso.Application;
using Reembolso.Infrastructure;

// Lê pedidos do stdin
var pedidos = CsvReaderWriter.LerCsv(Console.In);

// Processa pedidos
IProcessadorReembolso processador = new ProcessadorReembolso();
var resultados = processador.Processar(pedidos);

// Escreve resultados no stdout
CsvReaderWriter.EscreverCsv(Console.Out, resultados);
