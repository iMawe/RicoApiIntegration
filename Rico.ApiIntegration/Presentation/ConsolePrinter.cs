
using Rico.ApiIntegration.Models;

namespace Rico.ApiIntegration.Presentation;

public class ConsolePrinter
{
    public void PrintEquipments(ApiResponse<Equipment> response)
    {
        Console.WriteLine("======================================");
        Console.WriteLine("       AVIHUB - EQUIPMENTS");
        Console.WriteLine("======================================");

        Console.WriteLine(
            $"Total de registros: {response.Pagination?.TotalRecords ?? response.Data.Count}");

        Console.WriteLine(
            $"Página: {response.Pagination?.CurrentPage ?? 1}");

        Console.WriteLine();

        foreach (var equipment in response.Data)
        {
            Console.WriteLine($"ID: {equipment.Id}");
            Console.WriteLine($"Serie: {equipment.Serie}");
            Console.WriteLine($"Modelo: {equipment.EquipmentModel}");
            Console.WriteLine($"Estado: {equipment.Status}");

            if (equipment.Relationships is not null)
            {
                Console.WriteLine(
                    $"Lote: {equipment.Relationships.BatchNumber}");

                Console.WriteLine(
                    $"Sector: {equipment.Relationships.SectorNumber}");

                Console.WriteLine(
                    $"Lado: {equipment.Relationships.SideName}");
            }

            Console.WriteLine("--------------------------------------");
        }

        Console.WriteLine("Consulta completada.");
    }
}
