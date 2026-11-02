namespace Core.Reports;

public sealed record MovementLine(string Sku, string Name, int Delta);

public sealed record MovementSummary(string Sku, string Name, int Moves, int NetDelta);