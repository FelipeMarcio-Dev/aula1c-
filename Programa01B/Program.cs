using Programa01B;

Console.WriteLine("****** SISTEMA LOJA BIKE");

//INSTANCIANDO OBJETO DA CLASSE
Bike bike = new Bike();

Console.WriteLine("Modelo Bike");
bike.Modelo = Console.ReadLine();

Console.WriteLine("Capacidade da Bateria");
bike.Bateria = double.Parse(Console.ReadLine());

Console.WriteLine("Peso Ciclista");
bike.PesoCiclista = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Quantidade estimada de recargas:");
bike.RecargaMes = int.Parse(Console.ReadLine());

//EXIBE N ATELA RESULTADO
Console.WriteLine("\n----RELATÓRIO DE DESEMPENHO DA BIKA----");
Console.WriteLine($"Bike: {bike.Modelo.ToUpper()}");
Console.WriteLine($"Autonomia Estimada: {bike.CalcularAutonomia():F1}por carga");
Console.WriteLine($"Consumo Mensal: {bike.CalcularConsumoMensal():F2} KM");
Console.WriteLine($"Custo Mensal: {bike.CalcularCustoMensal():N2}");
Console.WriteLine($"A Bike é econômica: {bike.BikeEconomica()}");