namespace BattleTank.Domain;

public record Player(Guid Id, string Name, string TankName, Uri Endpoint);

public record Coord(int X, int Y);

public record Tank(Guid Id, string Name, byte Health, byte Shots, Coord Position);

public record Board(int Width, int Height);

public record Game(Board Board, List<Tank> Tanks, Tank Me);