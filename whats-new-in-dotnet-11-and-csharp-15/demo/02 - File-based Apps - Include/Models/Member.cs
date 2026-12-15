namespace MiddleEarth;

public enum Race { Hobbit, Maia, Man, Elf, Dwarf }

public record Member(string Name, Race Race);
