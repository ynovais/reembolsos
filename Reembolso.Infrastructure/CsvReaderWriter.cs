using System.Globalization;
using System.Text;
using Reembolso.Domain;
using Reembolso.Application;

namespace Reembolso.Infrastructure;

public static class CsvReaderWriter
{
    public static List<PedidoReembolso> LerCsv(TextReader reader)
    {
        var result = new List<PedidoReembolso>();
        string? line;
        bool headerLido = false;
        while ((line = reader.ReadLine()) != null)
        {
            if (!headerLido)
            {
                headerLido = true;
                continue;
            }
            if (string.IsNullOrWhiteSpace(line)) continue;
            var fields = line.Split(',');
            if (fields.Length < 5) continue;

            var pedido = new PedidoReembolso
            {
                Id = int.Parse(fields[0]),
                TipoProcedimento = ParseTipoProcedimento(fields[1]),
                DataProcedimento = DateTime.Parse(fields[2], CultureInfo.InvariantCulture),
                ValorPago = decimal.Parse(fields[3], CultureInfo.InvariantCulture),
                ClienteId = int.Parse(fields[4])
            };
            result.Add(pedido);
        }
        return result;
    }

    // Novo: função para remover acentos e normalizar
    private static string RemoverAcentos(string texto)
    {
        if (texto == null) return string.Empty;
        var normalized = texto.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private static TipoProcedimento ParseTipoProcedimento(string s)
    {
        if (s == null) return TipoProcedimento.Outros;
        var normalizado = RemoverAcentos(s.Trim()).ToLowerInvariant();
        switch (normalizado)
        {
            case var str when str.Contains("consulta medica") || str.Contains("consulta médica") || str.Contains("Consulta Médica"): return TipoProcedimento.ConsultaMedica;
            case var str when str.Contains("exame de imagem") || str.Contains("exame de imagem"): return TipoProcedimento.ExameImagem;
            case var str when str.Contains("exame laboratorial"): return TipoProcedimento.ExameLaboratorial;
            default: return TipoProcedimento.Outros;
        }
    }

    public static void EscreverCsv(TextWriter writer, IEnumerable<Reembolso.Application.ResultadoProcessamento> resultados)
    {
        writer.WriteLine("Id,TipoProcedimento,DataProcedimento,ValorPago,ValorReembolsado,ClienteId,Status");
        foreach (var r in resultados)
        {
            writer.WriteLine($"{r.Id},{r.TipoProcedimento},{r.DataProcedimento:yyyy-MM-dd},{r.ValorPago},{r.ValorReembolsado},{r.ClienteId},{r.Status}");
        }
    }
}
