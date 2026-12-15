#!/usr/bin/env dotnet
#:include Models/Member.cs
#:include Models/Quest.cs
#:include Helpers/Narrator.cs

using MiddleEarth;

Member[] fellowship =
[
    new("Frodo", Race.Hobbit),
    new("Sam", Race.Hobbit),
    new("Merry", Race.Hobbit),
    new("Pippin", Race.Hobbit),
    new("Gandalf", Race.Maia),
    new("Aragorn", Race.Man),
    new("Boromir", Race.Man),
    new("Legolas", Race.Elf),
    new("Gimli", Race.Dwarf),
];

var quest = new Quest("Destroy the One Ring", From: "Rivendell", To: "Mount Doom");

Narrator.Announce(quest);
fellowship.Dump();
