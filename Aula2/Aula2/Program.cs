using AssistenteDeCelulares;

Console.WriteLine("=== SISTEMA DE ASSISTENTE===");
Console.WriteLine();

AssistenciaCelulares cell = new AssistenciaCelulares();

Console.Write("Digite o nome do profissional: ");
cell.Tecnico = Console.ReadLine();

Console.Write("Quantidade de aparelhos no lote: ");
cell.CapacidadeTotalAparelhos = int.Parse(Console.ReadLine());

Console.Write("Digite o percentual de aparelhos consertados: ");
cell.PorcentagemPronta = double.Parse(Console.ReadLine());

Console.Write("Digite a velocidade de atendimento por hora: ");
cell.TaxaReparoPorHora = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\n--- CONTROLE DE ORDENS E SERVIÇOS ---");
Console.WriteLine($"Técnico: {cell.Tecnico.Trim().ToUpper()}");
Console.WriteLine($"Total de Aparelhos faltantes: {^cell.CalcularAparelhosFaltantes():F1}");
Console.WriteLine($"Tempo estimado em horas para concluir reparos restantes: {cell.CalcularTempoRestanteHoras():F2} hora(s)");
Console.WriteLine($"Valor financeiro: R$ {cell.ReparoExpresso():N2}");
