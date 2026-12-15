#:property OutputType=Library

namespace MiddleEarth;

public closed record Realm;
public record Shire : Realm;
public record Gondor(string Steward) : Realm;
public record Mordor : Realm;
