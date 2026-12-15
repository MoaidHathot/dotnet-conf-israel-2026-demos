#!/usr/bin/env dotnet
#:include Models/*.cs
#:include Helpers/Narrator.cs
#:include Riddles/SpeakFriend.cs

using MiddleEarth;

var quest = new Quest("Enter the Mines of Moria", From: "Hollin", To: "Lothlorien");

Narrator.Announce(quest);
