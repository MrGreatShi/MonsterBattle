public enum MonsterName
{
    Capsule,
    Sphere,
    Cube
}
public static class MonsterGroup
{
    public static string ToName(this MonsterName monsterName)
    {
        switch (monsterName)
        {
            case MonsterName.Capsule:
                return "CapsuleMonster";
            case MonsterName.Sphere:
                return "SphereMonster";
            case MonsterName.Cube:
                return "CubeMonster";
            default:
                return "UnknownMonster";
        }
    }
}
