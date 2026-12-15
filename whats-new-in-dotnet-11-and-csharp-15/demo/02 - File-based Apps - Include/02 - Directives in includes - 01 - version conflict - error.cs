#!/usr/bin/env dotnet
#:package Humanizer.Core@3.0.10
#:include Models/*.cs
#:include Helpers/Narrator.cs
#:include Helpers/Chronicle.cs

using Humanizer;
using MiddleEarth;

var quest = new Quest("Destroy the One Ring", From: "Rivendell", To: "Mount Doom");

Narrator.Announce(quest);
Narrator.Say($"Once there were {Chronicle.Count("ring", 20)} of power.");
Narrator.Say($"The quest began {DateTime.UtcNow.AddDays(-17).Humanize()}.");
